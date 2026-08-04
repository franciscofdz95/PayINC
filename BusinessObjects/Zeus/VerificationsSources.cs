using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class VerificationsSources
    {
        string m_VerificationUID = String.Empty;
        string m_SourceUID = String.Empty;        
        string m_Notes = string.Empty;

        bool m_Verified;
        bool m_Adequate;

        DateTime m_DateVerified;


        public string VerificationUID
        {
            get { return this.m_VerificationUID; }
            set { this.m_VerificationUID = value; }
        }

        public string SourceUID
        {
            get { return this.m_SourceUID; }
            set { this.m_SourceUID = value; }
        }

        public string Notes
        {
            get { return this.m_Notes; }
            set { this.m_Notes = value; }
        }

        public bool Verified
        {
            get { return this.m_Verified; }
            set { this.m_Verified = value; }
        }

        public bool Adequate
        {
            get { return this.m_Adequate; }
            set { this.m_Adequate = value; }
        }

        public DateTime DateVerified
        {
            get { return this.m_DateVerified; }
            set { this.m_DateVerified = value; }
        }        
    }
}
