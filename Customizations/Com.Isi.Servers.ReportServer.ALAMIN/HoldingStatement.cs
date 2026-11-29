using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Data;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using Com.Isi.Servers.ReportServer.Utils;
using System.IO;
using System.Configuration;



namespace Com.Isi.Servers.ReportServer
{
    class HoldingStatement : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;
        Encoding enc = UTF8Encoding.GetEncoding(1252);
        Encoding enc2 = UTF8Encoding.GetEncoding(1256);
        DataAccess dbmanager;
        static DataTable pCustomerListCopy;
        public static int hs = 0;
        DataRow cusRow;
        CrystalReport _cr;
        static ReportRequest pRequestT;
        string path;
        string saving;
        public static int CLIENT_DECIMALS_FOR_CURRENCY_VALUES = 3;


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
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Hoding Statement Report Creation Started." });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                
                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Holding_Statement_ALAMIN.rpt"))
                {
                    addlist = "FAILED Creation of Holding Statement Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Holding_Statement_ALAMIN.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    throw new FileNotFoundException(string.Format("Holding_Statement_ALAMIN.rpt file not found in the given path {0}", lRPTpath));
                }
                int i = 1;
                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    try
                    {
                        dbmanager._ErrorText = new StringBuilder("");
                       
                        path = string.Format("{0}\\{1}\\HS{2}_{3}.PDF", exportPath,
                        this.ReportPath,
                        pRequestT.DateFrom.Year.ToString() + Utility.Lead0(pRequestT.DateFrom.Month.ToString(), 2),
                        rowCusId["M01_LOGIN_ID"]);


                        StringBuilder SelectCustomer = new StringBuilder();
                        SelectCustomer.Append("select * from M01_CUSTOMER_V2 where M01_CUSTOMER_ID=" + rowCusId["M01_CUSTOMER_ID"].ToString());

                        dbmanager.CreateParameters(0);
                        DataRow rr=dbmanager.ExecuteDataRow(CommandType.Text,SelectCustomer.ToString());
                        string pMobile = "";
                        string pInvestor = "";

                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder("");
                        }

                        if (rr != null)
                        {
                            pMobile = rr["M01_C1_MOBILE"].ToString();
                            pInvestor = rr["M01_PRIMARY_INVESTOR_NO"].ToString();
                        }

                        dbmanager.CreateParameters(0);
                        
                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder("");
                        }
                       
                        dbmanager.CreateParameters(5);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pt06_security_ac_id", rowCusId["u05_id"].ToString(), ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(2, "pd1", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(3, "pd2", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(4, "pdecimals",CLIENT_DECIMALS_FOR_CURRENCY_VALUES.ToString(),ParameterDirection.Input,DbType.String);
                        DataTable dtHoldings = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "T06_HOLDINGS_LOG_PKG.cust_statement");
                        
                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder("");
                        }
               

                        if (dtHoldings != null)
                        {

                            LoadLanguageSpecificData(dtHoldings);

                         
                            string[] para = {"pName",
                                      "pPeriod",
                                      "pMubasherNo",
                                      "pMobile",                                    
                                      "pMSM",
                                      "pSecAccountNo"
                                       };
                            string[] pval =  {   
                                     enc2.GetString(enc.GetBytes(rowCusId["CustName"].ToString())),
                                     "From " + Utility._d(pRequestT.DateFrom)+ " To"+ Utility._d(pRequestT.DateTo),
                                     Utility.GetMubasherNo(rowCusId["M01_C1_CUSTOMER_ID"]),
                                     pMobile,
                                     pInvestor,
                                     rowCusId["U05_ACCOUNT_NO"].ToString()};
                            Thread.Sleep(100);
                            if (m_EventStop.WaitOne(0, true))
                            {
                                m_EventStopped.Set();
                                return;
                            }
                            _cr = new CrystalReport();
                            bool lCreated = _cr.ExportReport("Holding_Statement_ALAMIN.rpt", dtHoldings, para, pval, path, true);
                        
                            if (!lCreated)
                                lCreated = _cr.ExportReport("Holding_Statement_ALAMIN.rpt", dtHoldings, para, pval, path, true);
                            string process = "Processing Holding Report file " + i.ToString() +
                                           " of " + pCustomerList.Rows.Count.ToString();
                            m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                            saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                            m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                            int pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            if (lCreated)
                            {
                                addlist = string.Format("Created HS{0}_{1}.PDF to Customer: {3} - {2}", (pRequestT.DateFrom.Year.ToString() + Utility.Lead0(pRequestT.DateFrom.Month.ToString(), 2)), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId[1].ToString(), rowCusId["CustName"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Holding Statement Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                addlist = string.Format("FAILED Creation of HS{0}_{1}.PDF to Customer: {3} - {2}", (pRequestT.DateFrom.Year.ToString() + Utility.Lead0(pRequestT.DateFrom.Month.ToString(), 2)), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId[1].ToString(), rowCusId["CustName"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of HS_{0}.PDF for Customer: {1} - Login: {0} - Mubasher No: {2}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                            }
                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });

                        }
                    }
                    catch (Exception exx)
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Ex, new object[] { exx, "Exception Occured!" });
                    }
                    finally
                    {
                        i++;
                    }
                }
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });

            }
            catch (Exception ex)
            {
                m_form.Invoke(m_form.m_Delegatelog_Ex, new object[] { ex, "Exception Occured!" });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Exception Occured!" });
            }
        }

        private void LoadLanguageSpecificData(DataTable _dt)
        {
            foreach (DataRow r in _dt.Rows)
            {
                dbmanager.CreateParameters(0);
                if (dbmanager._ErrorText.Length > 0)
                {
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                    dbmanager._ErrorText = new StringBuilder("");
                }
                DataTable symbolTable = dbmanager.ExecuteDataTable(CommandType.Text, "select * from ESP_SYMBOLMAP");
                if (dbmanager._ErrorText.Length > 0)
                {
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                    dbmanager._ErrorText = new StringBuilder("");
                }
                if (symbolTable != null)
                {
                    DataRow[] d = symbolTable.Select(string.Format("SYMBOL='{0}' and EXCHANGE='{1}'", r["T06_SYMBOL"].ToString().Trim(), r["t06_exchange"].ToString().Trim()));
                    if (d != null && d.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(d[0]["SYMBOLDESCRIPTION_2"].ToString()))
                            r["T06_SYMBOL"] = enc2.GetString(enc.GetBytes(d[0]["SYMBOLDESCRIPTION_2"].ToString()));
                        else if (!string.IsNullOrEmpty(d[0]["SYMBOLSHORTDESCRIPTION_2"].ToString()))
                            r["T06_SYMBOL"] = enc2.GetString(enc.GetBytes(d[0]["SYMBOLSHORTDESCRIPTION_2"].ToString()));
                    }
                }
            }
        }      
    }
}
