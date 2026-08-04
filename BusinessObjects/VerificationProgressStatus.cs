using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class VerificationProgressStatus
    {
        private string m_ParentVerificationUID;
        private string m_ParentVerificationName;
        //private VerificationStatus m_ProgressStatus;
        private bool m_Verified;
        private bool m_Adequate;
        private bool m_Waive;

        public VerificationProgressStatus()
        {
               
        }

        public string ParentVerificationUID
        {
            get { return this.m_ParentVerificationUID; }
            set { this.m_ParentVerificationUID = value; }
        }

        public string ParentVerificationName
        {
            get { return this.m_ParentVerificationName; }
            set { this.m_ParentVerificationName = value; }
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

        public bool Waive
        {
            get { return this.m_Waive; }
            set { this.m_Waive = value; }
        }

        //public VerificationStatus ProgressStatus
        //{
        //    get { return this.m_ProgressStatus; }
        //    set { this.m_ProgressStatus = value; }
        //}        
    }

    //public enum VerificationStatus
    //{
    //    VerifiedAdequate = 0,
    //    VerifiedNotAdequate = 1,
    //    NotVerified = 2,
    //    Waived = 3
    //}
}
