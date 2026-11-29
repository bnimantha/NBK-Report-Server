using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Com.Isi.Servers.ReportServer.Utils;
using System.Diagnostics;

namespace Com.Isi.Servers.ReportServer
{
    public class CustomerListLoader : ICustomerListLoader
    {
        public DataSet LoadCustomerList(int pBranch,int pInstitution)
        {
            try
            {
                DataAccess dbManager = new DataAccess();
                string CusSql = "";
                StringBuilder sb = new StringBuilder();
                sb.Append("SELECT * FROM M01_CUSTOMER_ACCOUNTS_V");

                if (pInstitution != -1)
                {
                    sb.Append (string.Format(" WHERE U05_BRANCH_ID = {0}",pInstitution.ToString()));                   
                    if (pBranch != -1)
                    {
                        sb.Append(string.Format(" AND M01_SIGNUP_LOCATION={0}", pBranch.ToString()));
                    }
                    sb.Append(" and cust_status <> 8  ORDER BY m01_login_id DESC");

                }
                else
                    sb.Append(" where cust_status <> 8  ORDER BY m01_login_id DESC");

                CusSql = sb.ToString();                           
                
                DataSet lCustomerList = dbManager.ExecuteDataSet(CommandType.Text, CusSql);
                if (dbManager._ErrorText.Length > 0)
                    LogManager.Log(dbManager._ErrorText.ToString());
                if (dbManager._VerboseText.Length > 0)
                    LogManager.Log(dbManager._VerboseText.ToString(), TraceLevel.Verbose);
                return lCustomerList;
            }
            catch (Exception Ex)
            {
                return null;
            }
        }
    }
}
