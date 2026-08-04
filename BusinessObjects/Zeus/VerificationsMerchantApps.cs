using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class VerificationsMerchantApps
    {
        string m_VerificationUID = String.Empty;
        string m_MerchantUID = String.Empty;
        string m_VerificationName = String.Empty;

        bool m_Verified;
        DateTime m_DateVerified;

        bool m_Adequate;
        bool m_Waived;
        string m_Notes;
        string m_UserCreated;

        public string VerificationUID
        {
            get { return this.m_VerificationUID; }
            set
            {
                if (value != null)
                    this.m_VerificationUID = value.Trim();
                else
                    this.m_VerificationUID = value;
            }
        }

        public string VerificationName
        {
            get { return this.m_VerificationName; }
            set
            {
                if (value != null)
                    this.m_VerificationName = value.Trim();
                else
                    this.m_VerificationName = value;
            }
        }

        public string MerchantUID
        {
            get { return this.m_MerchantUID; }
            set
            {
                if (value != null)
                    this.m_MerchantUID = value.Trim();
                else
                    this.m_MerchantUID = value;
            }
        }

        public bool Verified
        {
            get { return this.m_Verified; }
            set { this.m_Verified = value; }
        }

        public DateTime DateVerified
        {
            get { return this.m_DateVerified; }
            set { this.m_DateVerified = value; }
        }

        public bool Adequate
        {
            get { return this.m_Adequate; }
            set { this.m_Adequate = value; }
        }

        public bool Waived
        {
            get { return this.m_Waived; }
            set { this.m_Waived = value; }
        }

        public string Notes
        {
            get { return this.m_Notes; }
            set
            {
                if (value != null)
                    this.m_Notes = value.Trim();
                else
                    this.m_Notes = value;
            }
        }

        public string CreatedBy
        {
            get { return this.m_Notes; }
            set
            {
                if (value != null)
                    this.m_UserCreated = value.Trim();
                else
                    this.m_UserCreated = value;
            }
        }


    }
}
