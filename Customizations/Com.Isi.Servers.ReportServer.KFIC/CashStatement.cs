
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
    public class CashStatement : AbstractReportJob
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

        public override void execute(ReportRequest pRequest, ReportServer obj, int j) { cs = j; }
        public CashStatement()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Cash Statement Report Creation Started.", TraceLevel.Info });
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;
                int pvalue = 0;

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Cash_Transaction_Statement_KFIC.rpt"))
                {
                    addlist = "FAILED Creation of Cash Statement Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Cash_Transaction_Statement_KFIC.rpt file not found." });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                #region Refresh MView
                dbmanager.CreateParameters(0);
                int result = dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "refresh_mv_t05_cash_acnt_log_d");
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
                #endregion
                int i = 1;
                ArrayList processedCashAccounts = new ArrayList();
                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        if (processedCashAccounts.Contains(rowCusId["T03_ACCOUNT_ID"].ToString()))
                        {
                            pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }

                        dbmanager._ErrorText = new StringBuilder("");
                        path = string.Format("{0}\\{1}\\CS_{2}.PDF", exportPath,
                        this.ReportPath,
                        rowCusId["M01_LOGIN_ID"]);

                        string pNIN = rowCusId["M01_C1_NIN"].ToString();
                        dbmanager.CreateParameters(5);

                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pT05_CASH_ACCOUNT_ID", rowCusId["T03_ACCOUNT_ID"].ToString(), ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(2, "pD1", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(3, "pD2", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(4, "pdecimals", "3", ParameterDirection.Input, DbType.String);

                        dt2 = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.cash_transaction_statement_nbk");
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
                        bool chequeReversals = bool.Parse(ConfigurationSettings.AppSettings["filterChequeRiversals"]);
                        if (!chequeReversals)
                            dt3 = dt2.Copy();
                        else
                        {
                            DataView dv = new DataView(dt2);
                            dv.RowFilter = "action not in ('Withdraw Reverse','Deposit Reverse')";
                            dt3 = dv.ToTable();
                        }
                        if (dt3 == null) return;
                        double zOpen = 0, zDeposits = 0, zWithdraw = 0, zBuy = 0, zSell = 0, zOther = 0, zClosing = 0, zAVClosing = 0;

                        foreach (DataRow ddr in dt3.Rows)
                        {
                            if (ddr["DESCRIPTION"].ToString().Equals("Opening Balance")) zOpen = Convert.ToDouble(ddr["T05_AMOUNT"]);
                            if (Convert.ToDouble(ddr["T05_AMOUNT"]) > 0)
                                ddr["CR"] = Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (Convert.ToDouble(ddr["T05_AMOUNT"]) < 0)
                                ddr["DR"] = -Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (Convert.ToInt32(ddr["T05_AMOUNT"]) == 0)
                            {
                                ddr["CR"] = "0";
                                ddr["DR"] = "0";
                            }
                            if (ddr["Action"].ToString().Equals("Deposit")) zDeposits = zDeposits + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (ddr["Action"].ToString().Equals("Withdraw")) zWithdraw = zWithdraw + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if ((ddr["Action"].ToString().Equals("Buy")) || (ddr["Action"].ToString().Equals("Buy Reverse"))) zBuy = zBuy + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if ((ddr["Action"].ToString().Equals("Sell")) || (ddr["Action"].ToString().Equals("Sell Reverse"))) zSell = zSell + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (!ddr["DESCRIPTION"].ToString().Equals("Opening Balance")) zOther = zOther + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            if (ddr["T05_AMOUNT"] != DBNull.Value)
                                zClosing = zClosing + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            if (ddr["AvailableAmt"] != DBNull.Value)
                                zAVClosing = zAVClosing + Convert.ToDouble(ddr["AvailableAmt"]);
                            ddr["T05_AMOUNT"] = zClosing;
                            ddr["AvailableAmt"] = zAVClosing;
                        }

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
                        double pAvailableBalance = double.Parse(drCash["t03_balance"].ToString()) + Utility._edb(drCash["t03_blocked_amount"]) - Utility._edb(drCash["t03_pending_settle"]) + Utility._edb(drCash["t03_pending_settle_utilized"]) - Utility._edb(drCash["t03_due_settle"]) - Utility._edb(drCash["T03_PLEDGED_AMT_WITHDRAWAL"]);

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
                                                     "pPeakNegative"
                        
                        
                        
                        };
                        string[] pval = new string[] {	rowCusId["CustName"].ToString(),
                                                    Utility.DateStr(pRequestT.DateFrom)+"  TO  "+Utility.DateStr(pRequestT.DateTo),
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
                                                    drCash["T03_PLEDGED_AMT_WITHDRAWAL"].ToString(),
                                                    drCash["t03_due_settle"].ToString(),
                                                    drCash["t03_peak_negative"].ToString()
                                                    
                     };
                        _cr = new CrystalReport();
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                        bool lCreated = _cr.ExportReport("Cash_Transaction_Statement_KFIC.rpt", dt3, para, pval, path, true);
                        if (!lCreated)
                            lCreated = _cr.ExportReport("Cash_Transaction_Statement_KFIC.rpt", dt3, para, pval, path, true);
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });

                        if (m_EventStop.WaitOne(0, true))
                        {
                            m_EventStopped.Set();
                            return;
                        }
                        string process = "Processing Cash Statement Report file " + i.ToString() +
                                         " of " + pCustomerList.Rows.Count.ToString();
                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                        saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                        pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                        if (lCreated)
                        {
                            addlist = string.Format("Created CS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Cash Statement Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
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
    }
}
