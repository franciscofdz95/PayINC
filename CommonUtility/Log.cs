using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public class SortYearMonthFileAppender : log4net.Appender.RollingFileAppender
    {
        protected override void OpenFile(string fileName, bool append)
        {
            //Inject folder [yyyyMMdd] before the file name
            string baseDirectory = Path.GetDirectoryName(fileName);
            string fileNameOnly = Path.GetFileName(fileName);
            string newDirectory = Path.Combine(baseDirectory, DateTime.Now.ToString("yyyyMM"));
            string newFileName = Path.Combine(newDirectory, fileNameOnly);

            base.OpenFile(newFileName, append);
        }
    }
    namespace Logging
    {
        public static class Log
        {

            /// <summary>        
            /// PXP-2218 Tech Debt -- Add logging to TapTrans solution 
            /// PXP-2219 Tech Debt -- Improve exception handling on TapTrans
            /// Sprint 2017-09-20 to 10-03 PXP-2218 Tech Debt -- Add logging to TapTrans solution 
            /// To Test Log4Net Errors ILoggerRepository[] _list = log4net.LogManager.GetAllRepositories();
            /// Fady Massoud         
            /// </summary>
            public enum LoggerName : int { TapTrans = 1, PCCS = 2, PCCS_RetryJob = 3 };
            public static LoggerName LogFile { get; set; }

            private static ILog _Logger;
            public static ILog Logger
            {
                get
                {
                    switch (LogFile)
                    {
                        case LoggerName.TapTrans:
                            _Logger = log4net.LogManager.GetLogger("Log.TapTrans");
                            break;
                        case LoggerName.PCCS:
                            _Logger = log4net.LogManager.GetLogger("Log.PCCS");
                            break;
                        case LoggerName.PCCS_RetryJob:
                            _Logger = log4net.LogManager.GetLogger("Log.PCCS_RetryJob");
                            break;
                    }
                    return _Logger;
                }
            }

            static Log()
            {
                try
                {
                    log4net.Config.XmlConfigurator.Configure();
                }
                catch (Exception ex)
                {
                }
            }

            private static ILog GetLoggerName(LoggerName _logName)
            {
                return Logger;
            }
            public static void Warn(string message, bool NewLine = false)
            {
                if (NewLine)
                    Logger.Warn(message + AddNewLine);
                else
                    Logger.Warn(message);
            }
            public static void Info(string message, bool NewLine = false)
            {
                if (NewLine)
                    Logger.Info(message + AddNewLine);
                else
                    Logger.Info(message);
            }
            public static void Error(string message)
            {
                Logger.Error(AddErrorLine + message + AddEndLine);
            }

            public static void Exception(string message)
            {
                Logger.ErrorFormat(message);
            }
            public static void Exception(string message, Exception exception)
            {
                Logger.Error(AddExceptionLine + message, exception);
                Logger.Error(AddEndLine);
            }
            private static string AddNewLine
            {
                get { return "\r\n      ---------------------------------------------------------------------------------------------------------------------------------     \r\n "; }
            }
            private static string AddErrorLine
            {
                get { return "\r\n      ----------------------------------------------------------    ERROR    ----------------------------------------------------------     \r\n "; }
            }

            private static string AddExceptionLine
            {
                get { return "\r\n      ---------------------------------------------------------   EXCEPTION    --------------------------------------------------------     \r\n "; }
            }

            private static string AddEndLine
            {
                get { return "\r\n      -----------------------------------------------------------   END    ------------------------------------------------------------     \r\n"; }
            }

            //public virtual void Debug(object message)
            //{
            //    Console.WriteLine("DEBUG - " + message);
            //}

            //public virtual void DebugFormat(string message, params object[] args)
            //{
            //    if (message == null)
            //        return;

            //    Console.WriteLine("DEBUG - " + message, args);
            //}





            //public virtual void Fatal(object message)
            //{
            //    Console.WriteLine("FATAL - " + message);
            //}

            //public virtual void FatalFormat(string message, params object[] args)
            //{
            //    if (message == null)
            //        return;

            //    Console.WriteLine("FATAL - " + message, args);
            //}

            //public virtual void Info(object message)
            //{
            //    Console.WriteLine("INFO - " + message);
            //}

            //public virtual void InfoFormat(string message, params object[] args)
            //{
            //    if (message == null)
            //        return;

            //    Console.WriteLine("INFO - " + message, args);
            //}

            //public virtual void Warn(object message)
            //{
            //    Console.WriteLine("WARN - " + message);
            //}

            //public virtual void WarnFormat(string message, params object[] args)
            //{
            //    if (message == null)
            //        return;

            //    Console.WriteLine("WARN - " + message, args);
            //}
        }

    }

}
