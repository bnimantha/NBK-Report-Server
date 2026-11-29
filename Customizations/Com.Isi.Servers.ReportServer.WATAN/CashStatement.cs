using System;
using System.Collections.Generic;
using System.Text;
using Com.Isi.Servers.ReportServer.Utils;
using System.Data;
using System.Threading;
using System.IO;
using System.Configuration;

namespace Com.Isi.Servers.ReportServer
{
    public class CashStatement : AbstractReportJob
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
        CrystalReport _cr;
        DataTable symboinfoTble;
        DataTable languageTable;
        string path;

        public CashStatement()
        {
            dbmanager = new DataAccess();
        }
        public override void execute(ReportRequest pRequest, ReportServer obj, int r)
        {
        }
        public override void execute(ReportRequest pRequest, System.Data.DataTable pCustomerList, ReportServer obj)
        {
            try
            {
                m_form = obj;
                bool isEnglish = false;
                string saving;
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Cash Statement Report Creation Started." });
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
                    addlist = "FAILED Creation of Cash Statement Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Cash_Transaction_Statement_SA.rpt file not found." });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    throw new FileNotFoundException(string.Format("Cash_Transaction_Statement_SA.rpt file not found in the given path {0}", lRPTpath));
                }
                int i = 1;
                bool lCreated = false;
                string ssql = "SELECT a.m107_symbol_id,a.m107_language,a.m107_short_description, a.m107_long_description,"
                               + " b.m77_exchange,b.m77_symbol"
                          + " FROM m107_symbol_descriptions a,M77_SYMBOLS b"
                          + " where b.m77_id=a.m107_symbol_id";
                symboinfoTble = dbmanager.ExecuteDataTable(CommandType.Text, ssql);
                loadReportStatements();
                loadLanguageCash();
                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    try
                    {
                        isEnglish = true;
                        dbmanager._ErrorText = new StringBuilder("");
                        try
                        {
                            _cr = new CrystalReport();
                            path = string.Format("{0}\\{1}\\CS_{2}.PDF", exportPath,
                                this.ReportPath,
                                rowCusId["M01_LOGIN_ID"]);
                            //pRequestT.DateFrom.Year.ToString() + Utility.Lead0(pRequestT.DateFrom.Month.ToString(), 2),

                            dbmanager.CreateParameters(5);
                            dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                            dbmanager.AddParameter(1, "pT05_CASH_ACCOUNT_ID", rowCusId["T03_ACCOUNT_ID"].ToString(), ParameterDirection.Input, DbType.String);
                            dbmanager.AddParameter(2, "pD1", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                            dbmanager.AddParameter(3, "pD2", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);
                            dbmanager.AddParameter(4, "pisgroup", "0", ParameterDirection.Input, DbType.String);
                            DataTable dt2 = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "T05_CASH_ACCOUNT_LOG_PKG.cust_statement_sa");
                            if (dbmanager._ErrorText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                                dbmanager._ErrorText = new StringBuilder("");
                            }
                            if (dt2 == null)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { "No records recturn from T01_ORDER_SUMMARY_INTRADAY_PKG.trading_statement_sa" });
                                return;
                            }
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
                            if (dt3 == null)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { "dt3 is null" });
                                return;
                            }
                            double zOpen = 0, zDeposits = 0, zWithdraw = 0, zBuy = 0, zSell = 0, zOther = 0, zClosing = 0, zAVClosing = 0;
                            DataRow _dr = rowCusId;
                            foreach (DataRow ddr in dt3.Rows)
                            {
                                if (ddr["DESCRIPTION"].ToString().Equals("Opening Balance"))
                                {
                                    zOpen = Convert.ToDouble(ddr["T05_AMOUNT"]);
                                    if ((ddr["T05_AMOUNT"] != DBNull.Value) && (Convert.ToDouble(ddr["T05_AMOUNT"]) > 0))
                                        ddr["CR"] = Convert.ToDouble(ddr["T05_AMOUNT"]);
                                    else if ((ddr["T05_AMOUNT"] != DBNull.Value) && (Convert.ToDouble(ddr["T05_AMOUNT"]) < 0))
                                        ddr["DR"] = -Convert.ToDouble(ddr["T05_AMOUNT"]);
                                }
                                else
                                {
                                    if (Convert.ToDouble(ddr["T05_AMOUNT"]) > 0)
                                        ddr["CR"] = Convert.ToDouble(ddr["T05_AMOUNT"]);
                                    else if (Convert.ToDouble(ddr["T05_AMOUNT"]) < 0)
                                        ddr["DR"] = -Convert.ToDouble(ddr["T05_AMOUNT"]);
                                }

                                if (ddr["Action"].ToString().Equals("Deposit")) zDeposits = zDeposits + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                else if (ddr["Action"].ToString().Equals("Withdraw")) zWithdraw = zWithdraw + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                else if (ddr["Action"].ToString().Equals("Buy")) zBuy = zBuy + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                else if (ddr["Action"].ToString().Equals("Sell")) zSell = zSell + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                else if (!ddr["DESCRIPTION"].ToString().Equals("Opening Balance")) zOther = zOther + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                if (ddr["T05_AMOUNT"] != DBNull.Value)
                                    zClosing = zClosing + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                if (ddr["AvailableAmt"] != DBNull.Value)
                                    zAVClosing = zAVClosing + Convert.ToDouble(ddr["AvailableAmt"]);
                                ddr["T05_AMOUNT"] = zClosing;
                                ddr["AvailableAmt"] = zAVClosing;
                                if ((_dr != null) && (!string.IsNullOrEmpty(_dr["M01_PREFERED_LANGUAGE"].ToString())) && (_dr["M01_PREFERED_LANGUAGE"].ToString() == "AR"))
                                {
                                    isEnglish = false;
                                    if (ddr["Action"].ToString().Equals("Buy")
                                        || ddr["Action"].ToString().Equals("Sell")
                                        || ddr["Action"].ToString().Equals("Buy Reverse")
                                        || ddr["Action"].ToString().Equals("Sell Reverse"))//
                                    {
                                        string last_px = Convert.ToDouble(ddr["t05_lastpx"].ToString()).ToString("#,###.00").TrimStart('-');
                                        string symbol_ar = ddr["t05_symbol"].ToString();
                                        symbol_ar = loadArabicsymbo(ddr, "AR"); //OMSSymbolInfoCache.SelfRef[ddr["t05_exchange"].ToString().Trim(), ddr["t05_symbol"].ToString().Trim()].GetTranslatedShortDescription("AR");

                                        string description_ar = string.Format("{0} {1} {2} @ {3}", getTranslatedword(ddr["action"].ToString()), symbol_ar, ddr["t05_orderqty"].ToString(), last_px);
                                        ddr["DESCRIPTION"] = description_ar;
                                        ddr["t05_reference_doc_no"] = string.Format("{0} {1}", getTranslatedword("Order No:"), ddr["t05_orderno"].ToString());

                                    }
                                    else if (!string.IsNullOrEmpty(ddr["t05_reference_doc_narration"].ToString()))
                                    { }
                                    else if (!string.IsNullOrEmpty(ddr["t12_cheque_no"].ToString()))
                                    {
                                        ddr["DESCRIPTION"] = string.Format("{0} {1} {2} {3} {4}", getTranslatedword(ddr["action"].ToString()), getTranslatedword("Chk:"), ddr["t12_cheque_no"].ToString(), getTranslatedword("Ref:"), ddr["t05_reference_doc_no"].ToString());
                                    }
                                    else
                                    {
                                        ddr["DESCRIPTION"] = string.Format("{0} {1} {2}", getTranslatedword(ddr["action"].ToString()), getTranslatedword("Ref:"), ddr["t05_reference_doc_no"].ToString());
                                    }
                                    ddr["action"] = getTranslatedword(ddr["action"].ToString());
                                }
                                else
                                {
                                    if (ddr["Action"].ToString().Equals("Buy")
                                        || ddr["Action"].ToString().Equals("Sell")
                                        || ddr["Action"].ToString().Equals("Buy Reverse")
                                        || ddr["Action"].ToString().Equals("Sell Reverse"))
                                    {
                                        string last_px = Convert.ToDouble(ddr["t05_lastpx"].ToString()).ToString("#,###.00"); ;
                                        string symbol_en = loadArabicsymbo(ddr, "EN");
                                        ddr["DESCRIPTION"] = string.Format("{0} {1} {2} @ {3}", ddr["action"].ToString(), symbol_en, ddr["t05_orderqty"].ToString(), last_px);
                                    }
                                }
                            }
                            zDeposits = Math.Abs(zDeposits);
                            zWithdraw = Math.Abs(zWithdraw);
                            zBuy = Math.Abs(zBuy);
                            zSell = Math.Abs(zSell);

                            string address = "";
                            string customerName = "";
                            string statement = (statements.ContainsKey("CS-FNS-ASR-EN") ? statements["CS-FNS-ASR-EN"] : "");
                            string reportCode = (reportCodes.ContainsKey("CS-FNS-ASR-EN") ? reportCodes["CS-FNS-ASR-EN"] : "");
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

                            }
                            string reportName = "Cash_Transaction_Statement_SA.rpt";
                            string dateRange = pRequestT.DateFrom.ToString("dd/MM/yyyy") + " - " + pRequestT.DateTo.ToString("dd/MM/yyyy");
                            if ((_dr != null) && (!string.IsNullOrEmpty(_dr["M01_PREFERED_LANGUAGE"].ToString())) && (_dr["M01_PREFERED_LANGUAGE"].ToString() == "AR"))
                            {
                                //LanguageCache.SelfRef[_dr["M130_DESCRIPTION"].ToString(), true] + " " +
                                customerName = _dr["m01_c1_arabic_first_name"].ToString() + " " + _dr["m01_c1_arabic_name"].ToString();
                                reportName = "Cash_Transaction_Statement_SA_AR.rpt";
                                dateRange = pRequestT.DateFrom.ToString("dd/MM/yyyy") + " - " + pRequestT.DateTo.ToString("dd/MM/yyyy");
                                address = customerName.Trim() + "\n"
                                          + _dr["m01_c1_arabic_address"].ToString();

                                statement = (statements.ContainsKey("CS-FNS-ASR-AR") ? statements["CS-FNS-ASR-AR"] : "");
                                reportCode = (reportCodes.ContainsKey("CS-FNS-ASR-AR") ? reportCodes["CS-FNS-ASR-AR"] : "");

                            }

                            string[] para = new string[] { "pName", "pPeriod", "pMubasherNo", "pAddress", "pAccountNo", "pStatement", "pReportCode" };
                            string[] pval = new string[] {	customerName.Trim(),
												dateRange,
                                                Utility.GetMubasherNo(_dr["M01_C1_CUSTOMER_ID"]),
                                                address,
                                                _dr["T03_ACCOUNTNO"].ToString(),
                                                statement,
                                                reportCode};
                            lCreated = _cr.ExportReport(reportName, dt3, para, pval, path, true);
                            if (!lCreated)
                                lCreated = _cr.ExportReport(reportName, dt3, para, pval, path, true);
                            if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._InfoText.ToString() });
                                m_form.Invoke(m_form.m_DelegatelistString, new object[] { _cr._InfoText.ToString() });
                            }
                            if (lCreated)
                            {
                                addlist = string.Format("Created TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Cash Statement Report Created for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                addlist = string.Format("FAILED Creation of TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Trading Statement Report Creation for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
                            }
                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                            if (!lCreated)
                                lCreated = _cr.ExportReport(reportName, dt3, para, pval, path, true);
                            if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._InfoText.ToString() });
                                m_form.Invoke(m_form.m_DelegatelistString, new object[] { _cr._InfoText.ToString() });
                            }
                            if (lCreated)
                            {
                                addlist = string.Format("Created TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Cash Statement Report Created for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                addlist = string.Format("FAILED Creation of TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Cash Statement Report Creation for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
                            }
                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });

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
                        string process = "Processing Cash Statement Report file " + i.ToString() +
                                         " of " + pCustomerList.Rows.Count.ToString();
                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                        saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                        int pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                    }
                    catch (Exception ex)
                    {
                        obj.Invoke(obj.m_Delegatelog_Ex, new object[] { ex, "Exception Occured!" });
                    }
                    finally
                    {
                        i++;
                    }
                }
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Cash Statement Report Creation Over" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
            catch (Exception ex)
            {
                obj.Invoke(obj.m_Delegatelog_Ex, new object[] { ex, "Exception Occured!" });
            }
        }

        private string getTranslatedword(string engword)
        {
            if (languageTable == null)
                return engword;
            else
            {
                DataRow[] drwords = languageTable.Select("z11_word='" + engword + "'");
                if (drwords.Length > 0)
                    return enc2.GetString(enc.GetBytes(drwords[0]["z09_translated_word"].ToString()));
                else
                    return engword;
            }
        }
        private void loadLanguageCash()
        {
            try
            {
                string sql = "SELECT * FROM mubasher_dc.z09_lang_dictionary_all a"
                             + " where z11_word  in ('Buy','Sell','Reverse','Ref','Chk','Order')";
                languageTable = dbmanager.ExecuteDataTable(CommandType.Text, sql);
            }
            catch (Exception ex)
            {
            
            }
        }
        private string loadArabicsymbo(DataRow dr, string language)
        {
            if (symboinfoTble == null)
                return dr["t05_symbol"].ToString();
            else
            {
                DataRow[] drsymbol = symboinfoTble.Select("m77_symbol='" + dr["t05_symbol"].ToString().Trim() + "' and m77_exchange='" + dr["t05_exchange"].ToString().Trim() + "' and m107_language='" + language.Trim() + "'");
                if (drsymbol.Length > 0)
                {
                    return enc2.GetString(enc.GetBytes(drsymbol[0]["m107_short_description"].ToString()));
                }
                else
                {
                    return dr["t05_symbol"].ToString();
                }
            }
        }
        private void loadReportStatements()
        {
            DataTable dtStatements = dbmanager.ExecuteDataTable(CommandType.Text, "select M176_REPORT_CODE,M176_STATEMENT,M176_CUSTOMER_RPT_CODE from m176_cust_rpt_statements");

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
