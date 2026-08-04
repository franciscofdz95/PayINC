using System;
using System.IO;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Logger
    {
        #region "variable"

        private readonly string LogFolder = "";
        private StreamWriter swlog = null;
        private DateTime logdate = DateTime.Now;

        #endregion

        public Logger()
        {
            try
            {
                string filePath = Util.GetConfigFilePath("TrxManager");
                LogFolder = Util.GetConfigValue(filePath, "LogFolder");
                if (!Directory.Exists(LogFolder))
                {
                    Directory.CreateDirectory(LogFolder);
                }
                CloseLog();
                OpenFiles();
            }
            catch (Exception e)
            {
                //				Console.WriteLine(e.Message);
                //				Console.WriteLine(e.StackTrace);
            }
            finally
            {
                CloseLog();
            }
        }

        #region "private methods"

        #region "void OpenFiles"
        private void OpenFiles()
        {
            string datestring = logdate.ToString("yyyyMMdd");
            try
            {
                swlog = File.AppendText(LogFolder + "\\" + datestring + "_ErrLog.log");
            }
            catch (Exception e)
            {
                //				Console.WriteLine(e.Message);
                //				Console.WriteLine(e.StackTrace);
            }
        }

        #endregion

        #region "void CheckForNewName"
        private void CheckForNewName()
        {
            if (!DateTime.Now.ToShortDateString().Equals(logdate.ToString("yyyyMMdd")))
            {
                logdate = DateTime.Now;
                CloseLog();
                OpenFiles();
            }
        }
        #endregion

        #region "void CloseLog"
        private void CloseLog()
        {
            if (swlog != null)
            {
                swlog.Close();
                swlog = null;
            }
        }
        #endregion

        #endregion

        #region "public methods"

        #region "void LogError"
        public void LogError(string msg)
        {
            try
            {
                CheckForNewName();
                swlog.WriteLine(DateTime.Now.ToString() + ", " + msg);
                swlog.Flush();
            }
            catch (Exception se)
            {
                //		Console.WriteLine("Error - > "+se.Message);
            }
            finally
            {
                swlog.Close();
                swlog = null;
            }
        }
        #endregion

        #endregion
    }
}
