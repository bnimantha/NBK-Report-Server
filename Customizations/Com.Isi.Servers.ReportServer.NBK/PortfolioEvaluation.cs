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
    public class PortfolioEvaluation : AbstractReportJob
    {
        DataAccess dbmanager;
        ReportServer m_form;
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        CrystalReport rpt;
        string exportFolderPath = string.Empty;
        string exportReportPath = string.Empty;
        string rptPath = string.Empty;
        string rptName = "Portfolio_Evaluation_NBK.rpt";
        string[] repPara = new string[] { "pCustNo", "pCustName", "pPreferredCurrency", "pTotalCashInUPD", "pTotalHoldingsInUPD", "pPostBoxNo", "pCity", "pCountry" };
        string msgList = string.Empty;
        string processMsg = string.Empty;
        string saveMsg = string.Empty;
        int processValue = 0;
        public static int hs = 0;
        static DataTable dtCustomerList;
        static DataTable dtValidCustList;
        bool marginEnabled = false;
        string repoName = string.Empty;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }

        public PortfolioEvaluation()
        {
            dbmanager = new DataAccess();

            exportFolderPath = Settings.REPORT_EXPORT_PATH;
            rptPath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
            marginEnabled = Settings.USER_SELECTED_INSTITUTE_MARGIN_ENABLED;
            repoName = "PE";

            if (Settings.USER_SELECTED_INSTITUTE.ToString() == "7")
                rptName = "Portfolio_Evaluation_SHARIA.rpt";
            else if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4")
            {
                rptName = "Portfolio_Evaluation_WFBC_AR.rpt";
                repoName = "PE_WIC_AR";
            }

            else if (marginEnabled)
            {
                rptName = "Portfolio_Evaluation_NBK_With_Receivables.rpt";
                repoName = "PE_M_";
                repPara = new string[] { "pCustNo", "pCustName", "pPreferredCurrency", "pTotalCashInUPD", "pTotalHoldingsInUPD", "pPostBoxNo", "pCity", "pCountry", "pCusAddress","pTotalPendingsInUPD", "pUnutilizedMargin", "pNetPortfolio", "pTotalPortfolio" };
             }
            else
                rptName = "Portfolio_Evaluation_NBK.rpt";

        }

        public override void execute(ReportRequest pRequest, System.Data.DataTable pCustomerList, ReportServer obj)
        {
            try
            {
                //Initialize Report Genaration
                m_form = obj;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Portfolio Evaluation Report Creation Started.", TraceLevel.Info });
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;

                msgList = string.Empty;
                processValue = 0;

                //Validate for Report Template
                if (!File.Exists(string.Format("{0}\\{1}", rptPath, rptName)))
                {
                    msgList = "FAILED to Create Portfolio Evaluation Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("{0} file not found", rptName) });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { msgList });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }

                //Log report genaration is going to start
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Portfolio Evaluation Reports for {0} Started.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Portfolio Evaluation Reports for {0}-{1}-{2} Started.", DateTime.Today.Day.ToString("00"), DateTime.Today.Month.ToString("00"), DateTime.Today.Year.ToString("0000")) });

                #region Initiate system customer list
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Full Customer List Download Started.", TraceLevel.Info });

                dbmanager.CreateParameters(3);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "pinstitution_id", Settings.USER_SELECTED_INSTITUTE.ToString(), ParameterDirection.Input, DbType.Int32);
                dbmanager.AddParameter(2, "psignup_location", Settings.USER_SELECTED_SIGNUP_LOCATION.ToString(), ParameterDirection.Input, DbType.Int32);

                dtCustomerList = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_portfolio_eval_rpt.sp_get_all_customers");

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

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Full Customer List Download Over", TraceLevel.Info });
                #endregion

                #region Get Valid Customer List for Portfolio Evaluation Report
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Valid Customer List Download Started.", TraceLevel.Info });

                dbmanager.CreateParameters(1);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);

                dtValidCustList = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_portfolio_eval_rpt.sp_get_valid_customers");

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

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Valid Customer List Download Over", TraceLevel.Info });

                #endregion

                #region Loop through each customer and export report
                int i = 1;
                foreach (DataRow drCustomer in dtCustomerList.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        dbmanager._ErrorText = new StringBuilder();
                        exportReportPath = string.Format("{0}\\{1}\\{2}{3}.PDF",
                                                        exportFolderPath,
                                                        this.ReportPath,
                                                        repoName,
                                                        drCustomer["M01_C1_CUSTOMER_ID"]);

                        #region Filter Empty Report Genaration
                        int customerCnt = dtValidCustList.Select(string.Format("m01_customer_id = {0}", drCustomer["M01_CUSTOMER_ID"])).Length;
                        if (customerCnt.Equals(0))
                        {
                            processValue = Convert.ToInt32(i * (100.0 / dtCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { processValue });
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Portfolio Evaluation Report NOT Created for Customer({0}). This customer has no cash or holdings.", drCustomer["M01_C1_CUSTOMER_ID"]), TraceLevel.Info });
                            continue;
                        }
                        #endregion

                        #region Retrive Report Content

                        //Cash Account Summary
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Customer ({0}) Cash Account Summary Download Started.", drCustomer["M01_C1_CUSTOMER_ID"]), TraceLevel.Info });


                        dbmanager.CreateParameters(3);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pcustomer_id", drCustomer["M01_CUSTOMER_ID"].ToString(), ParameterDirection.Input, DbType.Int32);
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
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Customer ({0}) Portfolio Details Download Started.", drCustomer["M01_C1_CUSTOMER_ID"]), TraceLevel.Info });


                        dbmanager.CreateParameters(3);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pcustomer_id", drCustomer["M01_CUSTOMER_ID"].ToString(), ParameterDirection.Input, DbType.Int32);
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

                        #endregion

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

                            //Attach content to a  Hash Table
                            Hashtable htPortfolioDet = new Hashtable();
                            htPortfolioDet.Add("cash_details", dtCashAcSummary);
                            htPortfolioDet.Add("portfolio_summary", dtPortfolioDetails);
                            htPortfolioDet.Add("portfolio_details", dtPortfolioDetails);

                            string[] rptVal = new string[] { };

                            if (marginEnabled)
                            {
                                //Receivable Portfolio Details
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Customer ({0}) Receivable Portfolio Details Download Started.", drCustomer["M01_C1_CUSTOMER_ID"]), TraceLevel.Info });


                                dbmanager.CreateParameters(3);
                                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                                dbmanager.AddParameter(1, "pcustomer_id", drCustomer["M01_CUSTOMER_ID"].ToString(), ParameterDirection.Input, DbType.Int32);
                                dbmanager.AddParameter(2, "pcurrency", "KWD", ParameterDirection.Input, DbType.String);

                                DataTable dtPortfolioPendingDetails = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_portfolio_eval_rpt.sp_get_portfolio_pending_data");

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

                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Customer Receivable Portfolio Details Download Over", TraceLevel.Info });

                                double totalPendings = 0d;
                                if (dtPortfolioPendingDetails != null)
                                {
                                    //Calculate Total Receivable Portfolio Value in UPD
                                    foreach (DataRow ddr in dtPortfolioPendingDetails.Rows)
                                    {
                                        if (!string.IsNullOrEmpty(ddr["market_value_pending_upc"].ToString()))
                                            totalPendings += double.Parse(ddr["market_value_pending_upc"].ToString());
                                    }
                                }

                                htPortfolioDet.Add("receivable_holding_summary", dtPortfolioPendingDetails);
                                htPortfolioDet.Add("receivable_holding_details", dtPortfolioPendingDetails);

                              

                                 rptVal = new string[] {
                                         drCustomer["M01_C1_CUSTOMER_ID"].ToString(),
                                         drCustomer["CUSTNAME"].ToString(),
                                         "KWD",
                                         totCash.ToString(),
                                         totPort.ToString(),
                                         drCustomer["M01_C1_POBOX"].ToString(),
                                         drCustomer["M01_C1_CITY"].ToString(),
                                         drCustomer["m30_country_name"].ToString(),
                                          "KWD",
                                         totalPendings.ToString(),
                                         unUtilizedMargin.ToString().Replace(",", ""),
                                         netPortValue.ToString().Replace(",", ""),
                                         totPortValue.ToString().Replace(",", "")
                                         };
                            }
                            else
                            {

                                if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4")
                                {
                                    rptVal = new string[] {
                                        drCustomer["m01_primary_investor_no"].ToString(),
                                        drCustomer["customer_ar"].ToString(),
                                        "KWD",
                                        totCash.ToString(),
                                        totPort.ToString(),
                                        drCustomer["M01_C1_POBOX"].ToString(),
                                        drCustomer["M01_C1_CITY"].ToString(),
                                        drCustomer["m30_country_name"].ToString()};
                                }
                                else
                                {
                                    rptVal = new string[] {
                                        drCustomer["M01_C1_CUSTOMER_ID"].ToString(),
                                        drCustomer["CUSTNAME"].ToString(),
                                        "KWD",
                                        totCash.ToString(),
                                        totPort.ToString(),
                                        drCustomer["M01_C1_POBOX"].ToString(),
                                        drCustomer["M01_C1_CITY"].ToString(),
                                        drCustomer["m30_country_name"].ToString()};
                                }
                            }

                            //Export Report
                            rpt = new CrystalReport();

                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before Exporting Report.", TraceLevel.Verbose });
                            bool hasCreated = rpt.ExportReport(rptName, null, repPara, rptVal, exportReportPath, true, htPortfolioDet);
                            if (!hasCreated)//Have To Check Validity
                                hasCreated = rpt.ExportReport(rptName, null, repPara, rptVal, exportReportPath, true, htPortfolioDet);
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After Exporting Report.", TraceLevel.Verbose });

                            if (m_EventStop.WaitOne(0, true))
                            {
                                m_EventStopped.Set();
                                return;
                            }

                            //Display Messages and Update Controls
                            processMsg = string.Format("Processing Portfolio Evaluation Report file {0} of {1}", i, dtCustomerList.Rows.Count);
                            m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { processMsg });

                            saveMsg = string.Format("Saving to {0}\\{1}", exportFolderPath, this.ReportPath);
                            m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saveMsg });

                            processValue = Convert.ToInt32(i * (100.0 / dtCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { processValue });

                            //Update Message List according to status and display
                            if (hasCreated)
                            {
                                msgList = string.Format("Created {0} to Customer: {2} - Login: {1}", exportReportPath, drCustomer["M01_LOGIN_ID"], drCustomer["CustName"]);
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Portfolio Evaluation Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", drCustomer["CustName"], drCustomer["M01_LOGIN_ID"], drCustomer["M01_C1_CUSTOMER_ID"]), TraceLevel.Info });
                            }
                            else//Failed to export report
                            {
                                if ((rpt._ErrorText != null) && (rpt._ErrorText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { rpt._ErrorText.ToString() });
                                if ((rpt._InfoText != null) && (rpt._InfoText.Length > 0))
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { rpt._InfoText.ToString(), TraceLevel.Verbose });

                                msgList = string.Format("FAILED Creation {0} to Customer: {2} - Login: {1}", exportReportPath, drCustomer["M01_LOGIN_ID"], drCustomer["CustName"]);
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED. Portfolio Evaluation Report Creation for Customer: {0} - Login: {1} - Mubasher No: {2}", drCustomer["CustName"], drCustomer["M01_LOGIN_ID"], drCustomer["M01_C1_CUSTOMER_ID"]) });
                            }

                            //--- Genarate EN

                            if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4") 
                            {


                               string  exportReportPath_en = string.Format("{0}\\{1}\\{2}{3}.PDF",
                                                   exportFolderPath,
                                                   this.ReportPath.Substring(0, this.ReportPath.Length - 2) + "EN",
                                                   "PE_WIC_EN_",
                                                   drCustomer["M01_C1_CUSTOMER_ID"]);



                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before Exporting Report.", TraceLevel.Verbose });
                                bool hasCreated_en = rpt.ExportReport("Portfolio_Evaluation_NBK_WFBC_EN.rpt", null, repPara, rptVal, exportReportPath_en, true, htPortfolioDet);
                                if (!hasCreated_en)//Have To Check Validity
                                    hasCreated_en = rpt.ExportReport(rptName, null, repPara, rptVal, exportReportPath_en, true, htPortfolioDet);
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After Exporting Report.", TraceLevel.Verbose });

                                if (m_EventStop.WaitOne(0, true))
                                {
                                    m_EventStopped.Set();
                                    return;
                                }

                                //Display Messages and Update Controls
                                processMsg = string.Format("Processing Portfolio Evaluation Report file {0} of {1}", i, dtCustomerList.Rows.Count);
                                m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { processMsg });

                                saveMsg = string.Format("Saving to {0}\\{1}", exportFolderPath, this.ReportPath);
                                m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saveMsg });

                                processValue = Convert.ToInt32(i * (100.0 / dtCustomerList.Rows.Count));
                                m_form.Invoke(m_form.m_Delegateprogress, new Object[] { processValue });

                                //Update Message List according to status and display
                                if (hasCreated_en)
                                {
                                    msgList = string.Format("Created {0} to Customer: {2} - Login: {1}", exportReportPath_en, drCustomer["M01_LOGIN_ID"], drCustomer["CustName"]);
                                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Portfolio Evaluation Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", drCustomer["CustName"], drCustomer["M01_LOGIN_ID"], drCustomer["M01_C1_CUSTOMER_ID"]), TraceLevel.Info });
                                }
                                else//Failed to export report
                                {
                                    if ((rpt._ErrorText != null) && (rpt._ErrorText.Length > 0))
                                        m_form.Invoke(m_form.m_Delegatelog, new object[] { rpt._ErrorText.ToString() });
                                    if ((rpt._InfoText != null) && (rpt._InfoText.Length > 0))
                                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { rpt._InfoText.ToString(), TraceLevel.Verbose });

                                    msgList = string.Format("FAILED Creation {0} to Customer: {2} - Login: {1}", exportReportPath_en, drCustomer["M01_LOGIN_ID"], drCustomer["CustName"]);
                                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED. Portfolio Evaluation Report Creation for Customer: {0} - Login: {1} - Mubasher No: {2}", drCustomer["CustName"], drCustomer["M01_LOGIN_ID"], drCustomer["M01_C1_CUSTOMER_ID"]) });
                                }
                            }



                        }
                        else//Unable to retrieve Cash or Portfolio Details
                        {
                            if ((rpt._ErrorText != null) && (rpt._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { rpt._ErrorText.ToString() });
                            if ((rpt._InfoText != null) && (rpt._InfoText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { rpt._InfoText.ToString(), TraceLevel.Verbose });

                            msgList = string.Format("FAILED to retrieve report content to Customer: {1} - Login: {0}", drCustomer["M01_LOGIN_ID"], drCustomer["CustName"]);
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED. Portfolio Evaluation Report Creation for Customer: {0} - Login: {1} - Mubasher No: {2}", drCustomer["CustName"], drCustomer["M01_LOGIN_ID"], drCustomer["M01_C1_CUSTOMER_ID"]) });
                        }

                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { msgList });
                    }
                    catch (Exception exx)
                    {
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });
                        m_form.Invoke(obj.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });
                    }
                    finally
                    {
                        i++;
                    }
                }
                #endregion

                //Log report genaration is over and finish task
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Portfolio Evaluation Reports for {0} Over.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Portfolio Evaluation Reports for {0}-{1}-{2} Over.", DateTime.Today.Day.ToString("00"), DateTime.Today.Month.ToString("00"), DateTime.Today.Year.ToString("0000")) });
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

