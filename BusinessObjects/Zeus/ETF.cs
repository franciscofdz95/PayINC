using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class ETF
    {
        string m_UID = string.Empty;
        string m_ETFID = string.Empty;
        string m_MerchantAppUID = string.Empty;
        string m_MerchantID = string.Empty;
        string m_DBAName = string.Empty;
        string m_StatusUID = string.Empty;
        string m_Status = string.Empty;
        string m_MerchantClosureCodeUID = string.Empty;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        string m_TransID = string.Empty;

        int m_ContractMonths;
        int m_RemainingMonths;

        decimal m_SuggestedETF;
        decimal m_ActualETF;
        decimal m_AvgMonthlyFees;
        decimal m_Balance;

        DateTime m_ApprovedDate;
        DateTime m_CancelledDate;
        DateTime m_ETFApprovedDate;
        DateTime m_DateCreated;
        DateTime m_DateUpdated;


        //Public Properties

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }

        public string ETFID
        {
            get { return m_ETFID; }
            set { m_ETFID = value; }
        }

        public string MerchantAppUID
        {
            get { return m_MerchantAppUID; }
            set { m_MerchantAppUID = value; }
        }

        public string MerchantID
        {
            get { return m_MerchantID; }
            set { m_MerchantID = value; }
        }

        public string DBAName
        {
            get { return m_DBAName; }
            set { m_DBAName = value; }
        }

        public string ETFStatusUID
        {
            get { return m_StatusUID; }
            set { m_StatusUID = value; }
        }

        public string ETFStatus
        {
            get { return m_Status; }
            set { m_Status = value; }
        }

        public string MerchantClosureCodeUID
        {
            get { return m_MerchantClosureCodeUID; }
            set { m_MerchantClosureCodeUID = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }

        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }

        public string TransID
        {
            get { return m_TransID; }
            set { m_TransID = value; }
        }

        public decimal ActualETF
        {
            get { return m_ActualETF; }
            set { m_ActualETF = value; }
        }

        public decimal AvgMonthlyFees
        {
            get { return m_AvgMonthlyFees; }
            set { m_AvgMonthlyFees = value; }
        }

        public decimal SuggestedETF
        {
            get { return m_SuggestedETF; }
            set { m_SuggestedETF = value; }
        }

        public decimal Balance
        {
            get { return m_Balance; }
            set { m_Balance = value; }
        }

        public int ContractMonths
        {
            get { return m_ContractMonths; }
            set { m_ContractMonths = value; }
        }

        public int RemainingMonths
        {
            get { return m_RemainingMonths; }
            set { m_RemainingMonths = value; }
        }

        public DateTime ApprovedDate
        {
            get { return m_ApprovedDate; }
            set { m_ApprovedDate = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }

        public DateTime CancelledDate
        {
            get { return m_CancelledDate; }
            set { m_CancelledDate = value; }
        }

        public DateTime ETFApprovedDate
        {
            get { return m_ETFApprovedDate; }
            set { m_ETFApprovedDate = value; }
        }
    }

}
