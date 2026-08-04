using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

using PaymentXP.BusinessObjects;
using System.Globalization;
using System.Collections.Specialized;

namespace PaymentXP.Facade
{
    public abstract class WebHost : iWebHost
    {
        //protected Transaction transaction;
        protected string _RequestID = string.Empty;

        #region iWebHost Members

        public string RequestID
        {
            get
            {
                return this._RequestID;
            }
        }

        public abstract object ParseRequest(HttpRequest request);

        public abstract string ExecuteTransaction(Transaction request);

        #endregion


        // common functions

        protected List<TransactionItem> HandleLineItems(HttpRequest request)
        {

            List<TransactionItem> liReturn = null;

            Dictionary<int, TransactionItem> ht = new Dictionary<int, TransactionItem>();

            foreach (string key in request.Params.Keys)
            {
                if (!string.IsNullOrEmpty(key))
                {
                    // possible values:
                    //    diIK["index"] = "0",  diIK["key"] = "ITEMNAME"
                    // or diIK["index"] = "3",  diIK["key"] = "ITEMDESC"
                    Dictionary<string, string> diIK = this.GetLineItemIndex(key);

                    if (diIK != null && diIK.Count == 2)
                    {
                        int index = Convert.ToInt32(diIK["index"]);
                        string mykey = diIK["key"];

                        if (index >= 0)
                        {
                            if (!ht.ContainsKey(index))
                            {
                                ht.Add(index, new TransactionItem());
                            }

                            switch (mykey)
                            {
                                case "ITEMNAME":
                                    ht[index].Name = request[key];
                                    break;

                                case "ITEMNUMBER":
                                    ht[index].ProductCode = request[key];
                                    break;

                                case "ITEMDESC":
                                    ht[index].Description = request[key];
                                    break;

                                case "ITEMAMT":
                                    ht[index].UnitCost = CommonUtility.Util.if_dec(request[key], 0);
                                    break;

                                case "ITEMQTY":
                                    ht[index].Quantity = CommonUtility.Util.if_i(request[key], 0);
                                    break;
                            }
                        }
                    }
                }
            }

            if (ht != null && ht.Count > 0)
            {
                liReturn = new List<TransactionItem>();

                foreach (KeyValuePair<int, TransactionItem> kvp in ht)
                {
                    if (!kvp.Value.IsEmpty())
                    {
                        liReturn.Add(kvp.Value);
                    }
                }

                if (liReturn.Count == 0)
                {
                    liReturn = null;
                }
            }

            return liReturn;

        }

        /// <summary>
        /// returns a dictionary 
        /// </summary>
        /// <param name="key"></param>
        /// <returns> a 2 row dictionary with keys: index (numeric index in query string), and key (key prefix).</returns>
        protected Dictionary<string, string> GetLineItemIndex(string key)
        {

            Dictionary<string, string> di = new Dictionary<string, string>();

            string mykey = key.ToUpper().Trim();

            if (mykey.StartsWith("ITEMNAME"))
            {
                di.Add("index", CommonUtility.Util.if_i(mykey.Replace("ITEMNAME", ""), -1).ToString());
                di.Add("key", "ITEMNAME");
            }
            else if (mykey.StartsWith("ITEMNUMBER"))
            {
                di.Add("index", CommonUtility.Util.if_i(mykey.Replace("ITEMNUMBER", ""), -1).ToString());
                di.Add("key", "ITEMNUMBER");
            }
            else if (mykey.StartsWith("ITEMDESC"))
            {
                di.Add("index", CommonUtility.Util.if_i(mykey.Replace("ITEMDESC", ""), -1).ToString());
                di.Add("key", "ITEMDESC");
            }
            else if (mykey.StartsWith("ITEMAMT"))
            {
                di.Add("index", CommonUtility.Util.if_i(mykey.Replace("ITEMAMT", ""), -1).ToString());
                di.Add("key", "ITEMAMT");
            }
            else if (mykey.StartsWith("ITEMQTY"))
            {
                di.Add("index", CommonUtility.Util.if_i(mykey.Replace("ITEMQTY", ""), -1).ToString());
                di.Add("key", "ITEMQTY");
            }

            if (di.Count > 0)
            {
                return di;
            }
            else
            {
                return null;
            }

        }

        /// <summary>
        /// attempts to parse MMDDYYYY format, else performs DateTime.TryParse()
        /// </summary>
        /// <param name="param_name"></param>
        /// <returns></returns>
        protected string GetWHDate(string param_name)
        {

            string mydate = WebHostFacade.GetStringValue(HttpContext.Current.Request[param_name]);

            DateTime tempDate;

            CultureInfo culture = new CultureInfo("en-US");

            string[] s = new string[] { 
                    "MMddyyyy"
                    , "MM/dd/yyyy"
                    , "MM/d/yyyy"
                    , "M/d/yyyy"
                    , "M/dd/yyyy"
                    , "MM-dd-yyyy" 
                    , "MM-d-yyyy" 
                    , "M-d-yyyy" 
                    , "M-dd-yyyy" 
                    };

            if (!string.IsNullOrEmpty(HttpContext.Current.Request[param_name])
                        && DateTime.TryParseExact(CommonUtility.Util.if_s(HttpContext.Current.Request[param_name]), s, culture, DateTimeStyles.None, out tempDate))
            {
                // short date pattern for en-US. ie:  6/15/2009 
                // http://msdn.microsoft.com/en-us/library/az4se3k1.aspx

                mydate = tempDate.ToString("d");
            }

            return mydate;

        }

        /// <summary>
        /// gets form data and masks sensitive customer data for logging purposes
        /// </summary>
        /// <param name="data">form data passed</param>
        /// <returns>masked data for sensitive information</returns>
        public static string MaskTransData(NameValueCollection data)
        {
            StringBuilder sb = new StringBuilder();

            if (data != null)
            {
                try
                {
                    foreach (string key in data.AllKeys)
                    {
                        switch (key.ToUpper())
                        {
                            case "MERCHANTKEY":
                                //only show the last 6 values of merchant key if applicable
                                if (!string.IsNullOrWhiteSpace(data[key]) && data[key].Length > 6)
                                {
                                    sb.AppendFormat("{0}=********-****-****-******{1}&", key, data[key].Substring(data[key].Length - 6));
                                }
                                else
                                {
                                    //this just means client passed in crap data
                                    sb.AppendFormat("{0}={1}&", key, data[key]);
                                }

                                break;
                            
                                

                            case "CARDNUMBER":
                            case "MCARDNUMBER":
                                if (!string.IsNullOrWhiteSpace(data[key]) && data[key].Length > 4)
                                {
                                    sb.AppendFormat("{0}={1}{2}&", key, string.Empty.PadLeft(data[key].Length - 4, '*'), data[key].Substring(data[key].Length - 4));
                                }
                                else
                                {
                                    sb.AppendFormat("{0}={1}&", key, data[key]);
                                }

                                break;

                            case "CARDCVV2":
                            case "CVV2":
                            case "CVV":
                            case "MCVV":
                                if (!string.IsNullOrWhiteSpace(data[key]) && data[key].Length > 0)
                                {
                                    sb.AppendFormat("{0}={1}&", key, string.Empty.PadLeft(data[key].Length, '*'));
                                }
                                else
                                {
                                    sb.AppendFormat("{0}={1}&", key, data[key]);
                                }

                                break;

                            case "ACCOUNTNUMBER":
                                if (!string.IsNullOrWhiteSpace(data[key]) && data[key].Length > 4)
                                {
                                    sb.AppendFormat("{0}={1}{2}&", key, string.Empty.PadLeft(data[key].Length - 4, '*'), data[key].Substring(data[key].Length - 4));
                                }
                                else
                                {
                                    sb.AppendFormat("{0}={1}&", key, data[key]);
                                }

                                break;
                            case "SECRETKEY":
                                //PXP-8038 abarua only show the last 6 values of SecretKey key if applicable
                                if (!string.IsNullOrWhiteSpace(data[key]) && data[key].Length > 6)
                                {
                                    sb.AppendFormat("{0}=********-****-****-******{1}&", key, data[key].Substring(data[key].Length - 6));
                                }
                                else
                                {
                                    //this just means client passed in crap data
                                    sb.AppendFormat("{0}={1}&", key, data[key]);
                                }

                                break;
                            default:
                                sb.AppendFormat("{0}={1}&", key, data[key]);
                                break;
                        }
                    }
                }
                catch
                {
                    //supress exception
                }
            }

            return sb.ToString();
        }


        /// <summary>
        /// truncates session ID because for security purposes we do now want to log full session IDs
        /// and open ourselves to session hijacking (very unlikely unless hacker gets access to our
        /// servers and logs)
        /// </summary>
        /// <param name="sessionId">the full session ID to be truncated</param>
        /// <returns>the truncated session ID</returns>
        public static string TruncateSessionID(string sessionId)
        {
            string maskedSessionId = "";

            try
            {
                //check for nulls or empty space
                if (string.IsNullOrWhiteSpace(sessionId))
                {
                    return maskedSessionId;
                }
                else if (sessionId.Length > 12)
                {
                    //in most cases we should fall in here since by default the session id should be 24 characters in asp.net
                    maskedSessionId = sessionId.Substring(12);
                }
                else
                {

                    if(sessionId.Length > 5)
                    {
                        //we shouldn't fall in here but if we do, we'll truncate and only show the session id starting at index 5
                        maskedSessionId = sessionId.Substring(5);
                    }
                    else
                    {
                        //we should not fall in here but in case we do, we won't truncate the session ID.
                        //but seriously, what app would ever make a session id 5 characters long?!?!
                        maskedSessionId = sessionId;
                    }
                }
            }
            catch
            {
                //suppress exception
            }

            return maskedSessionId;
        }
    }
}
