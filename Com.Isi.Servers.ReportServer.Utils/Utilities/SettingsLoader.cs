using System;
//using Com.Isi.Common.Shared;
using System.Configuration;
using System.Diagnostics;
using System.IO;

namespace Com.Isi.Servers.ReportServer.Utils
{

    public class SettingsLoader
    {
        public SettingsLoader()
        {

        }
        public static void LoadSettingsFromAppConfig()
        {
            try
            {
                Settings.CLIENT_LOCATION = ConfigurationManager.AppSettings["LocationId"];
                Settings.BranchCode = ConfigurationManager.AppSettings["BranchCode"];
                Settings.ALERT_REPORTING_ERRORS = true;
                Settings.APPLICATION_PATH = Directory.GetCurrentDirectory();
                Settings.REPORT_EXPORT_PATH = ConfigurationManager.AppSettings["ExportFolder"];
                Settings.KCC_PDF_FILE_PATH = ConfigurationManager.AppSettings["KCCPDFFilePath"];
                Settings.KCC_WEEKLY_PDF_FILE_PATH = ConfigurationManager.AppSettings["KCCWeeklyPDFFilePath"];
                Settings.SYS_DATE_FORMAT = ConfigurationManager.AppSettings["SysDateFormat"];
                Settings.SYS_DATE_TIME_FORMAT = ConfigurationManager.AppSettings["SysDateTimeFormat"];
                Settings.FTP_FULL_PATH = string.Format("ftp://{0}/{1}", ConfigurationManager.AppSettings["FTPServer"], ConfigurationManager.AppSettings["FTPPath"]);
                Settings.FTPServer = ConfigurationManager.AppSettings["FTPServer"];
                Settings.FTP_USER_NAME = ConfigurationManager.AppSettings["FTPUsername"];
                Settings.FTP_PASSWORD = ConfigurationManager.AppSettings["FTPPassword"];
                Settings.FTP_DIRECTORY = ConfigurationManager.AppSettings["FTPPath"];
                Settings.AUTOMATED = ConfigurationManager.AppSettings["Automated"];
                Settings.AUTOCLOSE = ConfigurationManager.AppSettings["AutoClose"];
                Settings.GETSYSDATE = ConfigurationManager.AppSettings["GetSysDate"];
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1} STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
                throw new ApplicationException("Error loading configuration from application configuration");
            }
        }

    }
}
