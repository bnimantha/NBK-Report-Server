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
    public class Order_Confirmation_FD_Custodian : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;

        DataAccess dbmanager;
        static DataTable _ValidCustomerList;
        public static int hs = 0;
        DataRow cusRow;
        CrystalReport _cr;
        static ReportRequest pRequestT;
        string path;
        string saving;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }
        public Order_Confirmation_FD_Custodian()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] {"Order Confirmation Custodian Report for Type 5 Non-Omnibus Clients started. Creation Started.", TraceLevel.Info});
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                int pvalue = 0;
                DataRow[] _validCustomers=null;
                

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Order_Confirmation_Type5_Custodian_MEFBC.rpt"))
                {                   
                    addlist = "FAILED Creation of Order Confirmation Custodian Reports for Type 5 Non-Omnibus Clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Order_Confirmation_Type5_Custodian_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });                    
                } 
               
                int i = 1;

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Order Confirmation Custodian Report for {0} Started.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Order Confirmation Custodian Report for {0}-{1}-{2} Started.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });

                dbmanager.CreateParameters(4);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "ptradedate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                dbmanager.AddParameter(2, "psignuploc", obj._Branch.ToString(), ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(3, "pinstitution", obj._Institution, ParameterDirection.Input, DbType.Int64);

                _ValidCustomerList = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "KWT_REPORTS_PKG.kwt_get_cust_list_order_conf_d");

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
                if (_ValidCustomerList != null && _ValidCustomerList.Rows.Count > 0)
                {
                  _validCustomers = _ValidCustomerList.Select("M01_CHARGE_TYPE = 7");
                }

                if ((_validCustomers == null) || (_validCustomers.Length == 0))
                {
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Order Confirmation Custodian Reports were not created. Type 5 Customers have not traded on {0}.", pRequestT.DateFrom.ToLongDateString()) });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Order Confirmation Custodian Reports were not created. Type 5 Customers have not traded on {0}-{1}-{2}.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }

                foreach (DataRow rowCusId in _validCustomers)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        dbmanager._ErrorText = new StringBuilder("");
                        path = string.Format("{0}\\{1}\\TCC{2}.PDF", exportPath,
                                          this.ReportPath,
                                          rowCusId["M01_C1_CUSTOMER_ID"]);
                        if (File.Exists(path))
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Order Confirmation Custodian Report already Created for Customer: {0} - Mubasher No: {1}", rowCusId["customer"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                            pvalue = Convert.ToInt32(i * (100.0 / _validCustomers.Length));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        } 

                        dbmanager.CreateParameters(3);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "ptradedate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(2, "pcustomerid", Utility.Get_Int(rowCusId["m01_customer_id"]), ParameterDirection.Input, DbType.Int32);

                        DataTable dtOrderConfirmation = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "KWT_REPORTS_PKG.kwt_fd_order_confirmation_d");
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
                        if (dtOrderConfirmation == null) continue; 
                      
                        string[] para = new string[] { "pTradeDate",
                                                       "pClientName",
                                                       "pSysDateFormat",
                                                       "pSysDateTimeFormat"
                                                     };
                        string[] pval = new string[] { Utility.ToRptSQLDate(pRequestT.DateFrom),                                             
                                                       rowCusId["customer"].ToString(),
                                                       Settings.SYS_DATE_FORMAT,
                                                       Settings.SYS_DATE_TIME_FORMAT
                                                     };

                        if (m_EventStop.WaitOne(0, true))
                        {
                            m_EventStopped.Set();
                            return;
                        }
                        _cr = new CrystalReport();
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });

                        bool lCreated = _cr.ExportReport("Order_Confirmation_Type5_Custodian_MEFBC.rpt", dtOrderConfirmation, para, pval, path, false);
                        //Added as a solution for 'Communication Channel Not Created' Exception.
                        if (!lCreated)
                            lCreated = _cr.ExportReport("Order_Confirmation_Type5_Custodian_MEFBC.rpt", dtOrderConfirmation, para, pval, path, false);
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });

                        string process = "Processing Order Confirmation Report file " + i.ToString() +
                                       " of " + _ValidCustomerList.Rows.Count.ToString();
                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                        saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                        pvalue = Convert.ToInt32(i * (100.0 / _validCustomers.Length));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                        if (lCreated)
                        {
                            addlist = string.Format("Created TCC{0}.PDF to Customer: {2} - Mubasher No: {1}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["customer"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Order Confirmation Custodian Report Created for Customer: {0} - Mubasher No: {1}", rowCusId["customer"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                        }
                        else
                        {
                            if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                            addlist = string.Format("FAILED Creation of TCC{0}.PDF to Customer: {2} - Mubasher No: {1}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["customer"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of TCC{0}.PDF for Customer: {1} - Mubasher No: {2}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["customer"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                        }
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });

                    }
                    catch (Exception exx)
                    {
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] {string.Format("Exception Occured! - {0}", exx.Message) });
                        m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });

                    }
                    finally
                    {
                        i++;
                    }
                }
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Order Confirmation Custodian Reports for {0} Over.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Order Confirmation Custodian Reports for {0}-{1}-{2} Over.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });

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


