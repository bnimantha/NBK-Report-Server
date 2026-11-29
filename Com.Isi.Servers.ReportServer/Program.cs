using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 
        [STAThread]

        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SettingsLoader.LoadSettingsFromAppConfig();           
            Application.Run((ReportServer)DynamicInvoker.GetInstance("ReportServer",true));            
        }
    }
}