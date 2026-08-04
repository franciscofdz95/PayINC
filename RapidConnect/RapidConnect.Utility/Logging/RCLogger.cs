using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using log4net;
using log4net.Config;

namespace Paysafe.RapidConnect.Utility
{
    public static class RCLogger
    {
        private static ILog _RapidConnectLog = log4net.LogManager.GetLogger("RapidConnect.RapidConnectUtility.RapidConnect");
        private static ILog _RapidConnectRootLog = log4net.LogManager.GetLogger("RapidConnect.RapidConnectUtility.RapidConnectRoot");


        static RCLogger()
        {
            log4net.Config.XmlConfigurator.Configure();
        }
        
        public static ILog RapidConnectLog
        {
            get { return _RapidConnectLog;}
        }

        public static ILog RapidConnectRootLog
        {
            get { return _RapidConnectRootLog; }
        }

        public static void LogXml(ILog logger, string xml)
        {
            try
            {
                MemoryStream mStream = new MemoryStream();
                XmlTextWriter writer = new XmlTextWriter(mStream, Encoding.Unicode);
                XmlDocument document = new XmlDocument();

                // Load the XmlDocument with the XML.
                document.LoadXml(xml);

                writer.Formatting = Formatting.Indented;

                // Write the XML into a formatting XmlTextWriter
                document.WriteContentTo(writer);
                writer.Flush();
                mStream.Flush();

                mStream.Position = 0;

                // Read MemoryStream contents into a StreamReader.
                StreamReader sReader = new StreamReader(mStream);

                // Extract the text from the StreamReader.
                string[] lines = sReader.ReadToEnd().Split(new string[] { Environment.NewLine }, StringSplitOptions.None);

                mStream.Close();
                writer.Close();
                sReader.Close();

                foreach (string line in lines)
                    logger.Info(line);
            }
            catch (Exception ex)
            {
                logger.ErrorFormat("Failed to log XML: {0}", ex.Message);
                logger.ErrorFormat("XML to log: {0}", xml);
            }
        }

    }
}
