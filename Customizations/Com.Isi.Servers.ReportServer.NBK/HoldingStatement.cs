
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Data;
using System.Collections;
using System.Linq;
using System.ComponentModel;
using System.Windows.Forms;
using Com.Isi.Servers.ReportServer.Utils;
using System.IO;
using System.Configuration;
using System.Diagnostics;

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
        
        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i ; }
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

                //string sql = string.Format("SELECT * FROM M01_CUSTOMER_ACCOUNTS_V_M313 WHERE U05_BRANCH_ID = {1} AND M01_SIGNUP_LOCATION = {0} and cust_status <> 8 ORDER BY m01_login_id DESC", obj._Branch.ToString(), obj._Institution);
                //dbmanager.CreateParameters(0);
                //DataTable mainSubCustomer = dbmanager.ExecuteDataTable(CommandType.Text, sql);
                //pCustomerListCopy = mainSubCustomer.DefaultView.ToTable(true, "m01_customer_id", "m01_c1_customer_id","U05_ACCOUNTNO", "m01_login_id", "m01_c1_pobox", "m01_c1_city", "m01_c1_zip", "m313_sub_portfolio_no", "m30_country_name", "custname");

              

                if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4")
                {
                    pCustomerListCopy = pCustomerList.AsEnumerable().Where(r => Convert.ToInt32(r["U05_STATUS_ID"]) != 5).CopyToDataTable();                    
                }
                else
                {
                    pCustomerListCopy = pCustomerList.Copy();
                }


                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string rptName = string.Format("Holding_Statement_NBK_{0}.rpt", Settings.USER_SELECTED_INSTITUTE_CODE);
                string altRptName = "Holding_Statement_NBK.rpt";
                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(string.Format("{0}\\{1}", lRPTpath, rptName)))
                {
                    if(File.Exists(string.Format("{0}\\{1}", lRPTpath, altRptName)))
                    {
                        rptName = altRptName;
                    }
                    else
                    {
                        addlist = "FAILED Creation of Holding Statement Reports. Report Template Not Found.";
                        m_form.Invoke(m_form.m_Delegatelog, new object[] { rptName+" file not found" });
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                        m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                        return;
                    }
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
                    //if (string.IsNullOrEmpty(rowCusId["m313_sub_portfolio_no"].ToString()))
                    //{
                        try
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                            dbmanager._ErrorText = new StringBuilder("");

                        if (Settings.USER_SELECTED_INSTITUTE.ToString() != "11")
                        {
                            path = string.Format("{0}\\{1}\\CHS_Normal_{2}.PDF", exportPath,
                                         this.ReportPath,
                                         rowCusId["M01_LOGIN_ID"]);
                        }
                        else
                        {
                            path = string.Format("{0}\\{1}\\CHS_Normal_{2}.PDF", exportPath,
                                         this.ReportPath,
                                         rowCusId["M01_C1_CUSTOMER_ID"]);
                        }

                       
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
                                            "AND    U05_ACCOUNTNO = '" + rowCusId["u05_accountno"].ToString() + "' " +
                                            " ORDER BY  T04_SYMBOL");
                        //  "AND    T04_NET_HOLDINGS > 0  ORDER BY  T04_SYMBOL");

                        dbmanager.CreateParameters(0);
                            DataTable dtHoldings = dbmanager.ExecuteDataTable(CommandType.Text, holdings.ToString());
                        if (dtHoldings.Rows.Count != 0)
                        {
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
                                      "pAddress",
                                      "pFromdate",
                                      "pTodate"
                                       };
                                string[] pval =  {
                                     rowCusId["CUSTNAME"].ToString(),
                                     "From " + Utility.ToRptSQLDate(pRequestT.DateFrom)+ " To "+ Utility.ToRptSQLDate(pRequestT.DateTo),
                                     rowCusId["M01_C1_CUSTOMER_ID"].ToString(),
                                     rowCusId["u05_accountno"].ToString(),
                                     address,
                                     Utility.ToRptSQLDate(pRequestT.DateFrom) , 
                                     Utility.ToRptSQLDate(pRequestT.DateTo)
                                 };
                                if (m_EventStop.WaitOne(0, true))
                                {
                                    m_EventStopped.Set();
                                    return;
                                }
                                _cr = new CrystalReport();
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                                bool lCreated = _cr.ExportReport(rptName, dtHoldings, para, pval, path, true, ht);
                                //Added as a solution for 'Communication Channel Not Created' Exception.
                                if (!lCreated)
                                    lCreated = _cr.ExportReport(rptName, dtHoldings, para, pval, path, true, ht);
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });

                                string process = "Processing Holding Report file " + i.ToString() +
                                               " of " + pCustomerListCopy.Rows.Count.ToString();
                                m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                                saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                                m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                                int pvalue = Convert.ToInt32(i * (100.0 / pCustomerListCopy.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                if (lCreated)
                                {
                                    addlist = string.Format("Created CHS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId[1].ToString(), rowCusId["CustName"].ToString());
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Holding Statement Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                                    if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { _cr._InfoText.ToString(), TraceLevel.Info });
                                }
                                else
                                {
                                    if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                        m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                    addlist = string.Format("FAILED Creation of CHS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId[1].ToString(), rowCusId["CustName"].ToString());
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of CHS_{0}.PDF for Customer: {1} - Login: {0} - Mubasher No: {2}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                                }



                                //********** Genarated Arabic for WFBC 


                                if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4")
                                {
                                    string rptNameAR = "Holding_Statement_NBK_AR.rpt";
                                    string pathAR = string.Format("{0}\\{1}\\CHS_Normal_{2}.PDF", exportPath, this.ReportPath.Replace("_EN_", "_AR_"), rowCusId["M01_LOGIN_ID"]);

                                    bool lCreatedAR = _cr.ExportReport(rptNameAR, dtHoldings, para, pval, pathAR, true, ht);
                                    //Added as a solution for 'Communication Channel Not Created' Exception.
                                    if (!lCreatedAR)
                                        lCreatedAR = _cr.ExportReport(rptName, dtHoldings, para, pval, pathAR, true, ht);
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });                                  

                                }
                                //**********End   Genarated Arabic for WFBC 
                                m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });                               
                            }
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
                    //}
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
