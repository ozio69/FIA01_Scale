namespace Etica_Scale
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label10 = new System.Windows.Forms.Label();
            this.txtPDWeight = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtPDMinWeight = new System.Windows.Forms.TextBox();
            this.txtPDMaxWeight = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_TestMode = new System.Windows.Forms.CheckBox();
            this._tBWeight2 = new System.Windows.Forms.RichTextBox();
            this._tBMinWeight = new System.Windows.Forms.TextBox();
            this._tBMaxWeight = new System.Windows.Forms.TextBox();
            this._tBCartonNum = new System.Windows.Forms.TextBox();
            this._tBWoNum = new System.Windows.Forms.TextBox();
            this.bt_save_path = new System.Windows.Forms.Button();
            this._tBSavePath = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this._dgvDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._dgvWoNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._dgvSn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._dgvCartonNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.tmCheckWeight = new System.Windows.Forms.Timer(this.components);
            this.scale = new System.Windows.Forms.Timer(this.components);
            this.comboBoxComPorts = new System.Windows.Forms.ComboBox();
            this._btnStart = new System.Windows.Forms.Button();
            this._btnCheckComPort = new System.Windows.Forms.Button();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.label6 = new System.Windows.Forms.Label();
            this.lblScanCount = new System.Windows.Forms.Label();
            this.btnSaveResult = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.tmUpdateConfig = new System.Windows.Forms.Timer(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.lblScanedBoxCountToday = new System.Windows.Forms.Label();
            this.btnPackagingWeight = new System.Windows.Forms.Button();
            this.txtPackWeight = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(5, 19);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(932, 132);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label10);
            this.tabPage1.Controls.Add(this.txtPDWeight);
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.txtPDMinWeight);
            this.tabPage1.Controls.Add(this.txtPDMaxWeight);
            this.tabPage1.Controls.Add(this.button2);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.cb_TestMode);
            this.tabPage1.Controls.Add(this._tBWeight2);
            this.tabPage1.Controls.Add(this._tBMinWeight);
            this.tabPage1.Controls.Add(this._tBMaxWeight);
            this.tabPage1.Controls.Add(this._tBCartonNum);
            this.tabPage1.Controls.Add(this._tBWoNum);
            this.tabPage1.Controls.Add(this.bt_save_path);
            this.tabPage1.Controls.Add(this._tBSavePath);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(924, 106);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "資料";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.Location = new System.Drawing.Point(660, 37);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(98, 21);
            this.label10.TabIndex = 27;
            this.label10.Text = "成品重量";
            // 
            // txtPDWeight
            // 
            this.txtPDWeight.Font = new System.Drawing.Font("新細明體", 16F);
            this.txtPDWeight.Location = new System.Drawing.Point(660, 63);
            this.txtPDWeight.Margin = new System.Windows.Forms.Padding(2);
            this.txtPDWeight.Name = "txtPDWeight";
            this.txtPDWeight.ReadOnly = true;
            this.txtPDWeight.Size = new System.Drawing.Size(94, 33);
            this.txtPDWeight.TabIndex = 26;
            this.txtPDWeight.Text = "9.27";
            this.txtPDWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label8.Location = new System.Drawing.Point(435, 37);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 13);
            this.label8.TabIndex = 24;
            this.label8.Text = "成品下限(kg)";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label9.Location = new System.Drawing.Point(435, 11);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(87, 13);
            this.label9.TabIndex = 23;
            this.label9.Text = "成品上限(kg)";
            // 
            // txtPDMinWeight
            // 
            this.txtPDMinWeight.Location = new System.Drawing.Point(527, 34);
            this.txtPDMinWeight.Margin = new System.Windows.Forms.Padding(2);
            this.txtPDMinWeight.Name = "txtPDMinWeight";
            this.txtPDMinWeight.ReadOnly = true;
            this.txtPDMinWeight.Size = new System.Drawing.Size(110, 22);
            this.txtPDMinWeight.TabIndex = 22;
            this.txtPDMinWeight.Text = "9.27";
            this.txtPDMinWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtPDMaxWeight
            // 
            this.txtPDMaxWeight.Location = new System.Drawing.Point(527, 8);
            this.txtPDMaxWeight.Margin = new System.Windows.Forms.Padding(2);
            this.txtPDMaxWeight.Name = "txtPDMaxWeight";
            this.txtPDMaxWeight.ReadOnly = true;
            this.txtPDMaxWeight.Size = new System.Drawing.Size(110, 22);
            this.txtPDMaxWeight.TabIndex = 21;
            this.txtPDMaxWeight.Text = "9.39";
            this.txtPDMaxWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button2
            // 
            this.button2.Enabled = false;
            this.button2.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button2.Location = new System.Drawing.Point(543, 61);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(94, 38);
            this.button2.TabIndex = 20;
            this.button2.Text = "海運模式";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button1.Location = new System.Drawing.Point(432, 63);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(94, 38);
            this.button1.TabIndex = 19;
            this.button1.Text = "空運模式";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(216, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "整箱下限(kg)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(216, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "整箱上限(kg)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(42, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 16;
            this.label3.Text = "箱號";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(14, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 15;
            this.label2.Text = "工單號碼";
            // 
            // cb_TestMode
            // 
            this.cb_TestMode.AutoSize = true;
            this.cb_TestMode.Location = new System.Drawing.Point(839, 10);
            this.cb_TestMode.Margin = new System.Windows.Forms.Padding(2);
            this.cb_TestMode.Name = "cb_TestMode";
            this.cb_TestMode.Size = new System.Drawing.Size(81, 16);
            this.cb_TestMode.TabIndex = 14;
            this.cb_TestMode.Text = "TEST Mode";
            this.cb_TestMode.UseVisualStyleBackColor = true;
            this.cb_TestMode.CheckedChanged += new System.EventHandler(this.cb_TestMode_CheckedChanged);
            // 
            // _tBWeight2
            // 
            this._tBWeight2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this._tBWeight2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._tBWeight2.Font = new System.Drawing.Font("微軟正黑體", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this._tBWeight2.Location = new System.Drawing.Point(775, 34);
            this._tBWeight2.Margin = new System.Windows.Forms.Padding(2);
            this._tBWeight2.Multiline = false;
            this._tBWeight2.Name = "_tBWeight2";
            this._tBWeight2.ReadOnly = true;
            this._tBWeight2.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this._tBWeight2.Size = new System.Drawing.Size(145, 62);
            this._tBWeight2.TabIndex = 13;
            this._tBWeight2.Text = "";
            this._tBWeight2.MouseClick += new System.Windows.Forms.MouseEventHandler(this._tBWeight2_MouseClick);
            this._tBWeight2.TextChanged += new System.EventHandler(this._tBWeight2_TextChanged);
            // 
            // _tBMinWeight
            // 
            this._tBMinWeight.Location = new System.Drawing.Point(308, 37);
            this._tBMinWeight.Margin = new System.Windows.Forms.Padding(2);
            this._tBMinWeight.Name = "_tBMinWeight";
            this._tBMinWeight.ReadOnly = true;
            this._tBMinWeight.Size = new System.Drawing.Size(110, 22);
            this._tBMinWeight.TabIndex = 12;
            this._tBMinWeight.Text = "9.27";
            this._tBMinWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _tBMaxWeight
            // 
            this._tBMaxWeight.Location = new System.Drawing.Point(308, 11);
            this._tBMaxWeight.Margin = new System.Windows.Forms.Padding(2);
            this._tBMaxWeight.Name = "_tBMaxWeight";
            this._tBMaxWeight.ReadOnly = true;
            this._tBMaxWeight.Size = new System.Drawing.Size(110, 22);
            this._tBMaxWeight.TabIndex = 11;
            this._tBMaxWeight.Text = "9.39";
            this._tBMaxWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _tBCartonNum
            // 
            this._tBCartonNum.Location = new System.Drawing.Point(83, 37);
            this._tBCartonNum.Margin = new System.Windows.Forms.Padding(2);
            this._tBCartonNum.Name = "_tBCartonNum";
            this._tBCartonNum.Size = new System.Drawing.Size(107, 22);
            this._tBCartonNum.TabIndex = 5;
            this._tBCartonNum.Text = "0123456789-2222";
            // 
            // _tBWoNum
            // 
            this._tBWoNum.Location = new System.Drawing.Point(82, 11);
            this._tBWoNum.Margin = new System.Windows.Forms.Padding(2);
            this._tBWoNum.Name = "_tBWoNum";
            this._tBWoNum.Size = new System.Drawing.Size(107, 22);
            this._tBWoNum.TabIndex = 4;
            this._tBWoNum.Text = "0123456789-1511";
            // 
            // bt_save_path
            // 
            this.bt_save_path.Location = new System.Drawing.Point(7, 79);
            this.bt_save_path.Margin = new System.Windows.Forms.Padding(2);
            this.bt_save_path.Name = "bt_save_path";
            this.bt_save_path.Size = new System.Drawing.Size(69, 19);
            this.bt_save_path.TabIndex = 2;
            this.bt_save_path.Text = "儲存路徑";
            this.bt_save_path.UseVisualStyleBackColor = true;
            this.bt_save_path.Click += new System.EventHandler(this.bt_save_path_Click);
            // 
            // _tBSavePath
            // 
            this._tBSavePath.Location = new System.Drawing.Point(82, 79);
            this._tBSavePath.Margin = new System.Windows.Forms.Padding(2);
            this._tBSavePath.Name = "_tBSavePath";
            this._tBSavePath.Size = new System.Drawing.Size(335, 22);
            this._tBSavePath.TabIndex = 3;
            this._tBSavePath.Text = "C:\\shopfloor";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._dgvDate,
            this._dgvWoNum,
            this._dgvSn,
            this._dgvCartonNum});
            this.dataGridView1.Location = new System.Drawing.Point(11, 155);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 31;
            this.dataGridView1.Size = new System.Drawing.Size(752, 437);
            this.dataGridView1.TabIndex = 1;
            // 
            // _dgvDate
            // 
            this._dgvDate.HeaderText = "日期時間";
            this._dgvDate.Name = "_dgvDate";
            this._dgvDate.ReadOnly = true;
            this._dgvDate.Width = 80;
            // 
            // _dgvWoNum
            // 
            this._dgvWoNum.HeaderText = "工單號碼";
            this._dgvWoNum.Name = "_dgvWoNum";
            this._dgvWoNum.ReadOnly = true;
            this._dgvWoNum.Width = 110;
            // 
            // _dgvSn
            // 
            this._dgvSn.HeaderText = "成品序號";
            this._dgvSn.Name = "_dgvSn";
            this._dgvSn.ReadOnly = true;
            this._dgvSn.Width = 350;
            // 
            // _dgvCartonNum
            // 
            this._dgvCartonNum.HeaderText = "箱號";
            this._dgvCartonNum.Name = "_dgvCartonNum";
            this._dgvCartonNum.ReadOnly = true;
            this._dgvCartonNum.Width = 110;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(827, 15);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 12);
            this.label1.TabIndex = 8;
            this.label1.Text = "2024-12-31  16:59:59";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(769, 7);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(50, 25);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(713, 7);
            this.btnLoad.Margin = new System.Windows.Forms.Padding(2);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(50, 25);
            this.btnLoad.TabIndex = 14;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // tmCheckWeight
            // 
            this.tmCheckWeight.Enabled = true;
            this.tmCheckWeight.Tick += new System.EventHandler(this.tmCheckWeight_Tick);
            // 
            // scale
            // 
            this.scale.Enabled = true;
            this.scale.Tick += new System.EventHandler(this.scale_Tick);
            // 
            // comboBoxComPorts
            // 
            this.comboBoxComPorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxComPorts.FormattingEnabled = true;
            this.comboBoxComPorts.Location = new System.Drawing.Point(447, 9);
            this.comboBoxComPorts.Margin = new System.Windows.Forms.Padding(2);
            this.comboBoxComPorts.Name = "comboBoxComPorts";
            this.comboBoxComPorts.Size = new System.Drawing.Size(85, 20);
            this.comboBoxComPorts.TabIndex = 15;
            // 
            // _btnStart
            // 
            this._btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this._btnStart.Location = new System.Drawing.Point(642, 6);
            this._btnStart.Margin = new System.Windows.Forms.Padding(2);
            this._btnStart.Name = "_btnStart";
            this._btnStart.Size = new System.Drawing.Size(50, 25);
            this._btnStart.TabIndex = 16;
            this._btnStart.Text = "Start";
            this._btnStart.UseVisualStyleBackColor = false;
            this._btnStart.Click += new System.EventHandler(this._btnStart_Click);
            // 
            // _btnCheckComPort
            // 
            this._btnCheckComPort.Location = new System.Drawing.Point(544, 6);
            this._btnCheckComPort.Margin = new System.Windows.Forms.Padding(2);
            this._btnCheckComPort.Name = "_btnCheckComPort";
            this._btnCheckComPort.Size = new System.Drawing.Size(87, 25);
            this._btnCheckComPort.TabIndex = 17;
            this._btnCheckComPort.Text = "CheckComPort";
            this._btnCheckComPort.UseVisualStyleBackColor = true;
            this._btnCheckComPort.Click += new System.EventHandler(this._btnCheckComPort_Click);
            // 
            // timer2
            // 
            this.timer2.Interval = 500;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(788, 157);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 16);
            this.label6.TabIndex = 18;
            this.label6.Text = "已掃描數量";
            // 
            // lblScanCount
            // 
            this.lblScanCount.AutoSize = true;
            this.lblScanCount.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblScanCount.Font = new System.Drawing.Font("新細明體", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblScanCount.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblScanCount.Location = new System.Drawing.Point(793, 184);
            this.lblScanCount.Name = "lblScanCount";
            this.lblScanCount.Padding = new System.Windows.Forms.Padding(0, 0, 50, 0);
            this.lblScanCount.Size = new System.Drawing.Size(76, 27);
            this.lblScanCount.TabIndex = 19;
            this.lblScanCount.Text = "0";
            // 
            // btnSaveResult
            // 
            this.btnSaveResult.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnSaveResult.Location = new System.Drawing.Point(789, 373);
            this.btnSaveResult.Name = "btnSaveResult";
            this.btnSaveResult.Size = new System.Drawing.Size(111, 55);
            this.btnSaveResult.TabIndex = 20;
            this.btnSaveResult.Text = "儲存結果";
            this.btnSaveResult.UseVisualStyleBackColor = true;
            this.btnSaveResult.Click += new System.EventHandler(this.btnSaveResult_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnClear.Location = new System.Drawing.Point(789, 446);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(115, 30);
            this.btnClear.TabIndex = 21;
            this.btnClear.Text = "當前資料清除";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // tmUpdateConfig
            // 
            this.tmUpdateConfig.Enabled = true;
            this.tmUpdateConfig.Interval = 1000;
            this.tmUpdateConfig.Tick += new System.EventHandler(this.tmUpdateConfig_Tick);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(788, 531);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(109, 16);
            this.label7.TabIndex = 22;
            this.label7.Text = "本日已掃箱數";
            // 
            // lblScanedBoxCountToday
            // 
            this.lblScanedBoxCountToday.AutoSize = true;
            this.lblScanedBoxCountToday.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblScanedBoxCountToday.Font = new System.Drawing.Font("新細明體", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblScanedBoxCountToday.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblScanedBoxCountToday.Location = new System.Drawing.Point(793, 565);
            this.lblScanedBoxCountToday.Name = "lblScanedBoxCountToday";
            this.lblScanedBoxCountToday.Padding = new System.Windows.Forms.Padding(0, 0, 50, 0);
            this.lblScanedBoxCountToday.Size = new System.Drawing.Size(76, 27);
            this.lblScanedBoxCountToday.TabIndex = 23;
            this.lblScanedBoxCountToday.Text = "0";
            // 
            // btnPackagingWeight
            // 
            this.btnPackagingWeight.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnPackagingWeight.Location = new System.Drawing.Point(793, 229);
            this.btnPackagingWeight.Name = "btnPackagingWeight";
            this.btnPackagingWeight.Size = new System.Drawing.Size(111, 55);
            this.btnPackagingWeight.TabIndex = 24;
            this.btnPackagingWeight.Text = "包材重量";
            this.btnPackagingWeight.UseVisualStyleBackColor = true;
            this.btnPackagingWeight.Click += new System.EventHandler(this.btnPackagingWeight_Click);
            // 
            // txtPackWeight
            // 
            this.txtPackWeight.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPackWeight.Location = new System.Drawing.Point(793, 289);
            this.txtPackWeight.Margin = new System.Windows.Forms.Padding(2);
            this.txtPackWeight.Name = "txtPackWeight";
            this.txtPackWeight.ReadOnly = true;
            this.txtPackWeight.Size = new System.Drawing.Size(110, 27);
            this.txtPackWeight.TabIndex = 25;
            this.txtPackWeight.Text = "9.27";
            this.txtPackWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 606);
            this.Controls.Add(this.txtPackWeight);
            this.Controls.Add(this.btnPackagingWeight);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblScanedBoxCountToday);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnSaveResult);
            this.Controls.Add(this.lblScanCount);
            this.Controls.Add(this.label6);
            this.Controls.Add(this._btnCheckComPort);
            this.Controls.Add(this._btnStart);
            this.Controls.Add(this.comboBoxComPorts);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Etica Scale V1.1.5";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.Form1_PreviewKeyDown);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox _tBSavePath;
        private System.Windows.Forms.TextBox _tBCartonNum;
        private System.Windows.Forms.TextBox _tBWoNum;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox _tBMinWeight;
        private System.Windows.Forms.TextBox _tBMaxWeight;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Timer tmCheckWeight;
        private System.Windows.Forms.Timer scale;
        protected System.Windows.Forms.ComboBox comboBoxComPorts;
        private System.Windows.Forms.Button _btnStart;
        private System.Windows.Forms.Button _btnCheckComPort;
        private System.Windows.Forms.RichTextBox _tBWeight2;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.CheckBox cb_TestMode;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button bt_save_path;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblScanCount;
        private System.Windows.Forms.Button btnSaveResult;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Timer tmUpdateConfig;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblScanedBoxCountToday;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvWoNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvSn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvCartonNum;
        private System.Windows.Forms.Button btnPackagingWeight;
        private System.Windows.Forms.TextBox txtPackWeight;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtPDMinWeight;
        private System.Windows.Forms.TextBox txtPDMaxWeight;
        private System.Windows.Forms.TextBox txtPDWeight;
        private System.Windows.Forms.Label label10;
    }
}

