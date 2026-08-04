using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using log4net;


namespace Meritus.AccountUpdater.TestApp
{
   
    public partial class Form1 : Form
    {
        // static long instance
        public static Log4NetWrapper MyLogger = new Log4NetWrapper("AccountUpdater.Service");

        public Form1()
        {
            InitializeComponent();
        }

        // button send file
        private void button1_Click(object sender, EventArgs e)
        {
            // init request service
            Meritus.AccountUpdater.Service.RequestService objM = new Service.RequestService(MyLogger);

            // read configuration from appsettings
            objM.Config = this.GetConfig(MyLogger);

            // submit request
            objM.SendAURequest();
        }

  

        // button download files
        private void button2_Click(object sender, EventArgs e)
        {
            // init response service
            Meritus.AccountUpdater.Service.ResponseService objM = new Service.ResponseService(MyLogger);

            // read config from app settings
            objM.Config = GetConfig(MyLogger);

            // download and handle responses
            objM.DownloadResponse();
        }

        private Service.ServiceConfiguration GetConfig(Log4NetWrapper myLog)
        {

            Service.ServiceConfiguration objSC = new Service.ServiceConfiguration();

            objSC.MessageWayAddress = ConfigurationManager.AppSettings["MessageWay_Address"].ToString();
            myLog.InfoFormat("Message Way Address: {0}", objSC.MessageWayAddress);

            objSC.MessageLogin = ConfigurationManager.AppSettings["MessageWay_Login"].ToString();
            myLog.InfoFormat("Message Way Login: {0}", objSC.MessageLogin);

            objSC.MessagePrivateKey = ConfigurationManager.AppSettings["MessageWay_PrivateKey"].ToString();
            myLog.InfoFormat("Message Way Private Key File: {0}", objSC.MessagePrivateKey);

            objSC.MessageWayPort = int.Parse(ConfigurationManager.AppSettings["MessageWay_Port"].ToString());
            myLog.InfoFormat("Message Way Port: {0}", objSC.MessageWayPort);

            objSC.MessageWayResponseDirectory = ConfigurationManager.AppSettings["MessageWay_ResponseDir"].ToString();
            myLog.InfoFormat("Message Way Response Directory: {0}", objSC.MessageWayResponseDirectory);

            objSC.MessagePassword = ConfigurationManager.AppSettings["MessageWay_Password"].ToString();

            objSC.MessageUploadDirectory = ConfigurationManager.AppSettings["MessageWay_UploadDir"].ToString();
            myLog.InfoFormat("Message Way Upload Directory: {0}", objSC.MessageUploadDirectory);

            objSC.DownloadDirectory = ConfigurationManager.AppSettings["Download_Directory"].ToString();
            myLog.InfoFormat("Directory Download: {0}", objSC.DownloadDirectory);

            objSC.DownloadTime = int.Parse(ConfigurationManager.AppSettings["MessageWay_ResponseTime"].ToString());
            myLog.InfoFormat("MessageWay ResponseTime: {0}", objSC.DownloadTime);

            objSC.FailedDownloadThreshold = int.Parse(ConfigurationManager.AppSettings["Failed_Download_Attempt_Thresold"].ToString());
            myLog.InfoFormat("Failed Download Attempt Threshold: {0}", objSC.FailedDownloadThreshold);

            objSC.RequestDirectory = ConfigurationManager.AppSettings["Local_RequestDirectory"].ToString();
            myLog.InfoFormat("Local Request Directory: {0}", objSC.RequestDirectory);

            objSC.SMSFrom = ConfigurationManager.AppSettings["SMSFrom"].ToString();
            myLog.InfoFormat("SMS From: {0}", objSC.SMSFrom);

            objSC.SMSTo = ConfigurationManager.AppSettings["SMSTo"].ToString();
            myLog.InfoFormat("SMS To: {0}", objSC.SMSTo);

            return objSC;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// purpose of this class is to wrap an specific logging system (ie, log4net) with our own logging interface.
        /// </summary>
        public class Log4NetWrapper : Meritus.AccountUpdater.Logging.ILog
        {
            private readonly log4net.ILog _logger;

            public Log4NetWrapper(string logname)
            {
                log4net.Config.XmlConfigurator.Configure();

                _logger = log4net.LogManager.GetLogger(logname);
                _logger.InfoFormat("Logging started for [{0}]", logname);
            }

            public void Debug(object message)
            {
                _logger.Debug(message);
            }

            public void DebugFormat(string format, params object[] args)
            {
                _logger.DebugFormat(format, args);
            }

            public void Error(object message)
            {
                _logger.Error(message);
            }

            public void ErrorFormat(string format, params object[] args)
            {
                _logger.ErrorFormat(format, args);
            }

            public void Fatal(object message)
            {
                _logger.Fatal(message);
            }

            public void FatalFormat(string format, params object[] args)
            {
                _logger.FatalFormat(format, args);
            }

            public void Info(object message)
            {
                _logger.Info(message);
            }

            public void InfoFormat(string format, params object[] args)
            {
                _logger.InfoFormat(format, args);
            }
        }

    }
}
