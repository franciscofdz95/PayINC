using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Configuration;

//using Microsoft.Practices.EnterpriseLibrary.Logging;

namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// Summary description for BuyPassLogger.
    /// </summary>
    public class NashvilleLogger : DataElement
    {
        public NashvilleLogger()
        {
            //
            // TODO: Add constructor logic here
            //
        }


        //internal static variable
        internal static readonly string LogFolder = "";
        internal static StreamWriter swlog = null;
        internal static StreamWriter swlogEvent = null;
        internal static StreamWriter swrawreq = null;
        internal static StreamWriter swrawres = null;
        internal static readonly byte[] NewLine = new byte[] { 13, 10 };
        internal static readonly string m_HostName = Dns.GetHostName().ToString();
        internal static DateTime logdate = DateTime.Now;
        internal static Util m_util = new Util();
        internal static NashvilleUtil m_Nashvilleutil = new NashvilleUtil();
        internal static readonly object logLock = new object();
        internal static string filePath = Util.GetConfigFilePath("NashvilleConfig");

        internal static string NASHVILLE_DEBUG = "nashville_debug";
        internal static int PRIORITY_INFORMATION = 1;
        internal static int PRIORITY_ERROR = 5;


        static NashvilleLogger()
        {
            try
            {

                //string s = "test";
                //  string filePath = Util.GetConfigFilePath("NashvilleConfig");
                //string strLog = Util.GetConfigValue(filePath, "Log").ToString();
                //LogFolder = Util.GetConfigValue(filePath, "LogFolder");
                //if (strLog.ToLower() == "true")
                //{
                //    if (!Directory.Exists(LogFolder))
                //    {
                //        Console.WriteLine("Creating Folder ..... " + LogFolder);
                //        Directory.CreateDirectory(LogFolder);
                //    }
                //    OpenFiles();
                //}
            }
            catch (Exception e)
            {
                //				Console.WriteLine(e.Message);
                //				Console.WriteLine(e.StackTrace);
            }
        }

        //internal static void LogError
        public static void LogError(string msg)
        {
            try
            {
                Monitor.Enter(logLock);

                string path;

                if (ConfigurationManager.AppSettings["NashvilleLogFolder"] != null)
                    path = ConfigurationManager.AppSettings["NashvilleLogFolder"].ToString() + "\\" + DateTime.Today.ToString("yyyyMM") + @"\";
                else
                    path = @"C:\Log\Nashville\" + DateTime.Today.ToString("yyyyMM") + @"\";

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                //string path = @"C:\Log\Nashville\";

                StreamWriter swlogEvent = new StreamWriter(path + DateTime.Today.ToString("yyyyMMdd") + ".log", true);
                swlogEvent.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + " Error --> " + msg); //DateTime.Now.ToString("HH:mm:ss:fff"),msg);
                swlogEvent.WriteLine("^^-------------------------------------------------------------------^^");
                swlogEvent.Close();

                //Microsoft.Practices.EnterpriseLibrary.Logging.Logger.Write(" Error --> " + msg, NASHVILLE_DEBUG, PRIORITY_ERROR, 0, System.Diagnostics.TraceEventType.Error);
                //Microsoft.Practices.EnterpriseLibrary.Logging.Logger.Write("^^-------------------------------------------------------------------^^", NASHVILLE_DEBUG, PRIORITY_INFORMATION, 0, System.Diagnostics.TraceEventType.Information);                                
            }
            catch (Exception se)
            {
                throw se;
            }
            finally
            {
                Monitor.Exit(logLock);
            }
        }

        public static string LogEvent(string msg)
        { 
            try
            {
                Monitor.Enter(logLock);

                string path;

                if(ConfigurationManager.AppSettings["NashvilleLogFolder"] != null)
                    path = ConfigurationManager.AppSettings["NashvilleLogFolder"].ToString() + "\\" + DateTime.Today.ToString("yyyyMM") + @"\";
                else
                    path = @"C:\Log\Nashville\" + DateTime.Today.ToString("yyyyMM") + @"\";

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                //string path = @"C:\Log\Nashville\";

                StreamWriter swlogEvent = new StreamWriter(path + DateTime.Today.ToString("yyyyMMdd") + ".log", true);
                swlogEvent.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + ", " + msg); //DateTime.Now.ToString("HH:mm:ss:fff"),msg);				 
                swlogEvent.Flush();
                swlogEvent.Close();

                //Microsoft.Practices.EnterpriseLibrary.Logging.Logger.Write(msg, NASHVILLE_DEBUG, PRIORITY_INFORMATION, 0, System.Diagnostics.TraceEventType.Information);
            }
            catch (Exception se)
            {
                return se.Message + " | " + se.StackTrace;
                //throw se;
            }
            finally
            {
                Monitor.Exit(logLock);
            }

            return "True: " + msg;
        }

        internal static void Initilize() { }

        internal static void LogBitMap(int requestLen, byte[] cTransRequest)
        {
            LogEvent(String.Format("Bit Map Trace - Hex {0:d4} bytes", requestLen));
            LogEvent(String.Format("Message Length: {0:d4}	 				 Direction: INPUT", (requestLen - NashvilleConstant.MessageLen)));

            LogEvent("Header");
            string strHeader = String.Format("0000-{0:d4}:   ", NashvilleConstant.HeaderLen - 1);
            int i, iAddSpace = 0;
            for (i = 0; i < NashvilleConstant.HeaderLen; i++)
            {
                strHeader += String.Format("{0:x2}", cTransRequest[i]);
                ++iAddSpace;
                if (iAddSpace == 2)
                {
                    strHeader += " ";
                    iAddSpace = 0;
                }
            }

            LogEvent(strHeader);
            LogEvent("BitMap State");
            iAddSpace = 0;
            int EndIndex = NashvilleConstant.BitMapLStateLen + NashvilleConstant.HeaderLen;
            string strBitMapState = String.Format("{0:d4}-", (NashvilleConstant.HeaderLen));
            strBitMapState += String.Format("{0:d4}:   ", (EndIndex - 1));
            for (i = NashvilleConstant.HeaderLen; i < EndIndex; i++)
            {
                strBitMapState += String.Format("{0:x2}", cTransRequest[i]);
                ++iAddSpace;
                if (iAddSpace == 2)
                {
                    strBitMapState += " ";
                    iAddSpace = 0;
                }
            }
            LogEvent(strBitMapState);

            LogEvent("Message");
            const int DisplayByte = 16;
            int j = 1;
            iAddSpace = 0;
            int StartIndex = EndIndex;
            string strMessage = String.Format("{0:d4}-", StartIndex);
            string strTransaction = m_Nashvilleutil.ByteArray2String(requestLen, cTransRequest);

            strMessage += String.Format("{0:d4}:   ", (StartIndex + DisplayByte - 1));
            for (i = StartIndex; i < requestLen; i++)
            {
                strMessage += String.Format("{0:x2}", cTransRequest[i]);
                ++iAddSpace;
                if (iAddSpace == 2)
                {
                    strMessage += " ";
                    iAddSpace = 0;
                }
                if (j == DisplayByte)
                {
                    LogEvent(strMessage);

                    StartIndex = StartIndex + DisplayByte;	//Increment for start of next row
                    strMessage = String.Format("{0:d4}", StartIndex);

                    int iEnd = requestLen - StartIndex;
                    if (iEnd < DisplayByte)
                    {
                        if (iEnd == 1)
                            strMessage += "     :   ";
                        else
                            strMessage += String.Format("-{0:d4}:   ", requestLen - 1);
                    }
                    else
                        strMessage += String.Format("-{0:d4}:   ", (StartIndex + DisplayByte - 1));
                    j = 0;
                }
                j++;
            }

            iAddSpace = 0;
            //print rest of the message bytes
            if (j > 0)
            {
                for (int k = j; k <= DisplayByte; k++)
                {
                    strMessage += "  ";
                    ++iAddSpace;
                    if (iAddSpace == 2)
                    {
                        strMessage += " ";
                        iAddSpace = 0;
                    }
                }
                LogEvent(strMessage);
            }
        }

        internal static void LogInputDataElements(BitNum bitnum, string strVal)
        {
            int bitNo = (int)bitnum;
            if (bitNo == 52) //PINData
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " is " + m_util.MaskTrackOrPinData(strVal));
            else
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " is " + strVal);
        }

        internal static void LogInputDataElements(BitNum bitnum, string strVal, string strSize)
        {
            int bitNo = (int)bitnum;

            LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " length is " + strSize);

            if (bitNo == 2)
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " is " + m_util.MaskAccountNumber(strVal));
            else if (bitNo == 35 || bitNo == 45) // mask bit no 35 track2 and track1 data 
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " is " + m_util.MaskTrackOrPinData(strVal));
            else if (bitNo == 126) // mask cvv number in bit no 126 Acquirer Trace Data.
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " is " + m_util.MaskCVVNumber(strVal));
            else
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " is " + strVal);
        }

        internal static void LogBlankMandatoryField(string strVal, BitNum bitNo)
        {
            if (strVal.Length == 0)
            {
                LogEvent(" ");
                int ibitNo = (int)bitNo;
                LogEvent(ibitNo + ", " + DataElementsName[ibitNo]);
            }
        }

        internal static void LogResponseTime(DateTime start, string strLog)
        {
            strLog += m_util.HostResponseTime(start);
            LogEvent(strLog);
        }

        internal static void LogInputDatatError(BitNum bitnum, string strVal, string strErr)
        {
            int bitNo = (int)bitnum;
            if (bitNo == 2)
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " - '" + m_util.MaskAccountNumber(strVal) + strErr);
            else if (bitNo == 35 || bitNo == 45) // mask bit no 35 track2 and track1 data 
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " - '" + m_util.MaskTrackOrPinData(strVal) + strErr);
            else if (bitNo == 127) // mask cvv number in bit no 127 Acquirer Trace Data.
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " - '" + m_util.MaskAcquirerTraceData(strVal) + strErr);
            else
                LogEvent(Convert.ToString(bitNo) + ", " + DataElementsName[bitNo] + " - '" + strVal + strErr);
            LogEvent("");
        }

    }
}
