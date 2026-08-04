using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CreditDetailVerifications
    {
        private string m_MerchantUID;
        private string m_VerificationUID;
        private bool m_PersonalInformation;
        private bool m_Inquiries;
        private bool m_Bankruptcy;
        private bool m_Judgement;
        private bool m_Alerts;
        private bool m_FedTaxLiens;
        private int m_CreditScore;
        private bool m_ScoreAdequate;

        public CreditDetailVerifications()
        {

        }

        public string MerchantUID
        {
            get { return this.m_MerchantUID; }
            set { this.m_MerchantUID = value; }
        }

        public string VerificationUID
        {
            get { return this.m_VerificationUID; }
            set { this.m_VerificationUID = value; }
        }

        public bool PersonalInformation
        {
            get { return this.m_PersonalInformation; }
            set { this.m_PersonalInformation = value; }
        }

        public bool Inquiries
        {
            get { return this.m_Inquiries; }
            set { this.m_Inquiries = value; }
        }

        public bool Bankruptcy
        {
            get { return this.m_Bankruptcy; }
            set { this.m_Bankruptcy = value; }
        }

        public bool Judgement
        {
            get { return this.m_Judgement; }
            set { this.m_Judgement = value; }
        }

        public bool Alerts
        {
            get { return this.m_Alerts; }
            set { this.m_Alerts = value; }
        }

        public bool FedTaxLien
        {
            get { return this.m_FedTaxLiens; }
            set { this.m_FedTaxLiens = value; }
        }

        public int CreditScore
        {
            get { return this.m_CreditScore; }
            set { this.m_CreditScore = value; }
        }

        public bool ScoreAdequate
        {
            get { return this.m_ScoreAdequate; }
            set { this.m_ScoreAdequate = value; }
        }
    }
}
