using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using System.Xml;
using System.Collections;
using System.Diagnostics;
using Com.Isi.Servers.ReportServer.Utils;

namespace Com.Isi.Servers.ReportServer
{
    public class Configuration_NBK : Configuration
    {
        public string instCode;
        
        public Configuration_NBK(string code)            
        {
            instCode = code;
            this.InitiateJobList();
        }

        private void InitiateJobList()
        {
            try
            {
                string FileName = string.Format("{0}\\Configs\\Config_{1}_{2}.xml", Settings.APPLICATION_PATH, Settings.CLIENT_LOCATION, instCode);
                if (!File.Exists(FileName))
                {
                    FileName = string.Format("{0}\\Configs\\Config_{1}_{2}.xml", Settings.APPLICATION_PATH, Settings.CLIENT_LOCATION, "DEFAULT");
                }
                TextReader reader = new StreamReader(FileName);
                XmlSerializer serializer = new XmlSerializer(typeof(Configuration));
                Configuration entity;

                entity = (Configuration)serializer.Deserialize(reader);
                reader.Close();
                Length = entity.JobList.Length;
                this.JobList = entity.JobList;
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception!");
            }
        }
    }
}
