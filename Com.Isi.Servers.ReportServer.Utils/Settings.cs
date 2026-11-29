using System;
using System.Text;
using System.Diagnostics;
using System.Security; 
using System.Security.Cryptography;
using System.Collections;

namespace Com.Isi.Servers.ReportServer.Utils
{
    public class Settings
    {
        public static Hashtable GV_H = new Hashtable();

        #region Client Based Settings
        public static string CLIENT_LOCATION = "";
        public static string BranchCode = string.Empty;

        #endregion

        #region OMS Client specific

        public static string APPLICATION_PATH = "";
        public static string APPLICATION_TRACE_FILE = "";
        public static string APPLICATION_TRACE_DIRECTORY = "";
        public static string APPLICATION_VERSION = "";
        public static string CUSTOMIZATION_VERSION = "";
        public static string REPORT_EXPORT_PATH = "";

        #endregion

        #region Standard Folders

        public static string FOLDER_REPORTS_CACHE = "\\Data\\ReportsCache";

        #endregion

        #region Error Alert Settings

        public static bool ALERT_REPORTING_ERRORS = false;

        #endregion

        #region Trace Switches

        public static TraceSwitch TRACE_LEVEL = new TraceSwitch("TraceLevelSwitch", "Trace Level for Entire Application");

        #endregion

        #region Pdf Processing

        public static string KCC_PDF_FILE_PATH = string.Empty;
        public static string KCC_WEEKLY_PDF_FILE_PATH = string.Empty;
        public static string FTP_FULL_PATH = string.Empty;
        public static string FTP_USER_NAME = string.Empty;
        public static string FTP_PASSWORD = string.Empty;
        public static string FTP_DIRECTORY = string.Empty;
        public static string FTPServer = string.Empty;
        public static string AUTOMATED = string.Empty;
        public static string AUTOCLOSE = string.Empty;
        public static string GETSYSDATE = string.Empty;
        
	    #endregion

        public static int USER_SELECTED_INSTITUTE = -1;
        public static string USER_SELECTED_INSTITUTE_CODE = "";
        public static int USER_SELECTED_SIGNUP_LOCATION = -1;
        public static bool USER_SELECTED_INSTITUTE_MARGIN_ENABLED = false;

        public static string SYS_DATE_FORMAT = "dd/MMM/yyyy";
        public static string SYS_DATE_TIME_FORMAT = "dd/MMM/yyyy hh:mm:ss tt";
    }
}
