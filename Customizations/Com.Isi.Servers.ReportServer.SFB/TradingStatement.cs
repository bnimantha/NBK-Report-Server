using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Windows.Forms;
using Com.Isi.Servers.ReportServer.Utils;
using System.Threading;
using System.Reflection;
using System.Diagnostics;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Collections.Specialized;
using System.Configuration;

namespace Com.Isi.Servers.ReportServer


{
    public class TradingStatement : AbstractReportJob
    {
        Encoding enc = UTF8Encoding.GetEncoding(1252);
        Encoding enc2 = UTF8Encoding.GetEncoding(1256);
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;

        DataAccess dbmanager;
        static DataTable pCustomerListCopy;
        public static int hs = 0;
        DataRow cusRow;
        CrystalReport _cr;
        static ReportRequest pRequestT;
        string path;
        string saving;

        private static string folderDL;
        private static string zDir_T;

        public override void execute(ReportRequest pRequest, ReportServer obj, int j) {}
        public TradingStatement()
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
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Trading Statement Report Creation Started." });
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Trading_Report_SFB.rpt"))
                {
                    addlist = "FAILED Creation of Trading Statement Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Trading_Report_SFB.rpt file not found." });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    throw new FileNotFoundException(string.Format("Trading_Report_SFB.rpt file not found in the given path {0}", lRPTpath));
                }
                int i = 1;
                bool lCreated = false;
                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    try
                    {
                        dbmanager._ErrorText = new StringBuilder("");                 
                        double d = System.Math.Round(Double.Parse(rowCusId["T03_BALANCE"].ToString()), 3);
                        string balance = "";
                        balance = d.ToString("#,#0.000");
                        try
                        {
                            _cr = new CrystalReport();
                            string path = string.Format("{0}\\{1}\\TR{2}{3}_{4}.PDF", exportPath, this.ReportPath, pRequest.DateFrom.Year.ToString(), pRequest.DateFrom.Month.ToString("00"), rowCusId["M01_PRIMARY_INVESTOR_NO"].ToString());
                            string sql1 = string.Format("select * from T04_HOLDINGS_INTRADAY_ALL where u05_accountno='{0}'", rowCusId["U05_ACCOUNTNO"].ToString());
                            string sql2 = string.Format("SELECT * FROM ke06_trade_report where U05_ACCOUNTNO='{0}' AND TRADE_DATE BETWEEN '" + Utility.DateStr(pRequest.DateFrom) + "' and '" + Utility.DateStr(pRequest.DateTo) + "'", rowCusId["U05_ACCOUNTNO"].ToString());

                            DataTable dt_1 = dbmanager.ExecuteDataTable(CommandType.Text, sql1);
                            if (dbmanager._ErrorText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                                dbmanager._ErrorText = new StringBuilder("");
                            }
                            DataTable dt_2 = dbmanager.ExecuteDataTable(CommandType.Text, sql2);
                            if (dbmanager._ErrorText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                                dbmanager._ErrorText = new StringBuilder("");
                            }
                            if (dt_1 != null && dt_2 != null)
                            {
                                loadArabicSymbol(dt_1, "t04_symbol", "KSE");
                                loadArabicSymbol(dt_2, "symbol", "KSE");

                                Hashtable ht = new Hashtable();
                                ht.Add("Hold_Report", dt_1);
                                ht.Add("Trade_Report", dt_2);

                                string[] para = new string[] { "pDateFrom", "pDateTo", "pSecurityAC", "pName", "pCurrency", "pBalance", "pCustID" };
                                string[] pval = new string[] { Utility.DateStr(pRequest.DateFrom), Utility.DateStr(pRequest.DateTo), rowCusId["U05_ACCOUNTNO"].ToString(), rowCusId["NAME"].ToString(), rowCusId["T03_CURRENCY"].ToString(), balance, rowCusId["u05_id"].ToString() };

                                lCreated = _cr.ExportReport("Trading_Report_SFB.rpt", null, para, pval, path, true, ht);
                                if (!lCreated)
                                    lCreated = _cr.ExportReport("Trading_Report_SFB.rpt", null, para, pval, path, true, ht);
                                if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                {
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._InfoText.ToString() });
                                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { _cr._InfoText.ToString() });
                                }
                                if (lCreated)
                                {
                                    addlist = string.Format("Created TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["M01_PRIMARY_INVESTOR_NO"].ToString(), rowCusId["Name"].ToString(), rowCusId["U05_ACCOUNTNO"].ToString());
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Trading Statement Report Created for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["Name"].ToString(), rowCusId["M01_PRIMARY_INVESTOR_NO"].ToString(), rowCusId["U05_ACCOUNTNO"].ToString()) });
                                }
                                else
                                {
                                    if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                        m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                    addlist = string.Format("FAILED Creation of TR_{0}.PDF to Customer: {1} - Primary Investor Number: {0} - Security Acc:{2}", rowCusId["M01_PRIMARY_INVESTOR_NO"].ToString(), rowCusId["Name"].ToString(), rowCusId["U05_ACCOUNTNO"].ToString());
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Trading Statement Report Creation for Customer: {0} - Primary Investor Number: {1} - Security Acc:{2}", rowCusId["Name"].ToString(), rowCusId["M01_PRIMARY_INVESTOR_NO"].ToString(), rowCusId["U05_ACCOUNTNO"].ToString()) });
                                }
                                m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                            }
                            else
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { "ERROR Loading Trading Data!-Trading Report Creation failed for Primary Investor No [" + rowCusId["M01_PRIMARY_INVESTOR_NO"].ToString() + "] - Security ACC [" + rowCusId["U05_ACCOUNTNO"].ToString() + "]" });
                                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "ERROR Loading Trading Data!-Trading Report Creation failed for Primary Investor No [" + rowCusId["M01_PRIMARY_INVESTOR_NO"].ToString() + "] - Security ACC [" + rowCusId["U05_ACCOUNTNO"].ToString() + "]" });
                            }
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
        protected void loadArabicSymbol(DataTable dt, string symbol, string exchange)
        {
            foreach (DataRow dr in dt.Rows)
            {
                string[] arr = dr[symbol].ToString().Split('-');
                DataTable drAR;

                if (arr.Length > 1)
                {
                    drAR = dbmanager.ExecuteDataTable(CommandType.Text, "select * from ESP_SYMBOLMAP_ALL where SYMBOL = '" + arr[1].Trim() + "' and EXCHANGE_CODE = '" + exchange + "'");
                    if (dbmanager._ErrorText.Length > 0)
                    {
                        m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                        dbmanager._ErrorText = new StringBuilder("");
                    }
                }
                else
                {
                    drAR = dbmanager.ExecuteDataTable(CommandType.Text, "select * from ESP_SYMBOLMAP_ALL where SYMBOL = '" + dr[symbol] + "' and EXCHANGE_CODE = '" + exchange + "'");
                }
                if (drAR.Rows.Count > 0)
                {
                    dr[symbol] = enc2.GetString(enc.GetBytes(drAR.Rows[0]["SYMBOLSHORTDESCRIPTION_2"].ToString()));
                }
            }
        }
    }
}
