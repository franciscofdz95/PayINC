using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class DeclineCode
    {
        private PaymentTypes paymentType = PaymentTypes.Undefined;
        public PaymentTypes PaymentType
        {
            get
            {
                return paymentType;
            }
            set
            {
                paymentType = value;
            }
        }

        private string code = string.Empty;
        public string Code
        {
            get
            {
                return code;
            }
            set
            {
                code = value;
            }
        }

        private string declineDescription = string.Empty;
        public string DeclineDescription
        {
            get
            {
                return declineDescription;
            }
            set
            {
                declineDescription = value;
            }
        }

        private string m_DeclineDescriptionGeneric;

        public string DeclineDescriptionGeneric
        {
            get { return m_DeclineDescriptionGeneric; }
            set { m_DeclineDescriptionGeneric = value; }
        }


        private string m_CodeGeneric;

        public string CodeGeneric
        {
            get { return m_CodeGeneric; }
            set { m_CodeGeneric = value; }
        }

        public static List<DeclineCode> GetCCDeclineCodeList(string sCCDeclineCodes)
        {
            List<DeclineCode> ccDeclineCodes = new List<DeclineCode>();
            if (sCCDeclineCodes != string.Empty)
            {
                string[] ccCodes = sCCDeclineCodes.Split(new char[] { ',' });
                for (int i = 0; i < ccCodes.Length; i++)
                {
                    ccDeclineCodes.Add(new DeclineCode() { PaymentType = PaymentTypes.CC, Code = ccCodes[i] });
                }
            }

            return (ccDeclineCodes.Count > 0) ? ccDeclineCodes : null;
        }

        public static List<DeclineCode> GetCCDeclineCodeList(List<DeclineCode> declineCodeList)
        {
            List<DeclineCode> ccDeclineCodeList = new List<DeclineCode>();
            foreach (DeclineCode code in declineCodeList)
            {
                if (code.PaymentType == PaymentTypes.CC)
                {
                    ccDeclineCodeList.Add(code);
                }
            }
            return (ccDeclineCodeList.Count > 0) ? ccDeclineCodeList : null;
        }

        public static List<DeclineCode> GetACHDeclineCodeList(string sACHDeclineCodes)
        {
            List<DeclineCode> achDeclineCodes = new List<DeclineCode>();
            if (sACHDeclineCodes != string.Empty)
            {
                string[] ccCodes = sACHDeclineCodes.Split(new char[] { ',' });
                for (int i = 0; i < ccCodes.Length; i++)
                {
                    achDeclineCodes.Add(new DeclineCode() { PaymentType = PaymentTypes.ACH, Code = ccCodes[i] });
                }
            }

            return (achDeclineCodes.Count > 0) ? achDeclineCodes : null;
        }

        public static List<DeclineCode> GetACHDeclineCodeList(List<DeclineCode> declineCodeList)
        {
            List<DeclineCode> ccDeclineCodeList = new List<DeclineCode>();
            foreach (DeclineCode code in declineCodeList)
            {
                if (code.PaymentType == PaymentTypes.ACH)
                {
                    ccDeclineCodeList.Add(code);
                }
            }
            return (ccDeclineCodeList.Count > 0) ? ccDeclineCodeList : null;
        }
    }
}
