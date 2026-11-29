using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    public class CustomerListLoader : ICustomerListLoader
    {
        public DataSet LoadCustomerList(int pBranch, int pInstitution)
        {
            try
            {
                //2009-05-21 : Send the U05_SECURITY_ACCOUNTS_V next time release will be made for Sharq
                string CusSql = "";

                StringBuilder sb = new StringBuilder();
                sb.Append("select NAME,M01_CUSTOMER_ID,M01_C1_CUSTOMER_ID,M01_PRIMARY_INVESTOR_NO,U05_ACCOUNTNO,T03_BALANCE,u05_id,t03_currency from U05_SECURITY_ACCOUNTS_V");

                if (pInstitution != -1)
                {
                    sb.Append(string.Format(" WHERE M01_OWNER_ID = {0}", pInstitution.ToString()));

                    if (pBranch != -1)
                    {
                        sb.Append(string.Format(" AND M01_LOCATIONS_ID={0}", pBranch.ToString()));
                    }
                }

                sb.Append(" ORDER BY u05_id");
                CusSql = sb.ToString();               
                
                DataAccess dbManager = new DataAccess();
                DataSet lCustomerList = dbManager.ExecuteDataSet(CommandType.Text, CusSql);
                if (dbManager._ErrorText.Length > 0)
                    LogManager.Log(dbManager._ErrorText.ToString());
                return lCustomerList;
            }
            catch (Exception Ex)
            {
                return null;
            }
        }
    }
}
