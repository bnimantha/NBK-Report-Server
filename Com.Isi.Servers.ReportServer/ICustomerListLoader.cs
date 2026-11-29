using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace Com.Isi.Servers.ReportServer
{
    public interface ICustomerListLoader
    {
       DataSet LoadCustomerList(int pBranch,int pInstitution);
    }
}
