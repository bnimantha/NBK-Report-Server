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
    class ConsolidatedReport : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;
        DataAccess dbmanager;
        static DataTable pCustomerListCopy;
        public static int cs = 0;
        DataRow cusRow;
        DataTable dtTradingSummary;
        DataTable dtCustomerList;
        DataRow drCash;
        CrystalReport _cr;
        static ReportRequest pRequestT;
        string path;
        string pathAR;
        string saving;
        protected string cashStatementProcedure = "REPORT_SERVER_CONSILDATED_PKG.cash_statement_kt";

        public override void execute(ReportRequest pRequest, ReportServer obj, int j) { cs = j; }
        public ConsolidatedReport()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Cash Statement Report Creation Started.", TraceLevel.Info });
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;
                int pvalue = 0;

                string rptName = string.Format("Consolidated_Report_{0}.rpt", Settings.USER_SELECTED_INSTITUTE_CODE);
                string altRptName = "Consolidated_Report.rpt";
                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(string.Format("{0}\\{1}", lRPTpath, rptName)))
                {
                    if (File.Exists(string.Format("{0}\\{1}", lRPTpath, altRptName)))
                    {
                        rptName = altRptName;
                    }
                    else
                    {
                        addlist = "FAILED Creation of Cash Statement Reports. Report Template Not Found.";
                        m_form.Invoke(m_form.m_Delegatelog, new object[] { rptName + " file not found." });
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                        m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                        return;
                    }
                }

                dbmanager.CreateParameters(3);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "pinstitution_id", Settings.USER_SELECTED_INSTITUTE.ToString(), ParameterDirection.Input, DbType.Int32);
                dbmanager.AddParameter(2, "psignup_location", Settings.USER_SELECTED_SIGNUP_LOCATION.ToString(), ParameterDirection.Input, DbType.Int32);

                dtCustomerList = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "report_server_consildated_pkg.sp_get_all_customers");

                int i = 1;
                ArrayList processedCashAccounts = new ArrayList();
                foreach (DataRow rowCusId in dtCustomerList.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        if (processedCashAccounts.Contains(rowCusId["m01_customer_id"].ToString()))
                        {
                            pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }

                        dbmanager._ErrorText = new StringBuilder("");
                        path = string.Format("{0}\\{1}\\CR_{2}.PDF", exportPath,
                        this.ReportPath,
                        rowCusId["M01_LOGIN_ID"]);
                        pathAR = string.Format("{0}\\{1}_AR\\CR_{2}.PDF", exportPath,
                        this.ReportPath,
                        rowCusId["M01_LOGIN_ID"]);

                        string pNIN = rowCusId["M01_C1_NIN"].ToString();
                        dbmanager.CreateParameters(4);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pcustomer_id", rowCusId["m01_customer_id"].ToString(), ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(2, "pD1", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(3, "pD2", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);


                        dtTradingSummary = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "report_server_consildated_pkg.sp_trading_summary_details");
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

                        dbmanager.CreateParameters(4);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pcustomer_id", rowCusId["m01_customer_id"].ToString(), ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(2, "pD1", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(3, "pD2", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);

                        DataTable dtAccountSummary = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "report_server_consildated_pkg.sp_activity_summary_details");

                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder();
                        }
                        if (dbmanager._VerboseText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                            dbmanager._VerboseText = new StringBuilder();
                        }

                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Cash Account Summary Download Over", TraceLevel.Info });



                        dbmanager.CreateParameters(2);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pm01_customer_id", rowCusId["m01_customer_id"].ToString(), ParameterDirection.Input, DbType.String);

                        DataTable dtAllocationByGeographicalFocus = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "report_server_consildated_pkg.sp_allocation_by_geo_focus");

                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder();
                        }
                        if (dbmanager._VerboseText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                            dbmanager._VerboseText = new StringBuilder();
                        }

                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Cash Account Summary Download Over", TraceLevel.Info });








                        dbmanager.CreateParameters(2);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pm01_customer_id", rowCusId["m01_customer_id"].ToString(), ParameterDirection.Input, DbType.String);

                        DataTable dtHoldingSummaryReport = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "report_server_consildated_pkg.sp_holdingsummarydetails");

                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder();
                        }
                        if (dbmanager._VerboseText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                            dbmanager._VerboseText = new StringBuilder();
                        }

                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Cash Account Summary Download Over", TraceLevel.Info });








                        //-------------------------Cash Statment Start --------------------------//

                        dbmanager.CreateParameters(2);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pm01_customer_id", rowCusId["m01_customer_id"].ToString(), ParameterDirection.Input, DbType.String);

                        DataTable dtCashSummaryReport = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "report_server_consildated_pkg.sp_cashsummarydetails");

                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder();
                        }
                        if (dbmanager._VerboseText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                            dbmanager._VerboseText = new StringBuilder();
                        }

                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Cash Account Summary Download Over", TraceLevel.Info });


                        //-------------------------Cash Statment End  --------------------------//


                        //-------------------------Portfolio Evaluation  Start --------------------------//

                        dbmanager.CreateParameters(3);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pcustomer_id", rowCusId["M01_CUSTOMER_ID"].ToString(), ParameterDirection.Input, DbType.Int32);
                        dbmanager.AddParameter(2, "pcurrency", "KWD", ParameterDirection.Input, DbType.String);

                        DataTable dtCashAcSummary = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_portfolio_eval_rpt.sp_get_cash_ac_summ");

                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder();
                        }
                        if (dbmanager._VerboseText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                            dbmanager._VerboseText = new StringBuilder();
                        }

                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Cash Account Summary Download Over", TraceLevel.Info });


                        //Portfolio Details
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Customer ({0}) Portfolio Details Download Started.", rowCusId["M01_C1_CUSTOMER_ID"]), TraceLevel.Info });


                        dbmanager.CreateParameters(3);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pcustomer_id", rowCusId["M01_CUSTOMER_ID"].ToString(), ParameterDirection.Input, DbType.Int32);
                        dbmanager.AddParameter(2, "pcurrency", "KWD", ParameterDirection.Input, DbType.String);

                        DataTable dtPortfolioDetails = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_portfolio_eval_rpt.sp_get_portfolio_data");

                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder();
                        }
                        if (dbmanager._VerboseText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                            dbmanager._VerboseText = new StringBuilder();
                        }

                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Portfolio Details Download Over", TraceLevel.Info });


                        if (dtCashAcSummary != null && dtPortfolioDetails != null)
                        {
                            //Calculate Total Cash in UPD
                            double totCash = 0d;
                            double totPortValue = 0d;
                            double unUtilizedMargin = 0d;
                            double netPortValue = 0d;

                            foreach (DataRow ddr in dtCashAcSummary.Rows)
                            {
                                if (!string.IsNullOrEmpty(ddr["current_balance_upc"].ToString()))
                                    totCash += double.Parse(ddr["current_balance_upc"].ToString());

                                if (!string.IsNullOrEmpty(ddr["total_portfolio_value"].ToString()))
                                    totPortValue += double.Parse(ddr["total_portfolio_value"].ToString());

                                if (!string.IsNullOrEmpty(ddr["unutilized_margin"].ToString()))
                                    unUtilizedMargin += double.Parse(ddr["unutilized_margin"].ToString());

                                if (!string.IsNullOrEmpty(ddr["net_portfolio_value"].ToString()))
                                    netPortValue += double.Parse(ddr["net_portfolio_value"].ToString());
                            }

                            //Calculate Total Portfolio Value in UPD
                            double totPort = 0d;
                            foreach (DataRow ddr in dtPortfolioDetails.Rows)
                            {
                                if (!string.IsNullOrEmpty(ddr["market_value_upc"].ToString()))
                                    totPort += double.Parse(ddr["market_value_upc"].ToString());
                            }


                            //-------------------------Portfolio Evaluation  End  --------------------------//

                            //----------------------- Cleint Activity Report -----------------------------//


                            dbmanager.CreateParameters(4);
                            dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                            dbmanager.AddParameter(1, "p_customer_id", rowCusId["m01_customer_id"].ToString(), ParameterDirection.Input, DbType.String);
                            dbmanager.AddParameter(2, "p_from_date", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                            dbmanager.AddParameter(3, "p_to_date", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);
                            DataTable dtCustomerActivityReport = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "report_server_consildated_pkg.sp_cliant_activity_report");

                            string asa = rowCusId["m01_customer_id"].ToString();

                            if (dbmanager._ErrorText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                                dbmanager._ErrorText = new StringBuilder();
                            }
                            if (dbmanager._VerboseText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                                dbmanager._VerboseText = new StringBuilder();
                            }

                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Cash Account Summary Download Over", TraceLevel.Info });


                            //------------------ End of Cleint Activity Report -----------------------------//





                            DataTable dt = dtCashAcSummary.Copy();

                            
                             
                             
                            Hashtable htPortfolioDet = new Hashtable();

                            
                             
                            htPortfolioDet.Add("TradingSummary", dtTradingSummary);
                            htPortfolioDet.Add("ActivitySummary", dtAccountSummary);
                            //htPortfolioDet.Add("AllocationByGeographicalFocus", dtAllocationByGeographicalFocus);
                           // htPortfolioDet.Add("HoldingSummaryReport", dtHoldingSummaryReport);
                            htPortfolioDet.Add("HoldingSummaryReport",  dtPortfolioDetails);
                            htPortfolioDet.Add("CashStatementSummary", dtCashSummaryReport);                            
                            htPortfolioDet.Add("portfolio_summary", dtPortfolioDetails);
                            htPortfolioDet.Add("portfoliocash", dtCashAcSummary);
                            htPortfolioDet.Add("CustomerActivityReport", dtCustomerActivityReport);

                            



                            if (dbmanager._ErrorText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                                dbmanager._ErrorText = new StringBuilder();
                            }
                            if (dbmanager._VerboseText.Length > 0)
                            {
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { dbmanager._VerboseText.ToString(), TraceLevel.Verbose });
                                dbmanager._VerboseText = new StringBuilder();
                            }

                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Cash Account Summary Download Over", TraceLevel.Info });



                            string[] para = new string[] { "pFrom", "pTo", "pPreferredCurrency", "pTotalCashInUPD", "pTotalHoldingsInUPD" , "pCustomerNo", "pInvestorNo", "pCustomerName", "pCustomerAddress" };
                            string[] pval = new string[] { Utility.ToRptSQLDate(pRequestT.DateFrom), 
                                                          Utility.ToRptSQLDate(pRequestT.DateTo), 
                                                          "KWD", 
                                                          totCash.ToString(), 
                                                         totPort.ToString() , 
                                                         rowCusId["m01_c1_customer_id"].ToString() ,
                                                        rowCusId["m01_primary_investor_no"].ToString() ,
                                                        rowCusId["custname"].ToString() ,
                                                        rowCusId["m01_address"].ToString() };
                            _cr = new CrystalReport();
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                            bool lCreated = _cr.ExportReport(rptName, null, para, pval, path, true, htPortfolioDet);
                            if (!lCreated)
                                lCreated = _cr.ExportReport(rptName, null, para, pval, path, true, htPortfolioDet);


                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });

                            if (m_EventStop.WaitOne(0, true))
                            {
                                m_EventStopped.Set();
                                return;
                            }
                            string process = "Processing Cash Statement Report file " + i.ToString() +
                                             " of " + pCustomerList.Rows.Count.ToString();
                            m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                            saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                            m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                            pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            if (lCreated)
                            {
                                addlist = string.Format("Created CS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Cash Statement Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                            }
                            else
                            {
                                if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { _cr._InfoText.ToString(), TraceLevel.Verbose });

                                addlist = string.Format("FAILED Creation of CS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString());
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Cash Statement Report Creation for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                            }





                            if (Settings.USER_SELECTED_INSTITUTE.ToString() == "1")
                            {

                                string[] paraAR = new string[] { "pFrom", "pTo", "pPreferredCurrency", "pTotalCashInUPD", "pTotalHoldingsInUPD", "pCustomerNo", "pInvestorNo", "pCustomerName", "pCustomerAddress" };
                                string[] pvaARl = new string[] { Utility.ToRptSQLDate(pRequestT.DateFrom),
                                                          Utility.ToRptSQLDate(pRequestT.DateTo),
                                                          "KWD",
                                                          totCash.ToString(),
                                                         totPort.ToString() ,
                                                         rowCusId["m01_c1_customer_id"].ToString() ,
                                                        rowCusId["m01_primary_investor_no"].ToString() ,
                                                        rowCusId["customer_ar"].ToString() ,
                                                        rowCusId["m01_address"].ToString() };
                                _cr = new CrystalReport();
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                                bool lCreatedAR = _cr.ExportReport("Consolidated_Report_AR.rpt", null, paraAR, pvaARl, pathAR, true, htPortfolioDet);
                                if (!lCreatedAR)
                                    lCreated = _cr.ExportReport("Consolidated_Report_AR.rpt", null, paraAR, paraAR, pathAR, true, htPortfolioDet);


                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });

                                if (m_EventStop.WaitOne(0, true))
                                {
                                    m_EventStopped.Set();
                                    return;
                                }
                                string processAR = "Processing Cash Statement Report file " + i.ToString() +
                                                 " of " + pCustomerList.Rows.Count.ToString();
                                m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { process });
                                saving = "Saving to " + exportPath + "\\" + this.ReportPath;
                                m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saving });
                               // pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                                if (lCreatedAR)
                                {
                                    addlist = string.Format("Created CS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString());
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Cash Statement Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                                }
                                else
                                {
                                    if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                        m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                                    if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { _cr._InfoText.ToString(), TraceLevel.Verbose });

                                    addlist = string.Format("FAILED Creation of CS_{0}.PDF to Customer: {2} - Login: {1}", rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["CustName"].ToString());
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Cash Statement Report Creation for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                                }
                            }




                            m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                            processedCashAccounts.Add(rowCusId["m01_customer_id"].ToString());
                        }
                    }
                    catch (Exception exx)
                    {
                        obj.Invoke(obj.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });
                        obj.Invoke(obj.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });

                    }
                    finally
                    {
                        i++;
                    }
                }
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Cash Statement Report Creation Over", TraceLevel.Info });
                m_form.Invoke(obj.m_DelegatelistString, new object[] { "Cash Statement Report Creation Over" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
            catch (Exception ex)
            {
                obj.Invoke(obj.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
                obj.Invoke(obj.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
            }

        }

    }
}
