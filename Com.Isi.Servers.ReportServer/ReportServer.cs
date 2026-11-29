using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Com.Isi.Servers.ReportServer.Utils;
using CrystalDecisions.CrystalReports.Engine;

namespace Com.Isi.Servers.ReportServer
{
    public partial class ReportServer : Form
    {
        public Configuration _Config;
        public DataSet _CustomerList;
        public ReportRequest _ReportRequest;
        public ReportManager _ReportManager;
        public bool _ErrorFlag = true;
        public bool _StopApplication = false;
        public bool _Selectstatus = false;
        public Process _Process = null;
        public int _Branch = -1;
        public int _Institution = -1;
        public DataTable dtInstitutions = null;
        public int previouslySelectedBranch = -1;
        public int previouslySelectedInstitution = -1;
        public DataAccess dbmanager;

        #region Members


        // worker thread
        Thread m_WorkerThread;

        // events used to stop worker thread
        public ManualResetEvent m_EventStopThread;
        public ManualResetEvent m_EventThreadStopped;

        public delegate void Delegatelblprocess(String s);
        public delegate void Delegatelblsaving(String s);
        public delegate void Delegateprogress(int i);
        public delegate void DelegatelistString(string s);
        public delegate void DelegateThreadFinished(bool error);
        public delegate void DelegateLog(string s);
        public delegate void DelegateLogException(string s, Exception ex);
        public delegate void DelegateLogWithTraceLevel(string s, TraceLevel level);

        // Delegate instances used to cal user interface functions 
        // from worker thread:
        public Delegatelblprocess m_Delegatelblprocess;
        public Delegatelblsaving m_Delegatelblsaving;
        public Delegateprogress m_Delegateprogress;
        public DelegateThreadFinished m_DelegateThreadFinished;
        public DelegatelistString m_DelegatelistString;
        public DelegateLog m_Delegatelog;
        public DelegateLogException m_Delegatelog_Ex;
        public DelegateLogWithTraceLevel m_Delegatelog_Trace;

        #endregion

        public ReportServer()
        {
            InitializeComponent();

            LogManager.LoadLogManagerSettings();
            Settings.APPLICATION_VERSION = Assembly.GetExecutingAssembly().GetName().Version.ToString();
            Assembly customizationAssembly = Assembly.LoadFrom(String.Format(Settings.APPLICATION_PATH + @"\Com.Isi.Servers.ReportServer.{0}.dll", Settings.CLIENT_LOCATION));
            Settings.CUSTOMIZATION_VERSION = customizationAssembly.GetName().Version.ToString();
            this.Text = string.Format("{0} {1}", this.Text, Settings.APPLICATION_VERSION);

            LogManager.Log("***********************************************************************************************************************************");
            LogManager.Log("***********************************************************************************************************************************");
            LogManager.Log(string.Format("Report Server Started. Version : {0} - {1} Customization Version {2}", Settings.APPLICATION_VERSION, Settings.CLIENT_LOCATION, Settings.CUSTOMIZATION_VERSION.ToString()));

            dbmanager = new DataAccess();
            if (dbmanager._ErrorText.Length > 0)
            {
                LogManager.Log(dbmanager._ErrorText.ToString());
                MessageBox.Show("Error in opening the Database Connection. Please check the Log file.");
                btnStart.Enabled = false;
                return;
            }

            //Fill Institutions Combo
            dbmanager.CreateParameters(0);
            string institutionsQuery = "select * from M05_BRANCHES_ALL";
            dtInstitutions = dbmanager.ExecuteDataTable(CommandType.Text, institutionsQuery);
            if (dbmanager._ErrorText.Length > 0)
            {
                LogManager.Log(dbmanager._ErrorText.ToString());
                dbmanager._ErrorText = new StringBuilder("");
            }
            if (dbmanager._VerboseText.Length > 0)
            {
                LogManager.Log(dbmanager._VerboseText.ToString(), TraceLevel.Verbose);
                dbmanager._VerboseText = new StringBuilder("");
            }
            if (dtInstitutions != null && dtInstitutions.Rows.Count > 0)
            {
                //DataRow newRow = dtInstitutions.NewRow();
                //newRow["M05_BRANCH_CODE"] = "All";
                //newRow["M05_BRANCH_ID"] = -1;
                //dtInstitutions.Rows.Add(newRow);

                this.cmbInstitution.SelectedIndexChanged -= new System.EventHandler(this.cmbInstitution_SelectedIndexChanged_1);
                Utility.FillCombo(cmbInstitution, dtInstitutions, "M05_BRANCH_CODE", "M05_BRANCH_ID");
                this.cmbInstitution.SelectedIndexChanged += new System.EventHandler(this.cmbInstitution_SelectedIndexChanged_1);

                if (cmbInstitution.Items.Count > 0)
                    cmbInstitution.SelectedIndex = 0;

                cmbInstitution.Text = Settings.BranchCode;
            }

            // initialize delegates
            m_Delegatelblprocess = new Delegatelblprocess(this.labelprocess);
            m_Delegatelblsaving = new Delegatelblsaving(this.labelsaving);
            m_Delegateprogress = new Delegateprogress(this.pvalue);
            m_DelegatelistString = new DelegatelistString(this.addlistview);
            m_Delegatelog = new DelegateLog(this.logprocess);
            m_Delegatelog_Ex = new DelegateLogException(this.logExprocess);
            m_Delegatelog_Trace = new DelegateLogWithTraceLevel(this.logWithTraceLevel);
            m_DelegateThreadFinished = new DelegateThreadFinished(this.ThreadFinished);

            // initialize events
            m_EventStopThread = new ManualResetEvent(false);
            m_EventThreadStopped = new ManualResetEvent(false);

        }

        public void logprocess(string s)
        {
            LogManager.Log(s);
        }

        public void logExprocess(string s, Exception ex)
        {
            LogManager.Log(ex, s);
        }

        public void logWithTraceLevel(string s, TraceLevel level)
        {
            LogManager.Log(s, level);
        }

        public void labelprocess(string s)
        {
            lblProcess.Text = s;
        }

        public void labelsaving(string s)
        {
            lblSaving.Text = s;
        }

        public void pvalue(int i)
        {
            progressBar1.Value = i;
        }

        public void addlistview(string list)
        {
            listView1.Items.Add(list);
        }

        public void ReportServer_Load(object sender, EventArgs e)
        {
            try
            {
                LogManager.Log("Report Server Loading...", TraceLevel.Info);
                try
                {
                    Assembly anm = Assembly.GetAssembly(typeof(ReportDocument));
                    if (!(anm.GetName().Version.Major.ToString().Equals("10")) && !(anm.GetName().Version.Major.ToString().Equals("11")) && !(anm.GetName().Version.Major.ToString().Equals("12")) && !(anm.GetName().Version.Major.ToString().Equals("13")))
                    {
                        MessageBox.Show("Existing CrystalReports Version Not Supported! ", "Report Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch (Exception exx)
                {
                    LogManager.Log(exx, "Existing CrystalReports Version Not Supported! ");
                    MessageBox.Show("Existing CrystalReports Version Not Supported! ", "Report Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
               // DtpFromDate.Value = DateTime.Today;
                //_Config = (Configuration)DynamicInvoker.GetInstance("Configuration", new object[] { "" }, true);
                if (Settings.GETSYSDATE == "1")
                    DtpFromDate.Value = DateTime.Today;
                else
                DtpFromDate.Value = DtpFromDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1, 0, 0, 0);


                loadingCircle1.Visible = false;
                DtpFromDate.MaxDate = DateTime.Today;
                DtpToDate.MaxDate = DateTime.Today;
                lblLocation.Text = Settings.CLIENT_LOCATION;
                txtDilyFile.Text = Settings.KCC_PDF_FILE_PATH;
                txtWeeklyFile.Text = Settings.KCC_WEEKLY_PDF_FILE_PATH;

                if (Convert.ToDecimal(Settings.AUTOCLOSE) == 1)
                    chkcompleted.Checked = true;
                else
                    chkcompleted.Checked = false;

                if (Convert.ToDecimal(Settings.AUTOMATED) == 1)
                    btnStart_Click(sender, e);

                LogManager.Log("Report Server Loaded.", TraceLevel.Info);
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Report Server Loading Failed! ");
            }
        }

        public void bwCustomerLoading_DoWork(object sender, DoWorkEventArgs e)
        {
            loadingCircle1.Active = true;
            LoadCustomerList();
        }

        public void LoadCustomerList()
        {
            _ErrorFlag = true;
            try
            {
                SetLabelText("Loading Customer List Please wait....");
                Thread.Sleep(1000);

                ICustomerListLoader lLoader = (ICustomerListLoader)DynamicInvoker.GetInstance("CustomerListLoader", false);

                _CustomerList = lLoader.LoadCustomerList(_Branch, _Institution);

                if (_CustomerList != null)
                    LogManager.Log("Customer List Loaded. ", TraceLevel.Info);
                else
                {
                    LogManager.Log("Customer List Loading Failed! ");
                    _ErrorFlag = false;
                }
            }
            catch (Exception Ex)
            {
                LogManager.Log(Ex, "Customer List Loading Failed! ");
                _ErrorFlag = false;
            }
        }

        public delegate void updateLabelText(string text);

        public void SetLabelText(string lText)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new updateLabelText(SetLabelText), new object[] { lText });
                return;
            }
            lblProcess.Text = lText;
        }

        public void bwCustomerLoading_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                if (_ErrorFlag)
                {
                    lblProcess.Text = "Customer List is Loaded.";
                }
                else
                {
                    lblProcess.Text = "Error Loading Customer List";
                }
                loadingCircle1.Active = false;
                loadingCircle1.Visible = false;
                ReportGeneration();
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Exception Occured!");
            }
        }

        public void StartReportPrinting()
        {
            try
            {
                _Selectstatus = false;
                _ReportRequest = new ReportRequest();
                _ReportRequest.DateFrom = this.DtpFromDate.Value;
                _ReportRequest.DateTo = this.DtpToDate.Value;
                _ReportRequest.SetJobList = _Config.JobList;

                SetSelectedJobs(trvReportList.Nodes, _Config.JobList);
                if (!_Selectstatus)
                {
                    MessageBox.Show("Please Select Report/s", "Report Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnPause.Enabled = false;
                    btnStart.Enabled = true;
                    btnPause.Text = "Pause";
                    button1.Enabled = false;
                    DtpFromDate.Enabled = true;
                    DtpToDate.Enabled = true;
                    cmbSignupLocation.Enabled = true;
                    cmbInstitution.Enabled = true;
                    trvReportList.Enabled = true;
                    chktransaction.Enabled = true;
                    lblSaving.Text = "";
                    progressBar1.Value = 0;
                    return;
                }
            }
            catch (Exception Ex)
            {
                LogManager.Log(Ex, "Exception Occured!");
            }
        }

        private void SetSelectedJobs(TreeNodeCollection nodes, JobDefinition[] jobList)
        {
            if ((nodes != null) && (jobList != null) && (nodes.Count == jobList.Length))
            {
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (nodes[i] != null && jobList[i] != null)
                    {
                        if (jobList[i].JobList != null && jobList[i].JobList.Length > 0)
                            jobList[i].Selected = false;
                        else
                        {
                            jobList[i].Selected = nodes[i].Checked;
                            if (nodes[i].Checked)
                                _Selectstatus = true;
                        }
                        SetSelectedJobs(nodes[i].Nodes, jobList[i].JobList);
                    }
                }
            }
        }

        public void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (TreeNode rootNodes in trvReportList.Nodes)
                {
                    if (rootNodes.Text == "KCC PDF File Splitter" && rootNodes.Checked && string.IsNullOrEmpty(txtDilyFile.Text))
                    {
                        MessageBox.Show("Please Select Daily File", "Report Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnPause.Enabled = false;
                        btnStart.Enabled = true;
                        btnPause.Text = "Pause";
                        button1.Enabled = false;
                        DtpFromDate.Enabled = true;
                        DtpToDate.Enabled = true;
                        cmbSignupLocation.Enabled = true;
                        cmbInstitution.Enabled = true;
                        trvReportList.Enabled = true;
                        chktransaction.Enabled = true;
                        lblSaving.Text = "";
                        progressBar1.Value = 0;
                        return;
                    }
                    else if (rootNodes.Text == "KCC Weekly PDF File Splitter" && rootNodes.Checked && rootNodes.Checked && string.IsNullOrEmpty(txtWeeklyFile.Text))
                    {
                        MessageBox.Show("Please Select Weekly File", "Report Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnPause.Enabled = false;
                        btnStart.Enabled = true;
                        btnPause.Text = "Pause";
                        button1.Enabled = false;
                        DtpFromDate.Enabled = true;
                        DtpToDate.Enabled = true;
                        cmbSignupLocation.Enabled = true;
                        cmbInstitution.Enabled = true;
                        trvReportList.Enabled = true;
                        chktransaction.Enabled = true;
                        lblSaving.Text = "";
                        progressBar1.Value = 0;
                        return;
                    }

                }

                btnStart.Enabled = false;
                _StopApplication = false;
                DtpFromDate.Enabled = false;
                DtpToDate.Enabled = false;
                cmbSignupLocation.Enabled = false;
                cmbInstitution.Enabled = false;
                trvReportList.Enabled = false;
                chktransaction.Enabled = false;
                if (DtpFromDate.Value > DtpToDate.Value)
                {
                    MessageBox.Show("Invalid Date Range !!!", "Report Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnStart.Enabled = true;
                    DtpFromDate.Enabled = true;
                    DtpToDate.Enabled = true;
                    cmbSignupLocation.Enabled = true;
                    cmbInstitution.Enabled = true;
                    trvReportList.Enabled = true;
                    chktransaction.Enabled = true;
                    return;
                }
                if (_StopApplication)
                {
                    lblProcess.Text = "Report Processing Restarting...";
                    Thread.Sleep(100);
                    //ChkReportList.Refresh();
                    trvReportList.Refresh();
                }

                if (chktransaction.Checked)
                {
                    try
                    {
                        LogManager.Log("Archiving Transaction Log Started!", TraceLevel.Info);
                        string Status = "Archiveing Trans:Log for " + Utility.DateStr(DtpToDate.Value) +
                                        " - Started";

                        listView1.Items.Add(DateTime.Now.ToString() + " - " + Status);
                        DateTime d1 = DateTime.Now;
                        DataAccess dbmanager = new DataAccess();
                        dbmanager.CreateParameters(1);
                        dbmanager.AddParameter(0, "pD", Utility._d(DtpToDate.Value), ParameterDirection.Input, DbType.Date);
                        bool exeutestate = dbmanager.ExecuteStatusbool(CommandType.StoredProcedure, "T05_CASH_ACCOUNT_LOG_PKG.ARCHIVE_LOG");
                        if (dbmanager._ErrorText.Length > 0)
                        {
                            LogManager.Log(dbmanager._ErrorText.ToString());
                            dbmanager._ErrorText = new StringBuilder("");
                        }
                        if (dbmanager._VerboseText.Length > 0)
                        {
                            LogManager.Log(dbmanager._VerboseText.ToString(), TraceLevel.Verbose);
                            dbmanager._VerboseText = new StringBuilder("");
                        }

                        if (exeutestate)
                        {
                            DateTime d2 = DateTime.Now;
                            TimeSpan d = d2.Subtract(d1);
                            Status = "Archiving Trans:Log for" + Utility.DateStr(DtpToDate.Value) +
                                     "-Ended" + d.ToString();
                            listView1.Items.Add(DateTime.Now.ToString() + " - " + Status);
                            LogManager.Log("Archiving Transaction Log Done!", TraceLevel.Info);
                        }
                        else
                        {
                            LogManager.Log("Archiving Transaction Log Failed!");
                            listView1.Items.Add("Archiving Transaction Log Failed");
                        }
                    }
                    catch (Exception exx)
                    {
                        LogManager.Log(exx, "Archiving Transaction Log Failed!");
                        listView1.Items.Add("Archiving Transaction Log Failed");
                    }
                }

                progressBar1.Value = 0;
                StartReportPrinting();
                if (!_Selectstatus)
                {
                    btnStart.Enabled = true;
                    trvReportList.Enabled = true;
                    chktransaction.Enabled = true;
                    chkcompleted.Enabled = true;
                    listView1.Refresh();
                    return;
                }

                if ((_CustomerList == null) ||
                  ((cmbInstitution.SelectedValue != null) && (previouslySelectedInstitution != Convert.ToInt32(cmbInstitution.SelectedValue.ToString()))) ||
                  ((cmbSignupLocation.SelectedValue != null) && (previouslySelectedBranch != Convert.ToInt32(cmbSignupLocation.SelectedValue.ToString()))))
                {
                    bwCustomerLoading.RunWorkerAsync();
                    loadingCircle1.Visible = true;
                    loadingCircle1.Active = true;
                }

                else
                    ReportGeneration();

                if (cmbInstitution.Items.Count > 0)
                    previouslySelectedInstitution = Convert.ToInt32(cmbInstitution.SelectedValue.ToString());
                if (cmbSignupLocation.Items.Count > 0)
                    previouslySelectedBranch = Convert.ToInt32(cmbSignupLocation.SelectedValue.ToString());
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Error Occured..");
            }
        }

        public void ReportGeneration()
        {
            if (!_ErrorFlag)
            {
                btnStart.Enabled = true;
                return;
            }

            listView1.Items.Add("Report Generation Starting.....");
            btnPause.Enabled = true;
            btnStart.Enabled = false;
            button1.Enabled = true;

            lblSaving.Text = "";
            m_EventStopThread.Reset();
            m_EventThreadStopped.Reset();
            LogManager.Log("Report Generation Starting...", TraceLevel.Info);
            //this.WorkerThreadFunction();
            m_WorkerThread = new Thread(new ThreadStart(this.WorkerThreadFunction));
            m_WorkerThread.Start();
        }

        public void btnPause_Click(object sender, EventArgs e)
        {
            Pause();
        }

        public void button1_Click(object sender, EventArgs e)
        {
            try
            {
                btnPause.Enabled = false;
                LogManager.Log("Process Stopping..", TraceLevel.Info);
                SetLabelText("Process Stopping..");
                if ((m_WorkerThread != null) && (m_WorkerThread.ThreadState == System.Threading.ThreadState.Suspended))
                {
                    m_WorkerThread.Resume();
                }
                StopThread();
                btnStart.Enabled = true;
                btnPause.Text = "Pause";
                button1.Enabled = false;
                DtpFromDate.Enabled = true;
                DtpToDate.Enabled = true;
                cmbSignupLocation.Enabled = true;
                cmbInstitution.Enabled = true;
                trvReportList.Enabled = true;
                chktransaction.Enabled = true;
                lblSaving.Text = "";
                listView1.Clear();
                lblSaving.Text = "";
                listView1.Columns.Add("Report Progress..............");
                listView1.Columns[0].Width = 419;
                progressBar1.Value = 0;
                lblProcess.Text = "Process Stopped by User.";
                LogManager.Log("Process Stopped by user.", TraceLevel.Info);
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Exception Occured!");
            }
        }

        public void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                if (_Process != null)
                    _Process.Close();
                ProcessStartInfo lStart = new ProcessStartInfo();
                lStart.FileName = Settings.REPORT_EXPORT_PATH;
                lStart.WindowStyle = ProcessWindowStyle.Normal;
                _Process = Process.Start(lStart);
                //OpenFileDialog dlg = new OpenFileDialog();
                //dlg.Filter = "Pdf Report Files (*.pdf)|*.pdf|" +
                //  "All files (*.*)|*.*";
                //dlg.CheckFileExists = true;
                //dlg.InitialDirectory = System.Configuration.
                //                       ConfigurationSettings.AppSettings["ExportFolder"].ToString();
                //if (dlg.ShowDialog() != DialogResult.OK)
                //{
                //    dlg.OpenFile(); 
                //}
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Exception Occured!");
            }
        }

        public void WorkerThreadFunction()
        {
            try
            {
                string sql = string.Format("SELECT * FROM  M01_CUSTOMER_V4 WHERE M01_OWNER_ID= {0}", _Institution);
                DataTable custInInstitution = dbmanager.ExecuteDataTable(CommandType.Text, sql);

                if (custInInstitution != null)
                {
                    _ReportManager = new ReportManager();
                    _ReportManager.GenerateReports(_ReportRequest, this, _CustomerList, custInInstitution);
                }
            }

            catch (Exception ex)
            {
                //this.Invoke(this.m_Delegatelog_Ex, new object[] { ex, "Exception Occured!" });
                //this.Invoke(this.m_DelegatelistString, new object[] { "Exception Occured!" });
            }
        }

        // Stop worker thread if it is running.
        // Called when user presses Stop button of form is closed.

        public void StopThread()
        {
            try
            {
                if (m_WorkerThread != null && m_WorkerThread.IsAlive)  // thread is active
                {
                    m_EventStopThread.Set();
                    while (m_WorkerThread.IsAlive)
                    {

                        /*   if (WaitHandle.WaitAll(
                                 (new ManualResetEvent[] { m_EventThreadStopped }),
                                 100,
                                 true))
                             { */
                        _StopApplication = true;
                            lblProcess.Text = "Process Stopped by User";
                            break;
                     /*  }
                       Application.DoEvents();*/
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Exception Occured in Stopping!");
            }
        }

        public void Pause()
        {
            try
            {
                if (btnPause.Text == "Pause")
                {
                    if (m_WorkerThread != null && m_WorkerThread.IsAlive)  // thread is active
                    {
                        m_WorkerThread.Suspend();
                        LogManager.Log("Process Paused", TraceLevel.Info);
                        listView1.Invoke((MethodInvoker)delegate()
                        {
                            listView1.Items.Add("Pausing ......");
                        });
                        btnPause.Text = "Resume";
                    }
                }
                else if (btnPause.Text == "Resume")
                {
                    btnPause.Text = "Pause";
                    listView1.Invoke((MethodInvoker)delegate()
                        {
                            listView1.Items.Add("Resuming ......");
                        });
                    m_WorkerThread.Resume();
                    LogManager.Log("Process Resumed", TraceLevel.Info);
                }
            }
            catch (Exception e)
            {
                LogManager.Log(e, "Exception Occured!");
                listView1.Items.Add("Exception Occured inPausing or Resuming!");
            }
        }

        public void ThreadFinished(bool pIsError)
        {
            try
            {
                if (!_StopApplication)
                {
                    if (_ReportManager.ReportQueue.Count != 0)
                    {
                        this.m_DelegatelistString("Starting Next Process ......");
                        m_EventStopThread.Reset();
                        m_EventThreadStopped.Reset();
                    }
                    else
                    {
                        btnStart.Enabled = true;
                        btnPause.Enabled = false;
                        button1.Enabled = false;
                        btnPause.Text = "Pause";
                        DtpFromDate.Enabled = true;
                        DtpToDate.Enabled = true;
                        cmbSignupLocation.Enabled = true;
                        cmbInstitution.Enabled = true;
                        trvReportList.Enabled = true;
                        chktransaction.Enabled = true;
                        lblSaving.Text = "";
                        m_EventStopThread.Reset();
                        m_EventThreadStopped.Reset();
                        if (!pIsError)
                        {
                            this.m_Delegatelblprocess("Report Generation is Completed..");
                            LogManager.Log("Report Generation is Completed..", TraceLevel.Info);
                            if (Convert.ToDecimal(Settings.AUTOCLOSE) != 1)
                                MessageBox.Show("Report Generation is Completed..", "Report Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            if (chkcompleted.Checked)
                            {
                                Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Exception Occured!");
            }
        }

        public void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                if (_Process != null)
                    _Process.Close();
                bool lPaused = false;
                if ((m_WorkerThread != null) && (m_WorkerThread.ThreadState == System.Threading.ThreadState.Suspended))
                    lPaused = true;
                ErrorLogD showlog = new ErrorLogD(m_WorkerThread, lPaused);
                showlog.ShowDialog();
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Exception Occured!");
            }
        }

        public void ReportServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            LogManager.CloseTrace();
            if (_Process != null)
                _Process.Close();
            //StopThread();
        }

        public virtual void cmbInstitution_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            try
            {
                //ChkReportList.Items.Clear();

                _Config = (Configuration)DynamicInvoker.GetInstance("Configuration", new object[] { "" }, true);

                if (_Config != null)
                {
                    trvReportList.Nodes.Clear();

                    AddNodes(_Config.JobList, null);
                }

                if (cmbInstitution.Items.Count > 0)
                {
                    if (_Institution != Convert.ToInt32(cmbInstitution.SelectedValue.ToString()))
                    {
                        if (cmbInstitution.SelectedIndex != -1)
                        {
                            _Institution = Convert.ToInt32(cmbInstitution.SelectedValue.ToString());
                            Settings.USER_SELECTED_INSTITUTE = _Institution;
                        }
                    }
                }

                cmbSignupLocation.Enabled = true;

                //Fill Signup Location Combo
                dbmanager.CreateParameters(0);
                string branchesQuery = string.Format("select * from M53_LOCATIONS_ALL where M53_INSTITUTE_ID={0}", _Institution.ToString());
                DataTable dtBranches = dbmanager.ExecuteDataTable(CommandType.Text, branchesQuery);
                if (dbmanager._ErrorText.Length > 0)
                    LogManager.Log(dbmanager._ErrorText.ToString());

                if (dtBranches != null && dtBranches.Rows.Count != 0)
                {
                    if (dtBranches.Rows.Count > 1)
                    {
                        DataRow newRow = dtBranches.NewRow();
                        newRow["m53_location"] = "All";
                        newRow["m53_location_id"] = -1;
                        dtBranches.Rows.Add(newRow);
                    }

                    this.cmbSignupLocation.SelectedIndexChanged -= new System.EventHandler(this.cmbSignupLocation_SelectedIndexChanged);
                    Utility.FillCombo(cmbSignupLocation, dtBranches, "m53_location", "m53_location_id");
                    this.cmbSignupLocation.SelectedIndexChanged += new System.EventHandler(this.cmbSignupLocation_SelectedIndexChanged);

                    if (cmbSignupLocation.Items.Count > 0)
                        cmbSignupLocation.SelectedIndex = cmbSignupLocation.Items.Count - 1;
                }
                else
                {
                    DataTable _dtBranches = new DataTable();
                    _dtBranches.Columns.Add(new DataColumn("m53_location"));
                    _dtBranches.Columns.Add(new DataColumn("m53_location_id"));

                    this.cmbSignupLocation.SelectedIndexChanged -= new System.EventHandler(this.cmbSignupLocation_SelectedIndexChanged);
                    Utility.FillCombo(cmbSignupLocation, _dtBranches, "m53_location", "m53_location_id");
                    this.cmbSignupLocation.SelectedIndexChanged += new System.EventHandler(this.cmbSignupLocation_SelectedIndexChanged);

                    if (cmbSignupLocation.Items.Count > 0)
                        cmbSignupLocation.SelectedIndex = 0;

                }
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Exception Occured!");
            }

        }

        public void cmbSignupLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbSignupLocation.Items.Count > 0)
                {
                    if (cmbSignupLocation.SelectedValue != null)
                    {
                        if (_Branch != Convert.ToInt32(cmbSignupLocation.SelectedValue.ToString()))
                        {
                            if (cmbSignupLocation.SelectedIndex != -1)
                            {
                                _Branch = Convert.ToInt32(cmbSignupLocation.SelectedValue.ToString());
                                Settings.USER_SELECTED_SIGNUP_LOCATION = _Branch;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Exception Occured!");
            }
        }

        private void trvReportList_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if ((e.Node.Nodes != null) && (e.Node.Nodes.Count > 0))
            {
                for (int i = 0; i < e.Node.Nodes.Count; i++)
                {
                    e.Node.Nodes[i].Checked = e.Node.Checked;
                }
            }
        }

        protected void AddNodes(JobDefinition[] JobList, TreeNode Node)
        {
            if (Node == null)
            {
                for (int i = 0; i < JobList.Length; i++)
                {
                    trvReportList.Nodes.Add(JobList[i].ReportName);
                    trvReportList.Nodes[i].Checked = JobList[i].Selected;
                    if (JobList[i].JobList != null)
                    {
                        AddNodes(JobList[i].JobList, trvReportList.Nodes[i]);
                    }
                }
            }
            else
            {
                for (int i = 0; i < JobList.Length; i++)
                {
                    Node.Nodes.Add(JobList[i].ReportName);
                    Node.Nodes[i].Checked = JobList[i].Selected;
                    if (JobList[i].JobList != null)
                    {
                        AddNodes(JobList[i].JobList, Node.Nodes[i]);
                    }
                }
            }
        }

        private void btnDaily_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog2 = new OpenFileDialog();
            openFileDialog2.Title = "Browse Text Files";
            openFileDialog2.CheckFileExists = true;
            openFileDialog2.CheckPathExists = true;
            openFileDialog2.DefaultExt = "txt";
            openFileDialog2.Filter = "PDF files (rep200.PDF)|*.PDF|All files (*.*)|*.*";
            openFileDialog2.FilterIndex = 2;
            openFileDialog2.RestoreDirectory = true;
            openFileDialog2.ReadOnlyChecked = true;
            openFileDialog2.ShowReadOnly = true;

            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                txtDilyFile.Text = openFileDialog2.FileName;
                Settings.KCC_PDF_FILE_PATH = txtDilyFile.Text;
            }
        }

        private void btnWeekly_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog3 = new OpenFileDialog();
            openFileDialog3.Title = "Browse Text Files";
            openFileDialog3.CheckFileExists = true;
            openFileDialog3.CheckPathExists = true;
            openFileDialog3.DefaultExt = "txt";
            openFileDialog3.Filter = "PDF files (rep200.PDF)|*.PDF|All files (*.*)|*.*";
            openFileDialog3.FilterIndex = 2;
            openFileDialog3.RestoreDirectory = true;
            openFileDialog3.ReadOnlyChecked = true;
            openFileDialog3.ShowReadOnly = true;

            if (openFileDialog3.ShowDialog() == DialogResult.OK)
            {
                txtWeeklyFile.Text = openFileDialog3.FileName;
                Settings.KCC_WEEKLY_PDF_FILE_PATH = txtWeeklyFile.Text;
            }
        }

    }
}