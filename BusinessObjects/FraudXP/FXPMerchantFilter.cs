using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    //public enum FilterAction
    //{
    //    Review = 33,
    //    Decline = 19,
    //    Approval = 0
    //}

    public enum FraudXPPaymentType : int
    {
        NotSet = 0,
        CC = 1,
        ACH = 2
    }

    public enum eFraudXPCost : int
    {
        Tier1 = 1,
        Tier2 = 2,
        Tier3 = 3
    }

    public enum FilterType
    {
        DuplicateIPThreshold = 1,
        ProxyScore = 2,
        CountryNoMatch = 3,
        HighRiskCountry = 4,
        AnonymousProxy = 5,
        FreeEmail = 6,
        CarderEmail = 7,
        DuplicateDeviceThreshold = 8,
        TransactionAmount = 9,
        DailyTransactionAmount = 10,
        DailyTransactionCount = 11,
        WeeklyTransactionAmount = 12,
        WeeklyTransactionCount = 13,
        IPDistance = 14,
        IsPrepaidCard = 15,
        HighRiskUserName = 16,
        HighRiskPassword = 17,
        CityPostalNoMatch = 18,
        ShipCityPostalNoMatch = 19,
        CustomerPhoneInBillingLocationOptions = 20,
        ShipForwardOptions = 21,
        DeviceCheck = 22,
        IsCountryIPBlocked = 23,
        IsCountryBINBlocked = 24,
        IsCardNumberBlocked = 25,
        IsDeviceBlocked = 26,
        IsIPBlocked = 27,
        BillingShippingNoMatch = 28,
        CVVDecline = 29,
        AVSDecline = 30,
        DuplicateCheck = 31,
        ReviewCountryIPBlocked = 32,
        ReviewCountryBINBlocked = 33,
        CardNumberWhiteList = 34,
        CVVNoMatch = 36,
        CVVNotProcessed = 37,
        CVVNotProvided = 38,
        CVVNotCertified = 39,
        AVSAddressMatch = 40,
        AVSNineDigitZipMatch = 41,
        AVSFiveDigitZipMatch = 42,
        AVSNoMatch = 43,
        AVSAddressNoVerifyDomesticTrans = 44,
        AVSNotAvailable = 45,
        AVSNotEligible = 46,
        AVSNotSupported = 47,
        AVSMatchOnIntlTrans = 48,
        AVSAddressMatchIntlTrans = 49,
        AVSPostalMatchIntlTrans = 50,
        AVSStreetPostalNoVerifyIntlTrans = 51,
        AVSAddressInfoNoVerifyIntlIssuer = 52,
        AVSNonUSIssuerNoParticipate = 53,
        DuplicateEmail = 54,
        DuplicateBilling = 55,
        DuplicateShipping = 56,
        Chargeback = 57,
        BinBlock = 58,
        ACHBalanceNegative = 59,
        ACHBankStatus = 60,
        ACHReturnHistory = 61,
        ACHRiskLevel = 62,
        MonthlyTransactionAmount = 63,
        DigitsOfCCMatchAmount = 64
    }

    public class FXPMerchantFilter : ICloneable
    {
        /// <summary>
        /// Filter ID for Fraud XP
        /// </summary>
        private int _FilterID;

        /// <summary>
        /// returns _FilterID
        /// </summary>
        public int FilterID
        {
            get { return _FilterID; }
            set { _FilterID = value; }
        }



        private FilterType _FilterType = 0;
        private string _FilterName = string.Empty;
        private DataType _ThresholdType = DataType.String;

        private string _ResponseCode = string.Empty;
        private int _Sequence = 0;

        private bool _GlobalEnabled = false;
        private bool _Basic = false;
        private long _FilterDelay = 0;
        private bool _FilterHit = false;

        public FXPMerchantFilter()
        {
        }


        public FilterType Filter
        {
            get { return this._FilterType; }
            set { this._FilterType = value; }
        }

        public string FilterName
        {
            get { return this._FilterName; }
            set { this._FilterName = value; }
        }

        public DataType ThresholdType
        {
            get { return this._ThresholdType; }
            set { this._ThresholdType = value; }
        }

        public string ResponseCode
        {
            get { return this._ResponseCode; }
            set { this._ResponseCode = value; }
        }

        public int Sequence
        {
            get { return this._Sequence; }
            set { this._Sequence = value; }
        }

        public bool GlobalEnabled
        {
            get { return _GlobalEnabled; }
            set { _GlobalEnabled = value; }
        }

        public bool Basic
        {
            get { return _Basic; }
            set { _Basic = value; }
        }

        /// <summary>
        /// used to measure the execution time of this FXPMerchantFilter on a per transaction basis
        /// </summary>
        public long FilterDelay
        {
            get { return _FilterDelay; }
            set { _FilterDelay = value; }
        }

        /// <summary>
        /// used to determine if this FXPMerchantFilter rule exceeded a threshold on a per transaction basis
        /// </summary>
        public bool FilterHit
        {
            get { return _FilterHit; }
            set { _FilterHit = value; }
        }

        #region ICloneable Members

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public FXPMerchantFilter Clone()
        {
            this.FXPMerchantFilterClone = (FXPMerchantFilter)this.MemberwiseClone();
            return this.FXPMerchantFilterClone;
        }

        public FXPMerchantFilter FXPMerchantFilterClone = null;


        #endregion

    }
}
