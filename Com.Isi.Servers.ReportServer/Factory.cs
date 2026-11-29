using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    public class Factory
    {
        public static string ClassName;
        public Factory() { }
        public AbstractReportJob GetReportJob(JobDefinition GetJob)
        {
            object obj = null;
            if(GetJob.ClassDefinition.Equals("MainReportJob"))
            {
                Type typecls = Type.GetType("Com.Isi.Servers.ReportServer.MainReportJob");
                if(typecls.IsClass)
                    obj = Activator.CreateInstance(typecls);
            }
            else
                obj = DynamicInvoker.GetInstance(GetJob.ClassDefinition, true);
            return (AbstractReportJob)obj;
        }
    }
}
