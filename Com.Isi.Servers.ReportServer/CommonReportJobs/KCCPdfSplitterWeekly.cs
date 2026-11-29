using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    public class KCCPdfSplitterWeekly : AbstractReportJob
    {
        public static int hs = 0;
        ManualResetEvent m_EventStop;
        ManualResetEvent m_EventStopped;
        ReportServer m_form;
        static ReportRequest pRequestT;
        string msgList = string.Empty;
        string processMsg = string.Empty;
        string saveMsg = string.Empty;
        string exportReportPath = string.Empty;
        string exportRepPathWithoutIP = string.Empty;
        string directoryPath = string.Empty;
        string filePathWithoutIP = string.Empty;
        int processValue = 0;
        string fileName = string.Empty;
        DataAccess dbmanager;
        private bool hasCreated = false;
        private string key;
        private string Location_id = string.Empty;

        public override void execute(ReportRequest pRequest, ReportServer obj, int r) { hs = r; }

        public override void execute(ReportRequest pRequest, DataTable pCustomerList, ReportServer obj)
        {
            try
            {
                m_form = obj;
                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "KCC Weekly PDF file splitting started.", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "KCC Weekly PDF file splitting started." });
                m_EventStop = obj.m_EventStopThread;
                m_EventStopped = obj.m_EventThreadStopped;
                m_form = obj;
                pRequestT = pRequest;
                bool isSuccess = true;

                if (!File.Exists(Settings.KCC_WEEKLY_PDF_FILE_PATH))
                {
                    m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("KCC Weekly PDF file '{0}' not found.", Settings.KCC_WEEKLY_PDF_FILE_PATH), TraceLevel.Info });
                    m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("KCC Weekly PDF file '{0}' not found.", Settings.KCC_WEEKLY_PDF_FILE_PATH) });
                    m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
                    return;
                }

                string txtFile = PdfProcessor.GetTextFileFromPdf(Settings.KCC_WEEKLY_PDF_FILE_PATH);
                List<string> stringList = PdfProcessor.ReadDataFile(txtFile);
                File.Delete(txtFile);
                Location_id = string.IsNullOrEmpty(Settings.BranchCode) ? Settings.CLIENT_LOCATION : Settings.BranchCode;

                DateTime reportDate = PdfProcessor.GetWeeklyReportDate(stringList);
                if (!string.IsNullOrEmpty(Settings.FTPServer))
                {
                    this.directoryPath = string.Format("{0}_{1}{2}{3}{4}", "KCCW", Location_id, reportDate.Year.ToString("0000"), reportDate.Month.ToString("00"), reportDate.Day.ToString("00"));
                    this.ReportPath = string.Format("{0}/{1}", Settings.FTP_FULL_PATH, this.directoryPath);
                    this.filePathWithoutIP = string.Format("{0}/{1}", Settings.FTP_DIRECTORY, this.directoryPath);
                }
                else
                {
                    this.ReportPath = Path.Combine(Settings.REPORT_EXPORT_PATH, string.Format("{0}_{1}{2}{3}{4}", "KCCW", Location_id, reportDate.Year.ToString("0000"), reportDate.Month.ToString("00"), reportDate.Day.ToString("00")));
                    if (!Directory.Exists(this.ReportPath))
                        Directory.CreateDirectory(this.ReportPath);
                }

                Dictionary<string, InvestorPDFDoc> customers = PdfProcessor.SplitWeeklyCustomers(stringList);

                #region Loop through each customer and export report

                int i = 1;
                PdfProcessor.directoryExists = false;
                dbmanager = new DataAccess();

                foreach (KeyValuePair<string, InvestorPDFDoc> drCustomer in customers)
                {
                    try
                    {
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "---------------------------------------------------------------------------------------------", TraceLevel.Verbose });

                        if (!string.IsNullOrEmpty(Settings.FTPServer))
                        {
                            byte[] b = Encoding.ASCII.GetBytes(drCustomer.Key.ToString());

                            key = Encoding.UTF8.GetString(b);
                            key = key.TrimStart('?');

                            fileName = string.Format("KCCW_{0}", key).Trim();
                            exportReportPath = string.Format("{0}\\KCCW_{1}.PDF", this.ReportPath, key).Trim();
                            exportRepPathWithoutIP = string.Format("{0}/KCCW_{1}.PDF", this.filePathWithoutIP, key).Trim();
                        }
                        else
                            exportReportPath = string.Format("{0}\\KCCW_{1}.PDF", this.ReportPath, drCustomer.Key.Trim()).Trim();


                        if (drCustomer.Value.PageCount > 0)
                        {
                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "Before Exporting Report.", TraceLevel.Verbose });

                            int start = drCustomer.Value.StartPage;
                            int end = start + drCustomer.Value.PageCount - 1;

                            if (!string.IsNullOrEmpty(Settings.FTPServer))
                                hasCreated = PdfProcessor.ExtractPagesFTP(Path.Combine(Settings.REPORT_EXPORT_PATH, Settings.KCC_WEEKLY_PDF_FILE_PATH), exportReportPath, start, end, this.ReportPath);
                            else
                                hasCreated = PdfProcessor.ExtractPages(Path.Combine(Settings.REPORT_EXPORT_PATH, Settings.KCC_WEEKLY_PDF_FILE_PATH), exportReportPath, start, end);

                            m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "After Exporting Report.", TraceLevel.Verbose });

                            if (m_EventStop.WaitOne(0, true))
                            {
                                m_EventStopped.Set();
                                return;
                            }

                            //Display Messages and Update Controls
                            processMsg = string.Format("Processing KCC Weekly PDF Report file {0} of {1}", i, customers.Count);
                            m_form.Invoke(m_form.m_Delegatelblprocess, new Object[] { processMsg });

                            saveMsg = string.Format("Saving to {0}", this.ReportPath);
                            m_form.Invoke(m_form.m_Delegatelblsaving, new Object[] { saveMsg });

                            processValue = Convert.ToInt32(i * (100.0 / customers.Count));
                            m_form.Invoke(m_form.m_Delegateprogress, new Object[] { processValue });

                            //Update Message List according to status and display
                            if (hasCreated)
                            {
                                msgList = string.Format("Created {0} to Customer: {1}", exportReportPath, drCustomer.Key);
                                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { string.Format("KCC Weekly PDF Report Created for Customer: {0}", drCustomer.Key), TraceLevel.Info });

                                dbmanager._ErrorText = new StringBuilder("");
                                dbmanager.CreateParameters(7);
                                dbmanager.AddParameter(0, "pke14_inst_id", obj._Institution, ParameterDirection.Input, DbType.Int64);
                                dbmanager.AddParameter(1, "pke14_investor_no", key, ParameterDirection.Input, DbType.String);
                                dbmanager.AddParameter(2, "pke14_fille_name", fileName, ParameterDirection.Input, DbType.String);
                                dbmanager.AddParameter(3, "pke14_fille_type", 1, ParameterDirection.Input, DbType.Int64);
                                dbmanager.AddParameter(4, "pke14_file_path", exportRepPathWithoutIP, ParameterDirection.Input, DbType.String);
                                dbmanager.AddParameter(5, "pke14_file_date", Utility._d(reportDate), ParameterDirection.Input, DbType.Date);
                                dbmanager.AddParameter(6, "pke14_is_weekly", 1, ParameterDirection.Input, DbType.Int64);

                                dbmanager.ExecuteNonQuery(CommandType.StoredProcedure, "pkg_dc_ke14_kcc_pdf_split_file.ke14_add");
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
                            }
                            else//Failed to export report
                            {
                                isSuccess = false;
                                msgList = string.Format("FAILED Creation {0} to Customer:{1}", exportReportPath, drCustomer.Key);
                                m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("FAILED. KCC Weekly PDF Report Creation for Customer: {0}", drCustomer.Key) });
                            }
                        }
                        else//Unable to retrieve Cash or Portfolio Details
                        {

                            msgList = string.Format("No Data for Customer:{0}", drCustomer.Key);
                            m_form.Invoke(m_form.m_Delegatelog, new object[] { string.Format("No Data for Customer: {0}. KCC Weekly PDF Report Not Created.", drCustomer.Key) });
                        }

                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { msgList });
                    }
                    catch (Exception exx)
                    {
                        isSuccess = false;
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });
                        m_form.Invoke(obj.m_Delegatelog, new object[] { string.Format("Exception Occured! - {0}", exx.Message) });
                    }
                    finally
                    {
                        i++;
                    }
                }
                #endregion

                m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "KCC Weekly PDF file split process finished", TraceLevel.Info });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "KCC Weekly PDF file split process finished" });

                if (isSuccess)
                {
                    string archivePath = Path.Combine(Settings.REPORT_EXPORT_PATH, string.Format("KCCW_Archive_{0}", Settings.CLIENT_LOCATION));
                    try
                    {
                        if (!Directory.Exists(archivePath))
                        {
                            Directory.CreateDirectory(archivePath);
                        }
                        archivePath = Path.Combine(archivePath, string.Format("KCCW_{0}{1}{2}.pdf", reportDate.Year.ToString("0000"), reportDate.Month.ToString("00"), reportDate.Day.ToString("00")));
                        if (File.Exists(archivePath))
                            File.Delete(archivePath);
                        File.Move(Settings.KCC_WEEKLY_PDF_FILE_PATH, archivePath);
                        m_form.Invoke(m_form.m_Delegatelog_Trace, new object[] { "KCC Weekly PDF file moved to archive.", TraceLevel.Info });
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { "KCC Weekly PDF file moved to archive." });
                    }
                    catch (Exception exx)
                    {
                        m_form.Invoke(m_form.m_DelegatelistString, new object[] { "KCC Weekly file archival failed. Exception Occured!" });
                        m_form.Invoke(obj.m_Delegatelog, new object[] { string.Format("KCC Weekly file archival failed. Exception Occured! - {0}", exx.Message) });
                    }
                }
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }
            catch (Exception ex)
            {
                m_form.Invoke(m_form.m_Delegatelog_Ex, new object[] { ex, "Exception Occured!" });
                m_form.Invoke(m_form.m_DelegatelistString, new object[] { "Exception Occured!" });
                m_form.Invoke(m_form.m_DelegateThreadFinished, new object[] { false });
            }


        }
    }
}
