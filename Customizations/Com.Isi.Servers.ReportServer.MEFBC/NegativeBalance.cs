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
    public class NegativeBalance : AbstractReportJob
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

        public override void execute(ReportRequest pRequest, ReportServer obj, int i) { hs = i; }
        public NegativeBalance()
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
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Negative Balance Memo Creation Started.", TraceLevel.Info });
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath + "\\Negative_Balance_MEFBC.rpt"))
                {
                    addlist = "FAILED Creation of Negative Balance Memo. Memo Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Negative_Balance_MEFBC.rpt file not found" });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                int i = 1;
                int pvalue = 0;
                DataSetHelper dsHelper = new DataSetHelper();

                #region Report Data
                dbmanager.CreateParameters(3);
                dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                dbmanager.AddParameter(1, "psignuploc", obj._Branch.ToString(), ParameterDirection.Input, DbType.Int64);
                dbmanager.AddParameter(2, "pinstitution", obj._Institution, ParameterDirection.Input, DbType.Int64);

                DataTable dtNegBalance = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "REPORT_SERVER_PKG.kwt_get_negative_bal");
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
                if (dtNegBalance == null || dtNegBalance.Rows == null)
                {
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }
                #endregion

                DataTable custList = dsHelper.SelectDistinct("custlist", dtNegBalance, "M01_CUSTOMER_ID");

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Negative Balance Memos for {0} Started.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Negative Balance Memos for {0}-{1}-{2} Started.", DateTime.Today.Day.ToString("00"), DateTime.Today.Month.ToString("00"), DateTime.Today.Year.ToString("0000")) });
                
                if (dtNegBalance == null || dtNegBalance.Rows.Count == 0)
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "No Data Found for Selected Date Period"});

                foreach (DataRow r in custList.Rows)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        DataTable temp = dsHelper.DataTableSelect(dtNegBalance, string.Format("m01_customer_id = {0}", r["m01_customer_id"].ToString()));

                        if ((temp == null) || (temp.Rows.Count == 0))
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Negative Balance Report not Created for Customer: {0}", r["m01_customer_id"].ToString()), TraceLevel.Info });
                            pvalue = Convert.ToInt32(i * (100.0 / custList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }
                        DataRow custdata = temp.Rows[0];


                        path = string.Format("{0}\\{1}\\NB{2}.PDF", exportPath,
                                      this.ReportPath,
                                      custdata["M01_C1_CUSTOMER_ID"]);

                        string feesInWords = string.Empty;
                        int zNumDecimals = 3;
                        string zSubUnit = string.Empty;
                        string zCurrDesc = string.Empty;
                        for (int x = 0; x < temp.Rows.Count; x++)
                        {
                            try
                            {
                                if (temp.Rows[x]["M02_SUB_UNIT_DESCRIPTION"] != null)
                                    zSubUnit = temp.Rows[x]["M02_SUB_UNIT_DESCRIPTION"].ToString().ToUpper();
                                if (temp.Rows[x]["M02_UNIT_DESCRIPTION"] != null)
                                    zCurrDesc = temp.Rows[x]["M02_UNIT_DESCRIPTION"].ToString().ToUpper();
                                zNumDecimals = Convert.ToInt32(temp.Rows[x]["m02_decimal_places"].ToString());
                            }
                            catch
                            {
                            }
                            if(string.IsNullOrEmpty(zCurrDesc.Trim()))
                                zCurrDesc = temp.Rows[x]["m02_description"].ToString();
                            if (string.IsNullOrEmpty(zSubUnit.Trim()))
                                zSubUnit = "Sub Units";
                             if (temp.Rows[x]["Fees"] != null || temp.Rows[x]["Fees"].ToString() != string.Empty)
                                 feesInWords = NWords.NumberToWords(double.Parse(temp.Rows[x]["Fees"].ToString()), temp.Rows[x]["t03_currency"].ToString(), zCurrDesc, zSubUnit, zNumDecimals);
                            temp.Rows[x]["in_words"] = feesInWords.ToUpper();
                            temp.Rows[x]["decimal_places"] = zNumDecimals;
                        }
                        if (m_EventStop.WaitOne(0, true))
                        {
                            m_EventStopped.Set();
                            return;
                        }
                        _cr = new CrystalReport();
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before exporting report.", TraceLevel.Verbose });
                        bool lCreated = _cr.ExportReport("Negative_Balance_MEFBC.rpt", temp, null, null, path, true);
                        //Added as a solution for 'Communication Channel Not Created' Exception.
                        if (!lCreated)
                            lCreated = _cr.ExportReport("Negative_Balance_MEFBC.rpt", temp, null, null, path, true);
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After exporting report.", TraceLevel.Verbose });

                        m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { string.Format("Processing Negative Balance file {0} of {1}", i.ToString(), custList.Rows.Count.ToString()) });
                        m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { string.Format("Saving to {0}\\{1}", exportPath, this.ReportPath) });
                        pvalue = Convert.ToInt32(i * (100.0 / custList.Rows.Count));
                        m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                        if (lCreated)
                        {
                            addlist = string.Format("Created NB{0}.PDF to Customer: {1}", custdata["M01_C1_CUSTOMER_ID"].ToString(), custdata["cust_name"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Negative Balance Memo Created for Customer: {0} - Mubasher No: {1}", custdata["cust_name"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()), TraceLevel.Info });
                        }
                        else
                        {
                            if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                            if ((_cr._InfoText != null) && (_cr._InfoText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { _cr._InfoText.ToString(), TraceLevel.Info });
                            addlist = string.Format("FAILED Creation of NB{0}.PDF to Customer: {1}", custdata["M01_C1_CUSTOMER_ID"].ToString(), custdata["cust_name"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED Creation of NB{1}.PDF for Customer: {0} - Mubasher No: {1}", custdata["cust_name"].ToString(), custdata["M01_C1_CUSTOMER_ID"].ToString()) });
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

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("Generation of Negative Balance Memos for {0} Over.", DateTime.Today.ToShortDateString()), TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Generation of Negative Balance Memos for {0}-{1}-{2} Over.", DateTime.Today.Day.ToString("00"), DateTime.Today.Month.ToString("00"), DateTime.Today.Year.ToString("0000")) });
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

