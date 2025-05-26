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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Text.RegularExpressions;

//using System.Threading;


namespace Etica_Scale
{


    public partial class Form1 : Form
    {

        private SerialPort _serialPort;
        private bool _continue;


        string _date_time = "";
        private StringBuilder barcode;
        private const string ConfigFileName = "_setup.ini";


        string indata;

        int test_int = 0;

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true; // Enable form to receive key events before they reach the focused control
            this.PreviewKeyDown += new PreviewKeyDownEventHandler(Form1_PreviewKeyDown); // Subscribe to PreviewKeyDown event
            this.KeyPress += new KeyPressEventHandler(Form1_KeyPress); // Subscribe to KeyPress event
            barcode = new StringBuilder();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss");
            dataGridView1.DefaultCellStyle.Font = new Font(dataGridView1.Font.FontFamily, 8F);

            // Set the column header style
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            SetDataGridViewColumnAlignment(DataGridViewContentAlignment.MiddleCenter);

            //檢查com port
            CheckComPort();

            //讀取設定
            LoadTextBoxesContent();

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
                    //MessageBox.Show("Selected Folder: " + folderPath);
                    _tBSavePath.Text = folderPath;

                }
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _date_time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            label1.Text = _date_time;
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {


            // Append the character to the barcode string if it's not an Enter key
            if (e.KeyChar != (char)Keys.Enter)
            {
                barcode.Append(e.KeyChar);
            }
            else
            {
                // If Enter key is pressed, process the barcode
                if (barcode.Length > 0)
                {
                    //string barcodeValue = barcode.ToString();
                    string barcodeValue = RemoveEvenChars(barcode.ToString());
                    barcodeValue = barcodeValue.TrimEnd();
                    // Check if work number or caton number is empty
                    if (_tBCartonNum.Text == "" || _tBWoNum.Text == "")
                    {
                        MessageBox.Show("工號 / 箱號不可為空!");
                        // Clear the barcode string
                        barcode.Clear();
                        return;
                    }

                    // 获取当前日期作为文件名的一部分
                    string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
                    string filePath = Path.Combine(_tBSavePath.Text, fileName);

                    // Check if barcode already exists in the DataGridView or is invalid or already exists in the CSV file 
                    if (!BarcodeExistsInDataGridView(barcodeValue) && IsValidSerialNumber(barcodeValue) && !CheckIfCsvContainsValue(filePath, barcodeValue))
                    {
                        // Add the new row to the DataGridView
                        dataGridView1.Rows.Add(_date_time, _tBWoNum.Text, barcodeValue, _tBCartonNum.Text);
                    }

                    // Clear the barcode string
                    barcode.Clear();
                }
            }

        }

        public static bool IsValidSerialNumber(string input)
        {
            // 嚴格格式：六段，固定長度，只含英數字
            string pattern = @"^[A-Za-z0-9]{10}-[A-Za-z0-9]{15}-[A-Za-z0-9]{1}-[A-Za-z0-9]{11}-[A-Za-z0-9]{8}-[A-Za-z0-9]{9}$";
            return Regex.IsMatch(input, pattern);
        }

        private void Form1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            // Handle Enter key in PreviewKeyDown to prevent it from being processed twice
            if (e.KeyCode == Keys.Enter)
            {
                e.IsInputKey = true;
            }
        }

        private string RemoveEvenChars(string input)
        {
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < input.Length; i++)
            {
                // Append characters at odd positions (1st, 3rd, 5th, ...) to result
                if (i % 2 == 0)
                {
                    result.Append(input[i]);
                }
            }

            return result.ToString();
        }

        private bool BarcodeExistsInDataGridView(string barcode)
        {
            // Check if the barcode already exists in any row of the DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["_dgvSn"].Value != null && row.Cells["_dgvSn"].Value.ToString() == barcode)
                {
                    return true;
                }
            }
            return false;
        }

        private void SetDataGridViewColumnAlignment(DataGridViewContentAlignment alignment)
        {
            // Set alignment for all columns in the DataGridView
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.DefaultCellStyle.Alignment = alignment;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveTextBoxesContent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            //讀取設定
            LoadTextBoxesContent();
            RecSerial();

            // Add the new row to the DataGridView
            //dataGridView1.Rows.Add(_date_time, _tBWoNum.Text, "9856791080-000000000000000-0-20LE0BW0001-19022024-10000188", _tBCartonNum.Text, _tBWeight.Text);
            //序號9856791080-000000000000000-0-20LE0BW0001-19022024-10000188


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
                    writer.WriteLine($"ComPort={comboBoxComPorts.SelectedItem.ToString()}");

                }

                //MessageBox.Show("Textboxes content saved successfully.");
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
                                // 將 COM5 設置為預設選項（如果存在）
                                string defaultPort = line.Substring("ComPort=".Length); ;
                                //MessageBox.Show("defaultPort:" + defaultPort);
                                if (comboBoxComPorts.Items.Contains(defaultPort))
                                {
                                    comboBoxComPorts.SelectedItem = defaultPort;
                                }
                                else if (comboBoxComPorts.Items.Count > 0)
                                {
                                    // 如果 COM5 不存在，設置第一個端口為預選項
                                    comboBoxComPorts.SelectedIndex = 0;
                                }
                            }


                        }
                    }

                    //MessageBox.Show("Textboxes content loaded successfully.");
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
        }

        private void SaveDataGridViewToCsv()
        {


            // 获取当前日期作为文件名的一部分
            string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
            string filePath = Path.Combine(_tBSavePath.Text, fileName);

            try
            {
                StringBuilder csvContent = new StringBuilder();

                // 遍历 dgv 中的每一行数据
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    // 获取 _dgvSn 列的值
                    object dgvSnValue = row.Cells["_dgvSn"].Value;

                    // 检查 _dgvSn 列的值是否存在
                    if (dgvSnValue != null)
                    {
                        // 构建整行数据，并使用逗号分隔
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

                // 把日期時間 工號 箱號 重量上限 重量下陷 量測重量 判斷結果寫入CSV
                string result = (float.Parse(_tBWeight2.Text) >= float.Parse(_tBMinWeight.Text) && float.Parse(_tBWeight2.Text) <= float.Parse(_tBMaxWeight.Text)) ? "OK" : "NG";
                string currentDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                csvContent.AppendLine($"Result,{currentDateTime},{_tBWoNum.Text},{_tBCartonNum.Text},{_tBMaxWeight.Text},{_tBMinWeight.Text},{_tBWeight2.Text},{result}");
                
                // 将内容写入 CSV 文件
                File.AppendAllText(filePath, csvContent.ToString(), Encoding.UTF8);

                //MessageBox.Show($"DataGridView saved to {filePath} successfully.");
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
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    // 检查每行的第一个字段（假设只有一个字段）
                    string[] fields = line.Split(',');
                    if (fields.Length > 0 && fields[2].Trim() == valueToCheck)
                    {
                        return true; // 找到相同值，返回 true
                    }
                }
            }
            return false; // 没有找到相同值，返回 false
        }


        private void tmCheckWeight_Tick(object sender, EventArgs e)
        {


            // 获取当前重量的数值
            if (double.TryParse(_tBWeight2.Text, out double currentWeight))
            {
                // 获取上限重量和下限重量的数值
                if (double.TryParse(_tBMaxWeight.Text, out double upperLimit) &&
                    double.TryParse(_tBMinWeight.Text, out double lowerLimit))
                {
                    // 根据当前重量与上下限进行比较，设置文本框的颜色
                    if (currentWeight > upperLimit)
                    {
                        _tBWeight2.ForeColor = Color.Red;

                        PlayWarningSound();
                        PlayWarningSound();
                    }
                    else if (currentWeight < lowerLimit)
                    {
                        _tBWeight2.ForeColor = Color.Yellow;

                        PlayWarningSound();
                        PlayWarningSound();
                    }
                    else
                    {
                        _tBWeight2.ForeColor = Color.Lime;

                    }
                }
            }

            //更新已掃描數量
            lblScanCount.Text = dataGridView1.RowCount.ToString();

            // 判斷是否達到海運標準：144 pcs
            if (int.TryParse(lblScanCount.Text, out int count))
            {
                if (count == 144)
                {
                    lblScanCount.ForeColor = Color.LightGreen;
                }
                else
                {
                    //滿一層的提醒黃色
                    if (count % 36 == 0)
                    {
                        lblScanCount.ForeColor = Color.Yellow;
                    }
                    else
                    {
                        lblScanCount.ForeColor = Color.Red;
                    }
                }
            }

            //更新今日已掃描數量
            lblScanedBoxCountToday.Text = GetTodayScanCount().ToString();

            //判斷是否可以儲存結果
            if (_tBWeight2.ForeColor == Color.Lime && lblScanCount.ForeColor == Color.LightGreen)
            {
                btnSaveResult.Enabled = true;
                //可以儲存結果的話 讓儲存結果的按鈕文字變為紅色與黑色交替閃爍
                if (btnSaveResult.ForeColor == Color.Red)
                    btnSaveResult.ForeColor = Color.Black;
                else
                    btnSaveResult.ForeColor = Color.Red;
            }
            else
            {
                btnSaveResult.Enabled = false;
            }

            //判斷是否可以清除資料
            if (dataGridView1.RowCount > 0)
            {
                btnClear.Enabled = true;
            }
            else
            {
                btnClear.Enabled = false;
            }
        }

        static void PlayWarningSound()
        {
            try
            {
                SystemSounds.Exclamation.Play();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error playing warning sound: {ex.Message}");
            }
        }

        private void scale_Tick(object sender, EventArgs e)
        {
            _tBWeight2.Text = indata;

            //this.Width = dataGridView1.Width + 35;
            //this.Height = dataGridView1.Height + 200;


        }


        public void RecSerial()
        {
            string portName = "COM1";
            int baudRate = 9600; // 根據你的設備設置波特率

            bool result = CheckComPortCommunication(portName, baudRate);
            if (result)
            {
                Console.WriteLine($"{portName} 通訊成功\n");

                try
                {
                    // 創建 SerialPort 對象並設置屬性
                    _serialPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);

                    // 設置資料接收事件處理器
                    _serialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);

                    // 開啟連接
                    _serialPort.Open();
                    Console.WriteLine("串口已打開，等待資料接收...\n");

                    // 設置標誌為 true，表示繼續接收數據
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
                // 使用 ReadLine 來讀取資料
                indata = sp.ReadLine();


                if (indata.Length >= 14)
                {
                    indata = indata.Substring(7, 7); // 第8個字符開始，取7個字符
                    //Console.WriteLine("擷取的資料: " + substring);
                }

                //Console.WriteLine("收到資料: " + indata);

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
                    // 打開串口
                    serialPort.Open();

                    // 檢查是否可寫
                    if (serialPort.IsOpen)
                    {
                        // 發送數據
                        //string message = "測試";
                        //serialPort.WriteLine(message);

                        // 接收數據（這裡假設設備會回應）
                        string response = serialPort.ReadLine();

                        // 檢查接收的數據
                        if (!string.IsNullOrEmpty(response))
                        {
                            // 關閉串口
                            serialPort.Close();
                            return true;
                        }
                    }

                    // 關閉串口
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
            // 獲取所有可用的 COM 端口
            string[] ports = SerialPort.GetPortNames();

            // 清空 ComboBox
            comboBoxComPorts.Items.Clear();

            // 將可用的 COM 端口添加到 ComboBox
            foreach (string port in ports)
            {
                comboBoxComPorts.Items.Add(port);
            }

            // 如果有可用的端口，設置第一個端口為預選項
            if (comboBoxComPorts.Items.Count > 0)
            {
                comboBoxComPorts.SelectedIndex = 0;
            }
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


                // 設置標誌為 false，停止接收數據
                _continue = false;

                // 關閉串口
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Close();
                    Console.WriteLine("串口已關閉。\n");
                }

            }
        }
        private void _btnStart_Click(object sender, EventArgs e)
        {
            change_status();
        }

        private void _btnCheckComPort_Click(object sender, EventArgs e)
        {

            //檢查com port
            CheckComPort();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            dataGridView1.Focus();
        }

        //測試模式，點擊 textbox_weight2
        private void _tBWeight2_MouseClick(object sender, MouseEventArgs e)
        {
            if (cb_TestMode.Checked)
            {

                long ticks = DateTime.Now.Ticks;
                test_int++;
                //dataGridView1.Rows.Add(_date_time, _tBWoNum.Text, "test"+ test_int.ToString() , _tBCartonNum.Text, _tBWeight2.Text);
                dataGridView1.Rows.Add(_date_time, _tBWoNum.Text, "test" + test_int.ToString(), _tBCartonNum.Text);
                SaveDataGridViewToCsv();

            }
        }

        private void cb_TestMode_CheckedChanged(object sender, EventArgs e)
        {
            test_int = 0;
        }

        private void _tBWeight2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("此功能尚不開放!");
        }

        private void btnSaveResult_Click(object sender, EventArgs e)
        {
            SaveDataGridViewToCsv();
            dataGridView1.Rows.Clear();
            change_status();
            _tBCartonNum.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _tBCartonNum.Text = "";
            dataGridView1.Rows.Clear();
        }

        private void tmUpdateConfig_Tick(object sender, EventArgs e)
        {
            LoadTextBoxesContent();
        }
        private int GetTodayScanCount()
        {
            string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
            string filePath = Path.Combine(_tBSavePath.Text, fileName);

            if (!File.Exists(filePath))
            {
                return 0;
            }

            try
            {
                var cartonNumbers = new HashSet<string>();
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] fields = line.Split(',');
                    if (fields[0] == "Result")
                    {
                        cartonNumbers.Add(fields[1].Trim());
                    }
                }

                return cartonNumbers.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading CSV file: {ex.Message}");
                return 0;
            }
        }
    }
}
