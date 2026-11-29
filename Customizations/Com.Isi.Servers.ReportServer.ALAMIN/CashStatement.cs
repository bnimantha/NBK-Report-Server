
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
    public class CashStatement : AbstractReportJob
    {
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;
        DataAccess dbmanager;
        static DataTable pCustomerListCopy;
        public static int cs = 0;
        DataRow cusRow;
        DataTable dt2;
        DataRow drCash;
        CrystalReport _cr;
        static ReportRequest pRequestT;
        string path;
        string saving;
        Encoding enc = UTF8Encoding.GetEncoding(1252);
        Encoding enc2 = UTF8Encoding.GetEncoding(1256);

        public override void execute(ReportRequest pRequest, ReportServer obj, int j) { cs = j ; }
        public CashStatement()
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
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Cash Statement Report Creation Started." });
                string exportPath = Settings.REPORT_EXPORT_PATH;
                string addlist = "";
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pCustomerListCopy = pCustomerList.Copy();
                pRequestT = pRequest;
                int pvalue = 0;

                string lRPTpath = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);
                if (!File.Exists(lRPTpath +"\\Customer_Statement_ALAMIN.rpt"))
                {
                    addlist = "FAILED Creation of Cash Statement Reports. Report Template Not Found.";
                    m_form.Invoke(m_form.m_Delegatelog, new object[] { "Customer_Statement_ALAMIN.rpt file not found." });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                    throw new FileNotFoundException(string.Format("Customer_Statement_ALAMIN.rpt file not found in the given path {0}", lRPTpath));
                }

                int i = 1;
                ArrayList processedCashAccounts = new ArrayList();
                foreach (DataRow rowCusId in pCustomerListCopy.Rows)
                {
                    try
                    {                                               
                        if(processedCashAccounts.Contains(rowCusId["T03_ACCOUNT_ID"].ToString()))
                        {
                            pvalue = Convert.ToInt32(i * (100.0 / pCustomerList.Rows.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { pvalue });
                            continue;
                        }

                        dbmanager._ErrorText = new StringBuilder(""); 
                        
                        path = string.Format("{0}\\{1}\\CS{2}_{3}.PDF", exportPath,
                        this.ReportPath,
                        pRequestT.DateFrom.Year.ToString() + Utility.Lead0(pRequestT.DateFrom.Month.ToString(), 2),
                        rowCusId["M01_LOGIN_ID"]);

                        StringBuilder SelectCustomer = new StringBuilder();
                        SelectCustomer.Append("SELECT * " +
                                              "FROM   M01_CUSTOMER_V2 " +
                                              "WHERE  M01_CUSTOMER_ID=" + rowCusId["m01_customer_id"].ToString() + "");

                        dbmanager.CreateParameters(0);
                        cusRow = dbmanager.ExecuteDataRow(CommandType.Text, SelectCustomer.ToString());
                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder("");
                        }
                        string pNIN = cusRow["M01_C1_NIN"].ToString();
                        dbmanager.CreateParameters(4);

                        dbmanager.AddParameter(0, "pview", ParameterDirection.Output, true);
                        dbmanager.AddParameter(1, "pT05_CASH_ACCOUNT_ID", rowCusId["T03_ACCOUNT_ID"].ToString(), ParameterDirection.Input, DbType.String);
                        dbmanager.AddParameter(2, "pD1", Utility._d(pRequestT.DateFrom), ParameterDirection.Input, DbType.Date);
                        dbmanager.AddParameter(3, "pD2", Utility._d(pRequestT.DateTo), ParameterDirection.Input, DbType.Date);

                        dt2 = dbmanager.ExecuteDataTable(CommandType.StoredProcedure, "T05_CASH_ACCOUNT_LOG_PKG.Cust_Statement_Arc");
                        if (dbmanager._ErrorText.Length > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { dbmanager._ErrorText.ToString() });
                            dbmanager._ErrorText = new StringBuilder("");
                        }
                        if (dt2 == null) return;

                        DataTable dt3 = new DataTable();
                        bool chequeReversals = bool.Parse(ConfigurationSettings.AppSettings["filterChequeRiversals"]);
                        if (!chequeReversals)
                            dt3 = dt2.Copy();
                        else
                        {
                            DataView dv = new DataView(dt2);
                            dv.RowFilter = "action not in ('Withdraw Reverse','Deposit Reverse')";
                            dt3 = dv.ToTable();
                        }
                        if (dt3 == null) return;
                        double zOpen = 0, zDeposits = 0, zWithdraw = 0, zBuy = 0, zSell = 0, zOther = 0, zClosing = 0, zAVClosing = 0;

                        foreach (DataRow ddr in dt3.Rows)
                        {
                            if (ddr["DESCRIPTION"].ToString().Equals("Opening Balance")) zOpen = Convert.ToDouble(ddr["T05_AMOUNT"]);
                            if (Convert.ToDouble(ddr["T05_AMOUNT"]) > 0)
                                ddr["CR"] = Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (Convert.ToDouble(ddr["T05_AMOUNT"]) < 0)
                                ddr["DR"] = -Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (Convert.ToInt32(ddr["T05_AMOUNT"]) == 0)
                            {
                                ddr["CR"] = "0";
                                ddr["DR"] = "0";
                            }
                            if (ddr["Action"].ToString().Equals("Deposit")) zDeposits = zDeposits + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (ddr["Action"].ToString().Equals("Withdraw")) zWithdraw = zWithdraw + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (ddr["Action"].ToString().Equals("Buy")) zBuy = zBuy + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (ddr["Action"].ToString().Equals("Sell")) zSell = zSell + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            else if (!ddr["DESCRIPTION"].ToString().Equals("Opening Balance")) zOther = zOther + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            if (ddr["T05_AMOUNT"] != DBNull.Value)
                                zClosing = zClosing + Convert.ToDouble(ddr["T05_AMOUNT"]);
                            if (ddr["AvailableAmt"] != DBNull.Value)
                                zAVClosing = zAVClosing + Convert.ToDouble(ddr["AvailableAmt"]);
                            ddr["T05_AMOUNT"] = zClosing;
                            ddr["AvailableAmt"] = zAVClosing;
                        }

                        zDeposits = Math.Abs(zDeposits);
                        zWithdraw = Math.Abs(zWithdraw);
                        zBuy = Math.Abs(zBuy);
                        zSell = Math.Abs(zSell);                       
                       
                        string[] para = new string[] {  "pName",
                                                    "pPeriod",
                                                    "pMubasherNo",                                                    
                                                    "pCur",
                                                    "pOpenBal",
                                                    "pDeposits",
                                                    "pWithdraw",
                                                    "pBuy",
                                                    "pSell",
                                                    "pOther",                                                    
                                                    "pNIN",
                                                    "pClosing",
                                                    "PCashAC"};
                        string[] pval = new string[] {enc2.GetString(enc.GetBytes(rowCusId["CustName"].ToString())),
                                                    Utility.DateStr(pRequestT.DateFrom)+"  TO  "+Utility.DateStr(pRequestT.DateTo),
                                                    Utility.GetMubasherNo(rowCusId["M01_C1_CUSTOMER_ID"]),
                                                    rowCusId["t03_currency"].ToString(),
                                                    zOpen.ToString(),
                                                    zDeposits.ToString(),
                                                    zWithdraw.ToString(),
                                                    zBuy.ToString(),
                                                    zSell.ToString(),
                                                    zOther.ToString(),                                                   
                                                    pNIN,
                                                    zClosing.ToString(),
                                                    rowCusId["T03_ACCOUNTNO"].ToString()
                     };
                        _cr = new CrystalReport();
                        bool lCreated = _cr.ExportReport("Customer_Statement_ALAMIN.rpt", dt3, para, pval, path, true);
                        if (!lCreated)
                            lCreated = _cr.ExportReport("Customer_Statement_ALAMIN.rpt", dt3, para, pval, path, true);
                        Thread.Sleep(100);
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
                            addlist = string.Format("Created CS{0}_{1}.PDF to Customer: {3} - {2}", (pRequestT.DateFrom.Year.ToString() + Utility.Lead0(pRequestT.DateFrom.Month.ToString(), 2)), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId[1].ToString(), rowCusId["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("Cash Statement Report Created for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                        }
                        else
                        {
                            if ((_cr._ErrorText != null) && (_cr._ErrorText.Length > 0))
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { _cr._ErrorText.ToString() });
                            addlist = string.Format("FAILED Creation of CS{0}_{1}.PDF to Customer: {3} - {2}", (pRequestT.DateFrom.Year.ToString() + Utility.Lead0(pRequestT.DateFrom.Month.ToString(), 2)), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId[1].ToString(), rowCusId["CustName"].ToString());
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED.. Cash Statement Report Creation for Customer: {0} - Login: {1} - Mubasher No: {2}", rowCusId["CustName"].ToString(), rowCusId["M01_LOGIN_ID"].ToString(), rowCusId["M01_C1_CUSTOMER_ID"].ToString()) });
                        }
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { addlist });
                        processedCashAccounts.Add(rowCusId["T03_ACCOUNT_ID"].ToString());
                    }
                    catch(Exception exx)
                    {
                        obj.Invoke(obj.m_Delegatelog_Ex, new object[] { exx, "Exception Occured!" });
                    }
                    finally
                    {
                        i++;
                    }
                }
                m_form.Invoke(m_form.m_Delegatelog, new object[] { "Cash Statement Report Creation Over" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
            catch (Exception ex)
            {
                obj.Invoke(obj.m_Delegatelog_Ex, new object[] { ex, "Exception Occured!" });
            }
            }
        }
 }
