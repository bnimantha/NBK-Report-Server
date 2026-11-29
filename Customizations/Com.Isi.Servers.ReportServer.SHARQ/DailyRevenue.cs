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
    public class DailyRevenue : AbstractReportJob
    {
        ReportServer m_form;
        DataAccess dbmanager;
        public static int hs = 0;
        DataRow cusRow;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }
        public DailyRevenue()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Daily Revenue Calculation for {0} Started.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Daily Revenue Calculation for {0}-{1}-{2} Started.", DateTime.Today.Day.ToString("00"), DateTime.Today.Month.ToString("00"), DateTime.Today.Year.ToString("0000")) });

                dbmanager._ErrorText = new StringBuilder("");
                dbmanager._ErrorText = new StringBuilder("");
                int pvalue = 0;
                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });

                dbmanager.CreateParameters(1);
                dbmanager.AddParameter(0, "pdate", DateTime.Today, ParameterDirection.Input, DbType.Date);
                dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "REPORT_SERVER_PKG.update_daily_revenue");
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

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Daily Revenue Calculation for {0} is Over.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Daily Revenue Calculation for {0}-{1}-{2} Over.", DateTime.Today.Day.ToString("00"), DateTime.Today.Month.ToString("00"), DateTime.Today.Year.ToString("0000")) });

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

