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
    public class ManagementFees : AbstractReportJob
    {    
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

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }
        public ManagementFees()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Management Fee Report Creation Started.", TraceLevel.Info });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Management_Fee_MEFBC.rpt"))
                {
                    addlist = "FAILED Creation of Management Fee Memo. Memo Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Management_Fee_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                int i = 1;

                #region Report Data
                dbmanager._ErrorText = new StringBuilder("");
               
                dbmanager.CreateParameters(4);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "pkt02_date", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                dbmanager.AddParameter(2, "psignuploc", obj._Branch.ToString(), ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(3, "pinstitution", obj._Institution, ParameterDirection.Input, DbType.Int64);

                DataTable dtManagementFees = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.kwt_get_cust_list_mgt_fee");
                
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
                if (dtManagementFees == null || dtManagementFees.Rows == null)
                {
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                #endregion

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Management Fee Memos for {0} Started.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Management Fee Memos for {0}-{1}-{2} Started.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });

                foreach (DataRow r in dtManagementFees.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        path = string.Format("{0}\\{1}\\MF{2}.PDF", exportPath,
                                      this.ReportPath,
                                      r["M01_C1_CUSTOMER_ID"]);
                        string[] para = { "@pTo",
                                      "@pFromDate",
                                      "@pToDate",                                    
                                      "@pCustomerName",
                                      "@pPortfolioNo",
                                      "@pAmountInNumber",
                                      "@pAmountInWords"
                                       };
                        string feesInWords = string.Empty;
                        if (r["Fees"] != null || r["Fees"].ToString() != string.Empty)
                            feesInWords = NWords.NumberToWords(double.Parse(r["Fees"].ToString()));
                        string[] pval =  {   
                                     r["IFA"].ToString(),
                                      Utility.ToRptSQLDate(pRequestT.DateFrom)  ,
                                      Utility.ToRptSQLDate(pRequestT.DateTo) ,
                                     r["CUSTNAME"].ToString(),
                                     r["U05_ACCOUNTNO"].ToString() ,
                                     r["Fees"].ToString(),
                                     feesInWords
                                 };
                        if (m_EventStop.WaitOne(0, true))
                        {
                            m_EventStopped.Set();
                            return;
                        }
                        _cr = new CrystalReport();
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                        bool lCreated = _cr.ExportReport("Management_Fee_MEFBC.rpt", dtManagementFees, para, pval, path, true);
                        //Added as a solution for 'Communication Channel Not Created' Exception.
                        if (!lCreated)
                            lCreated = _cr.ExportReport("Management_Fee_MEFBC.rpt", dtManagementFees, para, pval, path, true);
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });
                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { string.Format("Processing Management Fee file {0} of {1}", i.ToString(), dtManagementFees.Rows.Count.ToString()) });
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { string.Format("Saving to {0}\\{1}", exportPath, this.ReportPath) });
                        int pvalue = Convert.ToInt32(i * (100.0 / dtManagementFees.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                        if (lCreated)
                        {
                            addlist = string.Format("Created MF{0}.PDF to Customer: {1}", r["M01_C1_CUSTOMER_ID"].ToString(), r["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Management Fee Report Created for Customer: {0} - Mubasher No: {1}", r["CustName"].ToString(), r["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                        }
                        else
                        {
                            if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                            addlist = string.Format("FAILED Creation of MF{0}.PDF to Customer: {1}", r["M01_C1_CUSTOMER_ID"].ToString(), r["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of MF{1}.PDF for Customer: {0} - Mubasher No: {1}", r["CustName"].ToString(), r["M01_C1_CUSTOMER_ID"].ToString()) });
                        }
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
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
                //update memo generated 
                dbmanager.CreateParameters(2);
                dbmanager.AddParameter(0, "pfromdate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                dbmanager.AddParameter(1, "ptodate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);

                dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "REPORT_SERVER_PKG.set_mgmt_fees_memo_generated");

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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Management Fee Memos for {0} Over.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Management Fee Memos for {0}-{1}-{2} Over.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });

            }
            catch (Exception ex)
            {
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
        }
    }
}
