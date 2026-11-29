using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Com.Isi.Servers.ReportServer.Utils;
using System.Data;
using System.IO;

namespace Com.Isi.Servers.ReportServer
{
    public class TradingStatement : AbstractReportJob
    {
        Encoding enc = UTF8Encoding.GetEncoding(1252);
        Encoding enc2 = UTF8Encoding.GetEncoding(1256);
        Dictionary<string, string> statements = new Dictionary<string, string>();
        Dictionary<string, string> reportCodes = new Dictionary<string, string>();
        ReportServer m_form;
        DataAccess dbmanager;
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        static ReportRequest pRequestT;
        static DataTable pCustomerListCopy;
        DataTable symboinfoTble;
        CrystalReport _cr;
        string path;

        public override void execute(ReportRequest pRequest, ReportServer obj, int r){}
        public TradingStatement()
        {
            dbmanager = new DataAccess();
        }
        public override void execute(ReportRequest pRequest, System.Data.DataTable pCustomerList, ReportServer obj)
        {
            try
            {
                m_form = obj;
                bool isEnglish = false;
                string saving;
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Trading Statement Report Creation Started." });
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Trading_Statement_SA.rpt"))
                {
                    addlist = "FAILED Creation of Trading Statement Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Trading_Statement_SA.rpt file not found." });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    throw new FileNotFoundException(string.Format("Trading_Statement_SA.rpt file not found in the given path {0}", lRPTpath));
                }
                int i = 1;
                bool lCreated = false;
                string ssql="SELECT a.m107_symbol_id,a.m107_language,a.m107_short_description, a.m107_long_description,"
                               + " b.m77_exchange,b.m77_symbol"
                          + " FROM m107_symbol_descriptions a,M77_SYMBOLS b"
                          + " where b.m77_id=a.m107_symbol_id";
                symboinfoTble = dbmanager.ExecuteDataTable(CommandType.Text, ssql);
                loadReportStatements();
                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    try
                    {
                        isEnglish = true;
                        dbmanager._ErrorText = new StringBuilder("");
                        try
                        {
                            _cr = new CrystalReport(); 
                            path=string.Format("{0}\\{1}\\TS_{2}.PDF", exportPath,
                                this.ReportPath,
                                rowCusId["M01_LOGIN_ID"]);
                            // SA{2}_ pRequestT.DateFrom.Year.ToString() + Utility.Lead0(pRequestT.DateFrom.Month.ToString(), 2),
                                
                            
                            dbmanager.CreateParameters(4);
                            dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                            dbmanager.AddParameter(1, "pt01_mubasher_no", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), ParameterDirection.Input, DbType.String);
                            dbmanager.AddParameter(2, "pfromdate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                            dbmanager.AddParameter(3, "ptodate", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);
                            DataTable dtTrades=dbmanager.ExecuteDataTable(CommandType.StoredProcedure,"T01_ORDER_SUMMARY_INTRADAY_PKG.trading_statement_sa");
                            if (dbmanager._ErrorText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                                dbmanager._ErrorText = new StringBuilder("");
                            }
                            if (dtTrades == null)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { "No records recturn from T01_ORDER_SUMMARY_INTRADAY_PKG.trading_statement_sa" });
                                return;
                            }
                            DataRow _dr = rowCusId;
                            foreach (DataRow r in dtTrades.Rows)
                            {
                                if (r["M13_DESCRIPTION_1"].ToString() == "Sell")
                                {
                                    string sql = string.Format("select SUM (t05_realized_gainloss) AS gainloss from t05_cash_account_log where t05_orderno= {0}", r["t01_orderno"].ToString());
                                    DataTable dtAvCost = dbmanager.ExecuteDataTable(CommandType.Text,sql);
                                    if ((dtAvCost != null) && (dtAvCost.Rows.Count > 0))
                                    {
                                        r["gainloss"] = dtAvCost.Rows[0]["gainloss"].ToString();
                                    }
                                }
                                if ((_dr != null) && (!string.IsNullOrEmpty(_dr["M01_PREFERED_LANGUAGE"].ToString())) && (_dr["M01_PREFERED_LANGUAGE"].ToString() == "AR"))
                                {
                                    loadArabicsymbo(r, "AR");
                                    //r["M13_DESCRIPTION_1"] = LanguageCache.SelfRef[r["M13_DESCRIPTION_1"].ToString(), true];
                                }
                                else
                                    loadArabicsymbo(r, "EN");
                            }
                            string address = "";
                            string customerName = "";
                            string statement = (statements.ContainsKey("CS-TRD-CTR-EN") ? statements["CS-TRD-CTR-EN"] : "");
                            string reportCode = (reportCodes.ContainsKey("CS-TRD-CTR-EN") ? reportCodes["CS-TRD-CTR-EN"] : "");

                            string reportName = "Trading_Statement_SA.rpt";
                            string dateRange = pRequestT.DateFrom.ToString("dd/MM/yyyy") + " - " + pRequestT.DateTo.ToString("dd/MM/yyyy");
                            if (_dr != null)
                            {
                                customerName = _dr["M130_DESCRIPTION"].ToString() + " " + _dr["CustName"].ToString();
                                string line1 = string.IsNullOrEmpty(_dr["M01_C1_POBOX"].ToString().Trim()) ? "" : "P.O. Box " + _dr["M01_C1_POBOX"].ToString() + "\n";
                                string line2sec1 = (string.IsNullOrEmpty(_dr["M01_C1_CITY"].ToString().Trim()) ? "" : _dr["M01_C1_CITY"].ToString().Trim() + ", ");
                                string line2sec2 = _dr["M01_C1_ZIP"].ToString().Trim();
                                if (string.IsNullOrEmpty(line2sec2))
                                    line2sec1 = line2sec1.Trim().TrimEnd(',');
                                string line2 = (string.IsNullOrEmpty(line2sec1) && string.IsNullOrEmpty(line2sec2)) ? "" : line2sec1 + line2sec2 + "\n";

                                address = customerName.Trim() + "\n"
                                    + line1
                                    + line2
                                    + _dr["M30_COUNTRY_NAME"].ToString();

                                if ((!string.IsNullOrEmpty(_dr["M01_PREFERED_LANGUAGE"].ToString())) && (_dr["M01_PREFERED_LANGUAGE"].ToString() == "AR"))
                                {
                                    isEnglish = false;
                                    //LanguageCache.SelfRef[_dr["M130_DESCRIPTION"].ToString(), true] + " " +
                                    customerName =  _dr["m01_c1_arabic_first_name"].ToString() + " " + _dr["m01_c1_arabic_name"].ToString();
                                    reportName = "Trading_Statement_SA_AR.rpt";
                                    dateRange = pRequestT.DateTo.ToString("yyyy/MM/dd") + " - " + pRequestT.DateFrom.ToString("yyyy/MM/dd");
                                    address = customerName.Trim() + "\n"
                                          + _dr["m01_c1_arabic_address"].ToString();

                                    statement = (statements.ContainsKey("CS-TRD-CTR-AR") ? statements["CS-TRD-CTR-AR"] : "");
                                    reportCode = (reportCodes.ContainsKey("CS-TRD-CTR-AR") ? reportCodes["CS-TRD-CTR-AR"] : "");
                                }
                            }
                            string[] para = new string[] { "pCustName", "pPeriod", "pMubasherNo", "pAddress", "pStatement", "pReportCode" };
                            string[] pval = new string[] { customerName.Trim(),
                                                            dateRange, 
                                                            rowCusId["M01_C1_CUSTOMER_ID"].ToString(),
                                                            address,
                                                            statement,
                                                            reportCode};
                            lCreated = _cr.ExportReport(reportName, dtTrades, para, pval, path, true);
                            if (!lCreated)
                                lCreated = _cr.ExportReport(reportName, dtTrades, para, pval, path, true);
                            if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._InfoText.ToString() });
                                m_form.Invoke(m_form.m_DelegatelistString, new object[] { _cr._InfoText.ToString() });
                            }
                            if (lCreated)
                            {
                                addlist = string.Format("Created TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Trading Statement Report Created for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                addlist = string.Format("FAILED Creation of TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Trading Statement Report Creation for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
                            }
                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });

                            //if (isEnglish)
                            //{
                            //    if (!crEng.ExportReport(reportName, dtTrades, para, pval, s, false))
                            //        listBox1.Items.Add(DateTime.Now.ToString() + " - " + "Creating Trading Statement for " + dr["M01_C1_CUSTOMER_ID"].ToString() + "...FAILED!");
                            //    else
                            //        exportedTradingAccounts.Add(dr["M01_LOGIN_ID"].ToString());
                            //}
                            //else
                            //{
                            //    if (!crArb.ExportReport(reportName, dtTrades, para, pval, s, false))
                            //        listBox1.Items.Add(DateTime.Now.ToString() + " - " + "Creating Trading Statement for " + dr["M01_C1_CUSTOMER_ID"].ToString() + "...FAILED!");
                            //    else
                            //        exportedTradingAccounts.Add(dr["M01_LOGIN_ID"].ToString());
                            //}
                        }
                        catch (Exception ex2)
                        {
                            obj.Invoke(obj.m_Delegatelog_Ex, new object[] { ex2, "Exception Occured!" });
                        }
                        Thread.Sleep(100);
                        if (m_EventStop.WaitOne(0, true))
                        {
                            m_EventStopped.Set();
                            return;
                        }
                        string process = "Processing Trading Statement Report file " + i.ToString() +
                                         " of " + pCustomerList.Rows.Count.ToString();
                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                        saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                        int pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                    }
                    catch (Exception exx)
                    {
                        obj.Invoke(obj.m_Delegatelog_Ex, new object[] { exx, "Exception Occured!" });
                    }
                    finally
                    {
                        i++;
                    }
                }
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Trading Statement Report Creation Over" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
            catch (Exception ex)
            {
                obj.Invoke(obj.m_Delegatelog_Ex, new object[] { ex, "Exception Occured!" });
            }
        }

        private void loadArabicsymbo(DataRow dr,string language)
        {
            if (symboinfoTble == null)
                dr["stockname"] = dr["t01_symbol"].ToString();
            else
            {
                DataRow[] drsymbol = symboinfoTble.Select("m77_symbol='" + dr["t01_symbol"].ToString().Trim() + "' and m77_exchange='" + dr["t01_exchange"].ToString().Trim() + "' and m107_language='" + language.Trim() + "'");
              if (drsymbol.Length > 0)
              {
                  dr["stockname"] = enc2.GetString(enc.GetBytes(drsymbol[0]["m107_short_description"].ToString()));
              }
              else
              {
                  dr["stockname"] = dr["t01_symbol"].ToString();
              }
            }
        }
        private void loadReportStatements()
        {
            DataTable dtStatements = dbmanager.ExecuteDataTable(CommandType.Text,"select M176_REPORT_CODE,M176_STATEMENT,M176_CUSTOMER_RPT_CODE from m176_cust_rpt_statements");

            try
            {
                if (dtStatements != null)
                {
                    statements.Clear();
                    foreach (DataRow drStatement in dtStatements.Rows)
                    {
                        if (!statements.ContainsKey(drStatement["M176_REPORT_CODE"].ToString()))
                            statements.Add(drStatement["M176_REPORT_CODE"].ToString(), drStatement["M176_STATEMENT"].ToString());
                        if (!reportCodes.ContainsKey(drStatement["M176_REPORT_CODE"].ToString()))
                            reportCodes.Add(drStatement["M176_REPORT_CODE"].ToString(), drStatement["M176_CUSTOMER_RPT_CODE"].ToString());
                    }
                }
            }
            catch (Exception ex)
            { }
        }
    }
}