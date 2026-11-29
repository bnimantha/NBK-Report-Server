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
    public class UpdatePeakNegative : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;
        DataAccess dbmanager;
        public static int hs = 0;
        static ReportRequest pRequestT;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }
        public UpdatePeakNegative()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Update Peak Negative values Started.", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Update Peak Negative values Started." });
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                

                dbmanager._ErrorText = new StringBuilder("");
                int pvalue = 0;
                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });

                dbmanager.CreateParameters(2);
                dbmanager.AddParameter(0, "pfrom_date", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                dbmanager.AddParameter(1, "pto_date", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);

                dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "REPORT_SERVER_PKG.update_peak_negative");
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
                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { 100 });

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Update Peak Negative values Over", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Update Peak Negative values Over" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });

                
            }
            catch (Exception ex)
            {
                m_form.Invoke(m_form.m_Delegatelog_Ex, new object[] { ex, "Exception Occured!" });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Exception Occured!" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
        }
    }
}
