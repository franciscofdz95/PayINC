using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.IO;
using System.Threading;

/// <summary>
/// Summary description for Logger
/// </summary>
/// 
namespace CommonUtility
{
    public class Logger
    {
        private static Logger m_Instance;
        internal static readonly object logLock = new object();

        public static Logger GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new Logger();

            return m_Instance;
        }

        public Logger()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public static void LogEmptyLine()
        {
            string path = ConfigurationManager.AppSettings["LogFilePath"] + DateTime.Today.ToString("yyyyMM") + @"\";

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            StreamWriter sw = new StreamWriter(path + DateTime.Today.ToString("yyyyMMdd") + ".txt", true);
            sw.WriteLine("");
            sw.Flush();
            sw.Close();
        }

        public static void LogError(string msg)
        {
            Write2File("Error", msg);
        }

        public static void LogInfo(string msg)
        {
            Write2File("Info", msg);
        }

        public static void LogDebug(string msg)
        {
            Write2File("Debug", msg);
        }


        private static void Write2File(string type, string msg)
        {
            try
            {
                Monitor.Enter(logLock);
                string path = ConfigurationManager.AppSettings["LogFilePath"] + DateTime.Today.ToString("yyyyMM") + @"\";

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                StreamWriter sw = new StreamWriter(path + DateTime.Today.ToString("yyyyMMdd") + ".txt", true);
                sw.WriteLine(DateTime.Now.ToString() + " " + type + " --> " + msg);
                sw.Flush();
                sw.Close();

            }
            //catch (Exception exc)
            catch
            {
                //return se.Message + " | " + se.StackTrace;
                //throw se;
            }
            finally
            {
                Monitor.Exit(logLock);
            }
        }

        public static void Log(Exception e)
        {
            for (int i = 0; i < 1000; i++)
            {
                Logger.LogError(e.Message);
                Logger.LogError(e.StackTrace);
                if (e.InnerException != null)
                    e = e.InnerException;
                else
                    break;
            }
        }

    }
}