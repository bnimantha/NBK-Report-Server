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
using System.Diagnostics;

namespace Com.Isi.Servers.ReportServer
{
    public class AGMReportGenarator : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;

        DataAccess dbmanager;
        static DataTable dtKE30_AGM_DATA;
        static DataTable Customer_holding_data;
        private DataTable dummyDt = null;
        public static int hs = 0;
        private Int64 pke30_id = 0;
        private DateTime _ke30_date;
        private string _ke30_day;
        private string _ke30_name_of_kcc;
        private string _ke30_evenct_type;
        private string _ke30_held_on;
        private string _ke30_event_time;
        private string _ke30_agm_location;
        private string _ke30_share_holder_no;
        private string _ke30_symbol_short_desc;
        private string _KE30_DATE_MONTH;
        private string _ke30_symbol;
        string reportFullPath = string.Empty;

        DataRow cusRow;
        CrystalReport _cr;
        static ReportRequest pRequestT;
        string path;
        string saving;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }
        public AGMReportGenarator()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Order Confirmation Detailed Report Creation Started.", TraceLevel.Info });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                int pvalue = 0;
                pRequestT = pRequest;





                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\AGMReport.rpt"))
                {                   
                    addlist = "FAILED Creation of AGM Reports for  clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "AGMReport.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                }


                int i = 1;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of AGM  Reports for {0} Started.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of AGM Reports for {0}-{1}-{2} Started.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });

                dbmanager.CreateParameters(2);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "pke30_institute", obj._Institution, ParameterDirection.Input, DbType.Int64);

                dtKE30_AGM_DATA = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_ke30_agm_report.get_ke30_data");

               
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
                if ((dtKE30_AGM_DATA == null) || (dtKE30_AGM_DATA.Rows == null) || (dtKE30_AGM_DATA.Rows.Count == 0))
                {
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("AGM Reports were not created. Customers have not traded on {0}.", pRequestT.DateFrom.ToLongDateString()) });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("AGM Reports were not created. No one has traded on {0}-{1}-{2}.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }

                foreach (DataRow rowCusId in dtKE30_AGM_DATA.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });
                        if (pke30_id != Convert.ToInt64(rowCusId["ke30_id"]))
                        {
                            if (pke30_id != 0)
                            {
                                dbmanager.CreateParameters(3);
                                dbmanager.AddParameter(0, "pke30_id", pke30_id, ParameterDirection.Input, DbType.Int64);
                                dbmanager.AddParameter(1, "pke30_status_id", 27, ParameterDirection.Input, DbType.Int64);
                                dbmanager.AddParameter(2, "pke30_status_changed_by", "0", ParameterDirection.Input, DbType.String);
                                dummyDt = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_ke30_agm_report.ke30_setstatus");
                            }                          

                            dbmanager.CreateParameters(3);
                            dbmanager.AddParameter(0, "pke30_id", Convert.ToInt64(rowCusId["ke30_id"]), ParameterDirection.Input, DbType.Int64);
                            dbmanager.AddParameter(1, "pke30_status_id", 26, ParameterDirection.Input, DbType.Int64);
                            dbmanager.AddParameter(2, "pke30_status_changed_by", "0", ParameterDirection.Input, DbType.String);
                            dummyDt = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_ke30_agm_report.ke30_setstatus");

                            pke30_id = Convert.ToInt64(rowCusId["ke30_id"]);
                            _ke30_date = Convert.ToDateTime(rowCusId["ke30_date"]);
                            _ke30_day = Convert.ToString(rowCusId["ke30_day"]);
                            _ke30_name_of_kcc = Convert.ToString(rowCusId["ke30_name_of_kcc"]);
                            _ke30_evenct_type = Convert.ToString(rowCusId["ke30_event_type"]);
                            _ke30_held_on = Convert.ToString(rowCusId["ke30_held_on"]);
                            _ke30_event_time = Convert.ToString(rowCusId["ke30_event_time"]);
                            _ke30_agm_location = Convert.ToString(rowCusId["ke30_agm_location"]);
                            _ke30_share_holder_no = Convert.ToString(rowCusId["ke30_share_holder_no"]);
                            _ke30_symbol_short_desc = Convert.ToString(rowCusId["ke30_symbol_short_desc_ar"]);
                            _KE30_DATE_MONTH = Convert.ToString(rowCusId["KE30_DATE_MONTH"]);
                            _ke30_symbol = Convert.ToString(rowCusId["ke30_symbol"]);
                        }                    

                       
                        reportFullPath = string.Format("AGM_{0}_{1}{2}{3}{4}", Settings.USER_SELECTED_INSTITUTE_CODE , _ke30_symbol, pRequestT.DateFrom.Year.ToString("0000"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Day.ToString("00"));
                        this.ReportPath = reportFullPath;
                        reportFullPath = exportPath + "\\" + reportFullPath + "\\";
                        

                     if (!Directory.Exists(reportFullPath))
                             Directory.CreateDirectory(reportFullPath);                       

                        dbmanager.CreateParameters(3);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pke30_institute", obj._Institution, ParameterDirection.Input, DbType.Int64);
                        dbmanager.AddParameter(2, "pke30_symbol", rowCusId["ke30_symbol"].ToString(), ParameterDirection.Input, DbType.String);
                       

                        Customer_holding_data = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_ke30_agm_report.get_holding_data");

                        foreach (DataRow holdingData in Customer_holding_data.Rows)
                        {
                            string sd = holdingData["M01_C1_CUSTOMER_ID"].ToString();
                            dbmanager._ErrorText = new StringBuilder("");
                            path = string.Format("{0}\\{1}\\AGM{2}{3}.PDF", exportPath,
                                              this.ReportPath,
                                              holdingData["M01_C1_CUSTOMER_ID"],
                                             _ke30_symbol);
                            if (File.Exists(path))
                            {
                                //Report already generated.                            
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("AGM Report already Created for Customer: {0} -  Mubasher No: {1}", holdingData["custname"].ToString(), holdingData["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                                //m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Order Confirmation Report already Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                                pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                continue;
                            }

                            string[] para = new string[] { "Day" ,
                                "Date" ,
                                "NBKnameofKCC",
                                "CustomerNo",
                                "EventType",
                                "CompanyName",
                                "Time",
                                "PartOfTheDay" ,
                                "AGMLocation",
                                "ShareHolderNo",
                                "QTY" ,
                                "Month"};
                            string[] pval = new string[] { _ke30_day ,
                             Utility.ToRptSQLDate(_ke30_date)
                            ,_ke30_name_of_kcc,
                             holdingData["report_customer_no"].ToString(),
                             _ke30_evenct_type,
                             _ke30_symbol_short_desc ,
                             _ke30_event_time,
                             _ke30_held_on,
                              _ke30_agm_location,
                              _ke30_share_holder_no,
                              holdingData["t04_net_holdings"].ToString(),
                              _KE30_DATE_MONTH
                            };

                            if (m_EventStop.WaitOne(0, true))
                            {
                                m_EventStopped.Set();
                                return;
                            }
                            _cr = new CrystalReport();
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                            bool lCreated = _cr.ExportReport("AGMReport.rpt", Customer_holding_data, para, pval, path, false);
                            //Added as a solution for 'Communication Channel Not Created' Exception.
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });
                            string process = "Processing AGM Report file " + i.ToString() +
                                           " of " + Customer_holding_data.Rows.Count.ToString();
                            m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                            saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                            m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                            pvalue = Convert.ToInt32(i * (100.0 / Customer_holding_data.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue }                                );


                            if (lCreated)
                            {
                                addlist = string.Format("Created TCD{0}.PDF to Customer: {2} - Mubasher No: {1}", holdingData["M01_C1_CUSTOMER_ID"].ToString(), holdingData["M01_C1_CUSTOMER_ID"].ToString(), holdingData["custname"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("AGM Report Created for Customer: {0} - Mubasher No: {1}", holdingData["custname"].ToString(), holdingData["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                                i++;
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                addlist = string.Format("FAILED Creation of TCD{0}.PDF to Customer: {2} - Login: {1}", holdingData["M01_C1_CUSTOMER_ID"].ToString(), rowCusId[1].ToString(), holdingData["custname"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of TCD{0}.PDF for Customer: {1} - Mubasher No: {2}", holdingData["M01_C1_CUSTOMER_ID"].ToString(), holdingData["custname"].ToString(), holdingData["M01_C1_CUSTOMER_ID"].ToString()) });
                            }
                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                        }



                    }
                    catch (Exception exx)
                    {
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });
                        m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });

                    }
                    finally
                    {
                        i++;
                    }
                }

                dbmanager.CreateParameters(3);
                dbmanager.AddParameter(0, "pke30_id", pke30_id, ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(1, "pke30_status_id", 27, ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(2, "pke30_status_changed_by", "0", ParameterDirection.Input, DbType.String);
                Customer_holding_data = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_ke30_agm_report.ke30_setstatus");

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Order Confirmation Detailed Reports for {0} Over.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Order Confirmation Detailed Reports for {0}-{1}-{2} Over.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });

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
