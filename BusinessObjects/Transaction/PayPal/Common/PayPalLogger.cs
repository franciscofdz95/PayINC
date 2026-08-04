using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.IO;


// PAYPAL BREADCRUMB
//using com.paypal.sdk.util;

namespace PaymentXP.BusinessObjects.PayPal
{
    public class PayPalLogger
    {
        internal static readonly object logLock = new object();
        internal static string filePath = @"C:\Log\PayPal\";

        public static void LogString(string str)
        {
            try
            {
                Monitor.Enter(logLock);

                string path = string.Format(@"{0}{1}\", filePath, DateTime.Today.ToString("yyyyMM"));

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                StreamWriter swlogEvent = new StreamWriter(path + DateTime.Today.ToString("yyyyMMdd") + ".log", true);

                swlogEvent.WriteLine(string.Format("{0}{1}"
                    , Environment.NewLine.ToString()
                    , DateTime.Now.ToString()
                    ));

                swlogEvent.WriteLine(string.Format("{0}[{1}]"
                    , Environment.NewLine.ToString()
                    , str
                    ));
                
                swlogEvent.Flush();
                swlogEvent.Close();
            }
            catch (Exception se)
            {
                //return se.Message + " | " + se.StackTrace;
            }
            finally
            {
                Monitor.Exit(logLock);
            }

        }

        public static void LogNVP(string nvp)
        {
            Dictionary<string, string> di = CommonUtility.Util.UrlToDict(nvp);

            try
            {
                Monitor.Enter(logLock);

                string path = string.Format(@"{0}{1}\", filePath, DateTime.Today.ToString("yyyyMM"));

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                StreamWriter swlogEvent = new StreamWriter(path + DateTime.Today.ToString("yyyyMMdd") + ".log", true);

                swlogEvent.WriteLine(string.Format("{0}{1}"
                    , Environment.NewLine.ToString()
                    , DateTime.Now.ToString()
                    ));

                if ( di!= null && di.Count > 0)
                {
                    foreach (KeyValuePair<string, string> kvp in di)
                    {
                        swlogEvent.WriteLine(string.Format("{0}: [{1}]", kvp.Key, kvp.Value ));
                    }
                }

                swlogEvent.Flush();
                swlogEvent.Close();
            }
            catch (Exception se)
            {
                //return se.Message + " | " + se.StackTrace;
            }
            finally
            {
                Monitor.Exit(logLock);
            }

        }

        // PAYPAL BREADCRUMB
        //public static void LogNVP(NVPCodec nvp)
        //{
        //    try
        //    {
        //        Monitor.Enter(logLock);

        //        string path = string.Format(@"{0}{1}\", filePath, DateTime.Today.ToString("yyyyMM"));

        //        if (!Directory.Exists(path))
        //        {
        //            Directory.CreateDirectory(path);
        //        }

        //        StreamWriter swlogEvent = new StreamWriter(path + DateTime.Today.ToString("yyyyMMdd") + ".log", true);

        //        swlogEvent.WriteLine(string.Format("{0}{1}"
        //            , Environment.NewLine.ToString()
        //            , DateTime.Now.ToString()
        //            ));

        //        if (nvp != null && nvp.Count > 0)
        //        {
        //            for (int i = 0; i < nvp.Keys.Count; i++)
        //            {
        //                swlogEvent.WriteLine(string.Format("{0}: [{1}]", nvp.Keys[i].ToString(), nvp.GetValues(i)[0]));
        //            }
        //        }

        //        swlogEvent.Flush();
        //        swlogEvent.Close();
        //    }
        //    catch (Exception se)
        //    {
        //        //return se.Message + " | " + se.StackTrace;
        //    }
        //    finally
        //    {
        //        Monitor.Exit(logLock);
        //    }

        //}
    }
}
