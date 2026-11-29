using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;


namespace Com.Isi.Servers.ReportServer
{
    public partial class ErrorLogD : Form
    {
        public ErrorLogD()
        {
            InitializeComponent();
        }

        private void ErrorLogD_Load(object sender, EventArgs e)
        {

            try
            {
                string path = "LogFile.txt"; 
                FileStream s = new FileStream(path, FileMode.Open);
                StreamReader r = new StreamReader(s);
                string t;
                while ((t = r.ReadLine()) != null)
                {
                    rtxError.AppendText(t + "\n");
                }
                s.Close();
            }
            catch (Exception Ex)
            {
                Logger.ErrorLog.ErrorRoutine(false, Ex);
            }
        }

    }
}