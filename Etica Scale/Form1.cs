using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;
using System.Media;
using System.IO.Ports;
using System.Text.RegularExpressions;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Threading; // for SemaphoreSlim
namespace Etica_Scale
{
    public partial class Form1 : Form
    {
        private SerialPort _serialPort;
        private bool _continue;
        private SoundPlayer _warnPlayer;

        string _date_time = "";
        private StringBuilder barcode;
        private const string ConfigFileName = "_setup.ini";

        string indata;
        int test_int = 0;

        // 防止警告音效短時間內被連續觸發
        private DateTime _lastWarnTime = DateTime.MinValue;

        // API 相關
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        private string apiBase = "http://192.168.28.37:8800";

        // ==========================
        // 併發防護 / 防抖 / 工作階段去重
        // ==========================
        private readonly SemaphoreSlim _scanGate = new SemaphoreSlim(1, 1); // 序列化整段掃碼流程
        private volatile bool _isScanning = false;                           // reentrancy 雙保險
        private readonly HashSet<string> _snInSession = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // 畫面期間已加入的 SN
        private string _lastScanValue = null;                                // 防抖
        private DateTime _lastScanTimeUtc = DateTime.MinValue;               // 防抖
        private const int ScanDebounceMs = 250;                              // 防抖時間窗(毫秒)

        // 檔案層鎖，避免讀寫競態（同一行程內）
        private readonly object _fileLock = new object();

        // DataGridView SN 欄位索引（預設第 3 欄：0=日期時間,1=工單號碼,2=條碼序號,3=箱號）
        private int _snColumnIndex = 2;

        // ==========================
        // TEST-SN（測試樣品序號）清單
        // ==========================
        private HashSet<string> _testSn = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private FileSystemWatcher _testSnWatcher;
        private string _testSnPath; // 由 ini 的 TestListPath 指向；若無則用預設

        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;
            barcode = new StringBuilder();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss");
            dataGridView1.DefaultCellStyle.Font = new Font(dataGridView1.Font.FontFamily, 8F);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            SetDataGridViewColumnAlignment(DataGridViewContentAlignment.MiddleCenter);

            // 嘗試以欄位名稱或標題自動判定 SN 欄位索引
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                var col = dataGridView1.Columns[i];
                if (string.Equals(col.Name, "_dgvSn", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(col.HeaderText, "SN", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(col.HeaderText, "條碼序號", StringComparison.OrdinalIgnoreCase))
                {
                    _snColumnIndex = i;
                    break;
                }
            }

            CheckComPort();        // 檢查 COM
            LoadTextBoxesContent();// 讀設定（在最後會初始化 _testSn）

            try
            {
                string soundPath = Path.Combine(Application.StartupPath, "sound", "warning.wav");
                if (File.Exists(soundPath))
                {
                    _warnPlayer = new SoundPlayer(soundPath);
                    _warnPlayer.Load();   // 預先載入
                }
            }
            catch { }
        }

        private void bt_save_path_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.ValidateNames = false;
                openFileDialog.CheckFileExists = false;
                openFileDialog.CheckPathExists = true;
                openFileDialog.FileName = "Select Folder";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string folderPath = System.IO.Path.GetDirectoryName(openFileDialog.FileName);
                    _tBSavePath.Text = folderPath;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _date_time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            label1.Text = _date_time;
        }

        // 掃碼槍防抖
        private bool ShouldIgnoreBurst(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            var now = DateTime.UtcNow;
            if (_lastScanValue != null &&
                string.Equals(_lastScanValue, value, StringComparison.OrdinalIgnoreCase) &&
                (now - _lastScanTimeUtc).TotalMilliseconds <= ScanDebounceMs)
            {
                return true;
            }
            _lastScanValue = value;
            _lastScanTimeUtc = now;
            return false;
        }

        // ==========================
        // 箱號驗證：格式只在 10 碼時檢查；錯誤則清空並回焦點
        // ==========================
        private bool IsValidCartonNumber(string cartonNum)
        {
            if (string.IsNullOrWhiteSpace(cartonNum) || cartonNum.Length != 10) return false;
            if (!cartonNum.StartsWith("SE")) return false;

            string yy = cartonNum.Substring(2, 2);
            string m = cartonNum.Substring(4, 1);
            string dd = cartonNum.Substring(5, 2);
            string seq = cartonNum.Substring(7, 3);

            if (!Regex.IsMatch(yy, @"^\d{2}$")) return false;
            if (!Regex.IsMatch(m, @"^[1-9A-Ca-c]$")) return false;
            if (!Regex.IsMatch(dd, @"^(0[1-9]|[12][0-9]|3[01])$")) return false;
            if (!Regex.IsMatch(seq, @"^[0-9A-Z]{3}$")) return false;

            return true;
        }

        // 檢查箱號長度與格式（掃碼前檢查用）
        private bool PrecheckCartonForScan()
        {
            string s = _tBCartonNum.Text?.Trim() ?? "";
            if (s.Length == 10)
            {
                if (!IsValidCartonNumber(s))
                {
                    PlayWarningSound();
                    MessageBox.Show(
                        "箱號格式不符規則。\n\n範例：SE25A16007",
                        "箱號格式異常",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    _tBCartonNum.Clear();
                    _tBCartonNum.Focus();
                    return false;
                }
                return true;
            }
            else if (s.Length == 0)
            {
                // 空白交由後段工單/箱號不可為空的檢查
                return false;
            }
            else
            {
                // 未滿10碼，尚未定型，不提示，只是不進入掃碼處理
                return false;
            }
        }

        // Start 前的箱號確認（強制必須10碼正確）
        private bool EnsureCartonForStart()
        {
            string s = _tBCartonNum.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(s))
            {
                MessageBox.Show("箱號不可為空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tBCartonNum.Focus();
                return false;
            }
            if (s.Length != 10 || !IsValidCartonNumber(s))
            {
                //PlayWarningSound();
                MessageBox.Show(
                    "箱號需為 10 碼並符合 SEYYMDDXXX 規則。\n\n範例：SE25A16007",
                    "箱號格式異常",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                _tBCartonNum.Focus();
                return false;
            }
            return true;
        }

        // === 解析掃碼序號，取生產日期與運輸別 ===
        // 條碼格式假設：
        //   9856791080-000000000000000-0-20LE0BW1002-07082025-E10000005
        //   [0]固定  [1]固定          [2]固定
        //   [3]20LE0BW1002 (最後一碼:運輸別 1=空運(未啟用),2=海/陸)
        //   [4]07082025 (DDMMYYYY 生產日期)
        //   [5]E10000005 (流水號)
        private bool TryParseSnInfo(
            string sn,
            out DateTime prodDate,
            out char shipCode,
            out string errorMsg)
        {
            prodDate = DateTime.MinValue;
            shipCode = '\0';
            errorMsg = null;

            var parts = sn.Split('-');
            if (parts.Length < 5)
            {
                errorMsg = "序號格式不完整(段數不足)。";
                return false;
            }

            // 運輸別碼 = 第4段最後一碼
            string shipSegment = parts[3];
            if (string.IsNullOrEmpty(shipSegment))
            {
                errorMsg = "運輸別欄位異常。";
                return false;
            }
            shipCode = shipSegment[shipSegment.Length - 1];

            // 生產日期 = 第5段 (DDMMYYYY)
            string dateSegment = parts[4];
            if (dateSegment.Length != 8)
            {
                errorMsg = "生產日期欄位長度錯誤。";
                return false;
            }

            string dd = dateSegment.Substring(0, 2);
            string mm = dateSegment.Substring(2, 2);
            string yyyy = dateSegment.Substring(4, 4);

            if (!int.TryParse(dd, out int day) ||
                !int.TryParse(mm, out int month) ||
                !int.TryParse(yyyy, out int year))
            {
                errorMsg = "生產日期欄位格式錯誤(非數字)。";
                return false;
            }

            try
            {
                prodDate = new DateTime(year, month, day);
            }
            catch
            {
                errorMsg = "生產日期不是有效的日曆日期。";
                return false;
            }

            return true;
        }

        // === 生產日期 ±7 天檢查 ===
        // 基準日 = dataGridView1 第一列的SN所解析出的生產日
        private bool CheckProdDateWithinRangeAgainstGrid(DateTime newProdDate, out string errorMsg)
        {
            errorMsg = null;

            // 若目前畫面還沒有任何資料列，沒有基準可比，直接通過
            if (dataGridView1.Rows.Count == 0)
            {
                return true;
            }

            // 取第一列 SN 欄位值
            DataGridViewRow firstRow = dataGridView1.Rows[0];
            object firstSnObj = firstRow.Cells[_snColumnIndex].Value;
            if (firstSnObj == null)
            {
                // 如果第一列竟然沒有 SN，就視同無基準，放行
                return true;
            }

            string firstSn = firstSnObj.ToString();
            if (!TryParseSnInfo(firstSn, out DateTime baseProdDate, out _, out string parseErrBase))
            {
                // 若第一筆SN解析不到日期，為避免線上卡死放行
                // （如需嚴格，可改為攔截）
                return true;
            }

            double diffDaysAbs = Math.Abs((newProdDate - baseProdDate).TotalDays);
            if (diffDaysAbs > 7.0)
            {
                errorMsg =
                    "生產日期超出允許範圍。\n" +
                    $"第一筆：{baseProdDate:yyyy-MM-dd}\n" +
                    $"本筆：{newProdDate:yyyy-MM-dd}\n" +
                    $"允許差距：±7天";
                return false;
            }

            return true;
        }

        private async void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != (char)Keys.Enter)
            {
                barcode.Append(e.KeyChar);
            }
            else
            {
                if (barcode.Length > 0)
                {
                    // 若目前焦點在箱號欄位，代表使用者只是在輸入箱號按 Enter，不視為掃碼
                    if (ActiveControl == _tBCartonNum) return;

                    string raw = barcode.ToString();
                    barcode.Clear();

                    // 先檢查箱號（10碼才檢查格式；不足10碼則不處理掃碼）
                    if (!PrecheckCartonForScan()) return;

                    // 修正可能的雙重掃碼 (AABB...→AB...)
                    string barcodeValue = FixDoubleScanIfNeeded(raw).Trim();

                    // 從整串掃碼內容中抽出真正的 SN 主體（排除前後雜訊）
                    barcodeValue = ExtractSerialCore(barcodeValue);

                    // 防抖，避免極短時間內相同值重送
                    if (ShouldIgnoreBurst(barcodeValue)) return;

                    // 進入序列化區段，避免 await 期間第二次進入
                    await _scanGate.WaitAsync().ConfigureAwait(true);
                    try
                    {
                        if (_isScanning) return;
                        _isScanning = true;

                        // 基本欄位不得為空
                        if (string.IsNullOrWhiteSpace(_tBCartonNum.Text) ||
                            string.IsNullOrWhiteSpace(_tBWoNum.Text))
                        {
                            MessageBox.Show("工號 / 箱號不可為空!");
                            return;
                        }

                        // 解析本筆 SN 生產日期
                        if (!TryParseSnInfo(barcodeValue, out DateTime newProdDate, out char shipCode, out string parseErr))
                        {
                            PlayWarningSound();
                            MessageBox.Show(parseErr, "序號解析失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // 檢查生產日是否與畫面第一筆 ±7 天內
                        if (!CheckProdDateWithinRangeAgainstGrid(newProdDate, out string rangeErr))
                        {
                            PlayWarningSound();
                            MessageBox.Show(rangeErr, "生產日異常", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // 本批次畫面期間 SN 去重（早於 DataGridView 檢查）
                        if (_snInSession.Contains(barcodeValue)) return;

                        // 檢查是否重複或格式不符
                        string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
                        string filePath = Path.Combine(_tBSavePath.Text, fileName);

                        // 1. 先查畫面上的 dgv
                        if (BarcodeExistsInDataGridView(barcodeValue))
                            return;

                        if (!IsValidSerialNumber(barcodeValue))
                        {
                            MessageBox.Show("序號格式不符。");
                            return;
                        }

                        // 2. 測試樣品碼攔截（於呼叫 API 前最省成本）
                        if (IsTestSampleSn(barcodeValue))
                        {
                            PlayWarningSound();
                            MessageBox.Show("偵測到『測試樣品序號』，已中止加入清單。", "告警", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        // 3. 再檢查今天 txt 檔 (SavePath\yyyyMMdd.txt)
                        //if (CheckIfCsvContainsValue(filePath, barcodeValue))
                        //    return;

                        // 4. 最後才去 C:\shopfloor 找歷史資料
                        if (CheckShopfloorForDuplicateSN(barcodeValue, out string foundFile, out string foundCarton))
                        {
                            PlayWarningSound();
                            MessageBox.Show(
                                $"此序號已存在於歷史資料：\n\n" +
                                $"檔案：{foundFile}\n" +
                                $"箱號：{foundCarton}\n\n" +
                                $"請勿重複使用。",
                                "序號已存在",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            return;
                        }

                        // 呼叫 API 驗證
                        try
                        {
                            var (ok, errors, _) = await ValidateSnWithApiAsync(barcodeValue).ConfigureAwait(true);
                            if (!ok)
                            {
                                string msg = "以下工站未通過：\n" +
                                             string.Join("\n", errors.Select(s => "• " + s));
                                PlayWarningSound();
                                MessageBox.Show(msg, "告警", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            PlayWarningSound();
                            MessageBox.Show(
                                "查詢 API 發生錯誤：" + Environment.NewLine + ex.Message,
                                "告警",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            return;
                        }

                        // 全部通過才加入資料列
                        dataGridView1.Rows.Add(
                            _date_time,
                            _tBWoNum.Text,
                            barcodeValue,
                            _tBCartonNum.Text
                        );

                        // 記錄工作階段 SN，避免重複掃入
                        _snInSession.Add(barcodeValue);
                    }
                    finally
                    {
                        _isScanning = false;
                        _scanGate.Release();
                    }
                }
            }
        }

        private void Form1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) e.IsInputKey = true;
        }

        public static bool IsValidSerialNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            // 先抽出真正的 SN 主體
            string s = ExtractSerialCore(input);

            // 嚴格格式：六段，固定長度，只含英數字
            string pattern = @"^[A-Za-z0-9]{10}-[A-Za-z0-9]{15}-[A-Za-z0-9]{1}-[A-Za-z0-9]{11}-[A-Za-z0-9]{8}-[A-Za-z0-9]{9}$";
            return Regex.IsMatch(s, pattern);
        }


        // 修正「雙重掃碼」(AABBCC → ABC)
        private static string FixDoubleScanIfNeeded(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            if (s.Length % 2 == 0)
            {
                bool looksDoubled = true;
                for (int i = 0; i < s.Length; i += 2)
                {
                    if (s[i] != s[i + 1])
                    {
                        looksDoubled = false;
                        break;
                    }
                }
                if (looksDoubled)
                {
                    var sb = new StringBuilder(s.Length / 2);
                    for (int i = 0; i < s.Length; i += 2)
                        sb.Append(s[i]);
                    return sb.ToString();
                }
            }
            return s;
        }

        private bool BarcodeExistsInDataGridView(string barcodeValue)
        {
            // 以欄位索引為主，若異常則 fallback 全欄掃描
            if (_snColumnIndex >= 0 && _snColumnIndex < dataGridView1.Columns.Count)
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    var val = row.Cells[_snColumnIndex].Value;
                    if (val != null && val.ToString() == barcodeValue) return true;
                }
                return false;
            }
            else
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value != null && cell.Value.ToString() == barcodeValue) return true;
                    }
                }
                return false;
            }
        }

        private void SetDataGridViewColumnAlignment(DataGridViewContentAlignment alignment)
        {
            foreach (DataGridViewColumn column in dataGridView1.Columns)
                column.DefaultCellStyle.Alignment = alignment;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveTextBoxesContent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadTextBoxesContent();
            RecSerial();
        }

        private void SaveTextBoxesContent()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(ConfigFileName))
                {
                    writer.WriteLine($"WoNum={_tBWoNum.Text}");
                    writer.WriteLine($"MaxWeight={_tBMaxWeight.Text}");
                    writer.WriteLine($"MinWeight={_tBMinWeight.Text}");
                    writer.WriteLine($"SavePath={_tBSavePath.Text}");
                    var sel = comboBoxComPorts.SelectedItem;
                    writer.WriteLine($"ComPort={(sel == null ? "" : sel.ToString())}");

                    // 將 TestListPath 寫回（如已初始化）
                    if (!string.IsNullOrWhiteSpace(_testSnPath))
                        writer.WriteLine($"TestListPath={_testSnPath}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving textboxes content: {ex.Message}");
            }
        }

        private void LoadTextBoxesContent()
        {
            try
            {
                if (File.Exists(ConfigFileName))
                {
                    using (StreamReader reader = new StreamReader(ConfigFileName))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line.StartsWith("WoNum="))
                                _tBWoNum.Text = line.Substring("WoNum=".Length);
                            else if (line.StartsWith("MaxWeight="))
                                _tBMaxWeight.Text = line.Substring("MaxWeight=".Length);
                            else if (line.StartsWith("MinWeight="))
                                _tBMinWeight.Text = line.Substring("MinWeight=".Length);
                            else if (line.StartsWith("SavePath="))
                                _tBSavePath.Text = line.Substring("SavePath=".Length);
                            else if (line.StartsWith("ComPort="))
                            {
                                string defaultPort = line.Substring("ComPort=".Length);
                                if (comboBoxComPorts.Items.Contains(defaultPort))
                                    comboBoxComPorts.SelectedItem = defaultPort;
                                else if (comboBoxComPorts.Items.Count > 0)
                                    comboBoxComPorts.SelectedIndex = 0;
                            }
                            else if (line.StartsWith("TestListPath=", StringComparison.OrdinalIgnoreCase))
                            {
                                _testSnPath = line.Substring("TestListPath=".Length).Trim();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Config file not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading textboxes content: {ex.Message}");
            }

            // 初始化 TEST-SN 路徑與清單（若 ini 未提供，使用預設值）
            if (string.IsNullOrWhiteSpace(_testSnPath))
                _testSnPath = Path.Combine(Application.StartupPath, "test_sn_list.txt");

            InitTestSnList(_testSnPath);
        }

        // 初始化 TEST-SN：載入與監看
        private void InitTestSnList(string path)
        {
            try
            {
                LoadTestSnList(path);
                WatchTestSnList(path);
            }
            catch { /* ignore */ }
        }

        private void LoadTestSnList(string path)
        {
            _testSn.Clear();
            if (!File.Exists(path)) return;

            foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
            {
                var s = line.Trim();
                if (s.Length == 0 || s.StartsWith("#")) continue;
                _testSn.Add(s);
            }
        }

        private void WatchTestSnList(string path)
        {
            try { _testSnWatcher?.Dispose(); } catch { }
            var dir = Path.GetDirectoryName(path);
            var name = Path.GetFileName(path);
            if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir)) return;

            _testSnWatcher = new FileSystemWatcher(dir, name)
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName
            };
            _testSnWatcher.Changed += (s, e) => { try { LoadTestSnList(path); } catch { } };
            _testSnWatcher.Created += (s, e) => { try { LoadTestSnList(path); } catch { } };
            _testSnWatcher.Renamed += (s, e) => { try { LoadTestSnList(path); } catch { } };
            _testSnWatcher.EnableRaisingEvents = true;
        }

        private bool IsTestSampleSn(string sn)
        {
            // 直接在集合中查找（已忽略大小寫）
            return _testSn.Contains(sn);
        }

        private void SaveDataGridViewToCsv()
        {
            string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
            string filePath = Path.Combine(_tBSavePath.Text, fileName);

            try
            {
                StringBuilder csvContent = new StringBuilder();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    object dgvSnValue = row.Cells[_snColumnIndex].Value; // 使用索引
                    if (dgvSnValue != null)
                    {
                        StringBuilder rowData = new StringBuilder();
                        rowData.Append("Map");
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            rowData.Append(",");
                            rowData.Append(cell.Value);
                        }
                        csvContent.AppendLine(rowData.ToString());
                    }
                }

                string result = (float.TryParse(_tBWeight2.Text, out var w) &&
                                 float.TryParse(_tBMinWeight.Text, out var min) &&
                                 float.TryParse(_tBMaxWeight.Text, out var max) &&
                                 w >= min && w <= max) ? "OK" : "NG";

                string currentDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                csvContent.AppendLine($"Result,{currentDateTime},{_tBWoNum.Text},{_tBCartonNum.Text},{_tBMaxWeight.Text},{_tBMinWeight.Text},{_tBWeight2.Text},{result}");

                lock (_fileLock) // 避免併發寫入
                {
                    File.AppendAllText(filePath, csvContent.ToString(), Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving DataGridView to CSV: {ex.Message}");
            }
        }

        private bool CheckIfCsvContainsValue(string filePath, string valueToCheck)
        {
            if (File.Exists(filePath))
            {
                string[] lines;
                lock (_fileLock) // 避免與寫入競態
                {
                    lines = File.ReadAllLines(filePath);
                }
                foreach (string line in lines)
                {
                    string[] fields = line.Split(',');
                    // "Map,DateTime,WoNum,SN,Carton" → SN 在欄位 3（以 Map 行推估）
                    if (fields.Length > 3 && fields[3].Trim() == valueToCheck)
                        return true;
                }
            }
            return false;
        }

        private void tmCheckWeight_Tick(object sender, EventArgs e)
        {
            // 依量測重量決定顏色，只有顏色從非紅/非黃切換成紅/黃時才播放一次警告音
            if (double.TryParse(_tBWeight2.Text, out double currentWeight))
            {
                if (double.TryParse(_tBMaxWeight.Text, out double upperLimit) &&
                    double.TryParse(_tBMinWeight.Text, out double lowerLimit))
                {
                    if (currentWeight > upperLimit)
                    {
                        if (_tBWeight2.ForeColor != Color.Red)
                        {
                            _tBWeight2.ForeColor = Color.Red;
                            PlayWarningSound();
                        }
                        else
                        {
                            _tBWeight2.ForeColor = Color.Red;
                        }
                    }
                    else if (currentWeight < lowerLimit)
                    {
                        if (_tBWeight2.ForeColor != Color.Yellow)
                        {
                            _tBWeight2.ForeColor = Color.Yellow;
                            PlayWarningSound();
                        }
                        else
                        {
                            _tBWeight2.ForeColor = Color.Yellow;
                        }
                    }
                    else
                    {
                        _tBWeight2.ForeColor = Color.Lime;
                    }
                }
            }

            lblScanCount.Text = dataGridView1.RowCount.ToString();

            if (int.TryParse(lblScanCount.Text, out int count))
            {
                if (count == 144) lblScanCount.ForeColor = Color.LightGreen;
                else if (count % 36 == 0) lblScanCount.ForeColor = Color.Yellow;
                else lblScanCount.ForeColor = Color.Red;
            }

            lblScanedBoxCountToday.Text = GetTodayScanCount().ToString();

            if (_tBWeight2.ForeColor == Color.Lime && lblScanCount.ForeColor == Color.LightGreen)
            {
                btnSaveResult.Enabled = true;
                btnSaveResult.ForeColor = (btnSaveResult.ForeColor == Color.Red) ? Color.Black : Color.Red;
            }
            else
            {
                btnSaveResult.Enabled = false;
            }

            btnClear.Enabled = dataGridView1.RowCount > 0;
        }

        private void PlayWarningSound()
        {
            try
            {
                // 防止短時間內重複觸發導致音效一直從頭被打斷
                if ((DateTime.Now - _lastWarnTime).TotalMilliseconds < 800)
                    return;

                _lastWarnTime = DateTime.Now;

                if (_warnPlayer != null)
                    _warnPlayer.Play();
                else
                    SystemSounds.Beep.Play();
            }
            catch
            {
                SystemSounds.Beep.Play();
            }
        }

        private void scale_Tick(object sender, EventArgs e)
        {
            _tBWeight2.Text = indata;
        }

        public void RecSerial()
        {
            string portName = "COM1";
            int baudRate = 9600;

            bool result = CheckComPortCommunication(portName, baudRate);
            if (result)
            {
                try
                {
                    _serialPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);
                    _serialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
                    _serialPort.Open();
                    _continue = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("錯誤: " + ex.Message + "\n");
                }
            }
            else
            {
                Console.WriteLine($"{portName} 通訊失敗\n");
            }
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            try
            {
                indata = sp.ReadLine();
                if (indata.Length >= 14)
                    indata = indata.Substring(7, 7);
            }
            catch (Exception ex)
            {
                Console.WriteLine("讀取資料時發生錯誤: " + ex.Message);
            }
        }

        static bool CheckComPortCommunication(string portName, int baudRate)
        {
            try
            {
                using (SerialPort serialPort = new SerialPort(portName, baudRate))
                {
                    serialPort.Open();
                    if (serialPort.IsOpen)
                    {
                        string response = serialPort.ReadLine();
                        if (!string.IsNullOrEmpty(response))
                        {
                            serialPort.Close();
                            return true;
                        }
                    }
                    serialPort.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"錯誤: {ex.Message}");
            }
            return false;
        }

        private void CheckComPort()
        {
            string[] ports = SerialPort.GetPortNames();
            comboBoxComPorts.Items.Clear();
            foreach (string port in ports) comboBoxComPorts.Items.Add(port);
            if (comboBoxComPorts.Items.Count > 0) comboBoxComPorts.SelectedIndex = 0;
        }

        private void change_status()
        {
            if (_btnStart.Text == "Start")
            {
                dataGridView1.Focus();
                _btnStart.Text = "Stop";
                _btnStart.BackColor = Color.FromArgb(255, 128, 255);

                RecSerial();
                scale.Start();
                timer2.Start();

                _tBCartonNum.Enabled = false;
                _tBMaxWeight.Enabled = false;
                _tBMinWeight.Enabled = false;
                _tBSavePath.Enabled = false;
                _tBWoNum.Enabled = false;
                comboBoxComPorts.Enabled = false;
                btnSave.Enabled = false;
                btnLoad.Enabled = false;
                _btnCheckComPort.Enabled = false;
            }
            else
            {
                btnSave.Enabled = true;
                btnLoad.Enabled = true;
                _btnCheckComPort.Enabled = true;

                _tBCartonNum.Enabled = true;
                _tBMaxWeight.Enabled = true;
                _tBMinWeight.Enabled = true;
                _tBSavePath.Enabled = true;
                _tBWoNum.Enabled = true;
                comboBoxComPorts.Enabled = true;

                _btnStart.BackColor = Color.FromArgb(128, 255, 128);
                _btnStart.Text = "Start";

                scale.Stop();
                timer2.Stop();

                _tBWeight2.Clear();
                _continue = false;

                if (_serialPort != null && _serialPort.IsOpen)
                    _serialPort.Close();
            }
        }

        private void _btnStart_Click(object sender, EventArgs e)
        {
            // 在切換到 Start 狀態前先檢查箱號（必須 10 碼且格式正確）
            if (_btnStart.Text == "Start")
            {
                if (!EnsureCartonForStart()) return;
            }
            change_status();
        }

        private void _btnCheckComPort_Click(object sender, EventArgs e)
        {
            CheckComPort();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            dataGridView1.Focus();
        }

        private void _tBWeight2_MouseClick(object sender, MouseEventArgs e)
        {
            if (cb_TestMode.Checked)
            {
                test_int++;
                string testSn = "test" + test_int.ToString();
                if (_snInSession.Contains(testSn)) return;

                string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
                string filePath = Path.Combine(_tBSavePath.Text, fileName);
                if (BarcodeExistsInDataGridView(testSn)) return;
                if (CheckIfCsvContainsValue(filePath, testSn)) return;

                // 測試模式也尊重樣品序號清單（若 testSn 剛好在清單中也不加入）
                if (IsTestSampleSn(testSn))
                {
                    PlayWarningSound();
                    MessageBox.Show("偵測到『測試樣品序號』，已中止加入清單。", "告警", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dataGridView1.Rows.Add(_date_time, _tBWoNum.Text, testSn, _tBCartonNum.Text);
                _snInSession.Add(testSn);

                SaveDataGridViewToCsv();
            }
        }

        private void cb_TestMode_CheckedChanged(object sender, EventArgs e)
        {
            test_int = 0;
        }

        private void _tBWeight2_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("此功能尚不開放!");
        }

        private void btnSaveResult_Click(object sender, EventArgs e)
        {
            SaveDataGridViewToCsv();
            dataGridView1.Rows.Clear();
            _snInSession.Clear(); // 換批次清空
            change_status();
            _tBCartonNum.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _tBCartonNum.Text = "";
            dataGridView1.Rows.Clear();
            _snInSession.Clear(); // 清空畫面時清空 session SN
        }

        private void tmUpdateConfig_Tick(object sender, EventArgs e)
        {
            LoadTextBoxesContent();
        }

        private int GetTodayScanCount()
        {
            string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
            string filePath = Path.Combine(_tBSavePath.Text, fileName);

            if (!File.Exists(filePath)) return 0;

            try
            {
                var cartonNumbers = new HashSet<string>();
                string[] lines;
                lock (_fileLock) // 與寫入對齊
                {
                    lines = File.ReadAllLines(filePath);
                }

                foreach (string line in lines)
                {
                    string[] fields = line.Split(',');
                    // Result 行格式為 Result,DateTime,WoNum,Carton,... → Carton 在 index 3
                    if (fields.Length > 3 && fields[0] == "Result")
                        cartonNumbers.Add(fields[3].Trim());
                }
                return cartonNumbers.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading CSV file: {ex.Message}");
                return 0;
            }
        }

        // ==========================
        // ★ API 驗證邏輯
        // ==========================
        private async Task<(bool ok, List<string> errors, Dictionary<string, string> snapshot)> ValidateSnWithApiAsync(string sn)
        {
            // 先以 sn[] 參數呼叫；不行再 fallback sn=
            string urlBracket = $"{apiBase}/api/finalresults/merge/ws?sn%5B%5D={Uri.EscapeDataString(sn)}";
            string urlPlain = $"{apiBase}/api/finalresults/merge/ws?sn={Uri.EscapeDataString(sn)}";

            JObject obj = await FetchOneObject(urlBracket);
            if (obj == null) obj = await FetchOneObject(urlPlain);
            if (obj == null) throw new Exception("API 回傳為空或非 JSON。");

            string pcba_Result = GetString(obj, "pcba_Result");
            string cell_Result = GetString(obj, "cell_Result");
            string ultrasonic_Result = GetString(obj, "ultrasonic_Result");
            string labpst_CellSN = GetString(obj, "labpst_CellSN");
            string labchk_Result = GetString(obj, "labchk_Result");
            string final_Result = GetString(obj, "final_Result");
            string pdwt_Result = GetString(obj, "pdwt_Result");
            string gp12_Result = GetString(obj, "gp12_Result");

            var errors = new List<string>();
            if (!string.Equals(pcba_Result, "Pass", StringComparison.OrdinalIgnoreCase))
                errors.Add($"PCBA 測試 NG 或 未測試，測試結果為: {Fmt(pcba_Result)}");
            if (!string.Equals(cell_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"電芯 測試 NG 或 未測試，測試結果為: {Fmt(cell_Result)}");
            if (!string.Equals(ultrasonic_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"超音波 測試 NG 或 未測試，測試結果為: {Fmt(ultrasonic_Result)}");
            if (string.IsNullOrWhiteSpace(labpst_CellSN))
                errors.Add($"貼標機 測試 NG 或 未測試，測試結果為: {Fmt(labpst_CellSN)}");
            if (!string.Equals(labchk_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"標籤檢查 測試 NG 或 未測試，測試結果為: {Fmt(labchk_Result)}");
            if (!string.Equals(final_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"成品測試 測試 NG 或 未測試，測試結果為: {Fmt(final_Result)}");
            if (!string.Equals(pdwt_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"單體秤重 測試 NG 或 未測試，測試結果為: {Fmt(pdwt_Result)}");
            if (!string.Equals(gp12_Result, "Pass", StringComparison.OrdinalIgnoreCase))
                errors.Add($"GP12 測試 NG 或 未測試，測試結果為: {Fmt(gp12_Result)}");

            var snapshot = new Dictionary<string, string>
            {
                ["pcba_Result"] = pcba_Result,
                ["cell_Result"] = cell_Result,
                ["ultrasonic_Result"] = ultrasonic_Result,
                ["labpst_CellSN"] = labpst_CellSN,
                ["labchk_Result"] = labchk_Result,
                ["final_Result"] = final_Result,
                ["pdwt_Result"] = pdwt_Result,
                ["gp12_Result"] = gp12_Result
            };

            return (errors.Count == 0, errors, snapshot);
        }

        private async Task<JObject> FetchOneObject(string url)
        {
            string body = await _http.GetStringAsync(url);
            string trimmed = body?.Trim();

            // 診斷檔：最後一次呼叫的 URL 與 JSON
            try
            {
                File.WriteAllText(Path.Combine(Application.StartupPath, "api_last_url.txt"), url, Encoding.UTF8);
                File.WriteAllText(Path.Combine(Application.StartupPath, "api_last.json"), trimmed ?? "", Encoding.UTF8);
            }
            catch { }

            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("<")) return null;

            JToken token = JToken.Parse(trimmed);
            if (token is JObject o) return o;
            if (token is JArray a && a.Count > 0 && a[0] is JObject o2) return o2;
            return null;
        }

        /// <summary>
        /// 檢查指定 SN 是否已存在於 C:\shopfloor 的任何 .txt 檔中
        /// 比對邏輯：最後兩段（日期 + 流水碼）一致即視為重複
        /// </summary>
        private bool CheckShopfloorForDuplicateSN(string sn, out string foundFile, out string foundCarton)
        {
            foundFile = null;
            foundCarton = null;

            string folder = @"C:\shopfloor";
            if (!Directory.Exists(folder))
                return false;

            // 取掃碼 SN 末兩段，例如：20112025-E10000036
            string snTrim = (sn ?? string.Empty).Trim();
            string[] parts = snTrim.Split('-');
            if (parts.Length < 6)
                return false;

            string scanDate = parts[4].Trim();
            string scanSeq = parts[5].Trim();
            string scanKey = $"{scanDate}-{scanSeq}";  // 比對 key

            foreach (var file in Directory.GetFiles(folder, "*.txt"))
            {
                string[] lines;
                try
                {
                    lines = File.ReadAllLines(file, Encoding.UTF8);
                }
                catch
                {
                    continue;
                }

                foreach (string line in lines)
                {
                    if (!line.StartsWith("Map", StringComparison.OrdinalIgnoreCase))
                        continue;

                    var fields = line.Split(',');
                    if (fields.Length < 5)
                        continue;

                    // Map,Datetime,WoNum,SN,Carton
                    string mapSN = (fields[3] ?? string.Empty).Trim();
                    string[] mapParts = mapSN.Split('-');

                    if (mapParts.Length < 6)
                        continue;

                    string mapDate = mapParts[4].Trim();
                    string mapSeq = mapParts[5].Trim();
                    string mapKey = $"{mapDate}-{mapSeq}";

                    // 比對最後兩段（日期 + 流水碼）
                    if (string.Equals(mapKey, scanKey, StringComparison.OrdinalIgnoreCase))
                    {
                        foundFile = Path.GetFileName(file);
                        foundCarton = (fields[4] ?? string.Empty).Trim();
                        return true;
                    }
                }
            }

            return false;
        }
        // 移除所有可能的奇怪空白 / 控制碼（掃碼槍尾碼）
        private static string RemoveWeirdSpaces(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // 全面排除：所有控制碼、不可見字元、Zero-width、Nbsp
            return new string(input.Where(ch =>
                !char.IsControl(ch) &&               // 控制碼
                ch != '\u00A0' &&                    // non-breaking space
                ch != '\u2000' && ch != '\u2001' &&
                ch != '\u2002' && ch != '\u2003' &&
                ch != '\u2004' && ch != '\u2005' &&
                ch != '\u2006' && ch != '\u2007' &&
                ch != '\u2008' && ch != '\u2009' &&
                ch != '\u200A' &&                   // thin spaces (一整串)
                ch != '\u200B' &&                   // zero-width space
                ch != '\uFEFF'                      // BOM
            ).ToArray());
        }

        // 從掃碼字串中抽出真正的 SN 主體
        private static string ExtractSerialCore(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // 去掉所有奇怪的空白字元與掃碼槍尾碼垃圾
            string s = RemoveWeirdSpaces(input).Trim();

            // 嘗試在整串字元中找到符合 6 段格式的序號
            var m = Regex.Match(
                s,
                @"[A-Za-z0-9]{10}-[A-Za-z0-9]{15}-[A-Za-z0-9]{1}-[A-Za-z0-9]{11}-[A-Za-z0-9]{8}-[A-Za-z0-9]{9}"
            );

            return m.Success ? m.Value : s;
        }

        private static string GetString(JObject obj, string key)
        {
            var t = obj[key];
            return (t == null || t.Type == JTokenType.Null) ? null : t.ToString();
        }

        private static string Fmt(string v) => string.IsNullOrEmpty(v) ? "空字串/NULL" : v;
    }
}
