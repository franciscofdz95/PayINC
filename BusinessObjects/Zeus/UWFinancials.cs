using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class UWFinancials
    {
        string m_Period = string.Empty;
        decimal m_CurrentAsset = 0.0M;
        decimal m_CurrentLiability = 0.0M;
        decimal m_CurrentRatio = 0.0M;
        decimal m_WorkingCapital = 0.0M;
        decimal m_TotalAsset = 0.0M;
        decimal m_TotalLiability = 0.0M;
        decimal m_DebtRatio = 0.0M;
        decimal m_Networth = 0.0M;
        decimal m_GrossSales = 0.0M;
        decimal m_NetIncome = 0.0M;
        decimal m_SavingsBalance = 0.0M;
        decimal m_CheckingBalance = 0.0M;
        string m_MerchantAppUID = string.Empty;

        public string MerchantAppUID
        {
            set { m_MerchantAppUID = value; }
            get { return m_MerchantAppUID; }
        }

        public string Period
        {
            get { return m_Period; }
            set { m_Period = value; }
        }

        public decimal CurrentAsset
        {
            get { return m_CurrentAsset; }
            set { m_CurrentAsset = value; }
        }

        public decimal CurrentLiability
        {
            get { return m_CurrentLiability; }
            set { m_CurrentLiability = value; }
        }

        public decimal CurrentRatio
        {
            get { return m_CurrentRatio; }
            set { m_CurrentRatio = value; }
        }

        public decimal WorkingCapital
        {
            get { return m_WorkingCapital; }
            set { m_WorkingCapital = value; }
        }

        public decimal TotalAsset
        {
            get { return m_TotalAsset; }
            set { m_TotalAsset = value; }
        }

        public decimal TotalLiability
        {
            get { return m_TotalLiability; }
            set { m_TotalLiability = value; }
        }

        public decimal DebtRatio
        {
            get { return m_DebtRatio; }
            set { m_DebtRatio = value; }
        }

        public decimal Networth
        {
            get { return m_Networth; }
            set { m_Networth = value; }
        }

        public decimal GrossSales
        {
            get { return m_GrossSales; }
            set { m_GrossSales = value; }
        }

        public decimal NetIncome
        {
            get { return m_NetIncome; }
            set { m_NetIncome = value; }
        }

        public decimal SavingsBalance
        {
            get { return m_SavingsBalance; }
            set { m_SavingsBalance = value; }
        }

        public decimal CheckingBalance
        {
            get { return m_CheckingBalance; }
            set { m_CheckingBalance = value; }
        }

    }
}
