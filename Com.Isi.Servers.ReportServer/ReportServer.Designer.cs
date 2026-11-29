namespace Com.Isi.Servers.ReportServer
{
    partial class ReportServer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        public System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        public void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportServer));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.DtpToDate = new System.Windows.Forms.DateTimePicker();
            this.DtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblProcess = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.lblLocation = new System.Windows.Forms.Label();
            this.bwCustomerLoading = new System.ComponentModel.BackgroundWorker();
            this.lblSaving = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkcompleted = new System.Windows.Forms.CheckBox();
            this.chktransaction = new System.Windows.Forms.CheckBox();
            this.lblSignupLocation = new System.Windows.Forms.Label();
            this.cmbSignupLocation = new System.Windows.Forms.ComboBox();
            this.lblInstitution = new System.Windows.Forms.Label();
            this.cmbInstitution = new System.Windows.Forms.ComboBox();
            this.trvReportList = new System.Windows.Forms.TreeView();
            this.lblReportList = new System.Windows.Forms.Label();
            this.btnDaily = new System.Windows.Forms.Button();
            this.btnWeekly = new System.Windows.Forms.Button();
            this.gbpFileLocation = new System.Windows.Forms.GroupBox();
            this.txtWeeklyFile = new System.Windows.Forms.TextBox();
            this.txtDilyFile = new System.Windows.Forms.TextBox();
            this.loadingCircle1 = new Com.Isi.Servers.ReportServer.Controls.LoadingCircle();
            this.groupBox2.SuspendLayout();
            this.gbpFileLocation.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Location = new System.Drawing.Point(-3, -1);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1019, 98);
            this.label1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.Control;
            this.label2.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.Location = new System.Drawing.Point(833, 53);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 32);
            this.label2.TabIndex = 2;
            this.label2.Text = "Report Server";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // DtpToDate
            // 
            this.DtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtpToDate.Location = new System.Drawing.Point(128, 386);
            this.DtpToDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DtpToDate.Name = "DtpToDate";
            this.DtpToDate.Size = new System.Drawing.Size(132, 22);
            this.DtpToDate.TabIndex = 11;
            // 
            // DtpFromDate
            // 
            this.DtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtpFromDate.Location = new System.Drawing.Point(128, 354);
            this.DtpFromDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DtpFromDate.Name = "DtpFromDate";
            this.DtpFromDate.Size = new System.Drawing.Size(132, 22);
            this.DtpFromDate.TabIndex = 9;
            this.DtpFromDate.Value = new System.DateTime(2008, 6, 26, 0, 0, 0, 0);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(7, 391);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 21);
            this.label5.TabIndex = 10;
            this.label5.Text = "To Date";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(7, 358);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 21);
            this.label4.TabIndex = 9;
            this.label4.Text = "From Date";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(7, 597);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(1011, 26);
            this.progressBar1.TabIndex = 5;
            this.progressBar1.UseWaitCursor = true;
            // 
            // lblProcess
            // 
            this.lblProcess.BackColor = System.Drawing.SystemColors.Control;
            this.lblProcess.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProcess.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblProcess.Location = new System.Drawing.Point(12, 11);
            this.lblProcess.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProcess.Name = "lblProcess";
            this.lblProcess.Size = new System.Drawing.Size(635, 38);
            this.lblProcess.TabIndex = 6;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnStart.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.Location = new System.Drawing.Point(463, 25);
            this.btnStart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(93, 37);
            this.btnStart.TabIndex = 7;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnPause.Enabled = false;
            this.btnPause.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPause.FlatAppearance.BorderSize = 0;
            this.btnPause.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.Location = new System.Drawing.Point(356, 25);
            this.btnPause.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(99, 37);
            this.btnPause.TabIndex = 8;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // lblLocation
            // 
            this.lblLocation.BackColor = System.Drawing.SystemColors.Control;
            this.lblLocation.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblLocation.ForeColor = System.Drawing.Color.Blue;
            this.lblLocation.Location = new System.Drawing.Point(13, 53);
            this.lblLocation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(196, 32);
            this.lblLocation.TabIndex = 10;
            this.lblLocation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bwCustomerLoading
            // 
            this.bwCustomerLoading.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bwCustomerLoading_DoWork);
            this.bwCustomerLoading.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bwCustomerLoading_RunWorkerCompleted);
            // 
            // lblSaving
            // 
            this.lblSaving.BackColor = System.Drawing.Color.White;
            this.lblSaving.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaving.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblSaving.Location = new System.Drawing.Point(7, 566);
            this.lblSaving.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSaving.Name = "lblSaving";
            this.lblSaving.Size = new System.Drawing.Size(1007, 27);
            this.lblSaving.TabIndex = 12;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Enabled = false;
            this.button1.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(261, 25);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(87, 37);
            this.button1.TabIndex = 13;
            this.button1.Text = "Stop";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(8, 484);
            this.linkLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(65, 17);
            this.linkLabel1.TabIndex = 16;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "View Log";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Location = new System.Drawing.Point(91, 484);
            this.linkLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(127, 17);
            this.linkLabel2.TabIndex = 17;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Open Export folder";
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.SelectedPath = "D:\\ReportServer";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.listView1.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView1.FullRowSelect = true;
            this.listView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(455, 123);
            this.listView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(563, 223);
            this.listView1.TabIndex = 18;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Report Progress...";
            this.columnHeader1.Width = 800;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnStart);
            this.groupBox2.Controls.Add(this.btnPause);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Location = new System.Drawing.Point(455, 352);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Size = new System.Drawing.Size(564, 78);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            // 
            // chkcompleted
            // 
            this.chkcompleted.AutoSize = true;
            this.chkcompleted.Location = new System.Drawing.Point(7, 511);
            this.chkcompleted.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkcompleted.Name = "chkcompleted";
            this.chkcompleted.Size = new System.Drawing.Size(357, 21);
            this.chkcompleted.TabIndex = 20;
            this.chkcompleted.Text = "Close this dialog when report generation completed.";
            this.chkcompleted.UseVisualStyleBackColor = true;
            // 
            // chktransaction
            // 
            this.chktransaction.AutoSize = true;
            this.chktransaction.Location = new System.Drawing.Point(7, 538);
            this.chktransaction.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chktransaction.Name = "chktransaction";
            this.chktransaction.Size = new System.Drawing.Size(179, 21);
            this.chktransaction.TabIndex = 21;
            this.chktransaction.Text = "Archive transaction Log";
            this.chktransaction.UseVisualStyleBackColor = true;
            this.chktransaction.Visible = false;
            // 
            // lblSignupLocation
            // 
            this.lblSignupLocation.BackColor = System.Drawing.Color.Transparent;
            this.lblSignupLocation.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSignupLocation.ForeColor = System.Drawing.Color.Blue;
            this.lblSignupLocation.Location = new System.Drawing.Point(7, 457);
            this.lblSignupLocation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSignupLocation.Name = "lblSignupLocation";
            this.lblSignupLocation.Size = new System.Drawing.Size(119, 21);
            this.lblSignupLocation.TabIndex = 22;
            this.lblSignupLocation.Text = "Signup Location";
            // 
            // cmbSignupLocation
            // 
            this.cmbSignupLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSignupLocation.FormattingEnabled = true;
            this.cmbSignupLocation.Location = new System.Drawing.Point(128, 452);
            this.cmbSignupLocation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbSignupLocation.Name = "cmbSignupLocation";
            this.cmbSignupLocation.Size = new System.Drawing.Size(132, 24);
            this.cmbSignupLocation.TabIndex = 257;
            this.cmbSignupLocation.SelectedIndexChanged += new System.EventHandler(this.cmbSignupLocation_SelectedIndexChanged);
            // 
            // lblInstitution
            // 
            this.lblInstitution.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitution.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstitution.ForeColor = System.Drawing.Color.Blue;
            this.lblInstitution.Location = new System.Drawing.Point(8, 422);
            this.lblInstitution.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInstitution.Name = "lblInstitution";
            this.lblInstitution.Size = new System.Drawing.Size(119, 21);
            this.lblInstitution.TabIndex = 258;
            this.lblInstitution.Text = "Institution";
            // 
            // cmbInstitution
            // 
            this.cmbInstitution.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitution.FormattingEnabled = true;
            this.cmbInstitution.Location = new System.Drawing.Point(128, 418);
            this.cmbInstitution.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbInstitution.Name = "cmbInstitution";
            this.cmbInstitution.Size = new System.Drawing.Size(132, 24);
            this.cmbInstitution.TabIndex = 259;
            this.cmbInstitution.SelectedIndexChanged += new System.EventHandler(this.cmbInstitution_SelectedIndexChanged_1);
            // 
            // trvReportList
            // 
            this.trvReportList.CheckBoxes = true;
            this.trvReportList.Location = new System.Drawing.Point(7, 123);
            this.trvReportList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.trvReportList.Name = "trvReportList";
            this.trvReportList.Size = new System.Drawing.Size(439, 223);
            this.trvReportList.TabIndex = 260;
            this.trvReportList.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.trvReportList_AfterCheck);
            // 
            // lblReportList
            // 
            this.lblReportList.AutoSize = true;
            this.lblReportList.Location = new System.Drawing.Point(7, 103);
            this.lblReportList.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReportList.Name = "lblReportList";
            this.lblReportList.Size = new System.Drawing.Size(77, 17);
            this.lblReportList.TabIndex = 261;
            this.lblReportList.Text = "Report List";
            // 
            // btnDaily
            // 
            this.btnDaily.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDaily.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDaily.Location = new System.Drawing.Point(8, 23);
            this.btnDaily.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDaily.Name = "btnDaily";
            this.btnDaily.Size = new System.Drawing.Size(93, 37);
            this.btnDaily.TabIndex = 262;
            this.btnDaily.Text = "Daily ";
            this.btnDaily.UseVisualStyleBackColor = false;
            this.btnDaily.Click += new System.EventHandler(this.btnDaily_Click);
            // 
            // btnWeekly
            // 
            this.btnWeekly.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnWeekly.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWeekly.Location = new System.Drawing.Point(8, 68);
            this.btnWeekly.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnWeekly.Name = "btnWeekly";
            this.btnWeekly.Size = new System.Drawing.Size(93, 37);
            this.btnWeekly.TabIndex = 263;
            this.btnWeekly.Text = "Weekly File";
            this.btnWeekly.UseVisualStyleBackColor = false;
            this.btnWeekly.Click += new System.EventHandler(this.btnWeekly_Click);
            // 
            // gbpFileLocation
            // 
            this.gbpFileLocation.Controls.Add(this.txtWeeklyFile);
            this.gbpFileLocation.Controls.Add(this.txtDilyFile);
            this.gbpFileLocation.Controls.Add(this.btnDaily);
            this.gbpFileLocation.Controls.Add(this.btnWeekly);
            this.gbpFileLocation.Location = new System.Drawing.Point(455, 437);
            this.gbpFileLocation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbpFileLocation.Name = "gbpFileLocation";
            this.gbpFileLocation.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbpFileLocation.Size = new System.Drawing.Size(556, 134);
            this.gbpFileLocation.TabIndex = 264;
            this.gbpFileLocation.TabStop = false;
            this.gbpFileLocation.Text = "KCC File Location";
            // 
            // txtWeeklyFile
            // 
            this.txtWeeklyFile.Location = new System.Drawing.Point(132, 74);
            this.txtWeeklyFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtWeeklyFile.Name = "txtWeeklyFile";
            this.txtWeeklyFile.Size = new System.Drawing.Size(413, 22);
            this.txtWeeklyFile.TabIndex = 265;
            // 
            // txtDilyFile
            // 
            this.txtDilyFile.Location = new System.Drawing.Point(132, 30);
            this.txtDilyFile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDilyFile.Name = "txtDilyFile";
            this.txtDilyFile.Size = new System.Drawing.Size(413, 22);
            this.txtDilyFile.TabIndex = 264;
            // 
            // loadingCircle1
            // 
            this.loadingCircle1.Active = false;
            this.loadingCircle1.BackColor = System.Drawing.SystemColors.Control;
            this.loadingCircle1.Color = System.Drawing.Color.DeepSkyBlue;
            this.loadingCircle1.InnerCircleRadius = 5;
            this.loadingCircle1.Location = new System.Drawing.Point(963, 11);
            this.loadingCircle1.Margin = new System.Windows.Forms.Padding(4);
            this.loadingCircle1.Name = "loadingCircle1";
            this.loadingCircle1.NumberSpoke = 12;
            this.loadingCircle1.OuterCircleRadius = 11;
            this.loadingCircle1.RotationSpeed = 100;
            this.loadingCircle1.Size = new System.Drawing.Size(39, 47);
            this.loadingCircle1.SpokeThickness = 2;
            this.loadingCircle1.TabIndex = 11;
            this.loadingCircle1.Text = "loadingCircle1";
            // 
            // ReportServer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1024, 629);
            this.Controls.Add(this.gbpFileLocation);
            this.Controls.Add(this.lblReportList);
            this.Controls.Add(this.trvReportList);
            this.Controls.Add(this.cmbInstitution);
            this.Controls.Add(this.lblInstitution);
            this.Controls.Add(this.cmbSignupLocation);
            this.Controls.Add(this.lblSignupLocation);
            this.Controls.Add(this.chktransaction);
            this.Controls.Add(this.chkcompleted);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.DtpToDate);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.DtpFromDate);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.loadingCircle1);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.lblProcess);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblSaving);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "ReportServer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report Server";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ReportServer_FormClosing);
            this.Load += new System.EventHandler(this.ReportServer_Load);
            this.groupBox2.ResumeLayout(false);
            this.gbpFileLocation.ResumeLayout(false);
            this.gbpFileLocation.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.ProgressBar progressBar1;
        public System.Windows.Forms.Label lblProcess;
        public System.Windows.Forms.Button btnStart;
        public System.Windows.Forms.Button btnPause;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.DateTimePicker DtpFromDate;
        public System.Windows.Forms.DateTimePicker DtpToDate;
        public System.Windows.Forms.Label lblLocation;
        public Com.Isi.Servers.ReportServer.Controls.LoadingCircle loadingCircle1;
        public System.ComponentModel.BackgroundWorker bwCustomerLoading;
        public System.Windows.Forms.Label lblSaving;
        public System.Windows.Forms.Button button1;
        public System.Windows.Forms.LinkLabel linkLabel1;
        public System.Windows.Forms.LinkLabel linkLabel2;
        public System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        public System.Windows.Forms.ListView listView1;
        public System.Windows.Forms.ColumnHeader columnHeader1;
        public System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.CheckBox chkcompleted;
        public System.Windows.Forms.CheckBox chktransaction;
        public System.Windows.Forms.Label lblSignupLocation;
        protected System.Windows.Forms.ComboBox cmbSignupLocation;
        public System.Windows.Forms.Label lblInstitution;
        protected System.Windows.Forms.ComboBox cmbInstitution;
        protected System.Windows.Forms.TreeView trvReportList;
        private System.Windows.Forms.Label lblReportList;
        private System.Windows.Forms.OpenFileDialog openFileDialog2openFileDialog1;
        public System.Windows.Forms.Button btnDaily;
        public System.Windows.Forms.Button btnWeekly;
        private System.Windows.Forms.GroupBox gbpFileLocation;
        private System.Windows.Forms.TextBox txtWeeklyFile;
        private System.Windows.Forms.TextBox txtDilyFile;
    }
}

