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
    public class CustodianFees : AbstractReportJob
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
        private string zSubUnit, zCurrDesc = "";
        private int zNumDecimals = -1;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }
        public CustodianFees()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Custodian Fee Report Creation Started.", TraceLevel.Info });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Custodian_Fee_MEFBC.rpt"))
                {
                    addlist = "FAILED to create Custodian Fee Memo. Memo Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Custodian_Fee_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                int i = 1;

                dbmanager._ErrorText = new StringBuilder("");

                dbmanager.CreateParameters(4);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "pt40_date", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                dbmanager.AddParameter(2, "psignuploc", obj._Branch.ToString(), ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(3, "pinstitution", obj._Institution, ParameterDirection.Input, DbType.Int64);

                DataTable dtCustodyFees = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.kwt_get_cust_list_custo_fee");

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
                if (dtCustodyFees == null || dtCustodyFees.Rows.Count < 0)
                {
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Custody Fee Memos for {0} Started.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Custody Fee Memos for {0}-{1}-{2} Started.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });

                foreach (DataRow r in dtCustodyFees.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        #region Get Currency Details
                        try
                        {
                            string[] temp = (r["M02_PRICE_DISPLAY_FORMAT"].ToString()).Split('.');
                            zNumDecimals = temp[1].Length;
                        }
                        catch
                        {

                        }
                        if (r["M02_SUB_UNIT_DESCRIPTION"] != null)
                            zSubUnit = r["M02_SUB_UNIT_DESCRIPTION"].ToString().ToUpper();
                        if (r["M02_UNIT_DESCRIPTION"] != null)
                            zCurrDesc = r["M02_UNIT_DESCRIPTION"].ToString().ToUpper();
                        #endregion

                        path = string.Format("{0}\\{1}\\CF{2}.PDF", exportPath,
                                      this.ReportPath,
                                      r["M01_C1_CUSTOMER_ID"]);
                        Hashtable ht = new Hashtable();
                        ht.Add("Custodian_Fee_Memo", dtCustodyFees);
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
                            feesInWords = NWords.NumberToWords(double.Parse(r["Fees"].ToString()), r["T40_CURRENCY"].ToString(), zCurrDesc, zSubUnit, zNumDecimals);
                        string[] pval =  {   
                                     r["IFA"].ToString(),
                                     Utility.ToRptSQLDate(pRequestT.DateFrom) ,
                                     Utility.ToRptSQLDate (pRequestT.DateTo),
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
                        bool lCreated = _cr.ExportReport("Custodian_Fee_MEFBC.rpt", dtCustodyFees, para, pval, path, true);
                        //Added as a solution for 'Communication Channel Not Created' Exception.
                        if (!lCreated)
                            lCreated = _cr.ExportReport("Custodian_Fee_MEFBC.rpt", dtCustodyFees, para, pval, path, true);
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });
                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { string.Format("Processing Custodain Fee file {0} of {1}", i.ToString(), dtCustodyFees.Rows.Count.ToString()) });
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { string.Format("Saving to {0}\\{1}", exportPath, this.ReportPath) });
                        int pvalue = Convert.ToInt32(i * (100.0 / dtCustodyFees.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                        if (lCreated)
                        {
                            addlist = string.Format("Created CF{0}.PDF to Customer: {1}", r["M01_C1_CUSTOMER_ID"].ToString(), r["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Custodian Fee Report Created for Customer: {0} - Mubasher No: {1}", r["CustName"].ToString(), r["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                            if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { _cr._InfoText.ToString(), TraceLevel.Info });
                        }
                        else
                        {
                            if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                            addlist = string.Format("FAILED Creation of CF{0}.PDF to Customer: {1}", r["M01_C1_CUSTOMER_ID"].ToString(), r["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of CF{1}.PDF for Customer: {0} - Mubasher No: {1}", r["CustName"].ToString(), r["M01_C1_CUSTOMER_ID"].ToString()) });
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
                dbmanager.AddParameter(1, "ptodate", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);

                dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "REPORT_SERVER_PKG.set_cust_fees_memo_generated");

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Custody Fee Memos for {0} Over.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Custody Fee Memos for {0}-{1}-{2} Over.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });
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
