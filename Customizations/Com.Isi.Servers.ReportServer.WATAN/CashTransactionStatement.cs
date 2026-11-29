using System;
using System.Collections.Generic;
using System.Text;
using Com.Isi.Servers.ReportServer.Utils;
using System.Threading;
using System.IO;
using System.Data;

namespace Com.Isi.Servers.ReportServer
{
    public class CashTransactionStatement : AbstractReportJob
    {
        ReportServer m_form;
        DataAccess dbmanager;
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        static ReportRequest pRequestT;

        public override void execute(ReportRequest pRequest, ReportServer obj, int r){}

        public CashTransactionStatement()
        {
            dbmanager = new DataAccess();
        }

        public override void execute(ReportRequest pRequest, System.Data.DataTable pCustomerList, ReportServer obj)
        {
            try
            {
                m_form = obj;
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Cash Transction Statement Report Creation Started." });
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Cash_Transaction_Statement_SA.rpt"))
                {
                    addlist = "FAILED Creation of Cash Transaction Statement Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Cash_Transaction_Statement_SA.rpt file not found." });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    throw new FileNotFoundException(string.Format("Cash_Transaction_Statement_SA.rpt file not found in the given path {0}", lRPTpath));
                }
                int i = 1;
                bool lCreated = false;
                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    try
                    {
                        dbmanager._ErrorText = new StringBuilder("");
                        try
                        {
                            _cr = new CrystalReport();
                          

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
    }
}
