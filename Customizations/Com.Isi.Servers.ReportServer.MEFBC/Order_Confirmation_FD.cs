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
    public class Order_Confirmation_FD : AbstractReportJob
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
        public Order_Confirmation_FD()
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

                bool rptType1 = true;
                bool rptType2 = true;
                bool rptType3 = true;
                bool rptType4 = true;
                bool rptType5 = true;


                string rptName="", spName="";

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Order_Confirmation_Type14_Detailed_MEFBC.rpt"))
                {
                    //Order_Confirmation_Type134_Detailed_NBK.rpt
                    addlist = "FAILED Creation of Order Confirmation Detailed Reports for Type 1 & Type 4 basis clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Order_Confirmation_Type14_Detailed_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    rptType1 = false;
                    rptType4 = false;
                }
                if (!File.Exists(lRPTpath + "\\Order_Confirmation_Type3_Detailed_MEFBC.rpt"))
                {
                    //Order_Confirmation_Type134_Detailed_NBK.rpt
                    addlist = "FAILED Creation of Order Confirmation Detailed Reports for Type 1,Type 2,Type 3 basis clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Order_Confirmation_Type3_Detailed_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    rptType3 = false;
                }

                if (!File.Exists(lRPTpath + "\\Order_Confirmation_Type5_Detailed_MEFBC.rpt"))
                {
                    //Order_Confirmation_Type134_Detailed_NBK.rpt
                    addlist = "FAILED Creation of Order Confirmation Detailed Reports for Type 5 Clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Order_Confirmation_Type5_Detailed_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    rptType5 = false;
                }

                if (!File.Exists(lRPTpath + "\\Order_Confirmation_Type2_Detailed_MEFBC.rpt"))
                {
                    //Order_Confirmation_Type2_Detailed_MEFBC.rpt
                    addlist = "FAILED Creation of Order Confirmation Detailed Reports for Type 2 Clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Order_Confirmation_Type2_Detailed_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    rptType2 = false;
                }

                if (!rptType1 && !rptType3 && !rptType4 && !rptType5 && !rptType2)
                {
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                int i = 1;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Order Confirmation Detailed Reports for {0} Started.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Order Confirmation Detailed Reports for {0}-{1}-{2} Started.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });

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
                if ((_ValidCustomerList == null) || (_ValidCustomerList.Rows == null) || (_ValidCustomerList.Rows.Count == 0))
                {
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Order Confirmation Detailed Reports were not created. Customers have not traded on {0}.", pRequestT.DateFrom.ToLongDateString()) });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Order Confirmation Detailed Reports were not created. No one has traded on {0}-{1}-{2}.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }

                foreach (DataRow rowCusId in _ValidCustomerList.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        dbmanager._ErrorText = new StringBuilder("");
                        path = string.Format("{0}\\{1}\\TCD{2}.PDF", exportPath,
                                          this.ReportPath,
                                          rowCusId["M01_C1_CUSTOMER_ID"]);
                        if (File.Exists(path))
                        {
                            //Report already generated.
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Order Confirmation Detailed Report already Created for Customer: {0} -  Mubasher No: {1}", rowCusId["customer"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                            //m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Order Confirmation Report already Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                            pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }
                        //Get Order Confirmation Details for the Customer
                        if ((rowCusId["M01_CHARGE_TYPE"] != null) && (rowCusId["M01_CHARGE_TYPE"].ToString().Trim().Equals("3") || rowCusId["M01_CHARGE_TYPE"].ToString().Trim().Equals("6")))
                        {
                            if (rptType1 || rptType4)
                            {
                                pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                               // continue;
                            }
                            rptName = "Order_Confirmation_Type14_Detailed_MEFBC.rpt";
                            spName = "KWT_REPORTS_PKG.kwt_fd_order_confirmation_d"; 
                        }
                        if ((rowCusId["M01_CHARGE_TYPE"] != null) &&  rowCusId["M01_CHARGE_TYPE"].ToString().Trim().Equals("5") )
                        {
                            if ( rptType3 )
                            {
                                pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                // continue;
                            }
                            rptName = "Order_Confirmation_Type3_Detailed_MEFBC.rpt";
                            spName = "KWT_REPORTS_PKG.kwt_fd_order_confirmation_d"; 
                        }

                        if ((rowCusId["M01_CHARGE_TYPE"] != null) && rowCusId["M01_CHARGE_TYPE"].ToString().Trim().Equals("7"))
                        {
                            if (rptType5)
                            {
                                pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                // continue;
                            }
                            rptName = "Order_Confirmation_Type5_Detailed_MEFBC.rpt";
                            spName = "KWT_REPORTS_PKG.kwt_fd_order_conf_d_type_5";
                        }

                        if ((rowCusId["M01_CHARGE_TYPE"] != null) && rowCusId["M01_CHARGE_TYPE"].ToString().Trim().Equals("4"))
                        {
                            if (rptType2)
                            {
                                pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                // continue;
                            }
                            rptName = "Order_Confirmation_Type2_Detailed_MEFBC.rpt";
                            spName = "KWT_REPORTS_PKG.kwt_fd_order_conf_d_type_5";
                        }


                        dbmanager.CreateParameters(3);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "ptradedate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(2, "pcustomerid", Utility.Get_Int(rowCusId["m01_customer_id"]), ParameterDirection.Input, DbType.Int32);
                        
                        DataTable dtOrderConfirmation = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, spName);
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

                        if(dtOrderConfirmation.Rows.Count == 0)
                        {
                            pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }

                        int type = Convert.ToInt32(rowCusId["M01_CHARGE_TYPE"].ToString().Trim()) - 2;
                        string[] para = new string[] { "pTradeDate",
                                                       "pClientName",
                                                       "pCustomerType",
                                                       "pSysDateFormat",
                                                       "pSysDateTimeFormat"
                                                     };
                        string[] pval = new string[] { Utility.ToRptSQLDate(pRequestT.DateFrom),                                             
                                                       rowCusId["customer"].ToString(),
                                                       string.Format("T{0}",type.ToString()),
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
                        bool lCreated = _cr.ExportReport(rptName, dtOrderConfirmation, para, pval, path, false);
                        //Added as a solution for 'Communication Channel Not Created' Exception.
                        if (!lCreated)
                            lCreated = _cr.ExportReport(rptName, dtOrderConfirmation, para, pval, path, false);
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });
                        string process = "Processing Order Confirmation Report file " + i.ToString() +
                                       " of " + _ValidCustomerList.Rows.Count.ToString();
                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                        saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                        pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                        if (lCreated)
                        {
                            addlist = string.Format("Created TCD{0}.PDF to Customer: {2} - Mubasher No: {1}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["customer"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Order Confirmation Detailed Report Created for Customer: {0} - Mubasher No: {1}", rowCusId["customer"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                        }
                        else
                        {
                            if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                            addlist = string.Format("FAILED Creation of TCD{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId[1].ToString(), rowCusId["customer"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of TCD{0}.PDF for Customer: {1} - Mubasher No: {2}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["customer"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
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

