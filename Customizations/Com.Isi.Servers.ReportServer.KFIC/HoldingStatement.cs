
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    public class HoldingStatement : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;

        DataAccess dbmanager;
        static DataTable pCustomerListCopy;
        public static int hs = 0;
        CrystalReport _cr;
        static ReportRequest pRequestT;
        string path;
        string saving;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }
        public HoldingStatement()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Hoding Statement Report Creation Started.", TraceLevel.Info });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Holding_Statement_KFIC.rpt"))
                {
                    addlist = "FAILED Creation of Holding Statement Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Holding_Statement_KFIC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                int i = 1;

                #region Refresh MView
                dbmanager.CreateParameters(0);
                int result = dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "REFRESH_MV_HOLDING_SUMMARY");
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

                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        dbmanager._ErrorText = new StringBuilder("");
                        path = string.Format("{0}\\{1}\\HS_{2}.PDF", exportPath,
                                          this.ReportPath,
                                          rowCusId["M01_LOGIN_ID"]);
                        string poBox = "";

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
                        //Get Holdings Summary for the Portfolio A/C
                        StringBuilder holdings = new StringBuilder();
                        holdings.Append("SELECT * " +
                                        "FROM T04_HOLDINGS_PORTFOLIO_SUMMARY  " +
                                        "WHERE  m01_customer_id='" + rowCusId["m01_customer_id"].ToString() + "' " +
                                        "AND    U05_ACCOUNTNO = '" + rowCusId["U05_ACCOUNT_NO"].ToString() + "' " +
                                        "AND    T04_NET_HOLDINGS > 0  ORDER BY  T04_SYMBOL");

                        dbmanager.CreateParameters(0);
                        DataTable dtHoldings = dbmanager.ExecuteDataTable(CommandType.Text, holdings.ToString());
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
                        if (dtHoldings == null) return;
                        dbmanager.CreateParameters(4);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pu05_accountno", rowCusId["u05_accountno"].ToString(), ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(2, "pfromdate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(3, "ptodate", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);

                        DataTable dtTrades = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.trading_statement_nbk");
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
                        if (dtTrades == null)
                        {
                            return;
                        }
                        if (dtHoldings != null && dtTrades != null)
                        {
                            Hashtable ht = new Hashtable();
                            ht.Add("Trade_Report", dtTrades);
                            string[] para = { "pName",
                                      "pPeriod",
                                      "pMubasherNo",                                    
                                      "pPortfolioAC",
                                      "pAddress"
                                       };
                            string[] pval =  {   
                                     rowCusId["CUSTNAME"].ToString(),
                                     "From " + Utility._d(pRequestT.DateFrom)+ " To"+ Utility._d(pRequestT.DateTo),
                                     rowCusId["M01_C1_CUSTOMER_ID"].ToString(),
                                     rowCusId["U05_ACCOUNT_NO"].ToString(),
                                     address
                                 };
                            if (m_EventStop.WaitOne(0, true))
                            {
                                m_EventStopped.Set();
                                return;
                            }
                            _cr = new CrystalReport();
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                            bool lCreated = _cr.ExportReport("Holding_Statement_KFIC.rpt", dtHoldings, para, pval, path, true, ht);
                            //Added as a solution for 'Communication Channel Not Created' Exception.
                            if (!lCreated)
                                lCreated = _cr.ExportReport("Holding_Statement_KFIC.rpt", dtHoldings, para, pval, path, true, ht);
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });

                            string process = "Processing Holding Report file " + i.ToString() +
                                           " of " + pCustomerList.Rows.Count.ToString();
                            m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                            saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                            m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                            int pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            if (lCreated)
                            {
                                addlist = string.Format("Created HS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId[1].ToString(), rowCusId["CustName"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Holding Statement Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                                if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { _cr._InfoText.ToString(), TraceLevel.Info });
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                addlist = string.Format("FAILED Creation of HS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId[1].ToString(), rowCusId["CustName"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of HS_{0}.PDF for Customer: {1} - Login: {0} - Mubasher No: {2}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                            }
                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });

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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Holding Statement Creation Over", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Holding Statement Creation Over" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });

            }
            catch (Exception ex)
            {
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
            }
        }
    }
}
