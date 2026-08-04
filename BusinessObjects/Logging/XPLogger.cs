using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using log4net;
using log4net.Config;

namespace PaymentXP.BusinessObjects.Logging
{
    public static class XPLogger
    {
        private static ILog _CompassRootLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.CompassRoot");
        private static ILog _CompassLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.Compass");
        private static ILog _BorgunLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.Borgun");
        private static ILog _EmailInfoLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.EmailInfo");
        private static ILog _CCTrackLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.CreditCardTransaction");
        private static ILog _TsysLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.Tsys");
        private static ILog _InsightLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.Insight");
        private static ILog _InsightBalancingLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.InsightBalancingLog");
        private static ILog _ApexLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.Apex");
        private static ILog _ApexBalancingLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.ApexBalancingLog");
        private static ILog _PaymentXPErrorLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.PaymentXPErrorLog");
        private static ILog _PaymentXPBalancingLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.PaymentXPBalancingLog");
        private static ILog _ApplicationXPLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.ApplicationXP");
        private static ILog _ApplicationXPBalancingLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.ApplicationXPBalancingLog");
        private static ILog _ZeusLog = log4net.LogManager.GetLogger("Zeus.Error");
        private static ILog _ZeusBalancingLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.ZeusBalancingLog");
        private static ILog _WebHostBalancingLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.WebHostBalancingLog");
        private static ILog _TwoFactorAuthClientLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.TwoFactorAuthClientLog");
        private static ILog _TwoFactorAuthErrorLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.TwoFactorAuthErrorLog");
        private static ILog _TwoFactorAuthDBErrorLog = log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.TwoFactorAuthDBErrorLog");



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
        //Start code added for PXP-16776
        public static ILog PaymentXPErrorLog
        {
            get { return _PaymentXPErrorLog; }
        }

        //End code added for PXP-16776

        //Start code for DM-4600 Emanuel
        public static ILog InsightBalancingLog
        {
            get { return _InsightBalancingLog; }
        }

        public static ILog ApexBalancingLog
        {
            get { return _ApexBalancingLog; }
        }

        public static ILog PaymentXPBalancingLog
        {
            get { return _PaymentXPBalancingLog; }
        }

        public static ILog ZeusBalancingLog
        {
            get { return _ZeusBalancingLog; }
        }

        public static ILog WebHostBalancingLog
        {
            get { return _WebHostBalancingLog; }
        }

        public static ILog TwoFactorAuthClientLog
        {
            get { return _TwoFactorAuthClientLog; }
        }

        public static ILog TwoFactorAuthErrorLog
        {
            get { return _TwoFactorAuthErrorLog; }
        }

        public static ILog TwoFactorAuthDBErrorLog
        {
            get { return _TwoFactorAuthDBErrorLog; }
        }


        public static ILog ApplicationXPBalancingLog
        {
            get { return _ApplicationXPBalancingLog; }
        }
        //End code for DM-4600 Emanuel

        //PXP-16778:Code Changes:Start
        public static ILog ApplicationXPLog
        {
            get { return _ApplicationXPLog; }
        }

        public static ILog ZeusLog
        {
            get { return _ZeusLog; }
        }
        //PXP-16778:Code Changes:End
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
