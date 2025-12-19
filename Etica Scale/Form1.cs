using System;
using System.Collections.Generic;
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
using System.Threading;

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

        // ==========================
        // 併發防護 / 防抖 / 工作階段去重
        // ==========================
        private readonly SemaphoreSlim _scanGate = new SemaphoreSlim(1, 1); // 序列化整段掃碼流程
        private volatile bool _isScanning = false;                           // reentrancy 雙保險
        private readonly HashSet<string> _snInSession = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // 畫面期間已加入的 SN
        private string _lastScanValue = null;                                // 防抖
        private DateTime _lastScanTimeUtc = DateTime.MinValue;               // 防抖
        private const int ScanDebounceMs = 250;                              // 防抖時間窗(毫秒)        

        // DataGridView SN 欄位索引（預設第 3 欄：0=日期時間,1=工單號碼,2=條碼序號,3=箱號）
        private int _snColumnIndex = 2;

        // ==========================
        // TEST-SN（測試樣品序號）清單
        // ==========================
        private string _testSnPath;              // ini 設定 or 預設路徑
        private TestSnService _testSnService;    // 封裝清單 + 監看
        // 144 pcs 成品平均總重量 (kg) —— 暫定 10.468kg
        private const double ExpectedFullProductWeightKg = 10.468;

        // 本箱包材重量(kg)，由 [包材重量] 按鈕記錄
        private double? _packagingWeightKg;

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

            CheckComPort();        
            LoadTextBoxesContent();

            // 初始化 PD / 包材重量顯示
            ResetPdUi();
            UpdatePdUi();

            try
            {
                // 預設值
                if (txtPDMaxWeight != null) txtPDMaxWeight.Text = "0";
                if (txtPDMinWeight != null) txtPDMinWeight.Text = "0";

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


        // 箱號檢查：
        // - 0 碼：不處理，讓後續流程自己判斷「不可為空」
        // - 未滿 10 碼：視為使用者還在輸入，不跳錯，只是不進入掃碼流程
        // - 滿 10 碼：用 CartonRule 做格式檢查，錯誤就彈出訊息並清空
        private bool PrecheckCartonForScan()
        {
            string s = _tBCartonNum.Text?.Trim() ?? string.Empty;

            if (s.Length == 0)
            {
                // 交由後面流程去檢查「箱號不可為空」
                return false;
            }

            if (s.Length < CartonRule.ExpectedLength)
            {
                // 尚未輸滿 10 碼，不視為完成輸入；不提示錯誤，只是不進入掃碼流程
                return false;
            }

            // 長度 >= 10，一律當作完整輸入來檢查格式
            if (!CartonRule.IsFormatValid(s, out string errorMsg))
            {
                PlayWarningSound();
                MessageBox.Show(
                    errorMsg + Environment.NewLine + Environment.NewLine +
                    $"範例：{CartonRule.Example}",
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

        // 按下 Start 前檢查箱號存在且符合規則
        private bool EnsureCartonForStart()
        {
            string s = _tBCartonNum.Text?.Trim() ?? string.Empty;

            if (!CartonRule.ValidateForStart(s, out string errorMsg))
            {
                MessageBox.Show(
                    errorMsg + Environment.NewLine + Environment.NewLine +
                    $"範例：{CartonRule.Example}",
                    "箱號格式異常",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                _tBCartonNum.Focus();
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
                    if (ActiveControl == _tBCartonNum) return;

                    string raw = barcode.ToString();
                    barcode.Clear();

                    if (!PrecheckCartonForScan()) return;

                    // 記錄包材重量
                    if (_packagingWeightKg == null)
                    {
                        PlayWarningSound();
                        MessageBox.Show(
                            "請先將所有包材放上磅秤，按下「包材重量」記錄後，再開始掃描成品。",
                            "提醒",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    // 1) 修正雙重掃碼
                    string barcodeValue = SnRuleEngine.FixDoubleScanIfNeeded(raw).Trim();
                    // 2) 抽出真正 SN 主體
                    barcodeValue = SnRuleEngine.ExtractSerialCore(barcodeValue);

                    // 3) 防抖
                    if (ShouldIgnoreBurst(barcodeValue)) return;

                    await _scanGate.WaitAsync().ConfigureAwait(true);
                    try
                    {
                        if (_isScanning) return;
                        _isScanning = true;

                        if (string.IsNullOrWhiteSpace(_tBCartonNum.Text) ||
                            string.IsNullOrWhiteSpace(_tBWoNum.Text))
                        {
                            MessageBox.Show("工號 / 箱號不可為空!");
                            return;
                        }

                        // === 解析 SN 取得生產日期與運輸別 ===
                        if (!SnRuleEngine.TryParseSnInfo(barcodeValue,
                                                         out DateTime newProdDate,
                                                         out char shipCode,
                                                         out string parseErr))
                        {
                            PlayWarningSound();
                            MessageBox.Show(parseErr, "序號解析失敗",
                                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (_snInSession.Contains(barcodeValue)) return;

                        string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
                        string filePath = Path.Combine(_tBSavePath.Text, fileName);

                        if (BarcodeExistsInDataGridView(barcodeValue))
                            return;

                        // === SN 格式檢查改用 SnRuleEngine ===
                        if (!SnRuleEngine.IsValidSerialNumber(barcodeValue))
                        {
                            MessageBox.Show("序號格式不符。");
                            return;
                        }

                        // 2. 測試樣品碼攔截（於呼叫 API 前最省成本）
                        if (_testSnService != null && _testSnService.IsTestSampleSn(barcodeValue))
                        {
                            PlayWarningSound();
                            MessageBox.Show("偵測到『測試樣品序號』，已中止加入清單。", "告警", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }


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

                        // === 呼叫 API ===
                        try
                        {
                            var (ok, errors, _) = await ShopFloorAPI
                                .ValidateSnWithApiAsync(barcodeValue)
                                .ConfigureAwait(true);

                            if (!ok)
                            {
                                string msg = "以下工站未通過：\n" +
                                             string.Join("\n", errors.Select(s => "• " + s));
                                PlayWarningSound();
                                MessageBox.Show(msg, "告警",
                                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                        dataGridView1.Rows.Add(
                            _date_time,
                            _tBWoNum.Text,
                            barcodeValue,
                            _tBCartonNum.Text
                        );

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

                    // 顯示PD 上下限（寫回避免被覆蓋）
                    if (txtPDMaxWeight != null) writer.WriteLine($"PDMaxWeight={txtPDMaxWeight.Text}");
                    if (txtPDMinWeight != null) writer.WriteLine($"PDMinWeight={txtPDMinWeight.Text}");
                    writer.WriteLine($"SavePath={_tBSavePath.Text}");
                    var sel = comboBoxComPorts.SelectedItem;
                    writer.WriteLine($"ComPort={(sel == null ? "" : sel.ToString())}");
                                       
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
                            else if (line.StartsWith("PDMaxWeight=", StringComparison.OrdinalIgnoreCase))
                            {
                                if (txtPDMaxWeight != null) txtPDMaxWeight.Text = line.Substring("PDMaxWeight=".Length).Trim();
                            }
                            else if (line.StartsWith("PDMinWeight=", StringComparison.OrdinalIgnoreCase))
                            {
                                if (txtPDMinWeight != null) txtPDMinWeight.Text = line.Substring("PDMinWeight=".Length).Trim();
                            }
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

            UpdatePdUi();

            // OK/NG 樣品清單載入
            if (string.IsNullOrWhiteSpace(_testSnPath))
                _testSnPath = Path.Combine(Application.StartupPath, "test_sn_list.txt");

            try
            {
                _testSnService?.Dispose();
                _testSnService = new TestSnService(_testSnPath);
            }
            catch
            {                
            }
        }
        private void SaveDataGridViewToCsv()
        {
            BoxFileService.SaveDataGridAndResult(
                _tBSavePath.Text,
                dataGridView1,
                _snColumnIndex,
                _tBWoNum.Text,
                _tBCartonNum.Text,
                _tBMaxWeight.Text,
                _tBMinWeight.Text,
                _tBWeight2.Text);
        }

        private bool CheckIfCsvContainsValue(string filePath, string valueToCheck)
        {
            return BoxFileService.CsvContainsValue(filePath, valueToCheck);
        }

        private void tmCheckWeight_Tick(object sender, EventArgs e)
        {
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

            bool pdOk = false;
            if (_packagingWeightKg.HasValue && double.TryParse(_tBWeight2.Text, out double gross))
            {
                double pdNet = gross - _packagingWeightKg.Value;
                if (pdNet < 0) pdNet = 0;

                pdOk = IsPdNetWeightInRange(pdNet, out _);
            }

            if (_tBWeight2.ForeColor == Color.Lime &&
                lblScanCount.ForeColor == Color.LightGreen &&
                pdOk)
            {
                btnSaveResult.Enabled = true;
                btnSaveResult.ForeColor = (btnSaveResult.ForeColor == Color.Red) ? Color.Black : Color.Red;
            }
            else
            {
                btnSaveResult.Enabled = false;
                btnSaveResult.ForeColor = Color.Black; 
            }

            btnClear.Enabled = dataGridView1.RowCount > 0;
        }

        private void PlayWarningSound()
        {
            try
            {
                // 防止短時間內重複觸發音效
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

        // PD / 包材重量顯示
        private void ResetPdUi()
        {
            if (txtPDWeight != null) txtPDWeight.Text = "0";
            if (txtPackWeight != null) txtPackWeight.Text = "0";
        }

        private bool TryGetPdLimitValues(out double pdMin, out double pdMax)
        {
            pdMin = 0;
            pdMax = 0;

            if (txtPDMinWeight == null || txtPDMaxWeight == null)
                return false;

            if (!double.TryParse(txtPDMinWeight.Text, out pdMin))
                return false;

            if (!double.TryParse(txtPDMaxWeight.Text, out pdMax))
                return false;

            return true;
        }

        private bool IsPdNetWeightInRange(double pdNetWeight, out string reason)
        {
            reason = "";

            if (!TryGetPdLimitValues(out double pdMin, out double pdMax))
            {
                reason = "成品重量上下限設定值無效，請先確認 _setup.ini 或上限/下限欄位。";
                return false;
            }

            // 避免上限/下限顛倒
            if (pdMax < pdMin)
            {
                double tmp = pdMax;
                pdMax = pdMin;
                pdMin = tmp;
            }

            // 成品重量 = 目前量測 - 包材重量（kg）
            if (pdNetWeight < pdMin || pdNetWeight > pdMax)
            {
                reason = $"成品重量超出範圍：{pdNetWeight:0.###} kg（允許 {pdMin:0.###} ~ {pdMax:0.###} kg）。";
                return false;
            }

            return true;
        }


        private void UpdatePdUi()
        {
            // 顯示包材重量
            if (txtPackWeight != null)
                txtPackWeight.Text = (_packagingWeightKg.HasValue ? _packagingWeightKg.Value.ToString("0.###") : "0");

            // 顯示成品重量 = 目前量測(_tBWeight2) - 包材重量
            if (txtPDWeight == null) return;

            if (!_packagingWeightKg.HasValue)
            {
                txtPDWeight.Text = "0";
                return;
            }

            if (!double.TryParse(_tBWeight2.Text, out double grossWeight))
            {
                txtPDWeight.Text = "0";
                return;
            }

            double net = grossWeight - _packagingWeightKg.Value;
            if (net < 0) net = 0;
            txtPDWeight.Text = net.ToString("0.###");
        }

        private void scale_Tick(object sender, EventArgs e)
        {
            _tBWeight2.Text = indata;
            UpdatePdUi();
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
                _packagingWeightKg = null;
                ResetPdUi();
                UpdatePdUi();
                if (btnPackagingWeight != null)
                    btnPackagingWeight.Enabled = true;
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

                _packagingWeightKg = null;
                ResetPdUi();
                UpdatePdUi();
                if (btnPackagingWeight != null)
                    btnPackagingWeight.Enabled = true;
            }
        }

        private void _btnStart_Click(object sender, EventArgs e)
        {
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

        // 記錄目前磅秤上的包材重量，之後鎖住按鈕
        private void btnPackagingWeight_Click(object sender, EventArgs e)
        {
            // 必須在 Start 狀態且磅秤有數值
            if (_btnStart.Text == "Start")
            {
                MessageBox.Show("請先按下 Start，再放上包材並量測包材重量。", "提醒",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!double.TryParse(_tBWeight2.Text, out double w))
            {
                MessageBox.Show("目前磅秤讀值無效，無法記錄包材重量。", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _packagingWeightKg = w;

            UpdatePdUi();

            if (btnPackagingWeight != null)
                btnPackagingWeight.Enabled = false;

            MessageBox.Show($"已記錄包材重量：{w:F3} kg", "包材重量",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (_testSnService != null && _testSnService.IsTestSampleSn(testSn))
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
            // 成品數量檢查
            if (_packagingWeightKg == null)
            {
                PlayWarningSound();
                MessageBox.Show("尚未記錄包材重量。", "提醒",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(_tBWeight2.Text, out double grossWeight))
            {
                PlayWarningSound();
                MessageBox.Show("目前磅秤讀值無效，無法判斷成品數量。", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 成品重量檢查
            double pdNetWeight = grossWeight - _packagingWeightKg.Value;
            if (pdNetWeight < 0) pdNetWeight = 0;

            if (!IsPdNetWeightInRange(pdNetWeight, out string pdReason))
            {
                PlayWarningSound();
                MessageBox.Show(pdReason, "提醒",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // y = 箱子連同成品的總重 (kg)
            // x = 包材重量 (kg)
            // z = 144pcs 平均重量 (kg)
            double netProductWeight = grossWeight - _packagingWeightKg.Value;

            // 「短少重量」(預期 - 實際)，換算成 g
            double shortageGrams = (ExpectedFullProductWeightKg - netProductWeight) * 1000.0;

            // 若短少 >= 50g 視為可能少裝一顆以上 → 發出告警，不允許存檔
            if (shortageGrams >= 50.0)
            {
                PlayWarningSound();
                MessageBox.Show(
                    "偵測到本箱成品總重量低於理論值，可能少裝 1 顆以上成品！\n\n" +
                    $"理論重量(144pcs)：{ExpectedFullProductWeightKg:F3} kg\n" +
                    $"包材重量：{_packagingWeightKg.Value:F3} kg\n" +
                    $"實際成品重量：{netProductWeight:F3} kg\n" +
                    $"估計短少：約 {shortageGrams:F0} g",
                    "成品數量可能不足",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            //存檔前再確認成品重量上下限
            double pdNetWeightFinal = grossWeight - _packagingWeightKg.Value;
            if (pdNetWeightFinal < 0) pdNetWeightFinal = 0;

            if (!IsPdNetWeightInRange(pdNetWeightFinal, out string pdReasonFinal))
            {
                PlayWarningSound();
                MessageBox.Show(pdReasonFinal, "提醒",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
                        
            SaveDataGridViewToCsv();
            dataGridView1.Rows.Clear();
            _snInSession.Clear(); 
            change_status();
            _tBCartonNum.Text = "";

            // 存檔後釋放包材狀態
            _packagingWeightKg = null;
            ResetPdUi();
            UpdatePdUi();
            if (btnPackagingWeight != null)
                btnPackagingWeight.Enabled = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _tBCartonNum.Text = "";
            dataGridView1.Rows.Clear();
            _snInSession.Clear(); // 清空畫面時清空 session SN

            // 清空時也重置包材資訊
            _packagingWeightKg = null;
            ResetPdUi();
            UpdatePdUi();
            if (btnPackagingWeight != null)
                btnPackagingWeight.Enabled = true;
        }

        private void tmUpdateConfig_Tick(object sender, EventArgs e)
        {
            LoadTextBoxesContent();
        }

        private int GetTodayScanCount()
        {
            return BoxFileService.GetTodayScanCount(_tBSavePath.Text);
        }

        /// <summary>
        /// 檢查指定 SN 是否已存在於 C:\shopfloor 的任何 .txt 檔中
        /// 比對邏輯：最後兩段（日期 + 流水碼）一致即視為重複
        /// </summary>
        private bool CheckShopfloorForDuplicateSN(string sn, out string foundFile, out string foundCarton)
        {
            return BoxFileService.CheckShopfloorForDuplicateSN(sn, out foundFile, out foundCarton);
        }        
    }
}
