using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace Paysafe.Zeus3DE.Util
{
    public static class XPLogger
    {
        private static ILog _CompassRootLog = log4net.LogManager.GetLogger("Zeus3DERestService.BusinessObjects.CompassRoot");
        private static ILog _CompassLog = log4net.LogManager.GetLogger("Zeus3DERestService.BusinessObjects.Compass");
        private static ILog _BorgunLog = log4net.LogManager.GetLogger("Zeus3DERestService.BusinessObjects.Borgun");
        private static ILog _EmailInfoLog = log4net.LogManager.GetLogger("Zeus3DERestService.BusinessObjects.EmailInfo");
        private static ILog _CCTrackLog = log4net.LogManager.GetLogger("Zeus3DERestService.BusinessObjects.CreditCardTransaction");
        private static ILog _TsysLog = log4net.LogManager.GetLogger("Zeus3DERestService.BusinessObjects.Tsys");
        private static ILog _InsightLog = log4net.LogManager.GetLogger("Zeus3DERestService.BusinessObjects.Insight");
        private static ILog _ApexLog = log4net.LogManager.GetLogger("Zeus3DERestService.BusinessObjects.Apex");

        static XPLogger()
        {
            log4net.Config.XmlConfigurator.Configure();
        }

        public static ILog CompassLog
        {
            get { return _CompassLog; }
        }

        public static ILog CompassRootLog
        {
            get { return _CompassRootLog; }
        }

        public static ILog BorgunLog
        {
            get { return _BorgunLog; }
        }

        public static ILog EmailInfoLog
        {
            get { return _EmailInfoLog; }
        }

        public static ILog CCTrackLog
        {
            get { return _CCTrackLog; }
        }

        public static ILog TsysLog
        {
            get { return _TsysLog; }
        }

        public static ILog InsightLog
        {
            get { return _InsightLog; }
        }

        public static ILog ApexLog
        {
            get { return _ApexLog; }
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
