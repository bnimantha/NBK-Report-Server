using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Diagnostics;
using System.Threading;
using Com.Isi.Servers.ReportServer.Utils;
using System.IO;
using System.Security.Cryptography;
using System.Collections;

namespace Com.Isi.Servers.ReportServer
{
    public class AuthenticationDetailsReport : AbstractReportJob
    {
        #region Variables

        DataAccess dbmanager;
        ReportServer m_form;
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        Configuration _Config = (Configuration)DynamicInvoker.GetInstance("Configuration", new object[] { Settings.CLIENT_LOCATION }, true);
        string dueDate;
        //static DataTable dtCustomerListStaticCopy;
        //static ReportRequest rsRequestStaticCopy;

        string msgList = string.Empty;
        string exportFolderPath = string.Empty;
        string exportReportPath = string.Empty;
        string rptPath = string.Empty;
        string rptName = "Authentication_Detail_Report.rpt";

        CrystalReport rpt;
        string[] rptPara = new string[] {   
                                    "pTradeUserName", "pInqPass", "pTradePass", "pName", "pMR", "pNameAR",
                                    "pPriceLogin", "pPricePass", "pWithinUAETel", "pOutSideUAETel",
                                    "pHelpFaxCustPwd", "pHelpEmailCustPwd", "pm01_primary_investor_no"};

        string processMsg = string.Empty;
        string saveMsg = string.Empty;
        int processValue = 0;

        static DataTable dtLoginDetailsListStatic;
        static DataRow drM05M48DataStatic;

        int minimumPwdLength;
        bool doUpperCaseRequired;
        bool doLowerCaseRequired;
        bool doNumbersRequired;
        bool doSpecialCharsRequired;
        string tel_no_within_uae, tel_no_outside_uae, cust_fax, cust_email;

        string loginPassword, transactionPassword;
        #endregion

        #region Constructor

        public AuthenticationDetailsReport()
        {
            dbmanager = new DataAccess();

            exportFolderPath = Settings.REPORT_EXPORT_PATH;
            rptPath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
            foreach (JobDefinition jd in _Config.JobList)
            {

                if (jd.ClassDefinition == this.GetType().Name)
                {
                    dueDate = jd.DueDate;
                }
            }
        }

        #endregion

        #region Base Class Methods Override

        public override void execute(ReportRequest pRequest, ReportServer obj, int i)
        { }

        public override void execute(ReportRequest pRequest, DataTable pCustomerList, ReportServer obj)
        {
            try
            {
                m_form = obj;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Authentication Details Report Creation Started.", TraceLevel.Info });
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;

                msgList = string.Empty;
                //dtCustomerListStaticCopy = pCustomerList.Copy();
                //rsRequestStaticCopy = pRequest;
                processValue = 0;

                if (!File.Exists(string.Format("{0}\\{1}", rptPath, rptName)))
                {
                    msgList = "FAILED to Create Authentication Details Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("{0} file not found", rptName) });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { msgList });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }

                #region Get Customer Login Details

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Login Details Download Started.", TraceLevel.Info });

                dbmanager.CreateParameters(3);

                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "pinstitution", Settings.USER_SELECTED_INSTITUTE.ToString(), ParameterDirection.Input, DbType.Int32);
                //dbmanager.AddParameter(2, "psignuploc", Settings.USER_SELECTED_SIGNUP_LOCATION.ToString(), ParameterDirection.Input, DbType.Int32);

                dtLoginDetailsListStatic = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.sp_get_cust_login_details");

                if (dbmanager._ErrorText.Length > 0)
                {
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                    dbmanager._ErrorText = new StringBuilder("");
                }
                if (dbmanager._VerboseText.Length > 0)
                {
                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                    dbmanager._VerboseText = new StringBuilder("");
                }

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Login Details Download Over", TraceLevel.Info });

                #endregion

                #region Get Institute and M48 Details

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Master Data Download Started.", TraceLevel.Info });

                dbmanager.CreateParameters(2);

                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "pinstitution", Settings.USER_SELECTED_INSTITUTE.ToString(), ParameterDirection.Input, DbType.Int32);

                drM05M48DataStatic = dbmanager.ExecuteDataRow(CommandType.StoredProcedure, "REPORT_SERVER_PKG.sp_get_data_for_password");

                if (dbmanager._ErrorText.Length > 0)
                {
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                    dbmanager._ErrorText = new StringBuilder("");
                }
                if (dbmanager._VerboseText.Length > 0)
                {
                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                    dbmanager._VerboseText = new StringBuilder("");
                }

                if (drM05M48DataStatic != null)
                {
                    minimumPwdLength = Int32.Parse(drM05M48DataStatic["minimum_pwd_length"].ToString());
                    doUpperCaseRequired = Int32.Parse(drM05M48DataStatic["pwd_uppercase_required"].ToString()).Equals(1);
                    doLowerCaseRequired = Int32.Parse(drM05M48DataStatic["pwd_lowercase_required"].ToString()).Equals(1);
                    doNumbersRequired = Int32.Parse(drM05M48DataStatic["pwd_numbers_required"].ToString()).Equals(1);
                    doSpecialCharsRequired = Int32.Parse(drM05M48DataStatic["pwd_specials_required"].ToString()).Equals(1);

                    tel_no_within_uae = drM05M48DataStatic["tel_no_within_uae"].ToString();
                    tel_no_outside_uae = drM05M48DataStatic["tel_no_outside_uae"].ToString();
                    cust_fax = drM05M48DataStatic["cust_fax"].ToString();
                    cust_email = drM05M48DataStatic["cust_email"].ToString();

                    #region Minimum Password Length Validations
                    if (minimumPwdLength < 1) minimumPwdLength = 1;
                    else if (minimumPwdLength > 8) minimumPwdLength = 8;
                    #endregion
                }

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Master Data Download Over", TraceLevel.Info });

                #endregion

                #region Loop Through Each Customer Login for Save & Print the Report
                int i = 1;
                foreach (DataRow drLoginDe in dtLoginDetailsListStatic.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        dbmanager._ErrorText = new StringBuilder("");
                        exportReportPath = string.Format("{0}\\{1}\\AD_{2}.PDF",
                                                        exportFolderPath,
                                                        this.ReportPath,
                                                        drLoginDe["M01_C1_CUSTOMER_ID"]);//Better if it is Customer No

                        loginPassword = PasswordGenerator.Generate(minimumPwdLength, doUpperCaseRequired, doLowerCaseRequired, doNumbersRequired, doSpecialCharsRequired);
                        transactionPassword = PasswordGenerator.Generate(minimumPwdLength, doUpperCaseRequired, doLowerCaseRequired, doNumbersRequired, doSpecialCharsRequired);

                        dbmanager.CreateParameters(3);

                        dbmanager.AddParameter(0, "plogin_id", drLoginDe["M01_LOGIN_ID"].ToString(), ParameterDirection.Input, DbType.Int32);
                        dbmanager.AddParameter(1, "plogin_pw", GenerateHashCode(loginPassword), ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(2, "ptransaction_pw", GenerateHashCode(transactionPassword), ParameterDirection.Input, DbType.String);

                        int updateResult = dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "REPORT_SERVER_PKG.sp_update_password");

                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder("");
                        }
                        if (dbmanager._VerboseText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                            dbmanager._VerboseText = new StringBuilder("");
                        }

                        if (updateResult > 0)
                        {
                            string[] rptVal = new string[] { 
                                                drLoginDe["m04_login_name"].ToString(), 
                                                loginPassword,
                                                transactionPassword, 
                                                drLoginDe["custname"].ToString(),
                                                drLoginDe["MR"].ToString(),
                                                drLoginDe["custname_ar"].ToString(),
                                                drLoginDe["m04_price_user_name"].ToString(),
                                                drLoginDe["m04_price_password"].ToString(),
                                                tel_no_within_uae,
                                                tel_no_outside_uae,
                                                cust_fax, 
                                                cust_email,
                                                drLoginDe["m01_primary_investor_no"].ToString()};

                            rpt = new CrystalReport();
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before Exporting Report.", TraceLevel.Verbose });
                            bool hasCreated = rpt.ExportReport(rptName, null, rptPara, rptVal, exportReportPath, true);
                            if (!hasCreated)//Have To Check Validity
                                hasCreated = rpt.ExportReport(rptName, null, rptPara, rptVal, exportReportPath, true);
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After Exporting Report.", TraceLevel.Verbose });

                            if (m_EventStop.WaitOne(0, true))
                            {
                                m_EventStopped.Set();
                                return;
                            }

                            processMsg = string.Format("Processing Authentication Details Report file {0} of {1}", i, dtLoginDetailsListStatic.Rows.Count);
                            m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { processMsg });

                            saveMsg = string.Format("Saving to {0}\\{1}", exportFolderPath, this.ReportPath);
                            m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saveMsg });

                            processValue = Convert.ToInt32(i * (100.0 / dtLoginDetailsListStatic.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { processValue });

                            if (hasCreated)
                            {
                                msgList = string.Format("Created {0} to Customer: {2} - Login: {1}", exportReportPath, drLoginDe["m01_c1_customer_id"].ToString(), drLoginDe["custname"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Authentication Details Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", drLoginDe["custname"].ToString(), drLoginDe["m01_login_id"].ToString(), drLoginDe["m01_c1_customer_id"].ToString()), TraceLevel.Info });
                            }
                            else
                            {
                                if ((rpt._ErrorText != null) && (rpt._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { rpt._ErrorText.ToString() });
                                if ((rpt._InfoText != null) && (rpt._InfoText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { rpt._InfoText.ToString(), TraceLevel.Verbose });

                                msgList = string.Format("FAILED Creation {0} to Customer: {2} - Login: {1}", exportReportPath, drLoginDe["m01_login_id"].ToString(), drLoginDe["custname"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED. Authentication Details Report Creation for Customer: {0} - Login: {1} - Mubasher No: {2}", drLoginDe["custname"].ToString(), drLoginDe["m01_login_id"].ToString(), drLoginDe["m01_c1_customer_id"].ToString()) });
                            }

                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { msgList });
                        }
                    }
                    catch (Exception exx)
                    {
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });
                        m_form.Invoke(obj.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });
                    }
                    finally
                    {
                        i++;
                    }
                }
                #endregion

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Authentication Details Report Creation Over", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Authentication Details Report Creation Over" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
            catch (Exception ex)
            {
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
            }
        }

        #endregion

        public string GenerateHashCode(string s)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] buffer = System.Text.Encoding.Default.GetBytes(s.Trim());
            byte[] result = md5.ComputeHash(buffer);

            StringBuilder sb = new StringBuilder();
            foreach (byte b in result)
            {
                sb.Append(b.ToString("x2").ToUpper());
            }
            md5 = null;
            return sb.ToString();
        }
    }
}