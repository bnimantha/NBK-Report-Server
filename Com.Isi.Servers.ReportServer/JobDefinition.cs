using System;
using System.Collections.Generic;
using System.Text;

namespace Com.Isi.Servers.ReportServer
{
    public class JobDefinition
    {
        public  string ReportName;
        public  string ReportFileName;
        public  string ClassDefinition;
        public string ReportExportName;       
        public  JobDefinition[] JobList;
        public bool Selected;
        public string Filter;
        public string DueDate;
        public JobDefinition() { }

        public JobDefinition(String pName, String pClassDef, String pRptFile, string pExportName)
        {
            ReportName = pName;
            ReportFileName = pRptFile;
            ClassDefinition = pClassDef;
            Selected = false;          
            ReportExportName = pExportName;
            Filter = string.Empty;
        }

        public void SetJobList(JobDefinition[] pJobList)
        {
            JobList = pJobList;
        }
    }
}
