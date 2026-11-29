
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
    public class Commission_Report_Type_1 : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;

        DataAccess dbmanager;
        static DataTable pCustomerListCopy;
        public static int hs = 0;
        DataRow cusRow;
        CrystalReport _cr;
        static ReportRequest pRequestT;
        string path;
        string saving;
        static DataTable _ValidCustomerList;

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }

        public Commission_Report_Type_1()
        {
            dbmanager = new DataAccess();
        }

        public override void execute(ReportRequest pRequest, DataTable pCustomerList, ReportServer obj)
        {

            try
            {
                m_form = obj;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Non-Omnibus Client Type 1 Commission Report Creation Started.", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Non-Omnibus Client Type 1 Commission Report Creation Started." });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                int pvalue = 0;

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Commission_Report_Type_1_MEFBC.rpt"))
                {
                    addlist = "FAILED Creation of Non-Omnibus Client Type 1 Commission Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Commission_Report_Type_1_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                int i = 1;
                DataSetHelper dsHelper = new DataSetHelper();

                #region Report Data
                dbmanager.CreateParameters(4);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "ptradedate", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                dbmanager.AddParameter(2, "psignuploc", obj._Branch.ToString(), ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(3, "pinstitution", obj._Institution, ParameterDirection.Input, DbType.Int64);

                DataTable dtData = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.kwt_get_sec_com_type1_data");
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
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Non Omnibus Client Type 1 Commission Reports were not created. Customers have not traded on {0}.", pRequestT.DateFrom.ToLongDateString()) });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Non Omnibus Client Type 1 Commission Reports were not created. .No one has traded on {0}-{1}-{2}.", pRequestT.DateFrom.Day.ToString("00"), pRequestT.DateFrom.Month.ToString("00"), pRequestT.DateFrom.Year.ToString("0000")) });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                #endregion

                _ValidCustomerList = dsHelper.SelectDistinct("custlist", dtData, "ks02_customer_id");

                foreach (DataRow rowCusId in _ValidCustomerList.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        DataTable dtSecCommissions = dsHelper.DataTableSelect(dtData, string.Format("ks02_customer_id = {0}", rowCusId["ks02_customer_id"].ToString()));

                        if ((dtSecCommissions == null) || (dtSecCommissions.Rows == null) || (dtSecCommissions.Rows.Count == 0))
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Non Omnibus Client Type 1 Commission Report not Created for Customer: {0}", rowCusId["ks02_customer_id"].ToString()), TraceLevel.Info });
                            pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }

                        DataRow custdata = dtSecCommissions.Rows[0];
                        path = string.Format("{0}\\{1}\\SCR{2}.PDF", exportPath,
                                          this.ReportPath,
                                          custdata["M01_C1_CUSTOMER_ID"]);

                        
                        if (File.Exists(path))
                        {
                            //Report already generated.
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Non Omnibus Client Type 1 Commission Report already Created for Customer: {0} - Login: {1} - Mubasher No: {2}", custdata["CustName"].ToString(), custdata["M01_LOGIN_ID"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });                            
                            pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }                  
                        

                        string[] para = {       "pName",
                                                "pDate" 
                                            };
                        string[] pval =  
                                            {   
                                                custdata["CUSTNAME"].ToString(),
                                                Utility.ToRptSQLDate(pRequestT.DateFrom)
                                            };
                        if (m_EventStop.WaitOne(0, true))
                        {
                            m_EventStopped.Set();
                            return;
                        }
                        _cr = new CrystalReport();
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                        bool lCreated = _cr.ExportReport("Commission_Report_Type_1_MEFBC.rpt", dtSecCommissions, para, pval, path, false);
                        if (!lCreated)
                            lCreated = _cr.ExportReport("Commission_Report_Type_1_MEFBC.rpt", dtSecCommissions, para, pval, path, false);
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });
                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { string.Format("Processing Non-Omnibus Client Type 1 Commission Report file {0} of {1}", i.ToString(), pCustomerList.Rows.Count.ToString()) });
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { string.Format("Saving to {0}\\{1}", exportPath, this.ReportPath) });

                        pvalue = Convert.ToInt32(i * (100.0 / _ValidCustomerList.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                        
                        if (lCreated)
                        {
                            addlist = string.Format("Created SCR{0}.PDF to Customer: {2} - Login: {1}", custdata["M01_C1_CUSTOMER_ID"].ToString(), custdata["m01_login_id"].ToString(), custdata["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Non-Omnibus Client Type 1 Commission Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", custdata["CustName"].ToString(), custdata["M01_LOGIN_ID"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                        }
                        else
                        {
                            if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                            if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { _cr._InfoText.ToString(), TraceLevel.Info });
                            addlist = string.Format("FAILED Creation of SCR{0}.PDF to Customer: {2} - Login: {1}", custdata["M01_C1_CUSTOMER_ID"].ToString(), custdata["m01_login_id"].ToString(), custdata["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of SCR{0}.PDF for Customer: {1} - Login: {0} - Mubasher No: {2}", custdata["m01_login_id"].ToString(), custdata["CustName"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()) });
                        }
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                        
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Non-Omnibus Client Type 1 Commission Report Creation Over", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Non-Omnibus Client Type 1 Commission Report Creation Over" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });

            }
            catch (Exception ex)
            {
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", ex.Message) });
            }
        }
    }
}
