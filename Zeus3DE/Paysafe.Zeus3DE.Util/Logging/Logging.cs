using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using log4net;
//using System.Diagnostics;

namespace Paysafe.Zeus3DE.Util
{
    public static class Logging
    {

        public enum LoggerName : int { Zeus3DE_ServiceRequest = 1, Zeus3DE_ServiceResponse = 2, Zeus3DE_RefreshResponse = 3 };


        // private static ILog _Zeus3DERestServiceRequest = log4net.LogManager.GetLogger("API.Zeus3DERestServiceRequest");
        //  private static ILog _Zeus3DERestServiceResponse = log4net.LogManager.GetLogger("API.Zeus3DERestServiceResponse");
        //public static ILog Zeus3DERestServiceRequest
        //{
        //    get { return _Zeus3DERestServiceRequest; }
        //}

        //public static ILog Zeus3DERestServiceResponse
        //{
        //    get { return _Zeus3DERestServiceResponse; }

        //}

        public static LoggerName LogFile { get; set; }

        private static ILog _log;
        public static ILog CurrentLog
        {
            get
            {
                switch (LogFile)
                {
                    case LoggerName.Zeus3DE_ServiceRequest:
                        _log = log4net.LogManager.GetLogger("API.Zeus3DERestServiceRequest");
                        break;
                    case LoggerName.Zeus3DE_ServiceResponse:
                        _log = log4net.LogManager.GetLogger("API.Zeus3DERestServiceResponse");
                        break;
                    case LoggerName.Zeus3DE_RefreshResponse:
                        _log = log4net.LogManager.GetLogger("API.Zeus3DERestServiceRefreshResponse");
                        break;
                }
                return _log;
            }
        }

        //public static string _methodname = string.Empty;
        ////[MethodImpl(MethodImplOptions.NoInlining)]
        //public static string MethodName
        //{
        //    get
        //    {
        //        StackTrace st = new StackTrace();
        //        StackFrame sf = st.GetFrame(1);

        //        _methodname = sf.GetMethod().Name;
        //        return _methodname;
        //    }
        //    set { _methodname = value; }
        //} 

        static Logging()
        {
            log4net.Config.XmlConfigurator.Configure();
        }

        private static ILog GetLoggerName(LoggerName _logName)
        {
            return CurrentLog;
        }

        public static void Info(string message)
        {
            CurrentLog.Info(message);
        }
        public static void Exception(string message)
        {
            CurrentLog.ErrorFormat(message);
        }
        public static void Exception(string message, Exception exception)
        {
            CurrentLog.Error(AddNewLine + message, exception);

            Exception(AddNewLine);
        }
        private static string AddNewLine
        {
            get { return "\r\n  <-------------------------------------------------------------------------------------------------------->  \r\n "; }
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

        //public virtual void Error(object message)
        //{
        //    Console.WriteLine("ERROR - " + message);
        //}

        //public virtual void ErrorFormat(string message, params object[] args)
        //{
        //    if (message == null)
        //        return;

        //    Console.WriteLine("ERROR - " + message, args);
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
