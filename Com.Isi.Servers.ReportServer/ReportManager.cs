
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.IO;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    public class ReportManager
    {
        private Factory factory;
        private Queue printque;
        private ReportRequest pRequestT;
        private ReportServer _Obj;
        private DataTable customersInInstitution = null;

        public ReportManager()
        {
            printque = new Queue();
        }

        public Queue ReportQueue
        {
            get { return printque; }
            set { printque = value; }
        }

        public void GenerateReports(ReportRequest pRequest, ReportServer obj, DataSet pCustomerList, DataTable customers)
        {
            try
            {
                _Obj = obj;
                obj.Invoke(obj.m_DelegatelistString, new object[] { "Report Generation Started." });
                obj.Invoke(obj.m_Delegatelog_Trace, new object[] { "Report Generation Started.", TraceLevel.Info });
                factory = new Factory();
                pRequestT = pRequest;
                string rptpath = "";
                int count = 0;
                customersInInstitution = customers;

                AddtoQueue(pRequest.SetJobList, pRequest.DateFrom, pRequest.DateTo);

                count = printque.Count;
                for (int i = 0; i < count; i++)
                {
                    AbstractReportJob report = (AbstractReportJob)printque.Dequeue();
                    report.execute(pRequest, pCustomerList.Tables[0], obj);
                }
                obj.Invoke(obj.m_DelegatelistString, new object[] { "Report Generation Over." });
                obj.Invoke(obj.m_Delegatelog_Trace, new object[] { "Report Generation Over.", TraceLevel.Info });
            }
            catch (Exception e)
            {
                obj.Invoke(obj.m_Delegatelog_Ex, new object[] { e, "Error Occured in Report Generation!" });
                obj.Invoke(obj.m_DelegatelistString, new object[] { "Error Occured in Report Generation!" });

            }
        }

        private void AddtoQueue(JobDefinition[] jobList, DateTime frmDate, DateTime toDate)
        {
            string rptpath = "";
            if (jobList != null)
            {
                for (int i = 0; i < jobList.Length; i++)
                {
                    if (jobList[i].Selected)
                    {
                        rptpath = CreateExportFolders(frmDate, toDate, jobList[i].ReportExportName, jobList[i]);
                        if (rptpath == null)
                        {
                            _Obj.Invoke(_Obj.m_DelegateThreadFinished, new object[] { true });
                            return;
                        }
                        AbstractReportJob report = factory.GetReportJob(jobList[i]);
                        report.ReportPath = rptpath;
                        report.Filter = jobList[i].Filter;
                        printque.Enqueue(report);
                    }
                    AddtoQueue(jobList[i].JobList, frmDate, toDate);
                }
            }
        }

        private string CreateExportFolders(DateTime pD1, DateTime pD2, string RptName, JobDefinition b)
        {
            try
            {
                string folderDL = Settings.REPORT_EXPORT_PATH;
                if (!Directory.Exists(folderDL))
                {
                    try
                    {
                        Directory.CreateDirectory(folderDL);
                    }
                    catch (Exception exx)
                    {
                        _Obj.Invoke(_Obj.m_Delegatelog, new object[] { string.Format("Invalid Report Export Path - [{1}]! {0}", exx.Message, Settings.REPORT_EXPORT_PATH) });
                        _Obj.Invoke(_Obj.m_DelegatelistString, new object[] { string.Format("Report Export Path [{0}] is not a valid path.", Settings.REPORT_EXPORT_PATH) });
                        _Obj.Invoke(_Obj.m_DelegatelistString, new object[] { "Unable to proceed with report generation." });
                        return null;
                    }
                }
                string path = "";
                if (RptName.Equals("KCC"))
                    path = string.Empty;
                else if (RptName.Equals("KCCW"))
                    path = string.Empty;
                else if (Settings.CLIENT_LOCATION.Equals("SFB"))
                    path = string.Format("{0}{1}{2}", RptName, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));
                else if (Settings.CLIENT_LOCATION.Equals("NBK"))
                {
                    switch (RptName)
                    {
                        case "PE":
                            {
                                if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4")
                                {                                   
                                    path = string.Format("{0}_{1}{2}{3}_{4}", "PE_WIC", DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"), "AR");
                                }
                                break;
                            }
                           
                        case "PE_MARGIN":
                            path = string.Format("{0}_{1}{2}{3}", RptName,  DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"));
                            break;
                        case "NB":
                        case "PEX":
                            path = string.Format("{0}_{1}{2}{3}{4}", RptName, Settings.CLIENT_LOCATION, DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"));
                            break;
                        case "DR":
                        case "PN":
                        case "SC":
                            path = string.Empty;
                            break;
                        case "PE_PLEDGE":
                            path = string.Format("{0}", RptName);
                            break;
                        case "CS":
                            {
                                if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4")
                                {
                                    path = string.Format("{0}_{1}{2}{3}", "CS_WIC_EN", DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"));
                                }
                                break;
                            }
                        case "CS_SUB":
                        case "HS":
                            {
                                if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4")
                                {
                                    path = string.Format("{0}_{1}{2}{3}", "HS_WIC_EN", DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"));
                                }
                                break;
                            }
                        case "HS_SUB":
                            path = string.Format("{0}_{1}{2}{3}", RptName, Settings.CLIENT_LOCATION, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));
                            break;
                        case "AGM":
                           // path = string.Format("{0}_{1}{2}{3}", RptName,  pD1.Year.ToString("0000"), pD1.Month.ToString("00"), pD1.Day.ToString("00"));
                            break;
                        case "OC_AX":                            
                            break;
                        default:
                            path = string.Format("{0}_{1}{2}{3}{4}", RptName, Settings.CLIENT_LOCATION, pD1.Year.ToString("0000"), pD1.Month.ToString("00"), pD1.Day.ToString("00"));
                            break;
                        case "CR":
                            path = string.Format("{0}_{1}{2}{3}", RptName, DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"));
                            break;
                    }
                }
                else if (Settings.CLIENT_LOCATION.Equals("KFIC"))
                {
                    switch (RptName)
                    {
                        case "AD":
                            path = string.Format("{0}_{1}{2}{3}{4}", RptName, Settings.CLIENT_LOCATION, DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"));
                            break;
                        default:
                            path = string.Format("{0}_{1}{2}{3}", RptName, Settings.CLIENT_LOCATION, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));
                            break;
                    }
                }
                else if (Settings.CLIENT_LOCATION.Equals("SHARQ"))
                {
                    switch (RptName)
                    {
                        case "CS":
                            path = string.Format("{0}_{1}{2}{3}", RptName, Settings.BranchCode, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));
                            break;
                        case "HS":
                            path = string.Format("{0}_{1}{2}{3}", RptName, Settings.BranchCode, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));
                            break;
                        default:
                            path = string.Format("{0}_{1}{2}{3}", RptName, Settings.CLIENT_LOCATION, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));
                            break;
                    }
                }
                else if (Settings.CLIENT_LOCATION.Equals("MEFBC"))
                {
                    switch (RptName)
                    {
                        case "CS":
                            path = string.Format("{0}_{1}{2}{3}", RptName, Settings.BranchCode, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));
                            break;
                        case "HS":
                            path = string.Format("{0}_{1}{2}{3}", RptName, Settings.BranchCode, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));
                            break;
                        default:
                            path = string.Format("{0}_{1}{2}{3}", RptName, Settings.CLIENT_LOCATION, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));
                            break;
                    }
                }
                else
                    path = string.Format("{0}_{1}{2}{3}", RptName, Settings.CLIENT_LOCATION, pD1.Year.ToString("0000"), pD1.Month.ToString("00"));

                if (string.IsNullOrEmpty(path))
                    return path;
                //If the folder already contains exported reports, delete the files relevant to the selected institution
                if (Directory.Exists(folderDL + "\\" + path + "\\"))
                {
                    try
                    {
                        if (Directory.GetFiles(folderDL + "\\" + path + "\\").Length > 0)
                        {
                            if (b.ReportName.Equals("Holding Report") || b.ReportName.Equals("Cash Statement Report") || b.ReportName.Equals("Holding Report - Normal") || b.ReportName.Equals("Holding Statement - Sub Portfolio") || b.ReportName.Equals("Cash Statement Report - Normal"))
                            {

                                foreach (string file in Directory.GetFiles(folderDL + "\\" + path + "\\"))
                                {
                                    string[] arr = Path.GetFileName(file).Split('_');
                                    string loginID = "";
                                    string[] a = null;
                                    if (arr != null && arr.Length > 0)
                                    {
                                        if (b.ReportName.Equals("Holding Statement - Sub Portfolio") || b.ReportName.Equals("Holding Report - Normal"))
                                        {
                                            a = arr[2].ToString().Split('.');
                                        }
                                        else
                                        {
                                            a = arr[1].ToString().Split('.');
                                        }
                                        if (a != null && a.Length > 0)
                                            loginID = a[0].ToString();
                                    }
                                    DataRow[] cust = customersInInstitution.Select(string.Format("M01_LOGIN_ID = {0}", loginID));
                                    if (cust != null && cust.Length > 0)
                                    {
                                        File.Delete(file);
                                    }
                                }
                            }
                            else if (b.ReportName.Equals("Trading Report"))
                            {

                                foreach (string file in Directory.GetFiles(folderDL + "\\" + path + "\\"))
                                {
                                    string[] arr = Path.GetFileName(file).Split('_');
                                    string loginID = "";
                                    if (arr != null && arr.Length > 0)
                                    {
                                        string[] a = arr[1].ToString().Split('.');
                                        if (a != null && a.Length > 0)
                                            loginID = a[0].ToString();
                                    }
                                    DataRow[] cust = customersInInstitution.Select(string.Format("M01_PRIMARY_INVESTOR_NO = '{0}'", loginID));
                                    if (cust != null && cust.Length > 0)
                                    {
                                        File.Delete(file);
                                    }
                                }
                            }
                            else if (b.ReportName.Equals("Portfolio Evaluation Report-XML") || b.ReportName.Equals("Sub Portfolio Evaluation Report-XML"))
                            {
                                foreach (string file in Directory.GetFiles(folderDL + "\\" + path + "\\"))
                                {
                                    string[] arr = Path.GetFileName(file).Split('.');
                                    string custName = "";
                                    if (arr != null && arr.Length > 0)
                                    {
                                        string[] a = arr[0].Split(',');
                                        if (a != null && a.Length > 0)
                                        {
                                            custName = a[1].Substring(a[1].IndexOf(' ') + 1);
                                        }
                                    }

                                    DataRow[] cust = customersInInstitution.Select(string.Format("CUSTNAME = '{0}'", custName));
                                    if (cust != null && cust.Length > 0)
                                    {
                                        File.Delete(file);
                                    }
                                }
                            }                            
                            else
                            {
                                foreach (string file in Directory.GetFiles(folderDL + "\\" + path + "\\"))
                                {
                                    string[] arr = Path.GetFileName(file).Split('.');
                                    string mubasherNo = "";
                                    if (arr != null && arr.Length > 0)
                                    {
                                        mubasherNo = arr[0].Substring(b.ReportExportName.Length);
                                        mubasherNo = mubasherNo.Trim('_');

                                        if (Settings.CLIENT_LOCATION.Equals("NBK"))
                                        {
                                            string[] values = mubasherNo.Split('_');
                                            mubasherNo = values[0];
                                        }
                                    }
                                    if (!string.IsNullOrEmpty(mubasherNo))
                                    {
                                        DataRow[] cust = customersInInstitution.Select(string.Format("M01_C1_CUSTOMER_ID = {0}", mubasherNo));
                                        if (cust != null && cust.Length > 0)
                                        {
                                            File.Delete(file);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception exx)
                    {
                        _Obj.Invoke(_Obj.m_Delegatelog, new object[] { string.Format("Old Report files for Institution could not be deleted. - Exception : {0}", exx.Message) });
                        _Obj.Invoke(_Obj.m_DelegatelistString, new object[] { exx.Message });
                        _Obj.Invoke(_Obj.m_DelegatelistString, new object[] { "Old Report files for Institution could not be deleted. Unable to proceed with the report generation." });
                        return null;
                    }
                }

                string reportFullPath = folderDL + "\\" + path + "\\";
                if (!Directory.Exists(reportFullPath))

                    if (path.Contains("PE_WIC"))
                    {
                        string rpt = string.Format("{0}_{1}{2}{3}_{4}", "PE_WIC", DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"), "EN");
                        Directory.CreateDirectory(reportFullPath);
                        rpt = folderDL + "\\" + rpt + "\\";
                        Directory.CreateDirectory(rpt);
                    }
                     else if (path.Contains("CS_") || path.Contains("HS_") )
                    {
                        if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4" && path.Contains("CS_"))
                        {
                            string rpt = string.Format("{0}_{1}{2}{3}_{4}", RptName, Settings.CLIENT_LOCATION, pD1.Year.ToString("0000"), pD1.Month.ToString("00"),"AR");
                            rpt = string.Format("{0}_{1}{2}{3}", "CS_WIC_AR", DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"));
                            Directory.CreateDirectory(reportFullPath);
                            rpt = folderDL + "\\" + rpt + "\\";
                            Directory.CreateDirectory(rpt);
                        }    
                        else if (Settings.USER_SELECTED_INSTITUTE.ToString() == "4" && path.Contains("HS_"))
                        {
                            string rpt = string.Format("{0}_{1}{2}{3}_{4}", RptName, Settings.CLIENT_LOCATION, pD1.Year.ToString("0000"), pD1.Month.ToString("00"), "AR");
                            rpt = string.Format("{0}_{1}{2}{3}", "HS_WIC_AR", DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"));
                            Directory.CreateDirectory(reportFullPath);
                            rpt = folderDL + "\\" + rpt + "\\";
                            Directory.CreateDirectory(rpt);
                        }
                        else Directory.CreateDirectory(reportFullPath);
                    }
                    else if  (path.Contains("CR_"))
                    {
                        if (Settings.USER_SELECTED_INSTITUTE.ToString() == "1")
                        {
                            string rpt = string.Format("{0}_{1}{2}{3}_{4}", RptName, DateTime.Today.Year.ToString("0000"), DateTime.Today.Month.ToString("00"), DateTime.Today.Day.ToString("00"), "AR");
                            Directory.CreateDirectory(reportFullPath);
                            rpt = folderDL + "\\" + rpt + "\\";
                            Directory.CreateDirectory(rpt);
                        }
                    }
                    else
                    {
                        Directory.CreateDirectory(reportFullPath);
                    }

                
                _Obj.Invoke(_Obj.m_Delegatelog_Trace, new object[] { string.Format("Export Folder '{0}' is Ready.", path), TraceLevel.Info });
                return path;
            }
            catch (Exception ex)
            {
                _Obj.Invoke(_Obj.m_Delegatelog, new object[] { string.Format("Exception Occured in Export Folder Creation! {0}", ex.Message) });
                _Obj.Invoke(_Obj.m_DelegatelistString, new object[] { ex.Message });
                return "";
            }
        }
    }
}
