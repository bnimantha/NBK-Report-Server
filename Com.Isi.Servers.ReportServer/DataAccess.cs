using System;
using System.Collections.Generic;
using System.Text;
using System.Data.Common;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Data.Odbc;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    public class DataAccess
    {
        private DbProviderFactory ProviderFactory;
        private DbConnection DbConnection;
        private DbParameter[] Parameters;
        public StringBuilder _ErrorText;
        public StringBuilder _VerboseText;

        public DataAccess()
        {
            _ErrorText = new StringBuilder();
            _VerboseText = new StringBuilder();
            Open();
        }

        #region OpenDataBaseConnection
        private void Open()
        {
            try
            {                
                string connString;
                ProviderFactory = DbProviderFactories.GetFactory(ConfigurationSettings.AppSettings["DataProviderType"].ToString());
                DbConnection = ProviderFactory.CreateConnection();
                connString = CryptHelper.Decrypt(ConfigurationSettings.AppSettings["ConnectionString"].ToString());
                if(connString == null)
                {
                    _ErrorText.AppendLine("Error occured in decrypting the connection string. Make sure that the connection string is encrypted properly.");
                    return;
                }
                DbConnection.ConnectionString = connString;
                if (DbConnection.State != ConnectionState.Open)
                    DbConnection.Open();
            }
            catch (DbException  ex)
            {
               _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }
        }
        #endregion

        #region ExecuteDataSet
        public DataSet ExecuteDataSet(CommandType commandType, string StrSql)
        {
            try
            {
                DataSet ds = new DataSet();
                _VerboseText.AppendLine(string.Format("{0} Before the DB Call.", DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));
                Open();
                using (DbCommand command = ProviderFactory.CreateCommand())
                {
                    PrepareCommand(command, this.DbConnection, commandType, StrSql, this.Parameters);
                    using (DbDataAdapter Adapter = ProviderFactory.CreateDataAdapter())
                    {
                        Adapter.SelectCommand = command;
                        Adapter.Fill(ds);
                        return ds;
                    }
                }
            }
            catch (Exception ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
                return null;
            }
            finally
            {
                _VerboseText.AppendLine(string.Format("{1} After the DB Call. {0}", StrSql, DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));
                Close();
            }
            
        }
        #endregion
        #region ExecuteNonQuery
        public int ExecuteNonQuery(CommandType commandType, string StrSql)
        {
            try
            {
                _VerboseText.AppendLine(string.Format("{0} Before the DB Call.", DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));
                Open();
                using (DbCommand command = ProviderFactory.CreateCommand())
                {
                    PrepareCommand(command, this.DbConnection, commandType, StrSql, this.Parameters);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
            catch (Exception ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
                return -1;
            }
            finally
            {
                _VerboseText.AppendLine(string.Format("{1} After the DB Call. {0}", StrSql, DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));
                Close();
            }
        } 
        #endregion
        #region ExecuteStatusbool
        public bool ExecuteStatusbool(CommandType commandType, string StrSql)
        {
            try
            {
                DataSet ds = new DataSet();
                _VerboseText.AppendLine(string.Format("{0} Before the DB Call.", DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));

                using (DbCommand command = ProviderFactory.CreateCommand())
                {
                    PrepareCommand(command, this.DbConnection, commandType, StrSql, this.Parameters);
                    using (DbDataAdapter Adapter = ProviderFactory.CreateDataAdapter())
                    {
                        Adapter.SelectCommand = command;
                        Adapter.Fill(ds);

                        if (ds != null)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
                return false;
            }
            finally
            {
                _VerboseText.AppendLine(string.Format("{1} After the DB Call. {0}", StrSql, DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));
                Close();
            }

        }
        #endregion
        #region ExecuteDatarow
        public DataRow ExecuteDataRow(CommandType commandType, string StrSql)
        {
            try
            {
                _VerboseText.AppendLine(string.Format("{0} Before the DB Call.", DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));

                using (DbCommand command = ProviderFactory.CreateCommand())
                {
                    PrepareCommand(command, this.DbConnection, commandType, StrSql, this.Parameters);
                    using (DbDataAdapter Adapter = ProviderFactory.CreateDataAdapter())
                    {
                        Adapter.SelectCommand = command;
                        DataSet ds = new DataSet();
                        Adapter.Fill(ds);
                        return ds.Tables[0].Rows[0];
                    }
                }
            }
            catch (Exception ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
                return null;
            }
            finally
            {
                _VerboseText.AppendLine(string.Format("{1} After the DB Call. {0}", StrSql, DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));
                Close();
            }
        }

        #endregion
        #region Execute DataTable
        public DataTable ExecuteDataTable(CommandType commandType, string StrSql)
        {
            try
            {
                _VerboseText.AppendLine(string.Format("{0} Before the DB Call.", DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));

                using (DbCommand command = ProviderFactory.CreateCommand())
                {
                    PrepareCommand(command, this.DbConnection, commandType, StrSql, this.Parameters);
                    using (DbDataAdapter Adapter = ProviderFactory.CreateDataAdapter())
                    {
                        Adapter.SelectCommand = command;
                        DataSet ds = new DataSet();
                        Adapter.Fill(ds);
                        return ds.Tables[0];
                    }
                }
                        }
            catch (Exception ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
                return null;
            }
            finally
            {
                _VerboseText.AppendLine(string.Format("{1} After the DB Call. {0}", StrSql, DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt")));
                Close();
            }
        }
        #endregion
        #region CreateParameters(int paramsCount)
        public void CreateParameters(int paramsCount)
        {
            try
            {
                Parameters = new DbParameter[paramsCount];
                for (int i = 0; i < paramsCount; ++i)
                {
                    Parameters[i] = ProviderFactory.CreateParameter();
                }
            }
            catch (DbException ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }
        }
        #endregion
        #region AddParameter(int index , string name, ParameterDirection parameterDirection,bool cursorType)
        public void AddParameter(int index, string name, ParameterDirection parameterDirection, bool cursorType)
        {
            try
            {
                if (index < Parameters.Length)
                {
                    Parameters[index].ParameterName = name;

                    if (cursorType)
                    {
                        if (Parameters[index] is System.Data.OracleClient.OracleParameter && parameterDirection == ParameterDirection.Output)
                        {
                            ((System.Data.OracleClient.OracleParameter)Parameters[index]).OracleType = System.Data.OracleClient.OracleType.Cursor;
                        }
                        else
                        {
                            Parameters[index].DbType = DbType.String;
                        }
                    }
                }
                using (DbCommand command = ProviderFactory.CreateCommand())
                {
                    switch (parameterDirection)
                    {
                        case ParameterDirection.Input:
                            Parameters[index].Direction = System.Data.ParameterDirection.Input;
                            break;
                        case ParameterDirection.Output:
                            Parameters[index].Direction = System.Data.ParameterDirection.Output;
                            break;
                        case ParameterDirection.InputOutput:
                            Parameters[index].Direction = System.Data.ParameterDirection.InputOutput;
                            break;
                        case ParameterDirection.ReturnValue:
                            Parameters[index].Direction = System.Data.ParameterDirection.ReturnValue;
                            break;
                    }

                }

            }
            catch (DbException ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }
        }
        #endregion
        #region AddParameter(int index, string name, ParameterDirection parameterDirection,int Size)
        public void AddParameter(int index, string name, ParameterDirection parameterDirection, int Size)
        {
            try
            {
                if (index < Parameters.Length)
                {
                    Parameters[index].ParameterName = name;
                    Parameters[index].Size = Size;
                }
                using (DbCommand command = ProviderFactory.CreateCommand())
                {
                    switch (parameterDirection)
                    {
                        case ParameterDirection.Input:
                            Parameters[index].Direction = System.Data.ParameterDirection.Input;
                            break;
                        case ParameterDirection.Output:
                            Parameters[index].Direction = System.Data.ParameterDirection.Output;
                            break;
                        case ParameterDirection.InputOutput:
                            Parameters[index].Direction = System.Data.ParameterDirection.InputOutput;
                            break;
                        case ParameterDirection.ReturnValue:
                            Parameters[index].Direction = System.Data.ParameterDirection.ReturnValue;
                            break;
                    }

                }
            }
            catch (DbException ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }
        }
        #endregion
        #region AddParameter(int index , string name, object value, ParameterDirection parameterDirection,DbType dbType)
        public void AddParameter(int index, string name, object value, ParameterDirection parameterDirection, DbType dbType)
        {

            try
            {
                if (index < Parameters.Length)
                {

                    Parameters[index].ParameterName = name;
                    Parameters[index].Value = value;
                    Parameters[index].DbType = dbType;
                }
                using (DbCommand command = ProviderFactory.CreateCommand())
                {
                    switch (parameterDirection)
                    {
                        case ParameterDirection.Input:
                            Parameters[index].Direction = System.Data.ParameterDirection.Input;
                            break;
                        case ParameterDirection.Output:
                            Parameters[index].Direction = System.Data.ParameterDirection.Output;
                            break;
                        case ParameterDirection.InputOutput:
                            Parameters[index].Direction = System.Data.ParameterDirection.InputOutput;
                            break;
                        case ParameterDirection.ReturnValue:
                            Parameters[index].Direction = System.Data.ParameterDirection.ReturnValue;
                            break;
                    }
                }
            }
            catch (DbException ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }
        }
        #endregion
        #region PrepareCommand
        private void PrepareCommand(DbCommand command, DbConnection connection,
                                    CommandType commandType, string commandText,
                                    DbParameter[] commandParameters)
        {
            try
            {
                command.Connection = connection;
                command.CommandText = commandText;
                command.CommandType = commandType;

                if (commandParameters != null)
                {
                    AttachParameters(command, commandParameters);
                }
            }
            catch (DbException ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }
        }
        #endregion
        #region AttachParameters
        private void AttachParameters(DbCommand command, DbParameter[] commandParameters)
        {
            try
            {
                foreach (DbParameter idbParameter in commandParameters)
                {
                    command.Parameters.Add(idbParameter);
                }
            }
            catch (DbException ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }
        }
        #endregion

        private void Close()
        {
            try
            {
                DbConnection.Close();
                this.Parameters = null;
            }
            catch (Exception ex)
            {
                _ErrorText.AppendLine(string.Format("{0} - Exception Occured! - Exception : {1}", DateTime.Now.ToString(), ex.ToString()));
            }
        }
    }
}
