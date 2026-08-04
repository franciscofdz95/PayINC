using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class LogonToken
    {
        #region Helper Interface - used primarily by LogonTokenFacade

        public static string BuildTransferToken(LogonToken logonToken)
        {
            string internalParams = "{0}={1}&{2}={3}&{4}={5}&{6}={7}";

            return String.Format(internalParams,
                                    Constants.QUERYSTRING_TOKENID,        //0
                                    logonToken.TokenID,                   //1
                                    Constants.QUERYSTRING_TOKEN,          //2
                                    logonToken.Token,                     //3
                                    Constants.QUERYSTRING_USERUID,        //4
                                    logonToken.UserUID,                   //5
                                    Constants.QUERYSTRING_MERCHANTAPPUID, //6
                                    logonToken.MerchantAppUID);           //7
        }

        public static string EncryptTransferToken(string trxToken)
        {
            return CommonUtility.Cryptography.Encrypt(trxToken);
        }

        public static string BuildTransferQuerystring(string encrptedTransferToken)
        {
            return String.Format("?{0}={1}", PaymentXP.BusinessObjects.Constants.QUERYSTRING_SINGLE_SIGN_ON, encrptedTransferToken);
        }

        public static Dictionary<string, string> GetLogonTokenDictionaryFromQueryString(string query)
        {
            Dictionary<string, string> nameValues = new Dictionary<string, string>();
            string[] names = (query).Split(new char[] { '&' });

            for (int i = 0; i < names.Length; i++)
            {
                string[] split = names[i].Split(new char[]{'='});

                nameValues.Add(split[0], split[1]);
            }
            return nameValues;
        }

        /// <summary>
        /// Validates that Querystring has required parameters
        /// </summary>
        /// <param name="querystring"></param>
        /// <returns></returns>
        public static bool IsValidToken(string querystring)
        {
            if (querystring.Contains(Constants.QUERYSTRING_TOKEN) && 
                querystring.Contains(Constants.QUERYSTRING_TOKENID) && 
                querystring.Contains(Constants.QUERYSTRING_USERUID))
                return true;

            return false; 
        }

        #endregion

        #region Properties

        private long m_TokenID = long.MinValue;
        public long TokenID
        {
            get { return m_TokenID; }
            set { m_TokenID = value; }
        }

        private Guid m_Token = Guid.Empty;
        public Guid Token
        {
            get { return m_Token; }
            set { m_Token = value; }
        }

        private Guid m_UserUID = Guid.Empty;
        public Guid UserUID
        {
            get { return m_UserUID; }
            set { m_UserUID = value; }
        }

        private Guid m_MerchantAppUID = Guid.Empty;
        public Guid MerchantAppUID
        {
            get { return m_MerchantAppUID; }
            set { m_MerchantAppUID = value; }
        }

        private DateTime m_DateTimeIssued = DateTime.MinValue;
        public DateTime DateTimeIssued
        {
            get { return m_DateTimeIssued; }
            set { m_DateTimeIssued = value; }
        }

        #endregion
    }
}
