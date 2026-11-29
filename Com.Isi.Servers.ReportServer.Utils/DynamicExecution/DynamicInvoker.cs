using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.IO;

//using Com.Isi.Common.Shared;

namespace Com.Isi.Servers.ReportServer.Utils
{
    public class DynamicInvoker
    {
        private const string ASSEMBLY_NAMESPACE = "Com.Isi.Servers.ReportServer";
        private const string CORE_ASSEMBLY = @"ReportServerOMS.exe";
        private static Dictionary<string, Assembly> loadedAssemblies = new Dictionary<string, Assembly>();

        public static object GetInstance(Type type, object[] args)
        {
            return DynamicInvoker.GetInstance(type, args, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// 

        public static object GetInstance(Type type, object[] args, bool createFromCoreWhenNotFound)
        {
            if ( type == null )
                return null;

            return GetInstance(type.Name, args, createFromCoreWhenNotFound);
        }

        public static object GetInstance(Type type, bool createFromCoreWhenNotFound)
        {
            return DynamicInvoker.GetInstance(type, new object[] { }, createFromCoreWhenNotFound);
        }

        public static object GetInstance(Type type)
        {
            return DynamicInvoker.GetInstance(type, new object[] { }, false);
        }

        public static object GetInstance(string className, bool createFromCoreWhenNotFound)
        {
            return DynamicInvoker.GetInstance(className, new object[] { }, createFromCoreWhenNotFound);
        }

        public static object GetInstance(string className)
        {
            return DynamicInvoker.GetInstance(className, new object[] { });
        }

        public static object GetInstance(string className, object[] args)
        {
            return DynamicInvoker.GetInstance(className, args, false);
        }

        public static object GetInstance(string className, object[] args, bool createFromCoreWhenNotFound)
        {
            return DynamicInvoker.GetInstance(className, args, createFromCoreWhenNotFound, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="className"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// 

        public static object GetInstance(string className, object[] args, bool createFromCoreWhenNotFound, bool throwException)
        {
            Assembly assembly = null;
            Type type = null;
            object instance = null;
            string newClassName = "";
            try
            {
                if (Settings.CLIENT_LOCATION != null && Settings.CLIENT_LOCATION.Length > 0)
                {
                    if (className == "ReportServer" || className == "Configuration")
                    {
                        newClassName = String.Format("{0}.{1}_{2}", ASSEMBLY_NAMESPACE, className, Settings.CLIENT_LOCATION);
                    }
                    else
                    {
                        newClassName = String.Format("{0}.{1}", ASSEMBLY_NAMESPACE, className);
                    }
                    assembly = GetAssemblyForLocation(Settings.CLIENT_LOCATION);
                    type = assembly.GetType(newClassName);
                    if ((type == null) && (createFromCoreWhenNotFound))
                    {
                        //className = String.Format("{0}.{1}", ASSEMBLY_NAMESPACE, className);
                        //Type typecls = Type.GetType("Com.Isi.Servers.ReportServer.MainReportJob");

                        //type = assembly.GetType();
                        //type = Type.GetType("Com.Isi.Servers.ReportServer.MainReportJob");

                        className = String.Format("{0}.{1}", ASSEMBLY_NAMESPACE, className);
                        assembly = Assembly.LoadFrom(Settings.APPLICATION_PATH + @"\" + DynamicInvoker.CORE_ASSEMBLY);
                        type = assembly.GetType(className);
                    }
                }
                else
                {
                    className = String.Format("{0}.{1}", ASSEMBLY_NAMESPACE, className);
                    assembly = Assembly.LoadFrom(Settings.APPLICATION_PATH + @"\" + DynamicInvoker.CORE_ASSEMBLY);
                    type = assembly.GetType(className);
                }

                if (type != null)
                {
                    if (args == null)
                    {
                        instance = Activator.CreateInstance(type);
                    }
                    else
                    {
                        if (args.Length != 0)
                        {
                            instance = Activator.CreateInstance(type, args);
                        }
                        else
                        {
                            instance = Activator.CreateInstance(type);
                        }
                    }
                    return instance;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                DynamicInvoker.LogError(ex);
                if (throwException)
                    throw ex;
                return null;
            }
        }

        public static object GetInstance(string className, object[] args, string assemblyName)
        {
            Assembly assembly = null;
            Type type = null;
            object instance = null;

            try
            {
                assembly = GetAssembly(assemblyName);
                if (assembly == null)
                    return null;
                type = assembly.GetType(className);

                if (type != null)
                {
                    if (args == null)
                    {
                        instance = Activator.CreateInstance(type);
                    }
                    else
                    {
                        if (args.Length != 0)
                        {
                            instance = Activator.CreateInstance(type, args);
                        }
                        else
                        {
                            instance = Activator.CreateInstance(type);
                        }
                    }
                    return instance;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                DynamicInvoker.LogError(ex);
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="methodName"></param>
        /// <param name="instance"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// 

        public static object InvokeMethod( string methodName, object instance, object[] args )
        {
            if ( instance == null || methodName == null || methodName.Length == 0 )
                return null;

            try
            {
                return instance.GetType().InvokeMember( methodName,
                            BindingFlags.Public | BindingFlags.NonPublic |
                            BindingFlags.Instance | BindingFlags.InvokeMethod,
                            null,
                            instance,
                            args );
            }
            catch ( Exception ex )
            {
                DynamicInvoker.LogError(ex);
                return null;
            }
        }

        private static void LogError(Exception ex)
        {
            if (ex == null) return;
            DynamicInvoker.LogError(ex.InnerException);
            Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1} STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));

            //while (ex != null)
            //{
            //    Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1} STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
            //    ex = ex.InnerException;
            //}
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="methodName"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        /// 

        public static bool MethodExists( string methodName, object instance )
        {
            if ( instance == null )
                return false;

            MethodInfo methodInfo = instance.GetType().GetMethod( methodName,
                                        BindingFlags.NonPublic | BindingFlags.Public |
                                        BindingFlags.Instance | BindingFlags.Static );

            return ( methodInfo != null );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        /// 

        public static object GetField( string fieldName, object instance )
        {
            if ( instance == null || fieldName == null || fieldName.Length == 0 )
                return null;

            try
            {
                return instance.GetType().InvokeMember( fieldName,
                            BindingFlags.Public | BindingFlags.NonPublic |
                            BindingFlags.Instance | BindingFlags.GetField,
                            null,
                            instance,
                            null );
            }
            catch ( Exception )
            {
                return null;
            }
            //
            // TODO : Add error handling
            //
        }

        public static Assembly GetAssembly(string assemblyName)
        {
            Assembly assembly = null;

            if (!loadedAssemblies.ContainsKey(assemblyName))
            {
                assembly = Assembly.LoadFrom(assemblyName);
                loadedAssemblies.Add(assemblyName, assembly);
            }
            else
            {
                assembly = loadedAssemblies[assemblyName];
            }

            return assembly;
        }

        #region Private Helper Methods

        /// <summary>
        /// 
        /// </summary>
        /// <param name="region"></param>
        /// <returns></returns>
        private static Assembly GetAssemblyForLocation( string region )
        {
            Settings.APPLICATION_PATH = Directory.GetCurrentDirectory();
            string assemblyName = String.Format(Settings.APPLICATION_PATH + @"\Com.Isi.Servers.ReportServer.{0}.dll", region);
            return DynamicInvoker.GetAssembly(assemblyName);
        }




        #endregion
        
    }
}
