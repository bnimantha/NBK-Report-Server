
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Data;
using System.Data.Common;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;
using Com.Isi.Servers.ReportServer.Utils;
using System.Configuration;
using System.Diagnostics;
using System.Collections;

namespace Com.Isi.Servers.ReportServer
{
    public class PortFolio_CashStatement : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;
        DataAccess dbmanager;
        static DataTable pCustomerListCopy;
        public static int cs = 0;
        DataRow cusRow;
        DataTable dt2;
        DataRow drCash;
        CrystalReport _cr;
        static ReportRequest pRequestT;
        string path;
        string saving;
        protected string cashStatementProcedure = "T05_CASH_ACCOUNT_LOG_PKG.cash_statement_kt";
        public override void execute(ReportRequest pRequest, ReportServer obj, int j) { cs = j; }
        private PortFolio_CashStatement pCashStatement { get; set; }

        public PortFolio_CashStatement()
        {
            dbmanager = new DataAccess();
        }

        public override void execute(ReportRequest pRequest,
                                     DataTable pCustomerList,
                                     ReportServer obj)
        {
            try
            {
                m_form = obj;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Protfolio Group - Cash Statement Report Creation Started.", TraceLevel.Info });
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;
                int pvalue = 0;
                string rptName = string.Format("Portfolio Cash_Transaction_Statement_NBK_{0}.rpt", Settings.USER_SELECTED_INSTITUTE_CODE);
                string altRptName = "Portfolio_Cash_Transaction_Statement_MEFBC.rpt";
                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(string.Format("{0}\\{1}", lRPTpath, rptName)))
                {
                    if (File.Exists(string.Format("{0}\\{1}", lRPTpath, altRptName)))
                    {
                        rptName = altRptName;
                    }
                    else
                    {
                        addlist = "FAILED Creation of Cash Statement Reports. Report Template Not Found.";
                        m_form.Invoke(m_form.m_Delegatelog, new object[] { rptName + " file not found." });
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                        m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                        return;
                    }
                }

              //  int i = 1;

                // ----- Changes --

                // get portfolio groups ----
                string sql = string.Format("SELECT m313_sub_portfolio_no FROM m313_sub_portfolio_group a, m01_customer b WHERE a.m313_customer_id = b.m01_customer_id and b.m01_owner_id = {0} and a.m313_status_id <> 5 GROUP BY m313_sub_portfolio_no", pCustomerList.Rows[0]["u05_branch_id"].ToString());
                dbmanager.CreateParameters(0);
                DataTable portfoliogrups = dbmanager.ExecuteDataTable(CommandType.Text, sql);
                ArrayList processedCashAccounts = new ArrayList();
                foreach (DataRow dr in portfoliogrups.Rows)
                {
                    string sss = string.Format("SELECT t03_account_id,m01_login_id,m01_c1_nin,m01_c1_pobox,m01_c1_city,m01_c1_zip,m30_country_name , M01_C1_CUSTOMER_ID , t03_currency , T03_ACCOUNTNO , t03_m313_assign_id FROM t03_cash_account a, m313_sub_portfolio_group b,m01_customer m01, m30_country m30 WHERE     a.t03_m313_assign_id = b.m313_id AND m01.m01_customer_id = a.t03_profile_id AND m01.m01_country_id = m30.m30_country_id(+)AND m313_sub_portfolio_no = '{0}'", dr["m313_sub_portfolio_no"].ToString());
                  // DataRow[] getcashac = pCustomerList.Select(string.Format("m313_sub_portfolio_no = '{0}'", dr["m313_sub_portfolio_no"].ToString()));

                    dbmanager.CreateParameters(0);
                    DataTable pcashaccount = dbmanager.ExecuteDataTable(CommandType.Text, sss);

                    if (pcashaccount.Rows.Count != 0)
                    {

                        int i = 1;
                        foreach (DataRow rowCusId in pcashaccount.Rows)
                        {
                            try
                            {
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                                if (processedCashAccounts.Contains(rowCusId["T03_ACCOUNT_ID"].ToString()))
                                {
                                    pvalue = Convert.ToInt32(i * (100.0 / pcashaccount.Rows.Count));
                                    m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                    continue;
                                }

                                dbmanager._ErrorText = new StringBuilder("");
                                path = string.Format("{0}\\{1}\\CS_SUB_{2}_{3}.PDF", exportPath,
                                this.ReportPath,
                                rowCusId["M01_LOGIN_ID"].ToString(),
                                dr["m313_sub_portfolio_no"].ToString());

                                string pNIN = rowCusId["M01_C1_NIN"].ToString();

                                dbmanager.CreateParameters(2);
                                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                                dbmanager.AddParameter(1, "pt03_account_id", rowCusId["T03_ACCOUNT_ID"], ParameterDirection.Input, DbType.Int32);

                                DataTable dtCustomer = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_at_reports.sp_get_customer_details");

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

                                PortFolioCashStatementInfo cashStatementInfo = new PortFolioCashStatementInfo(int.Parse(rowCusId["T03_ACCOUNT_ID"].ToString()), dtCustomer.Rows[0]["m01_c1_customer_id"].ToString(),
                                    dtCustomer.Rows[0]["m01_external_ref_no"].ToString(), dtCustomer.Rows[0]["m01_prefered_language"].ToString(),
                                    dtCustomer.Rows[0]["t03_investor_acc_no"].ToString(), dtCustomer.Rows[0]["t03_currency"].ToString(),
                                    dtCustomer.Rows[0]["t03_iban_no"].ToString(), dtCustomer.Rows[0], dtCustomer.Rows[0]["m01_primary_investor_no"].ToString(),
                                    double.Parse(dtCustomer.Rows[0]["t03_balance"].ToString()), double.Parse(dtCustomer.Rows[0]["t03_blocked_amount"].ToString()), double.Parse(dtCustomer.Rows[0]["t03_due"].ToString()), double.Parse(dtCustomer.Rows[0]["t03_cleared"].ToString()), double.Parse(dtCustomer.Rows[0]["t03_due_settle"].ToString()), double.Parse(dtCustomer.Rows[0]["t03_pledged_amt_withdrawal"].ToString()));

                                bool checkRevarsals = bool.Parse(ConfigurationSettings.AppSettings["filterChequeRiversals"]);

                                if (!checkRevarsals)
                                    cashStatementProcedure = "T05_CASH_ACCOUNT_LOG_PKG.cash_statement_kt_wt_reverse";

                                dbmanager.CreateParameters(5);

                                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                                dbmanager.AddParameter(1, "pt05_cash_account_id", rowCusId["T03_ACCOUNT_ID"].ToString(), ParameterDirection.Input, DbType.String);
                                dbmanager.AddParameter(2, "pd1", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                                dbmanager.AddParameter(3, "pd2", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);
                                dbmanager.AddParameter(4, "pdecimals", "3", ParameterDirection.Input, DbType.String);

                                dt2 = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, cashStatementProcedure);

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


                                dbmanager.CreateParameters(2);
                                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                                dbmanager.AddParameter(1, "pcashid", rowCusId["T03_ACCOUNT_ID"], ParameterDirection.Input, DbType.Int32);

                                drCash = dbmanager.ExecuteDataRow(CommandType.StoredProcedure,
                                                                         "T03_CASH_ACCOUNT_PKG.GET_CASH_DETAILS");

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


                                if (dt2 == null) return;

                                DataTable dt3 = new DataTable();

                                dt3 = dt2.Copy();

                                if (dt3 == null) return;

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

                                double zOpen = 0, zDeposits = 0, zWithdraw = 0, zBuy = 0, zSell = 0, zOther = 0, zClosing = 0, zAVClosing = 0, zPledgedAmountWuthdrawal = 0;

                                double pAvailableBalance = double.Parse(drCash["t03_balance"].ToString());

                                if ((Int32.Parse(drCash["t03_transaction_restriction"].ToString()) == 5) || (Int32.Parse(drCash["t03_transaction_restriction"].ToString()) == 1) || (int.Parse(drCash["t03_transaction_restriction"].ToString()) == 3))
                                {

                                    zPledgedAmountWuthdrawal = (pAvailableBalance + double.Parse(drCash["T03_PLEDGED_AMT_WITHDRAWAL"].ToString(), 0));
                                    pAvailableBalance = 0;
                                }
                                else
                                {

                                    zPledgedAmountWuthdrawal = double.Parse(drCash["T03_PLEDGED_AMT_WITHDRAWAL"].ToString(), 0);
                                }

                                DataTable dt = new DataTable();
                                dt = dt2.Copy();

                                DataRow[] opnBalRow = dt2.Select("t05_code = 'OPENBAL'");

                                if (opnBalRow == null || opnBalRow.Length == 0)
                                {
                                    DataRow row = dt2.NewRow();
                                    row["description"] = "Opening Balance";
                                    row["t05_amount"] = 0;
                                    row["availableamt"] = 0;
                                    row["t05_code"] = "OPENBAL";
                                    row["t05_date"] = Utility.ToRptSQLDate(pRequestT.DateFrom);
                                    dt2.Rows.InsertAt(row, 0);
                                }

                                double t05_amount = 0, closingBalance = 0;

                                string t05_code = string.Empty;

                                foreach (DataRow ddr in dt2.Rows)
                                {
                                    if (ddr["t05_code"].ToString().Equals("OPENBAL"))
                                    {
                                        zOpen += double.Parse(ddr["t05_amount"].ToString());
                                        ddr["t05_date"] = Utility.ToRptSQLDate(pRequestT.DateFrom);
                                        ddr["CR"] = zOpen;
                                    }

                                    t05_amount = double.Parse(ddr["t05_amount"].ToString());
                                    t05_code = ddr["t05_code"].ToString();

                                    closingBalance += t05_amount;
                                    ddr["availableamt"] = closingBalance;
                                    ddr["t05_amount"] = closingBalance;

                                    PrepareCashStatementNarration(cashStatementInfo, ddr, t05_code);
                                }

                                if (dt2.Rows.Count > 0)
                                {
                                    DataRow row = dt2.NewRow();
                                    row["description"] = "Closing Balance";
                                    row["t05_date"] = Utility.ToRptSQLDate(pRequestT.DateTo);
                                    row["availableamt"] = closingBalance;
                                    row["t05_amount"] = closingBalance;
                                    row["t05_code"] = "CLOSEBAL";
                                    dt2.Rows.Add(row);
                                }


                                foreach (DataRow ddr in dt.Rows)
                                {
                                    if (ddr["Action"].ToString().Equals("Deposit")) zDeposits = zDeposits + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                    else if (ddr["Action"].ToString().Equals("Withdraw")) zWithdraw = zWithdraw + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                    else if ((ddr["Action"].ToString().Equals("Buy")) || (ddr["Action"].ToString().Equals("Buy Reverse"))) zBuy = zBuy + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                    else if ((ddr["Action"].ToString().Equals("Sell")) || (ddr["Action"].ToString().Equals("Sell Reverse"))) zSell = zSell + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                }

                                zClosing = closingBalance;
                                zDeposits = Math.Abs(zDeposits);
                                zWithdraw = Math.Abs(zWithdraw);
                                zBuy = Math.Abs(zBuy);
                                zSell = Math.Abs(zSell);

                                string address = string.Empty;
                                if (!string.IsNullOrEmpty(rowCusId["M01_C1_POBOX"].ToString()))
                                {
                                    address = address + "P.O. Box " + rowCusId["M01_C1_POBOX"].ToString() + "\n";
                                }
                                if (!string.IsNullOrEmpty(rowCusId["M01_C1_CITY"].ToString()))
                                {
                                    address = address + rowCusId["M01_C1_CITY"].ToString() + "\n";
                                }
                                if (!string.IsNullOrEmpty(rowCusId["M01_C1_ZIP"].ToString()))
                                {
                                    address = address + rowCusId["M01_C1_ZIP"].ToString() + "\n";
                                }
                                if (!string.IsNullOrEmpty(rowCusId["M30_COUNTRY_NAME"].ToString()))
                                {
                                    address = address + rowCusId["M30_COUNTRY_NAME"].ToString() + "\n";
                                }

                                dbmanager.CreateParameters(2);
                                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                                dbmanager.AddParameter(1, "pcashid", rowCusId["T03_ACCOUNT_ID"], ParameterDirection.Input, DbType.Int32);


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

                                string[] para = new string[] {"pName",
                                                    "pPeriod",
                                                    "pMubasherNo",
                                                    "pAddress", 
                                                    "pCur",
                                                    "pOpenBal",
                                                    "pDeposits",
                                                    "pWithdraw",
                                                    "pBuy",
                                                    "pSell",
                                                    "pOther",
                                                    "pAvailableBalance" ,
                                                    "pNIN",
                                                    "pClosing",
                                                    "pCashAC",
                                                    "pPledgedAmountWuthdrawal",
                                                     "pDueSettle",
                                                     "pPeakNegative",
                                                     "pSysDateFormat",
                                                     "pSysDateTimeFormat",
                                                     "pSubPortfolio"
                        
                        
                        
                        };
                                string[] pval = new string[] {	drCash["CustName"].ToString(),
                                                    Utility.ToRptSQLDate(pRequestT.DateFrom)+"  TO  "+Utility.ToRptSQLDate(pRequestT.DateTo),
                                                    Utility.GetMubasherNo(rowCusId["M01_C1_CUSTOMER_ID"]),
                                                    address,
                                                    rowCusId["t03_currency"].ToString(),
                                                    zOpen.ToString(),
                                                    zDeposits.ToString(),
                                                    zWithdraw.ToString(),
                                                    zBuy.ToString(),
                                                    zSell.ToString(),
                                                    zOther.ToString(),
                                                    pAvailableBalance.ToString(),
                                                    pNIN,
                                                    zClosing.ToString(),
                                                    rowCusId["T03_ACCOUNTNO"].ToString(),
                                                    zPledgedAmountWuthdrawal.ToString(),
                                                  //  drCash["T03_PLEDGED_AMT_WITHDRAWAL"].ToString(),
                                                    drCash["t03_due_settle"].ToString(),
                                                    drCash["t03_due"].ToString(),
                                                    Settings.SYS_DATE_FORMAT,
                                                    Settings.SYS_DATE_TIME_FORMAT,
                                                    dr["m313_sub_portfolio_no"].ToString()
                                                    
                     };
                                _cr = new CrystalReport();
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                                bool lCreated = _cr.ExportReport(rptName, dt2, para, pval, path, true);
                                if (!lCreated)
                                    lCreated = _cr.ExportReport(rptName, dt2, para, pval, path, true);
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });

                                if (m_EventStop.WaitOne(0, true))
                                {
                                    m_EventStopped.Set();
                                    return;
                                }
                                string process = "Processing Cash Statement Report file " + i.ToString() +
                                                 " of " + pcashaccount.Rows.Count.ToString();
                                m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                                saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                                m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                                pvalue = Convert.ToInt32(i * (100.0 / pcashaccount.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                if (lCreated)
                                {
                                    addlist = string.Format("Created CS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), drCash["CustName"].ToString());
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Cash Statement Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", drCash["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                                }
                                else
                                {
                                    if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                        m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                    if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { _cr._InfoText.ToString(), TraceLevel.Verbose });

                                    addlist = string.Format("FAILED Creation of CS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString());
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Cash Statement Report Creation for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                                }
                                m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                                processedCashAccounts.Add(rowCusId["T03_ACCOUNT_ID"].ToString());
                            }
                            catch (Exception exx)
                            {
                                obj.Invoke(obj.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });
                                obj.Invoke(obj.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });

                            }
                            finally
                            {
                                i++;
                            }
                        }

                    }

                }
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Cash Statement Report Creation Over", TraceLevel.Info });
                m_form.Invoke(obj.m_DelegatelistString, new object[] { "Cash Statement Report Creation Over" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
            catch (Exception ex)
            {
                obj.Invoke(obj.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
                obj.Invoke(obj.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
            }
        }

        protected virtual void PrepareCashStatementNarration(PortFolioCashStatementInfo info, DataRow ddr, string t05_code)
        {
            if (info.CustPreferedLanguage.Equals("AR"))
            {
                switch (t05_code)
                {
                    case "OPENBAL":
                        ddr["description"] = "Opening Balance";
                        break;
                    default:
                        ddr["description"] = ddr["t05_reference_doc_narration"].ToString();
                        break;
                }
                ddr["action"] = ddr["action"].ToString();
            }
            else
            {
                switch (t05_code)
                {
                    case "OPENBAL":
                        ddr["description"] = "Opening Balance";
                        break;
                    default:
                        ddr["description"] = ddr["t05_reference_doc_narration"].ToString();
                        break;
                }
                ddr["action"] = ddr["action"].ToString();
            }
        }



        public struct PortFolioCashStatementInfo
        {
            public int CashAccountID;
            public string CustPreferedLanguage;
            public string CustomerNo;
            public string CustomerRefNo;
            public string InverserAccNo;
            public string Currency;
            public string IbanNo;
            public DataRow drCustomer;
            public string InvestorNo;
            public double Due;
            public double Balance;
            public double Blockamount;
            public double CashCleared;
            public double DueSettle;
            public double Pledgewithdraw;

            public PortFolioCashStatementInfo(int cashAccountID, string customerNo, string customerRefNo, string custPreferedLanguage,
                string inverserAccNo, string currency, string ibanNo, DataRow customerRow, string investorNo, double balance, double blocked_amount, double due, double cashCleared, double dueSettle, double pledgewithdraw)
            {
                this.CashAccountID = cashAccountID;
                this.CustPreferedLanguage = custPreferedLanguage;
                this.CustomerNo = customerNo;
                this.CustomerRefNo = customerRefNo;
                this.InverserAccNo = inverserAccNo;
                this.Currency = currency;
                this.IbanNo = ibanNo;
                this.drCustomer = customerRow;
                this.InvestorNo = investorNo;
                this.Due = due;
                this.Balance = balance;
                this.Blockamount = blocked_amount;
                this.CashCleared = cashCleared;
                this.DueSettle = dueSettle;
                this.Pledgewithdraw = pledgewithdraw;
            }
        }
    }
}
