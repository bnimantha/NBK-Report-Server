using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization ;
using System.Xml;
using System.Collections;
using System.Diagnostics;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    public class Configuration
    {
        public JobDefinition[] JobList;
        public bool Selected;
        public int a = 0;
        public static int Length;
        
        public Configuration(string Init) 
        {
            InitJobList(); 
        }

        public Configuration()
        {
            
        }

        public void InitJobList()
        {
            try
            {
                string FileName = string.Format("{0}\\Configs\\Config_{1}.xml", Settings.APPLICATION_PATH, Settings.CLIENT_LOCATION);
                TextReader reader = new StreamReader(FileName);
                XmlSerializer serializer = new XmlSerializer(typeof(Configuration));
                Configuration entity;

                entity = (Configuration)serializer.Deserialize(reader);
                reader.Close();
                Length = entity.JobList.Length;                 
                //JobDefinition[] JobList = new JobDefinition[Length];
                //for (int i = 0; i < entity.JobList.Length; i++)
                //{
                //        JobList[i] =new JobDefinition();
                //        JobList[i].ReportName = entity.JobList[i].ReportName;
                //        JobList[i].ReportFileName = entity.JobList[i].ReportFileName;
                //        JobList[i].ClassDefinition = entity.JobList[i].ClassDefinition;
                //        JobList[i].Selected = entity.JobList[i].Selected;
                //        JobList[i].ReportExportName = entity.JobList[i].ReportExportName;                       
                //}
                this.JobList = entity.JobList;
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception!");
            }
        }

        public JobDefinition[] GetJobList()
        {
            return JobList;
        }

    }
}
