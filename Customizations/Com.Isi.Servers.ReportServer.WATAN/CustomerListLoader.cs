using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    public class CustomerListLoader : ICustomerListLoader
    {
        #region ICustomerListLoader Members

        public DataSet LoadCustomerList(int pBranch, int pInstitution)
        {
            try
            {
                 string CusSql = "";
                StringBuilder sb = new StringBuilder();
                sb.Append("select * from M01_CUSTOMER_ACCOUNTS_V");

                //if (pInstitution != -1)
                //{
                //    sb.Append(string.Format(" WHERE M01_OWNER_ID = {0}", pInstitution.ToString()));

                //    if (pBranch != -1)
                //    {
                //        sb.Append(string.Format(" AND M01_LOCATIONS_ID={0}", pBranch.ToString()));
                //    }
                //}

                sb.Append(" ORDER BY m01_login_id desc");
                CusSql = sb.ToString();               
                
                DataAccess dbManager = new DataAccess();
                DataSet lCustomerList = dbManager.ExecuteDataSet(CommandType.Text, CusSql);
                if (dbManager._ErrorText.Length > 0)
                    LogManager.Log(dbManager._ErrorText.ToString());
                return lCustomerList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion
    }
}
