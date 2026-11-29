using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Threading;

namespace Com.Isi.Servers.ReportServer.Utils
{
    public partial class ErrorLogD : Form
    {
        Thread _ReportThread;
        bool _Paused;
        public ErrorLogD(Thread pThread, bool pPaused)
        {
            InitializeComponent();
            _ReportThread = pThread;
            _Paused = pPaused;
        }

        private void ErrorLogD_Load(object sender, EventArgs e)
        {

            try
            {
                if (_ReportThread != null && _ReportThread.IsAlive && (!_Paused))  // thread is active
                {
                    _ReportThread.Suspend();
                }                
                fileSystemWatcher.Filter = Settings.APPLICATION_TRACE_FILE;
                fileSystemWatcher.Path = Settings.APPLICATION_TRACE_DIRECTORY;
                this.Text = string.Format("Log File Viewer : {0}", Settings.APPLICATION_TRACE_FILE);
                fileSystemWatcher_Changed(null, null);
                this.fileSystemWatcher.Changed += new System.IO.FileSystemEventHandler(this.fileSystemWatcher_Changed);
                rtxError.Select(0, rtxError.Text.Length);
                rtxError.ScrollToCaret();
                rtxError.Select(0, 0);
            }
            catch (Exception Ex)
            {
                LogManager.Log(Ex,"Exception!");
            }
        }

        private void fileSystemWatcher_Changed(object sender, FileSystemEventArgs e)
        {
            try
            {
                if (File.Exists(Settings.APPLICATION_TRACE_DIRECTORY + Settings.APPLICATION_TRACE_FILE))
                {
                    File.Copy(Settings.APPLICATION_TRACE_DIRECTORY + Settings.APPLICATION_TRACE_FILE, Settings.APPLICATION_TRACE_DIRECTORY + Settings.APPLICATION_TRACE_FILE + "v", true);
                    FileStream file = File.OpenRead(Settings.APPLICATION_TRACE_DIRECTORY + Settings.APPLICATION_TRACE_FILE + "v");
                    StreamReader reader = new StreamReader(file);
                    string text = reader.ReadToEnd();
                    reader.Close();
                    file.Close();
                    rtxError.SuspendLayout();
                    rtxError.Text = text;
                    rtxError.Select(0, rtxError.Text.Length);
                    rtxError.ScrollToCaret();
                    rtxError.ResumeLayout();
                    rtxError.Select(0, 0);
                }
                else
                {
                    rtxError.SuspendLayout();
                    rtxError.Text = rtxError.Text + "\r\n\r\n" + "LOG FILE NOT FOUND \r\n" +
                        Settings.APPLICATION_TRACE_DIRECTORY + Settings.APPLICATION_TRACE_FILE;
                    rtxError.Select(0, rtxError.Text.Length);
                    rtxError.ScrollToCaret();
                    rtxError.ResumeLayout();
                    rtxError.Select(0, 0);
                }

            }
            catch (Exception ex)
            {
                rtxError.SuspendLayout();
                rtxError.Text = rtxError.Text + "\r\n" + ex.StackTrace;
                rtxError.Select(0, rtxError.Text.Length);
                rtxError.ScrollToCaret();
                rtxError.ResumeLayout();
                rtxError.Select(0, 0);
            }
        }

        private void LogFileViewer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (File.Exists(Settings.APPLICATION_TRACE_DIRECTORY + Settings.APPLICATION_TRACE_FILE + "v"))
            {
                File.Delete(Settings.APPLICATION_TRACE_DIRECTORY + Settings.APPLICATION_TRACE_FILE + "v");
            }
            this.fileSystemWatcher.Changed -= new System.IO.FileSystemEventHandler(this.fileSystemWatcher_Changed);
            if (_ReportThread != null && (_ReportThread.ThreadState == ThreadState.Suspended) && (!_Paused))  // thread is active
            {
                _ReportThread.Resume();
            }                
        }

    }
}