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
using System.Xml.Serialization;
using System.Collections.Specialized;
using Com.Isi.Client.ClientUtils;

namespace Com.Isi.Servers.ReportServer
{
    public class SubPortfolioEvaluation_XML : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;

        DataAccess dbmanager;
        static DataTable _ValidCustomerList;
        public static int hs = 0;
        DataRow cusRow;
        static ReportRequest pRequestT;
        string path;
        string saving;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }
        public SubPortfolioEvaluation_XML()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Portfolio Evaluation Report(XML) Creation Started.", TraceLevel.Info });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                int value = 0;
                int i = 1;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Portfolio Evaluation Reports(XML) for {0} Started.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Portfolio Evaluation Reports(XML) for {0}-{1}-{2} Started.", DateTime.Today.Day.ToString("00"), DateTime.Today.Month.ToString("00"), DateTime.Today.Year.ToString("0000")) });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Portfolio Evaluation Reports(XML) are generated only for the customers in 'NBK Pledge' group." });

                #region Report Data
                dbmanager.CreateParameters(3);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "psignuploc", obj._Branch.ToString(), ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(2, "pinstitution", obj._Institution, ParameterDirection.Input, DbType.Int64);
                m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { "Loading data from the database..." });
                DataTable dtData = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.kwt_portfolio_xml_data_sub");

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
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Portfolio Evaluation Reports(XML) were not created. 'NBK Pledge' group does not belong to the selected institution or there is no customer with holdings in 'NBK Pledge' group." });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Portfolio Evaluation Reports(XML) were not created. " });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { "'NBK Pledge' group does not belong to the selected institution or there is no customer with holdings in 'NBK Pledge' group." });

                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                #endregion

                string today = Utility.Get_Date(DateTime.Today);
                string filename = "";
                DataSetHelper dsHelper = new DataSetHelper();

                _ValidCustomerList = dsHelper.SelectDistinct("custlist", dtData, "m313_sub_portfolio_no");

                dbmanager.CreateParameters(2);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "pcurrency", "KWD", ParameterDirection.Input, DbType.String);
                DataTable dtPortfolioValues = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.sp_get_sub_portfolio_data_xml");

                //dbmanager.CreateParameters(3);
                //dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                //dbmanager.AddParameter(1, "pcurrency", "KWD", ParameterDirection.Input, DbType.String);
                //dbmanager.AddParameter(2, "powner_id", obj._Institution, ParameterDirection.Input, DbType.String);
                //DataTable dtCashAcValues= dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.sp_get_cash_ac_summ_port_xml");

                foreach (DataRow rowCusId in _ValidCustomerList.Rows)
                {
                    try
                    {


                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });


                        //Get Portfolio Summary for the Customer
                        #region Filter Data and Create Datatable
                        DataTable dtPortfolioSummary = dsHelper.DataTableSelect(dtData, string.Format("m313_sub_portfolio_no = '{0}'", rowCusId["m313_sub_portfolio_no"].ToString().Trim()));
                        #endregion

                        if (dtPortfolioSummary == null || dtPortfolioSummary.Rows.Count == 0)
                        {
                            value = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { value });
                            continue;
                        };
                        DataRow custdata = dtPortfolioSummary.Rows[0];

                        path = string.Format("{0}\\{1}\\{2} {3}.xml", exportPath,
                                          this.ReportPath,
                                          today, custdata["m313_sub_portfolio_no"]);
                        filename = string.Format("{0} {1}.xml",
                                          today, custdata["m313_sub_portfolio_no"]);

                        if ((File.Exists(path)) || (File.Exists(string.Format("{0}\\{1}\\{2} {3}_1.xml", exportPath,
                                          this.ReportPath,
                                          today, custdata["m313_sub_portfolio_no"]))))
                        {

                            int k = 1;
                            while (true)
                            {
                                if (File.Exists(string.Format("{0}\\{1}\\{2} {3}_{4}.xml", exportPath,
                                          this.ReportPath,
                                          today, custdata["m313_sub_portfolio_no"], k.ToString())))
                                {
                                    k++;
                                }
                                else
                                {
                                    if (File.Exists(path))
                                    {
                                        File.Move(path, string.Format("{0}\\{1}\\{2} {3}_{4}.xml", exportPath,
                                          this.ReportPath,
                                          today, custdata["m313_sub_portfolio_no"], k.ToString()));
                                        path = string.Format("{0}\\{1}\\{2} {3}_{4}.xml", exportPath,
                                          this.ReportPath,
                                          today, custdata["m313_sub_portfolio_no"], (k + 1).ToString());
                                        filename = string.Format("{0} {1}_{2}.xml",
                                          today, custdata["m313_sub_portfolio_no"], (k + 1).ToString());
                                    }
                                    else
                                    {
                                        path = string.Format("{0}\\{1}\\{2} {3}_{4}.xml", exportPath,
                                          this.ReportPath,
                                          today, custdata["m313_sub_portfolio_no"], (k).ToString());
                                        filename = string.Format("{0} {1}_{2}.xml",
                                          today, custdata["m313_sub_portfolio_no"], (k).ToString());
                                    }
                                    break;
                                }
                            }
                        }

                        double totCash = 0d;

                        //foreach (DataRow ddr in dtPortfolioSummary.Rows)
                        //{
                        //    if (!string.IsNullOrEmpty(ddr["MARKET_VALUE_IN_KWD"].ToString()))
                        //        totCash += double.Parse(ddr["MARKET_VALUE_IN_KWD"].ToString());
                        //}

                        //totCash += Convert.ToDouble((dtPortfolioSummary.Rows[0]["cf_net_port_total_val"]).ToString());

                        //if (dtPortfolioValues != null || dtPortfolioValues.Rows.Count > 0)
                        //{
                        //    DataTable dtBalacePortfolio = dsHelper.DataTableSelect(dtPortfolioValues, string.Format("m313_sub_portfolio_no = '{0}'", rowCusId["m313_sub_portfolio_no"].ToString().Trim()));
                        //    if (dtBalacePortfolio != null && dtBalacePortfolio.Rows.Count > 0)
                        //    {
                        //        string balacePortfolio = dtBalacePortfolio.Rows[0]["market_value_upc"].ToString();
                        //        if (!string.IsNullOrEmpty(balacePortfolio))
                        //            totCash += Convert.ToDouble(balacePortfolio);
                        //    }
                        //}

                        //if (dtCashAcValues != null && dtCashAcValues.Rows.Count > 0)
                        //{
                        //    DataTable dtcashBalace = dsHelper.DataTableSelect(dtCashAcValues, string.Format("m313_sub_portfolio_no = '{0}'", rowCusId["m313_sub_portfolio_no"].ToString().Trim()));
                        //    if (dtcashBalace != null || dtcashBalace.Rows.Count > 0)
                        //    {
                        //        string cashBalace = dtcashBalace.Rows[0]["current_balance_upc"].ToString(); //available_balance_upc
                        //        if (!string.IsNullOrEmpty(cashBalace))
                        //            totCash += Convert.ToDouble(cashBalace);
                        //    }
                        //}

                        dbmanager.CreateParameters(4);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "psubportfolio_no", rowCusId["m313_sub_portfolio_no"].ToString(), ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(2, "pcurrency", "KWD", ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(3, "powner_id", obj._Institution, ParameterDirection.Input, DbType.String);
                        DataTable dtCashAcSummary = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_portfolio_eval_rpt.sp_get_cash_ac_summ_portfolio");

                        dbmanager.CreateParameters(3);
                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "psubportfolio_no", rowCusId["m313_sub_portfolio_no"].ToString(), ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(2, "pcurrency", "KWD", ParameterDirection.Input, DbType.String);
                        DataTable dtPortfolioDetails = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "pkg_dc_portfolio_eval_rpt.sp_get_sub_portfolio_data");

                        //Calculate Total Cash in UPD
                        double totalCash = 0d;
                        foreach (DataRow ddr in dtCashAcSummary.Rows)
                        {
                            if (!string.IsNullOrEmpty(ddr["current_balance_upc"].ToString()))
                                totalCash += double.Parse(ddr["current_balance_upc"].ToString());
                        }

                        //Calculate Total Portfolio Value in UPD
                        double totPort = 0d;
                        foreach (DataRow ddr in dtPortfolioDetails.Rows)
                        {
                            if (!string.IsNullOrEmpty(ddr["market_value_upc"].ToString()))
                                totPort += double.Parse(ddr["market_value_upc"].ToString());
                        }


                        totCash = totalCash + totPort;

                        LIST_G_PRODUCT_ID obj_LIST_G_PRODUCT_ID = new LIST_G_PRODUCT_ID();
                        Root objRoot = new Root();
                        List<string> exchanges = new List<string>();

                        DataSetHelper dsh = new DataSetHelper();

                        double clientId = GetDouble(dtPortfolioSummary.Rows[0]["M01_C1_CUSTOMER_ID"]);
                        string accId = dtPortfolioSummary.Rows[0]["m313_sub_portfolio_no"].ToString();
                        string clientName = dtPortfolioSummary.Rows[0]["CUSTNAME"].ToString();
                        string tel = dtPortfolioSummary.Rows[0]["M01_C1_MOBILE"].ToString();
                        string poBox = dtPortfolioSummary.Rows[0]["M01_C1_POBOX"].ToString();
                        string fax = dtPortfolioSummary.Rows[0]["M01_C1_POBOX"].ToString();
                        string city = dtPortfolioSummary.Rows[0]["M01_C1_CITY"].ToString();
                        string zip = dtPortfolioSummary.Rows[0]["M01_C1_ZIP"].ToString();
                        string country = dtPortfolioSummary.Rows[0]["M30_COUNTRY_NAME"].ToString();
                        string address = dtPortfolioSummary.Rows[0]["CustName"].ToString();
                        string cf_net_port_total_val = Math.Round(totCash, 3).ToString();

                        if (!string.IsNullOrEmpty(poBox))
                        {
                            address = string.Format("{0}, P.O. Box {1}", address, poBox);
                        }
                        if (!string.IsNullOrEmpty(city))
                        {
                            address = string.Format("{0}, {1}", address, city);
                        }
                        if (!string.IsNullOrEmpty(zip))
                        {
                            address = string.Format("{0}, {1}", address, zip);
                        }
                        if (!string.IsNullOrEmpty(country))
                        {
                            address = string.Format("{0}, {1},", address, country);
                        }

                        if (!string.IsNullOrEmpty(address) && address.Length > 0)
                            address = address.Remove(address.Length - 1);

                        LIST_G_MARKET_ID1 obj_LIST_G_MARKET_ID1 = new LIST_G_MARKET_ID1();

                        foreach (DataRow item in dtPortfolioSummary.Rows)
                        {
                            if (!exchanges.Contains(item["T04_EXCHANGE"].ToString()))
                                exchanges.Add(item["T04_EXCHANGE"].ToString());
                        }

                        foreach (string ex in exchanges)    //loop exchanges
                        {

                            DataTable dtmkt = dsh.DataTableSelect(dtPortfolioSummary, string.Format("T04_EXCHANGE='{0}' ", ex));


                            if (dtmkt == null || dtmkt.Rows.Count == 0)
                            {
                                continue;
                            }
                            List<string> secList = new List<string>();
                            foreach (DataRow drSec in dtmkt.Rows)
                            {
                                if (!secList.Contains(drSec["M99_DESCRIPTION_1"].ToString()))
                                    secList.Add(drSec["M99_DESCRIPTION_1"].ToString());
                            }

                            string mktId = "0";
                            LIST_G_PRODUCT_CURRENCY obj_LIST_G_PRODUCT_CURRENCY = new LIST_G_PRODUCT_CURRENCY();
                            string cfMktName = dtmkt.Rows[0]["M11_DESCRIPTION_1"].ToString();
                            string cfSecAccNo = dtmkt.Rows[0]["U05_ACCOUNTNO"].ToString();
                            double csSumProfitBase = 0;
                            double csSumMktWtg = 100;
                            double csSumMktValueBase = 0;
                            double csSumMktValueCurr = 0;
                            double csSumTotalCost = 0;
                            double csMktGain = 0;
                            string cfCashAccNo = dtmkt.Rows[0]["T03_ACCOUNTNO"].ToString();
                            double cfCashBal = GetDouble(dtmkt.Rows[0]["AVAILABLE_BALANCE"]);
                            double cfCashBalKWD = GetDouble(dtmkt.Rows[0]["CURRENT_BALANCE_UPC"]);
                            double cfNetPortVal = 0;
                            double csSumProfit = 0;
                            double cfUnsettled = GetDouble(dtmkt.Rows[0]["T03_PENDING_SETTLE"]) - GetDouble(dtmkt.Rows[0]["T03_PENDING_SETTLE_UTILIZED"]);
                            double cfPl = 0;
                            double cfMaintained = GetDouble(dtmkt.Rows[0]["T03_BALANCE"]);


                            foreach (string var in secList)  //loop sec
                            {
                                DataTable dt = dsh.DataTableSelect(dtmkt, string.IsNullOrEmpty(var.ToString()) ? "M99_DESCRIPTION_1 is null" : string.Format("M99_DESCRIPTION_1= '{0}'", var));
                                if (dt == null || dt.Rows.Count == 0)
                                {
                                    continue;
                                }
                                LIST_G_MARKET_GAIN_LOSS obj_LIST_G_MARKET_GAIN_LOSS = new LIST_G_MARKET_GAIN_LOSS();

                                string secDesc = string.IsNullOrEmpty(dt.Rows[0]["M99_DESCRIPTION_1"].ToString()) ? "" : dt.Rows[0]["M99_DESCRIPTION_1"].ToString();
                                string sector = String.IsNullOrEmpty(dt.Rows[0]["M77_SECTOR"].ToString()) ? "" : dt.Rows[0]["M77_SECTOR"].ToString();
                                double fx_rate = GetDouble(dt.Rows[0]["FX_RATE"]);
                                double sumProfitBase = 0;
                                double sumProfitCurr = 0;
                                double sumMktValueBase = 0;
                                double sumMktValueCurr = 0;
                                double sumTotalCost = 0;


                                foreach (DataRow dr in dt.Rows) //loop values
                                {
                                    obj_LIST_G_MARKET_GAIN_LOSS.Add(XMLExporter.Add_G_MARKET_GAIN_LOSS(new G_MARKET_GAIN_LOSS(), dr["T04_SYMBOL"].ToString(), Math.Round(GetDouble(dr["T04_AVG_COST"]), 4),
                                     GetInt(dr["T04_NET_HOLDINGS"]), DateTime.Today.ToShortDateString(), dr["T04_ISSUE_CURRENCY"].ToString()
                                    , dr["SYMBOLCODE"].ToString(), Math.Round(GetDouble(dr["total_value"]), 3), Math.Round(GetDouble(dr["MARKET_PRICE"]), 4), Math.Round(GetDouble(dr["MARKET_VALUE"]), 3)
                                    , Math.Round(GetDouble(dr["PROFIT"]), 3), Math.Round(GetDouble(dr["PROFIT_IN_KWD"]), 3), Math.Round(GetDouble(dr["MARKET_VALUE_IN_KWD"]), 3), 0, dr["M107_LONG_DESCRIPTION"].ToString(), Math.Round(GetDouble(dr["PROFIT_PERCENTAGE"]), 3)));

                                    sumProfitCurr += GetDouble(dr["PROFIT"]);
                                    sumProfitBase += GetDouble(dr["PROFIT_IN_KWD"]);
                                    sumMktValueCurr += GetDouble(dr["MARKET_VALUE"]);
                                    sumMktValueBase += GetDouble(dr["MARKET_VALUE_IN_KWD"]);
                                    sumTotalCost += GetDouble(dr["total_value"]);
                                }
                                obj_LIST_G_PRODUCT_CURRENCY.Add(XMLExporter.Add_G_PRODUCT_CURRENCY(new G_PRODUCT_CURRENCY(), sector, obj_LIST_G_MARKET_GAIN_LOSS, Math.Round(fx_rate, 3)
                                    , Math.Round(sumProfitBase, 3), Math.Round(sumProfitCurr, 3), Math.Round(sumMktValueCurr, 3), Math.Round(sumMktValueBase, 3), Math.Round(sumTotalCost, 3), secDesc));

                                csSumMktValueBase += sumMktValueBase;
                                csSumMktValueCurr += sumMktValueCurr;
                                csSumProfit += sumProfitCurr;
                                csSumProfitBase += sumProfitBase;
                                csSumTotalCost += sumTotalCost;
                                csMktGain += sumProfitCurr;
                            }

                            //Update Wtg Values
                            for (int j = 0; j < obj_LIST_G_PRODUCT_CURRENCY.obj_G_PRODUCT_CURRENCY.Length; j++)
                            {
                                for (int k = 0; k < obj_LIST_G_PRODUCT_CURRENCY.obj_G_PRODUCT_CURRENCY[j].obj_LIST_G_MARKET_GAIN_LOSS.obj_G_MARKET_GAIN_LOSS.Length; k++)
                                {
                                    G_MARKET_GAIN_LOSS a = obj_LIST_G_PRODUCT_CURRENCY.obj_G_PRODUCT_CURRENCY[j].obj_LIST_G_MARKET_GAIN_LOSS.obj_G_MARKET_GAIN_LOSS[k];
                                    if (a.mrk_value == 0)
                                        a.wgt = 0.000;
                                    else
                                        a.wgt = Math.Round((a.mrk_value / csSumMktValueCurr) * 100, 3);
                                }
                            }

                            //Update Profit Percentages
                            if (csSumTotalCost == 0)
                                cfPl = 0.000;
                            else
                                cfPl = Math.Round((csSumProfit / csSumTotalCost) * 100, 3);

                            //cfNetPortVal = csSumMktValueBase + GetDouble(dtmkt.Rows[0]["T03_PENDING_SETTLE"]) - GetDouble(dtmkt.Rows[0]["T03_PENDING_SETTLE_UTILIZED"])
                            //+ GetDouble(dtmkt.Rows[0]["T03_DUE_SETTLE"]) + GetDouble(dtmkt.Rows[0]["AVAILABLE_BALANCE"]);

                            cfNetPortVal = csSumMktValueBase + GetDouble(dtmkt.Rows[0]["T03_BALANCE"]);

                            obj_LIST_G_MARKET_ID1.Add(XMLExporter.Add_G_MARKET_ID1(new G_MARKET_ID1(), mktId, obj_LIST_G_PRODUCT_CURRENCY,
                                cfMktName, cfSecAccNo, Math.Round(csSumProfitBase, 3), Math.Round(csSumMktWtg, 3), Math.Round(csSumMktValueBase, 3), Math.Round(csSumTotalCost, 3), Math.Round(csSumMktValueCurr, 3), Math.Round(csMktGain, 3), 
                                cfCashAccNo, Math.Round(cfCashBal, 3), Math.Round(cfCashBalKWD, 3), Math.Round(cfNetPortVal, 3), Math.Round(csSumProfit, 3), Math.Round(cfUnsettled, 3), Math.Round(cfPl, 3), Math.Round(cfMaintained, 3)));
                        }


                        obj_LIST_G_PRODUCT_ID.Add(XMLExporter.Add_G_PRODUCT_ID(new G_PRODUCT_ID(), clientId, accId, obj_LIST_G_MARKET_ID1, clientName
                        , poBox, fax, tel, city, address, country, cf_net_port_total_val));

                        objRoot.obj_LIST_G_PRODUCT_ID = obj_LIST_G_PRODUCT_ID;
                        if (m_EventStop.WaitOne(0, true))
                        {
                            m_EventStopped.Set();
                            return;
                        }

                        bool lCreated = XMLExporter.Serialize(path, objRoot);

                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { string.Format("Processing Portfolio Evaluation XML file {0} of {1}", i.ToString(), _ValidCustomerList.Rows.Count.ToString()) });
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { string.Format("Saving to {0}\\{1}", exportPath, this.ReportPath) });
                        value = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { value });
                        if (lCreated)
                        {
                            addlist = string.Format("Created {0} for Customer : {1}", filename, custdata["M01_C1_CUSTOMER_ID"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Portfolio Evaluation Report(XML) Created for Customer: {0} - Login: {1} - Mubasher No: {2}", custdata["CustName"].ToString(), custdata["M01_LOGIN_ID"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                        }
                        else
                        {
                            addlist = string.Format("FAILED Creation of {0} for Customer: {1} ", filename, custdata["M01_C1_CUSTOMER_ID"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of {0} for Customer: {1} - Login: {0} - Mubasher No: {2}", filename, custdata["CustName"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()) });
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Portfolio Evaluation Reports(XML) for {0} Over.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Portfolio Evaluation Reports(XML) for {0}-{1}-{2} Over.", DateTime.Today.Day.ToString("00"), DateTime.Today.Month.ToString("00"), DateTime.Today.Year.ToString("0000")) });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });

            }
            catch (Exception ex)
            {
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
        }

        #region Utility Methods
        private double GetDouble(object pO)
        {
            if (pO == null) return 0;
            else if (pO == DBNull.Value) return 0;
            else return Convert.ToDouble(pO);
        }

        private int GetInt(object pO)
        {
            if (pO == null) return 0;
            else if (pO == DBNull.Value) return 0;
            else return Convert.ToInt32(pO);
        }


        #endregion
    }
}

