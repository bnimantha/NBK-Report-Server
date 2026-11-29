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
    public class SecondaryCommissinCalculator : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;
        DataAccess dbmanager;
        public static int hs = 0;
        static ReportRequest pRequestT;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }

        public SecondaryCommissinCalculator()
        {
            dbmanager = new DataAccess();
        }

        public override void execute(ReportRequest pRequest,DataTable pCustomerList,ReportServer obj)
        {

            try
            {
                m_form = obj;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Secondary Commission Calculation for {0} Started.",DateTime.Today.ToShortDateString()), TraceLevel.Info});
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Secondary Commission Calculation for {0} Started.", DateTime.Today.ToShortDateString()) });
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;

                dbmanager._ErrorText = new StringBuilder("");

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Secondary Commission Calculation per Order Execution for {0} Started.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Secondary Commission Calculation per Order Execution for {0} Started.", DateTime.Today.ToShortDateString()) });
                                
                int pvalue = 0;
                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });

                dbmanager.CreateParameters(1);
                dbmanager.AddParameter(0, "pdate", Utility._d(DateTime.Today), ParameterDirection.Input, DbType.Date);              
               
                dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "PKG_EOD.cal_secondary_com_for_orders");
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Secondary Commission Calculation per Order Execution Completed.", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Secondary Commission Calculation per Order Execution Completed." });

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Secondary Commission Summary Calculation on Customer Trades for {0} Started.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Secondary Commission Summary Calculation on Customer Trades for {0} Started.", DateTime.Today.ToShortDateString()) });

                pvalue = 0;
                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                dbmanager._ErrorText = new StringBuilder("");

                dbmanager.CreateParameters(1);
                dbmanager.AddParameter(0, "p_date", Utility._d(DateTime.Today), ParameterDirection.Input, DbType.Date);       
                dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "PKG_EOD.calc_customer_trade_summary");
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Secondary Commission Summary Calculation on Customer Trades Completed.", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Secondary Commission Summary Calculation on Customer Trades Completed." });

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Secondary Commission Calculation Completed.", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Secondary Commission Calculation Completed." });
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
