using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Collections.Specialized;
using System.Data;
using System.Collections;
using Com.Isi.Common.iTextSharp.text;
using Com.Isi.Common.iTextSharp.text.pdf;
using System.Configuration;

namespace Com.Isi.Servers.ReportServer.Utils
{
    public class CrystalReport
    {
        private static bool zCheckUpdates = false;
        private DiskFileDestinationOptions dOpt;
        private ExportOptions eO;
        private static ReportDocument oRpt = new ReportDocument();
        public StringBuilder _ErrorText;
        public StringBuilder _InfoText;
     
        #region Report Parameters
        const string reportFieldGraphicLocation = "pLogoGraphicLocation";
        const string reportFieldInstituteNameEn = "pInstituteNameEn";
        const string reportFieldInstituteNameAr = "pInstituteNameAr";
        const string reportFieldInstituteAddressEn = "pInstituteAddressEn";
        const string reportFieldInstituteAddressAr = "pInstituteAddressAr";
        const string reportFieldInstituteTel = "pInstituteTel";
        const string reportFieldInstituteFax = "pInstituteFax";
        const string reportFieldInstituteEmail = "pInstituteEmail";
        const string reportFieldInstituteWeb = "pInstituteWeb";
        const string reportFieldProductNameEn = "pInstituteProductNameEn";
        const string reportFieldProductNameAr = "pInstitueProductNameAr";
        #endregion

        public CrystalReport() { }


        private void SetCurrentValuesForParameterField(ReportDocument reportDocument, string[] pFields, string[] pVal)
        {
            try
            {

                List<string> fieldList = new List<string>();
                List<string> valueList = new List<string>();

                if (pFields != null && pFields.Length > 0)
                {
                    fieldList.AddRange(pFields);
                    valueList.AddRange(pVal);
                }
                // Report Graphic Location
                fieldList.Add(reportFieldGraphicLocation);
                valueList.Add(@"C:\");

                fieldList.Add(reportFieldInstituteNameEn);
                valueList.Add("");

                fieldList.Add(reportFieldInstituteNameAr);
                valueList.Add("");

                fieldList.Add(reportFieldInstituteAddressEn);
                valueList.Add("");

                fieldList.Add(reportFieldInstituteAddressAr);
                valueList.Add("");

                fieldList.Add(reportFieldInstituteTel);
                valueList.Add("");

                fieldList.Add(reportFieldInstituteFax);
                valueList.Add("");

                fieldList.Add(reportFieldInstituteEmail);
                valueList.Add("");

                fieldList.Add(reportFieldInstituteWeb);
                valueList.Add("");

                fieldList.Add(reportFieldProductNameEn);
                valueList.Add("");

                fieldList.Add(reportFieldProductNameAr);
                valueList.Add("");

                pFields = fieldList.ToArray();
                pVal = valueList.ToArray();

                for (int i = 0; i < pFields.Length; i++)
                {
                    if (reportDocument.ParameterFields.Find(pFields[i], "") == null) continue;
                    ParameterFieldDefinitions parameterFieldDefinitions = reportDocument.DataDefinition.ParameterFields;
                    ParameterValues currentParameterValues = new ParameterValues();
                    ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
                    parameterDiscreteValue.Value = pVal[i];
                    currentParameterValues.Add(parameterDiscreteValue);
                    ParameterFieldDefinition parameterFieldDefinition = parameterFieldDefinitions[pFields[i]];
                    parameterFieldDefinition.ApplyCurrentValues(currentParameterValues);
                }
            }
            catch (Exception ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }
        }
        public bool ExportReport(string pReportName, DataTable pDT, string[] pFields, string[] pVal, string pFilenName)
        {
            return this.ExportReport(pReportName, pDT, pFields, pVal, pFilenName, false);
        }

        public bool ExportReport(string pReportName, DataTable pDT, string[] pFields, string[] pVal, string pFilenName, bool shouldMerge)
        {
            return this.ExportReport(pReportName, pDT, pFields, pVal, pFilenName, shouldMerge, null);
        }

        public bool ExportReport(string pReportName, DataTable pDT, string[] pFields, string[] pVal, string pFilenName, bool shouldMerge, Hashtable ht)
        {
            oRpt = null;
            oRpt = new ReportDocument();
            string mainFile = "";
            bool firstTime = true;
            string str = null;
            _ErrorText = new StringBuilder();
            _InfoText = new StringBuilder();
            string lFileName = pFilenName;
            try
            {
                if (shouldMerge)
                {
                    //Check whether the file exists in the Export Folder
                    if (File.Exists(pFilenName))
                    {
                        mainFile = pFilenName;
                        str = mainFile.Substring(0, (mainFile.ToUpper().LastIndexOf(".PDF")));
                        if (!String.IsNullOrEmpty(str))
                        {
                            pFilenName = str + "_TEMP.PDF";
                        }

                        firstTime = false;
                    }
                }
                string path = string.Format("{0}\\Reports", Settings.APPLICATION_PATH);

                oRpt.Load(path + "\\" + pReportName);
                if (pDT != null)
                    oRpt.SetDataSource(pDT);
                if (ht != null)
                {
                    if (ht.Count > 0)
                    {
                        foreach (string s in ht.Keys)
                        {
                            try
                            {
                                oRpt.Subreports[s].SetDataSource((DataTable)ht[s]);
                            }
                            catch (Exception ex)
                            {
                                if (!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off))
                                    _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
                            }
                        }
                    }
                }
                SetCurrentValuesForParameterField(oRpt, pFields, pVal);

                dOpt = new DiskFileDestinationOptions();
                eO = new ExportOptions();
                eO.ExportDestinationType = ExportDestinationType.DiskFile;
                eO.FormatOptions = null;

                eO.ExportFormatType = ExportFormatType.PortableDocFormat;
                dOpt.DiskFileName = pFilenName;
                eO.DestinationOptions = dOpt;
                oRpt.Export(eO);
                if (!firstTime)
                {
                    string[] sPath = { mainFile, pFilenName };
                    MergePDF(sPath, str);
                    if (!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off))
                        _InfoText.AppendLine(string.Format("Report Merged to {0}.", lFileName));
                }
                return true;
            }
            catch (System.Runtime.InteropServices.COMException exx)
            {
                if (!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off))
                    _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), exx.ToString()));
                return false;
            }
            catch (CrystalDecisions.CrystalReports.Engine.InternalException exxx)
            {
                if (!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off))
                    _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), exxx.ToString()));
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                if (!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off))
                    _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
                return false;
            }
            finally
            {
                try
                {
                    oRpt.Close();
                }
                catch (Exception ee)
                {
                    _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ee.ToString()));
                }
            }
        }
        private void MergePDF(string[] sPath, string newFile)
        {
            try
            {
                string file = newFile;
                newFile = newFile + "_NEW.PDF";
                Document _masterReportDocument = new Document(PageSize.A4);
                PdfWriter _pdfWriter = PdfWriter.GetInstance(_masterReportDocument, File.Open(newFile, FileMode.OpenOrCreate));


                Int32 i = 0;
                for (i = 0; i < sPath.Length; i++)
                {
                    System.IO.FileStream filestream = new System.IO.FileStream(sPath[i], System.IO.FileMode.Open);
                    AddFileInDocument(filestream, _masterReportDocument, _pdfWriter);
                    filestream.Close();
                    filestream = null;
                }

                _masterReportDocument.Close();
                File.Copy(newFile, file + ".PDF", true);
                File.Delete(newFile);
                File.Delete(file + "_TEMP.PDF");
            }
            catch (Exception ex)
            {
                if(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off))
                    _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }

        }

        private void AddFileInDocument(System.IO.Stream fileStream, Document _masterReportDocument, PdfWriter _pdfWriter)
        {
            PdfReader pdfReader = null;

            if (fileStream is MemoryStream)
            {
                pdfReader = new PdfReader(((MemoryStream)fileStream).ToArray());
            }
            else
            {
                pdfReader = new PdfReader(fileStream);
            }

            for (Int32 pageIndex = 1; pageIndex <= pdfReader.NumberOfPages; pageIndex++)
            {
                _masterReportDocument.SetPageSize(pdfReader.GetPageSize(pageIndex));
                if (_masterReportDocument.IsOpen() == false)
                {
                    _masterReportDocument.Open();
                }
                else
                {
                    _masterReportDocument.NewPage();
                }
                PdfImportedPage pdfImportedPage = _pdfWriter.GetImportedPage(pdfReader, pageIndex);
                _pdfWriter.DirectContent.AddTemplate(pdfImportedPage, -0f, -0f);
                pdfImportedPage = null;
            }
        }

        public void TradeExportReport(string pReportName, string[] pFields, string[] pVal, string pFilenName, Hashtable htSubreports)
        {
            oRpt.Load(Settings.APPLICATION_PATH + "\\Reports\\" + pReportName);

            foreach (string s in htSubreports.Keys)
            {
                oRpt.Subreports[s].SetDataSource((DataTable)htSubreports[s]);

            }
            //crystalReportViewer1.ReportSource = oRpt;
            SetCurrentValuesForParameterField(oRpt, pFields, pVal);
            ExportReport(oRpt, pFilenName);
        }



        public bool ExportReport(ReportDocument oRPT, string pFileName)
        {
            try
            {
                dOpt = new DiskFileDestinationOptions();
                eO = new ExportOptions();
                eO.ExportDestinationType = ExportDestinationType.DiskFile;
                eO.FormatOptions = null;

                eO.ExportFormatType = ExportFormatType.PortableDocFormat;
                dOpt.DiskFileName = pFileName;
                eO.DestinationOptions = dOpt;
                oRpt.Export(eO);
                return true;
            }

            catch (Exception ex)
            {
                oRpt = null;
                oRpt = new ReportDocument();
                if (!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off))
                    _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
                return false;
            }
        }
    }
}
