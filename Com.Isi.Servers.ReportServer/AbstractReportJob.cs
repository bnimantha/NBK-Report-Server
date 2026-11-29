using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Threading;

namespace Com.Isi.Servers.ReportServer
{
    public abstract class AbstractReportJob
    {
        protected JobDefinition[] JobSet;
        protected DataSet ResultSet = null;
        public abstract void execute(ReportRequest pRequest, ReportServer obj, int r);
        public abstract void execute(ReportRequest pRequest,
                                     DataTable pCustomerList,
                                     ReportServer obj);
        private string _Path;
        private string _Filter;

        public string Filter
        {
            get { return _Filter; }
            set { _Filter = value; }
        }
        
        public string ReportPath
        {
            get { return _Path; }
            set { _Path = value;}
        }        
    }
}
