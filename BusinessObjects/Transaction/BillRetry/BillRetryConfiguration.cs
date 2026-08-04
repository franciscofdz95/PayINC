using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace PaymentXP.BusinessObjects
{
    public class BillRetryConfiguration // : ICloneable
    {
        public BillRetryConfiguration()
        {
            m_BillRetryList = new Dictionary<int, BillRetry>();
            m_BillRetryActionList = new Dictionary<string, BillRetryAction>();
        }

        private Dictionary<int, BillRetry> m_BillRetryList = null;
        public Dictionary<int, BillRetry> BillRetryList
        {
            get
            {
                return m_BillRetryList;
            }
            set
            {
                m_BillRetryList = value;
            }
        }

        private Dictionary<string, BillRetryAction> m_BillRetryActionList = null;
        public Dictionary<string, BillRetryAction> BillRetryActionList
        {
            get
            {
                return m_BillRetryActionList;
            }
            set
            {
                m_BillRetryActionList = value;
            }
        }

        public int Attempt1DayInterval
        {
            get
            {
                if (m_BillRetryList != null && m_BillRetryList.ContainsKey(1))
                    return m_BillRetryList[1].DayInterval;
                else
                    return -1;
            }
            set
            {
                if (m_BillRetryList.ContainsKey(1))
                    m_BillRetryList[1].DayInterval = value;
            }
        }


        public int Attempt2DayInterval
        {
            get
            {
                if (m_BillRetryList != null && m_BillRetryList.ContainsKey(2))
                    return m_BillRetryList[2].DayInterval;
                else
                    return -1;
            }
            set
            {
                if (m_BillRetryList.ContainsKey(2))
                    m_BillRetryList[2].DayInterval = value;
            }
        }


        public int Attempt3DayInterval
        {
            get
            {
                if (m_BillRetryList != null && m_BillRetryList.ContainsKey(3))
                    return m_BillRetryList[3].DayInterval;
                else
                    return -1;
            }
            set
            {
                if (m_BillRetryList.ContainsKey(3))
                    m_BillRetryList[3].DayInterval = value;
            }
        }

        private int m_BillRetryActionID = -1;
        public int BillRetryActionID
        {
            get
            {
                return m_BillRetryActionID;
            }
            set
            {
                m_BillRetryActionID = value;
            }
        }

        //object ICloneable.Clone()
        //{
        //    return this.Clone();
        //}

        ///// <summary>
        ///// By implementation, this would be the original
        ///// </summary>
        ///// <returns></returns>
        //public BillRetryConfiguration Clone()
        //{
        //    return (BillRetryConfiguration)this.MemberwiseClone();
        //}

        //public BillRetryConfiguration BillRetryConfigurationClone = null;

        public static string GetDifferences(BillRetryConfiguration oldBillRetryConfiguration, BillRetryConfiguration newBillRetryConfiguration, List<DeclineCode> oldDeclineCodes, string newCCDeclineCodes, string newACHDeclineCodes)
        {
            StringBuilder sb = new StringBuilder();

            if (oldBillRetryConfiguration == null && newBillRetryConfiguration == null) { return string.Empty; } //if there is no configuration, then we don't care about decline codes either

            //handle adding new configuration
            if (oldBillRetryConfiguration == null && newBillRetryConfiguration != null)
            {
                sb.Append(LogIfDifferent("Attempt1stDayInterval", string.Empty, Convert.ToString(newBillRetryConfiguration.Attempt1DayInterval)));
                sb.Append(LogIfDifferent("Attempt2ndDayInterval", string.Empty, Convert.ToString(newBillRetryConfiguration.Attempt1DayInterval)));
                sb.Append(LogIfDifferent("Attempt3rdDayInterval", string.Empty, Convert.ToString(newBillRetryConfiguration.Attempt1DayInterval)));

                foreach (KeyValuePair<string, BillRetryAction> kvp in newBillRetryConfiguration.BillRetryActionList)
                {
                    sb.Append(CommonUtility.Formatting.GetLogItemFormatted("BillRetryActionList", "", kvp.Key.ToString()));
                }
            }
            else if (oldBillRetryConfiguration != null && newBillRetryConfiguration == null)
            {
                //handle deleting a configuration
                sb.Append(LogIfDifferent("Attempt1stDayInterval", Convert.ToString(oldBillRetryConfiguration.Attempt1DayInterval), string.Empty));
                sb.Append(LogIfDifferent("Attempt2ndDayInterval", Convert.ToString(oldBillRetryConfiguration.Attempt2DayInterval), string.Empty));
                sb.Append(LogIfDifferent("Attempt3rdDayInterval", Convert.ToString(oldBillRetryConfiguration.Attempt3DayInterval), string.Empty));

                foreach (KeyValuePair<string, BillRetryAction> kvp in oldBillRetryConfiguration.BillRetryActionList)
                {
                    sb.Append(CommonUtility.Formatting.GetLogItemFormatted("BillRetryActionList", kvp.Key.ToString(), ""));
                }
            }
            else
            {
                //handle differences
                sb.Append(LogIfDifferent("Attempt1stDayInterval", Convert.ToString(oldBillRetryConfiguration.Attempt1DayInterval), Convert.ToString(newBillRetryConfiguration.Attempt1DayInterval)));
                sb.Append(LogIfDifferent("Attempt2ndDayInterval", Convert.ToString(oldBillRetryConfiguration.Attempt2DayInterval), Convert.ToString(newBillRetryConfiguration.Attempt2DayInterval)));
                sb.Append(LogIfDifferent("Attempt3rdDayInterval", Convert.ToString(oldBillRetryConfiguration.Attempt3DayInterval), Convert.ToString(newBillRetryConfiguration.Attempt3DayInterval)));

                if (HasActionItems(oldBillRetryConfiguration.BillRetryActionList) && !HasActionItems(newBillRetryConfiguration.BillRetryActionList))
                {
                    foreach (KeyValuePair<string, BillRetryAction> kvp in oldBillRetryConfiguration.BillRetryActionList)
                    {
                        //remove actions
                        sb.Append(CommonUtility.Formatting.GetLogItemFormatted("BillRetryActionList", kvp.Key.ToString(), ""));
                    }
                }
                else if (!HasActionItems(oldBillRetryConfiguration.BillRetryActionList) && HasActionItems(newBillRetryConfiguration.BillRetryActionList))
                {
                    foreach (KeyValuePair<string, BillRetryAction> kvp in newBillRetryConfiguration.BillRetryActionList)
                    {
                        //add actions
                        sb.Append(CommonUtility.Formatting.GetLogItemFormatted("BillRetryActionList", "", kvp.Key.ToString()));
                    }
                }
                else
                {
                    //we don't need to check differences yet - we only have one action
                }
            }

            // ************************
            // Handle Decline Codes    
            // ************************
            if (HasCCDeclineCodes(oldDeclineCodes) && newCCDeclineCodes == string.Empty)
            {
                //log removal of CC codes 
                foreach (DeclineCode oldCode in oldDeclineCodes)
                {
                    if (oldCode.PaymentType == PaymentTypes.CC)
                    {
                        sb.Append(CommonUtility.Formatting.GetLogItemFormatted("CC Decline Code", oldCode.Code, ""));
                    }
                }
            }
            
            if (HasACHDeclineCodes(oldDeclineCodes) && newACHDeclineCodes == string.Empty)
            {
                //log removal of ACH codes
                foreach (DeclineCode oldCode in oldDeclineCodes)
                {
                    if (oldCode.PaymentType == PaymentTypes.ACH)
                    {
                        sb.Append(CommonUtility.Formatting.GetLogItemFormatted("ACH Decline Code", oldCode.Code, ""));
                    }
                }
            }
            
            //log new cc decline codes
            if (newCCDeclineCodes != string.Empty && !HasCCDeclineCodes(oldDeclineCodes))
            {
                List<DeclineCode> ccCodes = DeclineCode.GetCCDeclineCodeList(newCCDeclineCodes);
                foreach (DeclineCode c in ccCodes)
                {
                    sb.Append(CommonUtility.Formatting.GetLogItemFormatted("CC Decline Code", "", c.Code));
                }
            }
            
            //log new ach decline codes
            if (newACHDeclineCodes != string.Empty && !HasACHDeclineCodes(oldDeclineCodes))
            {
                List<DeclineCode> achCodes = DeclineCode.GetACHDeclineCodeList(newACHDeclineCodes);
                foreach (DeclineCode c in achCodes)
                {
                    sb.Append(CommonUtility.Formatting.GetLogItemFormatted("ACH Decline Code", "", c.Code));
                }
            }

            //get CC differences
            if (HasCCDeclineCodes(oldDeclineCodes) && newCCDeclineCodes != string.Empty)
            {
                //go thru old codes
                foreach (DeclineCode oldDeclineCode in DeclineCode.GetCCDeclineCodeList(oldDeclineCodes))
                {
                    //old code was not found in new codes
                    if (!HasCCDeclineCode(DeclineCode.GetCCDeclineCodeList(newCCDeclineCodes), oldDeclineCode))
                    {
                        //log removing old code
                        sb.Append(CommonUtility.Formatting.GetLogItemFormatted("CC Decline Code", oldDeclineCode.Code, ""));
                    }           
                }
                //go thru new codes
                foreach (DeclineCode newDeclineCode in DeclineCode.GetCCDeclineCodeList(newCCDeclineCodes))
                {
                    //new code was not found in old codes
                    if (!HasCCDeclineCode(oldDeclineCodes, newDeclineCode))
                    {
                        sb.Append(CommonUtility.Formatting.GetLogItemFormatted("CC Decline Code", "", newDeclineCode.Code));
                    }
                }
            }

            //get differences
            if (HasACHDeclineCodes(oldDeclineCodes) && newACHDeclineCodes != string.Empty)
            {
                //go thru old codes
                foreach (DeclineCode oldDeclineCode in DeclineCode.GetACHDeclineCodeList(oldDeclineCodes))
                {
                    //old code was not found in new codes
                    if (!HasACHDeclineCode(DeclineCode.GetACHDeclineCodeList(newACHDeclineCodes), oldDeclineCode))
                    {
                        //log removing old code
                        sb.Append(CommonUtility.Formatting.GetLogItemFormatted("ACH Decline Code", oldDeclineCode.Code, ""));
                    }
                }
                //go thru new codes
                foreach (DeclineCode newDeclineCode in DeclineCode.GetACHDeclineCodeList(newACHDeclineCodes))
                {
                    //new code was not found in old codes
                    if (!HasACHDeclineCode(oldDeclineCodes, newDeclineCode))
                    {
                        sb.Append(CommonUtility.Formatting.GetLogItemFormatted("ACH Decline Code", "", newDeclineCode.Code));
                    }
                }
            }

            return sb.ToString();
        }

        private static bool HasActionItems(Dictionary<string, BillRetryAction> dictionary)
        {
            return (dictionary != null && dictionary.Count > 0);
        }
        
        private static bool HasCCDeclineCodes(List<DeclineCode> declineCodeList)
        {
            if (declineCodeList == null)
                return false;

            foreach (DeclineCode code in declineCodeList)
            {
                if (code.PaymentType == PaymentTypes.CC)
                    return true;
            }
            return false;
        }

        private static bool HasCCDeclineCode(List<DeclineCode> declineCodeList, DeclineCode searchCode)
        {
            if (declineCodeList == null)
                return false;

            foreach (DeclineCode code in declineCodeList)
            {
                if (code.PaymentType == PaymentTypes.CC)
                {
                    if (code.Code == searchCode.Code && searchCode.PaymentType == PaymentTypes.CC)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool HasACHDeclineCodes(List<DeclineCode> declineCodeList)
        {
            if (declineCodeList == null)
                return false;   

            foreach (DeclineCode code in declineCodeList)
            {
                if (code.PaymentType == PaymentTypes.ACH)
                    return true;
            }
            return false;
        }

        private static bool HasACHDeclineCode(List<DeclineCode> declineCodeList, DeclineCode searchCode)
        {
            if (declineCodeList == null)
                return false;

            foreach (DeclineCode code in declineCodeList)
            {
                if (code.PaymentType == PaymentTypes.ACH)
                {
                    if (code.Code == searchCode.Code && searchCode.PaymentType == PaymentTypes.ACH)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        
        private static string LogIfDifferent(string PropertyName, string OldValue, string newValue)
        {
            if (OldValue.Trim() != newValue.Trim())
            {
                return (CommonUtility.Formatting.GetLogItemFormatted(PropertyName, OldValue, newValue));
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
