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
    public class PortfolioOrderConfirmation_Exchange : AbstractReportJob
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
        public PortfolioOrderConfirmation_Exchange()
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
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                int pvalue = 0;

                bool rptMgt = true;
                bool rptPerTrade = true;
                string rptName;

                DataSetHelper dsHelper = new DataSetHelper();

                if (string.IsNullOrEmpty(Filter))
                {
                    addlist = "FAILED Creation of Order Confiramtion Reports for Exchange. Exchange is not mentioned in the Config file.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Exchange is not given in the Config file." });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Order Confirmation Report Creation for Exchange {0} Started.", Filter), TraceLevel.Info });

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\PF_Order_Confirmation_Mgt_Fee_NBK.rpt"))
                {
                    addlist = "FAILED Creation of Order Confiramtion Reports for Management fee basis clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Order_Confirmation_Mgt_Fee_NBK.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    rptMgt = false;
                }
                if (!File.Exists(lRPTpath + "\\PF_Order_Confirmation_Per_Trade_NBK.rpt"))
                {
                    addlist = "FAILED Creation of Order Confiramtion Reports for Per Trade basis clients. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Order_Confirmation_Per_Trade_NBK.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    rptPerTrade = false;
                }
                if (!rptMgt && !rptPerTrade)
                {
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                int i = 1;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Order Confirmation Reports - {1} for {0} Started.", pRequestT.DateFrom.ToShortDateString(), Filter), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Order Confirmation Reports - {3} for {0}-{1}-{2} Started.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000"), Filter) });

                string sql = string.Format("SELECT * FROM M01_CUSTOMER_ACCOUNTS_V_M313 WHERE U05_BRANCH_ID = {1} AND M01_SIGNUP_LOCATION = {0} and cust_status <> 8 and m313_sub_portfolio_no IS NOT NULL ORDER BY m01_login_id DESC", obj._Branch.ToString(), obj._Institution);
                dbmanager.CreateParameters(0);
                DataTable mainSubCustomer = dbmanager.ExecuteDataTable(CommandType.Text, sql);
                DataTable pCustomerListCopy = mainSubCustomer.DefaultView.ToTable(true, "m01_customer_id", "m01_c1_customer_id", "m01_login_id", "m01_c1_pobox", "m01_c1_city", "m01_c1_zip", "m313_sub_portfolio_no", "m30_country_name", "M01_CHARGE_TYPE", "custname");

                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    if (!string.IsNullOrEmpty(rowCusId["m313_sub_portfolio_no"].ToString()))
                    {
                        string sds = rowCusId["m313_sub_portfolio_no"].ToString();

                        if (sds == "N1F-0502")
                        {

                        }

                        dbmanager.CreateParameters(6);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "ptradedate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(2, "psignuploc", obj._Branch.ToString(), ParameterDirection.Input, DbType.Int64);
                        dbmanager.AddParameter(3, "pinstitution", obj._Institution, ParameterDirection.Input, DbType.Int64);
                        dbmanager.AddParameter(4, "pexchange", this.Filter, ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(5, "pm313_sub_portfolio_no", rowCusId["m313_sub_portfolio_no"].ToString(), ParameterDirection.Input, DbType.String);
                        DataTable dtOrderConfirmation = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.p_kwt_order_conf_mena_exchange");

                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { "Loading data from the database..." });
                        

                        //if ((dtData == null) || (dtData.Rows == null) || (dtData.Rows.Count == 0))
                        //{
                        //    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Order Confirmation Reports for exchange {1} were not created. Customers have not traded during {0}.", pRequestT.DateFrom.ToLongDateString(), Filter) });
                        //    m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Order Confirmation Reports for exchange {3} were not created. No one has traded during {0}-{1}-{2}.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000"), Filter) });
                        //    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                        //    return;
                        //}

                        try
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "-----------------------------------------------------------------------------------------------------------------------------", TraceLevel.Verbose });
                         
                            if ((dtOrderConfirmation == null) || (dtOrderConfirmation.Rows.Count == 0))
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Order Confirmation Report for exchange {1} not Created for Customer: {0}", rowCusId["m01_customer_id"].ToString(), Filter) });
                                pvalue = Convert.ToInt32(i * (100.0 / pCustomerListCopy.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                continue;
                            }
                          
                            path = string.Format("{0}\\{1}\\OC_{3}_SUB_{2}_{4}.PDF", exportPath,
                                          this.ReportPath,
                                          rowCusId["m01_c1_customer_id"].ToString(),
                                          this.Filter,
                                          rowCusId["m313_sub_portfolio_no"]);

                            if (File.Exists(path))
                            {
                                //Report already generated.
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Order Confirmation Report - {3} already Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString(), Filter), TraceLevel.Info });
                                pvalue = Convert.ToInt32(i * (100.0 / pCustomerListCopy.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                continue;
                            }

                            if ((rowCusId["M01_CHARGE_TYPE"] != null) && (rowCusId["M01_CHARGE_TYPE"].ToString().Trim().Equals("1")))
                            {
                                if (!rptMgt)
                                {
                                    pvalue = Convert.ToInt32(i * (100.0 / pCustomerListCopy.Rows.Count));
                                    m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                    continue;
                                }
                                rptName = "PF_Order_Confirmation_Mgt_Fee_NBK.rpt";
                            }
                            else
                            {
                                if (!rptPerTrade)
                                {
                                    pvalue = Convert.ToInt32(i * (100.0 / pCustomerListCopy.Rows.Count));
                                    m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                    continue;
                                }
                                rptName = "PF_Order_Confirmation_Per_Trade_NBK.rpt";
                            }
                            m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { "Loading data from the database..." });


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

                            string order_id_temp = string.Empty;
                            string order_id = string.Empty;
                            foreach (DataRow order in dtOrderConfirmation.Rows)
                            {
                                order_id_temp = string.Concat(order["T01_ORDERNO"].ToString(), ",");
                                order_id = string.Concat(order_id, order_id_temp);
                            }
                            order_id = order_id.Remove(order_id.Length - 1);

                            string  sd = Utility._d(pRequestT.DateFrom);

                            string execute_orders = string.Format("SELECT  t11_clordid,m77_symbol_code,m77_short_description_en,t11_side_desc,t11_currency,t11_filled_volume, (t11_datetime + 3/24 ) as t11_datetime ,t11_price " +
                                                                  " FROM vw_dc_executed_orders WHERE T11_ORDERNO IN ({0}) and t11_datetime BETWEEN TO_DATE ('{1}') AND TO_DATE ('{1}') + .99999  order by t11_datetime", order_id, Utility._d(pRequestT.DateFrom));
                            dbmanager.CreateParameters(0);
                            DataTable ExecuteOrders = dbmanager.ExecuteDataTable(CommandType.Text, execute_orders);

                            Hashtable ht = new Hashtable();
                            ht.Add("ExecutionDetails", ExecuteOrders);

                            string[] para = new string[] { "pTradeDate",
                                               "pTradeDateTo",
                                               "pCustName",
                                               "pCustNo",
                                               "pSysDateFormat",
                                               "pSysDateTimeFormat",
                                               "pm313_sub_portfolio_no"
                                               };
                            string[] pval = new string[] { Utility.ToRptSQLDate(pRequestT.DateFrom),
                                               Utility.ToRptSQLDate(pRequestT.DateFrom),
                                               rowCusId["CUSTNAME"].ToString(),
                                               rowCusId["M01_C1_CUSTOMER_ID"].ToString(),
                                               Settings.SYS_DATE_FORMAT,
                                               Settings.SYS_DATE_TIME_FORMAT,
                                               rowCusId["m313_sub_portfolio_no"].ToString()
                                               };

                            if (m_EventStop.WaitOne(0, true))
                            {
                                m_EventStopped.Set();
                                return;
                            }
                            _cr = new CrystalReport();
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                            bool lCreated = _cr.ExportReport(rptName, dtOrderConfirmation, para, pval, path, false, ht);
                            //Added as a solution for 'Communication Channel Not Created' Exception.
                            if (!lCreated)
                                lCreated = _cr.ExportReport(rptName, dtOrderConfirmation, para, pval, path, false, ht);


                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });
                            m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { string.Format("Processing Order Confirmation Report - {2} file {0} of {1}", i.ToString(), pCustomerListCopy.Rows.Count.ToString(), Filter) });
                            m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { string.Format("Saving to {0}\\{1}", exportPath, this.ReportPath) });
                            pvalue = Convert.ToInt32(i * (100.0 / pCustomerListCopy.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            if (lCreated)
                            {
                                addlist = string.Format("Created OC_{3}_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString(), Filter);
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Order Confirmation Report - {3} Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString(), Filter), TraceLevel.Info });
                                if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { _cr._InfoText.ToString(), TraceLevel.Info });
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                addlist = string.Format("FAILED Creation of OC_{3}_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString(), Filter);
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of OC_{3}_{0}.PDF for Customer: {1} - Login: {0} - Mubasher No: {2}", rowCusId["M01_C1_CUSTOMER_ID"].ToString(), rowCusId["CustName"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString(), Filter) });
                            }
                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });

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
                }
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Order Confirmation Reports - {1} for {0} Over.", pRequestT.DateFrom.ToShortDateString(), Filter), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Order Confirmation Reports - {3} for {0}-{1}-{2} Over.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000"), Filter) });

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

