using System;
using System.Collections.Generic;
using System.Text;

namespace Com.Isi.Servers.ReportServer
{
    public class ReportRequest
    {
        public  JobDefinition[] SetJobList;
        public  DateTime DateFrom;
        public  DateTime DateTo;

        public ReportRequest() { }

        public ReportRequest(JobDefinition[] pJobList, DateTime pDateFrom, DateTime pDateTo)
        {
            SetJobList = pJobList;
            DateFrom = pDateFrom;
            DateTo = pDateTo;
        } 

        public JobDefinition[] GSetJobList()
        {
            return SetJobList;
        }

        public JobDefinition GetJobDefinitionByName(string pJob)
        {
            return GetJobDefinitionByName(pJob, SetJobList);
        }

        public JobDefinition GetJobDefinitionByName(string pJob, JobDefinition[] pJobList)
        {
            JobDefinition job = null;
            if (pJobList != null && pJobList.Length > 0)
            {
                foreach (JobDefinition j in pJobList)
                {
                    if (j.ReportName.Equals(pJob))
                    {
                        job = j;
                        break;
                    }
                    else
                        job = GetJobDefinitionByName(pJob, j.JobList);
                }
            }
            return job;
        }
    }
}
