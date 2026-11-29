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
    public class OrderConfirmation_By_AvgPrice : AbstractReportJob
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
        public OrderConfirmation_By_AvgPrice()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Order Confirmation By Average Price Report Creation Started.", TraceLevel.Info });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                int pvalue = 0;

                bool rptMgt = true;
                bool rptPerTrade = true;
                string rptName, spName;

                DataSetHelper dsHelper = new DataSetHelper();

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Order_Confirmation_Management_Fee_AVGP.rpt"))
                {
                    //Order_Confirmation_Per_Trade_MEFBC.rpt
                    addlist = "FAILED Creation of Order Confiramtion By Avg. Price Reports for Management fee basis clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Order_Confirmation_Management_Fee_AVGP.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    rptMgt = false;
                }
                if (!File.Exists(lRPTpath + "\\Order_Confirmation_Per_Trade_AVGP.rpt"))
                {
                    //Order_Confirmation_Per_Trade_MEFBC.rpt
                    addlist = "FAILED Creation of Order Confiramtion By Avg. Price Reports for Per Trade basis clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Order_Confirmation_Per_Trade_AVGP.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    rptPerTrade = false;
                }
                if (!rptMgt && !rptPerTrade)
                {
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                int i = 1;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Order Confirmation By Avg. Price Reports for {0} Started.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Order Confirmation By Avg. Price Reports for {0}-{1}-{2} Started.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });


                #region Report Data
                dbmanager.CreateParameters(4);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "ptradedate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                dbmanager.AddParameter(2, "psignuploc", obj._Branch.ToString(), ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(3, "pinstitution", obj._Institution, ParameterDirection.Input, DbType.Int64);

                m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { "Loading data from the database..." });
                DataTable dtData = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.kwt_order_conf_avgp_mena_data");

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
                if ((dtData == null) || (dtData.Rows == null) || (dtData.Rows.Count == 0))
                {
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Order Confirmation Reports were not created. Customers have not traded during {0}.", pRequestT.DateFrom.ToLongDateString()) });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Order Confirmation Reports were not created. No one has traded during {0}-{1}-{2}.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;

                }
                #endregion

                _ValidCustomerList = dsHelper.SelectDistinct("custlist", dtData, "M01_CUSTOMER_ID");

                string[] para = new string[] { "pTradeDate",
                                               "pTradeDateTo",
                                               "pCustName",
                                               "pCustNo",
                                               "pSysDateFormat",
                                               "pSysDateTimeFormat"
                                               };
                string[] pval = new string[] { Utility.ToRptSQLDate(pRequestT.DateFrom),
                                               Utility.ToRptSQLDate(pRequestT.DateFrom),
                                               "",
                                               "",
                                               Settings.SYS_DATE_FORMAT,
                                               Settings.SYS_DATE_TIME_FORMAT
                                               };

                foreach (DataRow rowCusId in _ValidCustomerList.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        DataTable dtOrderConfirmation = dsHelper.DataTableSelect(dtData, string.Format("m01_customer_id = {0}", rowCusId["m01_customer_id"].ToString()));

                        if ((dtOrderConfirmation == null) || (dtOrderConfirmation.Rows.Count == 0))
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Order Confirmation By Average Price Report not Created for Customer: {0}", rowCusId["m01_customer_id"].ToString()) });
                            pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }

                        DataRow custdata = dtOrderConfirmation.Rows[0];
                        
                        path = string.Format("{0}\\{1}\\OCAP{2}.PDF", exportPath,
                                          this.ReportPath,
                                          custdata["M01_C1_CUSTOMER_ID"]);
                        if (File.Exists(path))
                        {
                            //Report already generated.
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Order Confirmation By Average Price Report already Created for Customer: {0} - Login: {1} - Mubasher No: {2}", custdata["CustName"].ToString(), custdata["M01_LOGIN_ID"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                            pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }
                        //Get Order Confirmation Details for the Customer
                        if ((custdata["M01_CHARGE_TYPE"] != null) && (custdata["M01_CHARGE_TYPE"].ToString().Trim().Equals("1")))
                        {
                            if (!rptMgt)
                            {
                                pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                continue;
                            }
                            rptName = "Order_Confirmation_Management_Fee_AVGP.rpt";
                        }
                        else
                        {
                            if (!rptPerTrade)
                            {
                                pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                continue;
                            }
                            rptName = "Order_Confirmation_Per_Trade_AVGP.rpt";
                        }

                        pval[2] = custdata["custname"].ToString();
                        pval[3] = custdata["m01_c1_customer_id"].ToString();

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

                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { string.Format("Processing Order Confirmation By Avg. Price Report file {0} of {1}", i.ToString(), _ValidCustomerList.Rows.Count.ToString()) });
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { string.Format("Saving to {0}\\{1}", exportPath, this.ReportPath) });
                        pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                        if (lCreated)
                        {
                            addlist = string.Format("Created OCAP{0}.PDF to Customer: {2} - Login: {1}", custdata["M01_C1_CUSTOMER_ID"].ToString(), custdata["m01_login_id"].ToString(), custdata["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Order Confirmation By Avg. Price Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", custdata["CustName"].ToString(), custdata["M01_LOGIN_ID"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                        }
                        else
                        {
                            if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                            addlist = string.Format("FAILED Creation of OCAP{0}.PDF to Customer: {2} - Login: {1}", custdata["M01_C1_CUSTOMER_ID"].ToString(), custdata["m01_login_id"].ToString(), custdata["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of OCAP{0}.PDF for Customer: {1} - Login: {0} - Mubasher No: {2}", custdata["M01_C1_CUSTOMER_ID"].ToString(), custdata["CustName"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()) });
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Order Confirmation By Avg. Price Reports for {0} Over.", pRequestT.DateFrom.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Order Confirmation By Avg. Price Reports for {0}-{1}-{2} Over.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });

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

