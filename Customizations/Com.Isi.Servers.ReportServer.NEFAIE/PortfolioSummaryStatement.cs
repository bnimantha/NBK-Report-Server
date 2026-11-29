using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Data;
using Com.Isi.Servers.ReportServer.Utils;
using System.IO;
using System.Collections;

namespace Com.Isi.Servers.ReportServer
{
    public class PortfolioSummaryStatement: AbstractReportJob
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
        DataTable languageTable;
        DataTable symboinfoTble;
        CrystalReport _cr;
        ArrayList chargeTypes = null;
        string path;
        public PortfolioSummaryStatement()
        {
            dbmanager = new DataAccess();
            chargeTypes = new ArrayList();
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
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Portfolio Summary Report Creation Started." });
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Portfolio_Summary.rpt"))
                {
                    addlist = "FAILED Creation of Cash Statement Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Cash_Transaction_Statement_SA.rpt file not found." });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    throw new FileNotFoundException(string.Format("Cash_Transaction_Statement_SA.rpt file not found in the given path {0}", lRPTpath));
                }
                int i = 1;
                bool lCreated = false;
                loadReportStatements();
                loadLanguageCash();
                LoadChargeTypes();
                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    try
                    {
                        isEnglish = true;
                        dbmanager._ErrorText = new StringBuilder("");
                        try
                        {
                            _cr = new CrystalReport();
                            path = string.Format("{0}\\{1}\\PS_{2}_{3}.PDF", exportPath,
                                this.ReportPath,
                                rowCusId["M01_LOGIN_ID"], rowCusId["U05_ACCOUNT_NO"].ToString());
                            //pRequestT.DateFrom.Year.ToString() + Utility.Lead0(pRequestT.DateFrom.Month.ToString(), 2),

                            double totalAvailableCash = 0;
                            isEnglish = true;
                            DataRow _dr = rowCusId;
                            string address = "";
                            string customerName = "";
                            string statement = (statements.ContainsKey("CS-HLD-PSR-EN") ? statements["CS-HLD-PSR-EN"] : "");
                            string reportCode = (reportCodes.ContainsKey("CS-HLD-PSR-EN") ? reportCodes["CS-HLD-PSR-EN"] : "");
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
                            dbmanager.CreateParameters(2);
                            dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                            dbmanager.AddParameter(1, "pCashID", rowCusId["T03_ACCOUNT_ID"].ToString(), ParameterDirection.Input, DbType.String);
                            DataTable dtcash = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "T03_CASH_ACCOUNT_PKG.GET_CASH_DETAILS");
                            if (dbmanager._ErrorText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                                dbmanager._ErrorText = new StringBuilder("");
                            }
                            if (dtcash == null)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { "No records recturn from T03_CASH_ACCOUNT_PKG.GET_CASH_DETAILS" });
                                return;
                            }
                            if (dtcash != null)
                            {
                                DataRow drow = dtcash.Rows[0];
                                totalAvailableCash = Convert.ToDouble(double.Parse(drow["t03_balance"].ToString()) + Utility._edb(drow["t03_blocked_amount"]) - Utility._edb(drow["t03_pending_settle"]));
                            }

                            dbmanager.CreateParameters(5);
                            dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                            dbmanager.AddParameter(1, "pT05_CASH_ACCOUNT_ID", rowCusId["T03_ACCOUNT_ID"].ToString(), ParameterDirection.Input, DbType.String);
                            dbmanager.AddParameter(2, "pD1", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                            dbmanager.AddParameter(3, "pD2", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);
                            dbmanager.AddParameter(4, "pdecimals", "2", ParameterDirection.Input, DbType.String);
                            DataTable dtCashData = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "T05_CASH_ACCOUNT_LOG_PKG.cust_statement_sa"); 
                            
                            double zDeposits = 0, zWithdraw = 0, zBuy = 0, zSell = 0, zCharges = 0, zCommission = 0;
                            if (dbmanager._ErrorText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                                dbmanager._ErrorText = new StringBuilder("");
                            }
                            if (dtCashData == null)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { "No records recturn from T05_CASH_ACCOUNT_LOG_PKG.cust_statement_sa" });
                                return;
                            }
                            if (dtCashData != null)
                            {
                                if (dtCashData.Rows.Count > 0)
                                {
                                    foreach (DataRow ddr in dtCashData.Rows)
                                    {
                                        if (Convert.ToDouble(ddr["T05_AMOUNT"]) > 0)
                                            ddr["CR"] = Convert.ToDouble(ddr["T05_AMOUNT"]);
                                        else if (Convert.ToDouble(ddr["T05_AMOUNT"]) < 0)
                                            ddr["DR"] = -Convert.ToDouble(ddr["T05_AMOUNT"]);
                                        if (ddr["Action"].ToString().Equals("Deposit"))
                                        {
                                            zDeposits = zDeposits + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                        }
                                        else if (ddr["Action"].ToString().Equals("Withdraw")) zWithdraw = zWithdraw + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                        else if (ddr["Action"].ToString().Equals("Buy")) zBuy = zBuy + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                        else if (ddr["Action"].ToString().Equals("Sell")) zSell = zSell + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                        else if (chargeTypes.Contains(ddr["T05_CODE"].ToString()))
                                            zCharges = zCharges + Convert.ToDouble(ddr["T05_AMOUNT"]);
                                        zCommission = zCommission + Convert.ToDouble(string.IsNullOrEmpty(ddr["T05_COMMISSION"].ToString()) ? "0" : ddr["T05_COMMISSION"].ToString());
                                    }
                                }
                                int decimals = 2;

                                zDeposits = Math.Abs(Math.Round(zDeposits, decimals));
                                zWithdraw = Math.Abs(Math.Round(zWithdraw, decimals));
                                zBuy = Math.Abs(Math.Round(zBuy, decimals));
                                zSell = Math.Abs(Math.Round(zSell, decimals));
                                zCharges = Math.Abs(Math.Round(zCharges, decimals));
                                zCommission = Math.Abs(Math.Round(zCommission, decimals));
                            }

                            string s = string.Format("select *from T04_HOLDINGS_PTFOLIO_SUM_WT where m01_customer_id={0} AND U05_ACCOUNTNO='{1}' ORDER BY T04_SYMBOL", rowCusId["m01_customer_id"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                            DataTable dtHoldings = dbmanager.ExecuteDataTable(CommandType.Text, s);
                            if (dbmanager._ErrorText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                                dbmanager._ErrorText = new StringBuilder("");
                            }
                            if (dtHoldings == null)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { "No records recturn from T04_HOLDINGS_PTFOLIO_SUM_WT" });
                                return;
                            }
                            string dateRange = pRequestT.DateFrom.ToString("dd/MM/yyyy") + " - " + pRequestT.DateTo.ToString("dd/MM/yyyy");
                            string reportName = "Portfolio_Summary.rpt";
                            if ((_dr != null) && (!string.IsNullOrEmpty(_dr["M01_PREFERED_LANGUAGE"].ToString())) && (_dr["M01_PREFERED_LANGUAGE"].ToString() == "AR"))
                            {
                                isEnglish = false;
                                foreach (DataRow drHoldings in dtHoldings.Rows)
                                {
                                    drHoldings["SYMBOLLONGDESCRIPTION_1"] = loadArabicsymbo(drHoldings, "AR"); 
                                }
                                customerName = getTranslatedword(_dr["M130_DESCRIPTION"].ToString()) + " " + _dr["m01_c1_arabic_first_name"].ToString() + " " + _dr["m01_c1_arabic_name"].ToString();
                                reportName = "Portfolio_Summary_AR.rpt";
                                dateRange = pRequestT.DateFrom.ToString("yyyy/MM/dd") + " - " + pRequestT.DateTo.ToString("yyyy/MM/dd");
                                address = customerName.Trim() + "\n"
                                          + _dr["m01_c1_arabic_address"].ToString();

                                statement = (statements.ContainsKey("CS-HLD-PSR-AR") ? statements["CS-HLD-PSR-AR"] : "");
                                reportCode = (reportCodes.ContainsKey("CS-HLD-PSR-AR") ? reportCodes["CS-HLD-PSR-AR"] : "");

                            }
                            string[] para = {     "pName",
                                      "pPeriod",
                                      "pMubasherNo",
                                      "pDeposits",
                                      "pWithdrawals",
                                      "pBuy",
                                      "pSell",
                                      "pPortfolioAC",                                     
                                      "pCommission",
                                      "pCharges", 
                                      "pAvailableCash",
                                      "pAddress",
                                      "pStatement",
                                      "pReportCode"
                                   };

                            string[] pval =  {   
                                 customerName.Trim(),
                                 dateRange,
                                 rowCusId["M01_C1_CUSTOMER_ID"].ToString(),
                                 zDeposits.ToString("#,###,##0.00"),
                                 zWithdraw.ToString("#,###,##0.00"),
                                 zBuy.ToString("#,###,##0.00"),
                                 zSell.ToString("#,###,##0.00"),
                                 rowCusId["U05_ACCOUNT_NO"].ToString(),                                 
                                 zCommission.ToString("#,###,##0.00"),
                                 zCharges.ToString("#,###,##0.00"),
                                 totalAvailableCash.ToString("#,###,##0.00"),
                                 address,
                                 statement,
                                 reportCode
                             };
                            lCreated = _cr.ExportReport(reportName, dtHoldings, para, pval, path, true);
                            if (!lCreated)
                                lCreated = _cr.ExportReport(reportName, dtHoldings, para, pval, path, true);
                            if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._InfoText.ToString() });
                                m_form.Invoke(m_form.m_DelegatelistString, new object[] { _cr._InfoText.ToString() });
                            }
                            if (lCreated)
                            {
                                addlist = string.Format("Created PR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Portfolio Summary Statement Report Created for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                addlist = string.Format("FAILED Creation of TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Portfolio Summary Statement Report Creation for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
                            }
                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                            if (!lCreated)
                                lCreated = _cr.ExportReport(reportName, dtHoldings, para, pval, path, true);
                            if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._InfoText.ToString() });
                                m_form.Invoke(m_form.m_DelegatelistString, new object[] { _cr._InfoText.ToString() });
                            }
                            if (lCreated)
                            {
                                addlist = string.Format("Created TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Portfolio Summary Statement Report Created for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                addlist = string.Format("FAILED Creation of TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Portfolio Summary Statement Report Creation for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["CUSTNAME"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString(), rowCusId["U05_ACCOUNT_NO"].ToString()) });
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
                        string process = "Processing Portfolio Summary Statement Report file " + i.ToString() +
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
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Portfolio Summary Statement Report Creation Over" });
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
                return dr["t04_symbol"].ToString();
            else
            {
                DataRow[] drsymbol = symboinfoTble.Select("m77_symbol='" + dr["t04_symbol"].ToString().Trim() + "' and m77_exchange='" + dr["t04_exchange"].ToString().Trim() + "' and m107_language='" + language.Trim() + "'");
                if (drsymbol.Length > 0)
                {
                    return enc2.GetString(enc.GetBytes(drsymbol[0]["m107_short_description"].ToString()));
                }
                else
                {
                    return dr["t04_symbol"].ToString();
                }
            }
        }
        private void LoadChargeTypes()
        {
            chargeTypes.Clear();
            DataTable dtCharges = dbmanager.ExecuteDataTable(CommandType.Text,"Select M41_CODE from M41_CHARGES_ALL where M41_CATEGORY='Charge'");
            if (dtCharges != null)
            {
                foreach (DataRow rc in dtCharges.Rows)
                {
                    chargeTypes.Add(rc["M41_CODE"].ToString());
                }
            }
        }
    }
}
