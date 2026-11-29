using System;
using System.Collections.Generic;
using System.Text;
using Com.Isi.Servers.ReportServer.Utils;
using System.Data;
using System.Threading;
using System.IO;
using System.Globalization;
using System.Diagnostics;

namespace Com.Isi.Servers.ReportServer
{
    class WithdrawalMemo : AbstractReportJob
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
        public WithdrawalMemo()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Withdrawal Memo Report Creation Started.", TraceLevel.Info });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Withdrawal_Memo_MEFBC.rpt"))
                {
                    addlist = "FAILED Creation of Withdrawal Memo. Memo Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Withdrawal_Memo_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                int i = 1;

                dbmanager._ErrorText = new StringBuilder("");

                dbmanager.CreateParameters(4);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "psettlementdate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                dbmanager.AddParameter(2, "psignuploc", obj._Branch.ToString(), ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(3, "pinstitution", obj._Institution, ParameterDirection.Input, DbType.Int64);

                DataTable dtWithdrawal = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "KWT_REPORTS_PKG.kwt_get_cust_list_wd_memo");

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
                if (dtWithdrawal == null || dtWithdrawal.Rows.Count < 0)
                {
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Withdrawal Memos for {0} Started.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Withdrawal Memos for {0}-{1}-{2} Started.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });

                foreach (DataRow r in dtWithdrawal.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        path = string.Format("{0}\\{1}\\WM{2}.PDF", exportPath,
                                      this.ReportPath,
                                      r["custid"]);
                        string[] para = {
                                      "@pAmountInNumber",
                                      "@pAmountInWords",
                            "@pAccNo","@pCurrency"
                                       };
                        string amountInWords = string.Empty;
                        if (r["t12_amt_in_trans_currency"] != null || r["t12_amt_in_trans_currency"].ToString() != string.Empty)
                            amountInWords = NWords.NumberToWords(double.Parse(r["t12_amt_in_trans_currency"].ToString()), r["t12_transaction_currency"].ToString(), r["m02_unit_description"].ToString(), r["m02_sub_unit_description"].ToString(), zNumDecimals);
                        string[] pval =  {   
                                     
                                     String.Format("{0:#,0.000}",Double.Parse(r["t12_amt_in_trans_currency"].ToString())),
                                     amountInWords,
                                     r["m128_ac_no"].ToString(),
                           r["t12_transaction_currency"].ToString()
                                    
                                 };
                        if (m_EventStop.WaitOne(0, true))
                        {
                            m_EventStopped.Set();
                            return;
                        }
                        _cr = new CrystalReport();
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });

                        bool lCreated = _cr.ExportReport("Withdrawal_Memo_MEFBC.rpt", dtWithdrawal, para, pval, path, true);
                        //Added as a solution for 'Communication Channel Not Created' Exception.
                        if (!lCreated)
                            lCreated = _cr.ExportReport("Withdrawal_Memo_MEFBC.rpt", dtWithdrawal, para, pval, path, true);
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });

                        string process = "Processing Withdrawal Memo file " + i.ToString() +
                                       " of " + dtWithdrawal.Rows.Count.ToString();
                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                        saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                        int pvalue = Convert.ToInt32(i * (100.0 / dtWithdrawal.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                        if (lCreated)
                        {
                            addlist = string.Format("Created WM{0}.PDF to Customer: {1}", r["custid"].ToString(), r["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Withdrawal Memo Created for Customer: {0} - Mubasher No: {1}", r["CustName"].ToString(), r["custid"].ToString()), TraceLevel.Info });
                        }
                        else
                        {
                            if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                            addlist = string.Format("FAILED Creation of WM{0}.PDF to Customer: {1}", r["custid"].ToString(), r["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of WM{1}.PDF for Customer: {0} - Mubasher No: {1}", r["CustName"].ToString(), r["custid"].ToString()) });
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

                dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "REPORT_SERVER_PKG.set_withdrawal_memo_generated");


                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Withdrawal Memos for {0} Over.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Withdrawal Memos for {0}-{1}-{2} Over.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });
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
