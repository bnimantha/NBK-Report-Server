using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.IO;

namespace Com.Isi.Servers.ReportServer.Utils
{
    public class LogManager
    {
        private static TextWriterTraceListener _Listener;
        public static void LoadLogManagerSettings()
        {
            if (!Directory.Exists(Settings.APPLICATION_PATH + @"\Logs"))
                Directory.CreateDirectory(Settings.APPLICATION_PATH + @"\Logs");
            ClearOldLogFiles();
            Settings.TRACE_LEVEL = new TraceSwitch("TraceLevelSwitch", "Trace Level for Entire Application");
            _Listener = new TextWriterTraceListener(GetTraceFileName());
            Trace.Listeners.Add(_Listener);
        }
        private static void ClearOldLogFiles()
        {
            int logFileClearPeriod = 2;
            try
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} Old Log File Deletion Started", DateTime.Now.ToString()));
                try
                {
                    logFileClearPeriod = int.Parse(System.Configuration.
                           ConfigurationSettings.AppSettings["LogFileClearPeriod"].ToString());
                }
                catch (Exception ex)
                {
                    Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1}\r\n STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
                    logFileClearPeriod = 2;
                }
                DateTime sevenDaysBack = DateTime.Now.AddDays(logFileClearPeriod * -1);
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} Log Files older than {1} are deleted.", DateTime.Now.ToString(), sevenDaysBack.ToString()));

                if (Directory.Exists(Environment.CurrentDirectory + @"\Logs\"))
                {
                    DirectoryInfo directory = new DirectoryInfo(Environment.CurrentDirectory + @"\Logs\");
                    FileInfo[] fileList = directory.GetFiles();
                    foreach (FileInfo file in fileList)
                    {
                        if (file.LastWriteTime < sevenDaysBack)
                        {
                            file.Delete();
                            Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} Old Log File {1} Deleted: Last Write Time {2}", DateTime.Now.ToString(), file.Name, file.LastWriteTime.ToString()));
                        }
                    }
                    Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} Old Log File Deletion Completed", DateTime.Now.ToString()));
                }
                else
                {
                    Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} Log File Location does not exists", DateTime.Now.ToString()));
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1}\r\n STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} Log Export File Deletion Failed", DateTime.Now.ToString()));
            }
        }

        public static string GetTraceFileName()
        {
            Settings.APPLICATION_TRACE_DIRECTORY = Environment.CurrentDirectory + @"\Logs\";
            Settings.APPLICATION_TRACE_FILE = DateTime.Now.ToString("yyyy-MMM-dd") + " RS.log";
            return Settings.APPLICATION_TRACE_DIRECTORY + Settings.APPLICATION_TRACE_FILE;
        }

        public static void Log(Exception pEx, string pMessage, TraceLevel pLevel)
        {
            try
            {
                if ((pLevel.Equals(TraceLevel.Verbose)) && !(Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Verbose)))
                    return;
                else if ((pLevel.Equals(TraceLevel.Info)) && ((!(Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Verbose))) && (!(Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Info)))))
                    return;
                if (pEx == null)
                {
                    Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off),string.Format("{0} - {1}", DateTime.Now.ToString(), pMessage));
                }
                else
                {
                    Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} - {1} - Exception : {2}", DateTime.Now.ToString(), pMessage, pEx.Message));
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} - Error! - {1} - Stack Trace : {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
            }
        }

        public static void Log(Exception pEx, string pMessage)
        {
            try
            {
                Log(pEx, pMessage, TraceLevel.Error);
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} - Error! - {1} - Stack Trace : {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
            }
        }

        public static void Log(string pMessage)
        {
            try
            {
                Log(null, pMessage, TraceLevel.Error);
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} - Error! - {1} - Stack Trace : {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
            }
        }

        public static void Log(string pMessage, TraceLevel pLevel)
        {
            try
            {
                Log(null, pMessage, pLevel);
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} - Error! - {1} - Stack Trace : {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
            }
        }

        public static void CloseTrace()
        {
            try
            {
                Trace.Flush();
                _Listener.Flush();
                _Listener.Close();
            }
            catch (Exception ex)
            {
            }                
        }

    }


}
