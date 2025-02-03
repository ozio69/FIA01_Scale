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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this._tBWeight2 = new System.Windows.Forms.RichTextBox();
            this._tBMinWeight = new System.Windows.Forms.TextBox();
            this._tBMaxWeight = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this._tBCartonNum = new System.Windows.Forms.TextBox();
            this._tBWoNum = new System.Windows.Forms.TextBox();
            this.bt_save_path = new System.Windows.Forms.Button();
            this._tBSavePath = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this._dgvDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._dgvTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._dgvWoNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._dgvSn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._dgvCartonNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._dgvWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.BarcodeTimer = new System.Windows.Forms.Timer(this.components);
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.tmCheckWeight = new System.Windows.Forms.Timer(this.components);
            this.scale = new System.Windows.Forms.Timer(this.components);
            this.comboBoxComPorts = new System.Windows.Forms.ComboBox();
            this._btnStart = new System.Windows.Forms.Button();
            this._btnCheckComPort = new System.Windows.Forms.Button();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.cb_TestMode = new System.Windows.Forms.CheckBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(8, 28);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1398, 183);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.cb_TestMode);
            this.tabPage1.Controls.Add(this._tBWeight2);
            this.tabPage1.Controls.Add(this._tBMinWeight);
            this.tabPage1.Controls.Add(this._tBMaxWeight);
            this.tabPage1.Controls.Add(this.button3);
            this.tabPage1.Controls.Add(this.button4);
            this.tabPage1.Controls.Add(this.button2);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this._tBCartonNum);
            this.tabPage1.Controls.Add(this._tBWoNum);
            this.tabPage1.Controls.Add(this.bt_save_path);
            this.tabPage1.Controls.Add(this._tBSavePath);
            this.tabPage1.Location = new System.Drawing.Point(4, 28);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1390, 151);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "資料";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // _tBWeight2
            // 
            this._tBWeight2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this._tBWeight2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._tBWeight2.Font = new System.Drawing.Font("微軟正黑體", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this._tBWeight2.Location = new System.Drawing.Point(1093, 31);
            this._tBWeight2.Multiline = false;
            this._tBWeight2.Name = "_tBWeight2";
            this._tBWeight2.ReadOnly = true;
            this._tBWeight2.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this._tBWeight2.Size = new System.Drawing.Size(217, 78);
            this._tBWeight2.TabIndex = 13;
            this._tBWeight2.Text = "";
            this._tBWeight2.MouseClick += new System.Windows.Forms.MouseEventHandler(this._tBWeight2_MouseClick);
            // 
            // _tBMinWeight
            // 
            this._tBMinWeight.Location = new System.Drawing.Point(885, 77);
            this._tBMinWeight.Name = "_tBMinWeight";
            this._tBMinWeight.Size = new System.Drawing.Size(163, 29);
            this._tBMinWeight.TabIndex = 12;
            this._tBMinWeight.Text = "17.5";
            this._tBMinWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _tBMaxWeight
            // 
            this._tBMaxWeight.Location = new System.Drawing.Point(885, 38);
            this._tBMaxWeight.Name = "_tBMaxWeight";
            this._tBMaxWeight.Size = new System.Drawing.Size(163, 29);
            this._tBMaxWeight.TabIndex = 11;
            this._tBMaxWeight.Text = "18.5";
            this._tBMaxWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button3
            // 
            this.button3.Enabled = false;
            this.button3.Location = new System.Drawing.Point(776, 77);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(103, 29);
            this.button3.TabIndex = 10;
            this.button3.Text = "下限重量";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Enabled = false;
            this.button4.Location = new System.Drawing.Point(776, 37);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(103, 29);
            this.button4.TabIndex = 9;
            this.button4.Text = "上限重量";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Enabled = false;
            this.button2.Location = new System.Drawing.Point(12, 56);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(103, 29);
            this.button2.TabIndex = 7;
            this.button2.Text = "箱號";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Enabled = false;
            this.button1.Location = new System.Drawing.Point(12, 16);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 29);
            this.button1.TabIndex = 6;
            this.button1.Text = "工單號碼";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // _tBCartonNum
            // 
            this._tBCartonNum.Location = new System.Drawing.Point(124, 56);
            this._tBCartonNum.Name = "_tBCartonNum";
            this._tBCartonNum.Size = new System.Drawing.Size(549, 29);
            this._tBCartonNum.TabIndex = 5;
            this._tBCartonNum.Text = "0123456789-2222";
            // 
            // _tBWoNum
            // 
            this._tBWoNum.Location = new System.Drawing.Point(124, 16);
            this._tBWoNum.Name = "_tBWoNum";
            this._tBWoNum.Size = new System.Drawing.Size(549, 29);
            this._tBWoNum.TabIndex = 4;
            this._tBWoNum.Text = "0123456789-1511";
            // 
            // bt_save_path
            // 
            this.bt_save_path.Location = new System.Drawing.Point(12, 96);
            this.bt_save_path.Name = "bt_save_path";
            this.bt_save_path.Size = new System.Drawing.Size(103, 29);
            this.bt_save_path.TabIndex = 2;
            this.bt_save_path.Text = "儲存路徑";
            this.bt_save_path.UseVisualStyleBackColor = true;
            this.bt_save_path.Click += new System.EventHandler(this.bt_save_path_Click);
            // 
            // _tBSavePath
            // 
            this._tBSavePath.Location = new System.Drawing.Point(124, 96);
            this._tBSavePath.Name = "_tBSavePath";
            this._tBSavePath.Size = new System.Drawing.Size(549, 29);
            this._tBSavePath.TabIndex = 3;
            this._tBSavePath.Text = "C:\\_EticaScaleTools\\_Data";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._dgvDate,
            this._dgvTime,
            this._dgvWoNum,
            this._dgvSn,
            this._dgvCartonNum,
            this._dgvWeight});
            this.dataGridView1.Location = new System.Drawing.Point(12, 226);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 31;
            this.dataGridView1.Size = new System.Drawing.Size(1394, 606);
            this.dataGridView1.TabIndex = 1;
            // 
            // _dgvDate
            // 
            this._dgvDate.HeaderText = "日期";
            this._dgvDate.Name = "_dgvDate";
            this._dgvDate.ReadOnly = true;
            this._dgvDate.Width = 80;
            // 
            // _dgvTime
            // 
            this._dgvTime.HeaderText = "時間";
            this._dgvTime.Name = "_dgvTime";
            this._dgvTime.ReadOnly = true;
            this._dgvTime.Width = 60;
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
            this._dgvSn.HeaderText = "條碼序號";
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
            // _dgvWeight
            // 
            this._dgvWeight.HeaderText = "重量";
            this._dgvWeight.Name = "_dgvWeight";
            this._dgvWeight.ReadOnly = true;
            this._dgvWeight.Width = 60;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1240, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 18);
            this.label1.TabIndex = 8;
            this.label1.Text = "2024-12-31  16:59:59";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // BarcodeTimer
            // 
            this.BarcodeTimer.Tick += new System.EventHandler(this.BarcodeTimer_Tick);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(1153, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 38);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(1070, 10);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 38);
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
            this.comboBoxComPorts.Location = new System.Drawing.Point(671, 14);
            this.comboBoxComPorts.Name = "comboBoxComPorts";
            this.comboBoxComPorts.Size = new System.Drawing.Size(126, 26);
            this.comboBoxComPorts.TabIndex = 15;
            // 
            // _btnStart
            // 
            this._btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this._btnStart.Location = new System.Drawing.Point(963, 9);
            this._btnStart.Name = "_btnStart";
            this._btnStart.Size = new System.Drawing.Size(75, 38);
            this._btnStart.TabIndex = 16;
            this._btnStart.Text = "Start";
            this._btnStart.UseVisualStyleBackColor = false;
            this._btnStart.Click += new System.EventHandler(this._btnStart_Click);
            // 
            // _btnCheckComPort
            // 
            this._btnCheckComPort.Location = new System.Drawing.Point(816, 9);
            this._btnCheckComPort.Name = "_btnCheckComPort";
            this._btnCheckComPort.Size = new System.Drawing.Size(131, 38);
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
            // cb_TestMode
            // 
            this.cb_TestMode.AutoSize = true;
            this.cb_TestMode.Location = new System.Drawing.Point(1145, 119);
            this.cb_TestMode.Name = "cb_TestMode";
            this.cb_TestMode.Size = new System.Drawing.Size(117, 22);
            this.cb_TestMode.TabIndex = 14;
            this.cb_TestMode.Text = "TEST Mode";
            this.cb_TestMode.UseVisualStyleBackColor = true;
            this.cb_TestMode.CheckedChanged += new System.EventHandler(this.cb_TestMode_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1418, 844);
            this.Controls.Add(this._btnCheckComPort);
            this.Controls.Add(this._btnStart);
            this.Controls.Add(this.comboBoxComPorts);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Etica Scale";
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
        private System.Windows.Forms.Button bt_save_path;
        private System.Windows.Forms.TextBox _tBSavePath;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox _tBCartonNum;
        private System.Windows.Forms.TextBox _tBWoNum;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox _tBMinWeight;
        private System.Windows.Forms.TextBox _tBMaxWeight;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Timer BarcodeTimer;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Timer tmCheckWeight;
        private System.Windows.Forms.Timer scale;
        protected System.Windows.Forms.ComboBox comboBoxComPorts;
        private System.Windows.Forms.Button _btnStart;
        private System.Windows.Forms.Button _btnCheckComPort;
        private System.Windows.Forms.RichTextBox _tBWeight2;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvWoNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvSn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvCartonNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn _dgvWeight;
        private System.Windows.Forms.CheckBox cb_TestMode;
    }
}

