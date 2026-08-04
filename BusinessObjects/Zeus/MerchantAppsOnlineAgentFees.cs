using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;


namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class MerchantAppsOnlineAgentFees
    {
        private Dictionary<string, decimal> _di = new Dictionary<string, decimal>();

        
        
        
        

        decimal m_AchTransFee;
        public decimal AchTransFee
        {
            get { return m_AchTransFee; }
            set { m_AchTransFee = value; }
        }

        decimal m_AchReturnFee;
        public decimal AchReturnFee
        {
            get { return m_AchReturnFee; }
            set { m_AchReturnFee = value; }
        }

        decimal m_AchOverdraftFee;
        public decimal AchOverdraftFee
        {
            get { return m_AchOverdraftFee; }
            set { m_AchOverdraftFee = value; }
        }

        decimal m_AchDiscountFee;
        public decimal AchDiscountFee
        {
            get { return m_AchDiscountFee; }
            set { m_AchDiscountFee = value; }
        }

        decimal m_AchMonthlyMinFee;
        public decimal AchMonthlyMinFee
        {
            get { return m_AchMonthlyMinFee; }
            set { m_AchMonthlyMinFee = value; }
        }

        decimal m_AchStatementFee;
        public decimal AchStatementFee
        {
            get { return m_AchStatementFee; }
            set { m_AchStatementFee = value; }
        }

        private string _UID;

        public string UID
        {
            get { return _UID; }
            set { _UID = value; }
        }

        private string _AgentKey;

        public string AgentKey
        {
            get { return _AgentKey; }
            set { _AgentKey = value; }
        }

        private string _AgentName;

        public string AgentName
        {
            get { return _AgentName; }
            set { _AgentName = value; }
        }

        private string _AgentEmailAddress;

        public string AgentEmailAddress
        {
            get { return _AgentEmailAddress; }
            set { _AgentEmailAddress = value; }
        }

        private string _AgentPhone;

        public string AgentPhone
        {
            get { return _AgentPhone; }
            set { _AgentPhone = value; }
        }

        private DateTime _EffectiveDate;

        public DateTime EffectiveDate
        {
            get { return _EffectiveDate; }
            set { _EffectiveDate = value; }
        }

        private bool _Enabled;

        public bool Enabled
        {
            get { return _Enabled; }
            set { _Enabled = value; }
        }

        public decimal VisaQualRate
        {
            get { return this._di["VisaQualRate"]; }
            set { this._di["VisaQualRate"] = value; }
        }

        public decimal VisaQualFee
        {
            get { return this._di["VisaQualFee"]; }
            set { this._di["VisaQualFee"] = value; }
        }

        public decimal VisaMidQualRate
        {
            get { return this._di["VisaMidQualRate"]; }
            set { this._di["VisaMidQualRate"] = value; }
        }

        public decimal VisaMidQualFee
        {
            get { return this._di["VisaMidQualFee"]; }
            set { this._di["VisaMidQualFee"] = value; }
        }

        public decimal VisaNonQualRate
        {
            get { return this._di["VisaNonQualRate"]; }
            set { this._di["VisaNonQualRate"] = value; }
        }

        public decimal VisaNonQualFee
        {
            get { return this._di["VisaNonQualFee"]; }
            set { this._di["VisaNonQualFee"] = value; }
        }

        public decimal MCQualRate
        {
            get { return this._di["MCQualRate"]; }
            set { this._di["MCQualRate"] = value; }
        }

        public decimal MCQualFee
        {
            get { return this._di["MCQualFee"]; }
            set { this._di["MCQualFee"] = value; }
        }

        public decimal MCMidQualRate
        {
            get { return this._di["MCMidQualRate"]; }
            set { this._di["MCMidQualRate"] = value; }
        }

        public decimal MCMidQualFee
        {
            get { return this._di["MCMidQualFee"]; }
            set { this._di["MCMidQualFee"] = value; }
        }

        public decimal MCNonQualRate
        {
            get { return this._di["MCNonQualRate"]; }
            set { this._di["MCNonQualRate"] = value; }
        }

        public decimal MCNonQualFee
        {
            get { return this._di["MCNonQualFee"]; }
            set { this._di["MCNonQualFee"] = value; }
        }

        public decimal DiscoverQualRate
        {
            get { return this._di["DiscoverQualRate"]; }
            set { this._di["DiscoverQualRate"] = value; }
        }

        public decimal DiscoverQualFee
        {
            get { return this._di["DiscoverQualFee"]; }
            set { this._di["DiscoverQualFee"] = value; }
        }

        public decimal DiscoverMidQualRate
        {
            get { return this._di["DiscoverMidQualRate"]; }
            set { this._di["DiscoverMidQualRate"] = value; }
        }

        public decimal DiscoverMidQualFee
        {
            get { return this._di["DiscoverMidQualFee"]; }
            set { this._di["DiscoverMidQualFee"] = value; }
        }

        public decimal DiscoverNonQualRate
        {
            get { return this._di["DiscoverNonQualRate"]; }
            set { this._di["DiscoverNonQualRate"] = value; }
        }

        public decimal DiscoverNonQualFee
        {
            get { return this._di["DiscoverNonQualFee"]; }
            set { this._di["DiscoverNonQualFee"] = value; }
        }

        public decimal VoiceAuthorizationFee
        {
            get { return this._di["VoiceAuthorizationFee"]; }
            set { this._di["VoiceAuthorizationFee"] = value; }
        }

        public decimal AVSVoiceAuthorizationFee
        {
            get { return this._di["AVSVoiceAuthorizationFee"]; }
            set { this._di["AVSVoiceAuthorizationFee"] = value; }
        }

        public decimal VruARUFee
        {
            get { return this._di["VruARUFee"]; }
            set { this._di["VruARUFee"] = value; }
        }

        public decimal ChargebackFee
        {
            get { return this._di["ChargebackFee"]; }
            set { this._di["ChargebackFee"] = value; }
        }

        public decimal ACHBatchFee
        {
            get { return this._di["ACHBatchFee"]; }
            set { this._di["ACHBatchFee"] = value; }
        }

        public decimal MonthlyMinimumFee
        {
            get { return this._di["MonthlyMinimumFee"]; }
            set { this._di["MonthlyMinimumFee"] = value; }
        }

        public decimal ServiceFee
        {
            get { return this._di["ServiceFee"]; }
            set { this._di["ServiceFee"] = value; }
        }

        public decimal RetrievalRequestFee
        {
            get { return this._di["RetrievalRequestFee"]; }
            set { this._di["RetrievalRequestFee"] = value; }
        }

        public decimal MerchantClubFee
        {
            get { return this._di["MerchantClubFee"]; }
            set { this._di["MerchantClubFee"] = value; }
        }

        public decimal ApplicationFee
        {
            get { return this._di["ApplicationFee"]; }
            set { this._di["ApplicationFee"] = value; }
        }

        public decimal WirelessSetupFee
        {
            get { return this._di["WirelessSetupFee"]; }
            set { this._di["WirelessSetupFee"] = value; }
        }

        public decimal WirelessTransactionFee
        {
            get { return this._di["WirelessTransactionFee"]; }
            set { this._di["WirelessTransactionFee"] = value; }
        }

        public decimal WirelessDataMonthlyFee
        {
            get { return this._di["WirelessDataMonthlyFee"]; }
            set { this._di["WirelessDataMonthlyFee"] = value; }
        }

        public decimal GatewaySetupFee
        {
            get { return this._di["GatewaySetupFee"]; }
            set { this._di["GatewaySetupFee"] = value; }
        }

        public decimal GatewayMonthlyFee
        {
            get { return this._di["GatewayMonthlyFee"]; }
            set { this._di["GatewayMonthlyFee"] = value; }
        }

        public decimal GatewayTransactionFee
        {
            get { return this._di["GatewayTransactionFee"]; }
            set { this._di["GatewayTransactionFee"] = value; }
        }

        public decimal ERRVisaDiscount
        {
            get { return this._di["ERRVisaDiscount"]; }
            set { this._di["ERRVisaDiscount"] = value; }
        }

        public decimal ERRVisaNonQualFee
        {
            get { return this._di["ERRVisaNonQualFee"]; }
            set { this._di["ERRVisaNonQualFee"] = value; }
        }

        public decimal ERRVisaAuthFee
        {
            get { return this._di["ERRVisaAuthFee"]; }
            set { this._di["ERRVisaAuthFee"] = value; }
        }

        public decimal ERRMCDiscount
        {
            get { return this._di["ERRMCDiscount"]; }
            set { this._di["ERRMCDiscount"] = value; }
        }

        public decimal ERRMCNonQualFee
        {
            get { return this._di["ERRMCNonQualFee"]; }
            set { this._di["ERRMCNonQualFee"] = value; }
        }

        public decimal ERRMCAuthFee
        {
            get { return this._di["ERRMCAuthFee"]; }
            set { this._di["ERRMCAuthFee"] = value; }
        }

        public decimal ERRDiscoverDiscount
        {
            get { return this._di["ERRDiscoverDiscount"]; }
            set { this._di["ERRDiscoverDiscount"] = value; }
        }

        public decimal ERRDiscoverNonQualFee
        {
            get { return this._di["ERRDiscoverNonQualFee"]; }
            set { this._di["ERRDiscoverNonQualFee"] = value; }
        }

        public decimal ERRDiscoverAuthFee
        {
            get { return this._di["ERRDiscoverAuthFee"]; }
            set { this._di["ERRDiscoverAuthFee"] = value; }
        }

        public decimal InterchangePlus
        {
            get { return this._di["InterchangePlus"]; }
            set { this._di["InterchangePlus"] = value; }
        }

        public decimal InterchangePerItem
        {
            get { return this._di["InterchangePerItem"]; }
            set { this._di["InterchangePerItem"] = value; }
        }

        public decimal DebitAccessFee
        {
            get { return this._di["DebitAccessFee"]; }
            set { this._di["DebitAccessFee"] = value; }
        }

        public decimal DebitTransactionFee
        {
            get { return this._di["DebitTransactionFee"]; }
            set { this._di["DebitTransactionFee"] = value; }
        }

        public decimal DebitPercentage
        {
            get { return this._di["DebitPercentage"]; }
            set { this._di["DebitPercentage"] = value; }
        }

        private string _PINDebitCardChoice;

        public string PINDebitCardChoice
        {
            get { return _PINDebitCardChoice; }
            set { _PINDebitCardChoice = value; }
        }


        private bool _EnableGatewayFees;

        public bool EnableGatewayFees
        {
            get { return _EnableGatewayFees; }
            set { _EnableGatewayFees = value; }
        }

        private bool _EnableWirelessFees;

        public bool EnableWirelessFees
        {
            get { return _EnableWirelessFees; }
            set { _EnableWirelessFees = value; }
        }

        private string _SpecialRequests;

        public string SpecialRequests
        {
            get { return _SpecialRequests; }
            set { _SpecialRequests = value; }
        }


        private string _AgentUID;

        public string AgentUID
        {
            get { return _AgentUID; }
            set { _AgentUID = value; }
        }

        private bool _EmailAgent;

        public bool EmailAgent
        {
            get { return _EmailAgent; }
            set { _EmailAgent = value; }
        }

        private bool _EmailMerchant;

        public bool EmailMerchant
        {
            get { return _EmailMerchant; }
            set { _EmailMerchant = value; }
        }

        private int _AgentID;

        public int AgentID
        {
            get { return _AgentID; }
            set { _AgentID = value; }
        }

        private string _PricingType;

        public string PricingType
        {
            get { return _PricingType; }
            set { _PricingType = value; }
        }

        private string _BuyRateSummary;

        public string BuyRateSummary
        {
            get { return _BuyRateSummary; }
            set { _BuyRateSummary = value; }
        }

        private string _AgentDBAName;

        public string AgentDBAName
        {
            get { return _AgentDBAName; }
            set { _AgentDBAName = value; }
        }

        private string _MerchantAppTypeUID;

        public string MerchantAppTypeUID
        {
            get { return _MerchantAppTypeUID; }
            set { _MerchantAppTypeUID = value; }
        }

        private bool _IncludeACH;

        public bool IncludeACH
        {
            get { return _IncludeACH; }
            set { _IncludeACH = value; }
        }

        public decimal this[string property_name]
        {
            get
            {
                if (this._di.ContainsKey(property_name))
                {
                    return this._di[property_name];
                }
                else
                {
                    return 0.00m;
                }
            }
            set
            {
                if (this._di.ContainsKey(property_name))
                {
                    this._di[property_name] = value;
                }
                else
                {
                    this._di.Add(property_name, value);
                }
            }
        }

        public MerchantAppsOnlineAgentFees()
        {
            this.UID = "";
            this.AgentKey = "";
            this.AgentName = "";
            this.AgentEmailAddress = "";
            this.AgentPhone = "";
            this.EffectiveDate = DateTime.MinValue;
            this.Enabled = true;
            this.VisaQualRate = 0.00m;
            this.VisaQualFee = 0.00m;
            this.VisaMidQualRate = 0.00m;
            this.VisaMidQualFee = 0.00m;
            this.VisaNonQualRate = 0.00m;
            this.VisaNonQualFee = 0.00m;
            this.MCQualRate = 0.00m;
            this.MCQualFee = 0.00m;
            this.MCMidQualRate = 0.00m;
            this.MCMidQualFee = 0.00m;
            this.MCNonQualRate = 0.00m;
            this.MCNonQualFee = 0.00m;
            this.DiscoverQualRate = 0.00m;
            this.DiscoverQualFee = 0.00m;
            this.DiscoverMidQualRate = 0.00m;
            this.DiscoverMidQualFee = 0.00m;
            this.DiscoverNonQualRate = 0.00m;
            this.DiscoverNonQualFee = 0.00m;
            this.VoiceAuthorizationFee = 0.00m;
            this.AVSVoiceAuthorizationFee = 0.00m;
            this.VruARUFee = 0.00m;
            this.ChargebackFee = 0.00m;
            this.ACHBatchFee = 0.00m;
            this.MonthlyMinimumFee = 0.00m;
            this.ServiceFee = 0.00m;
            this.RetrievalRequestFee = 0.00m;
            this.MerchantClubFee = 0.00m;
            this.ApplicationFee = 0.00m;
            this.WirelessSetupFee = 0.00m;
            this.WirelessTransactionFee = 0.00m;
            this.WirelessDataMonthlyFee = 0.00m;
            this.GatewaySetupFee = 0.00m;
            this.GatewayMonthlyFee = 0.00m;
            this.GatewayTransactionFee = 0.00m;
            this.ERRVisaDiscount = 0.00m;
            this.ERRVisaNonQualFee = 0.00m;
            this.ERRVisaAuthFee = 0.00m;
            this.ERRMCDiscount = 0.00m;
            this.ERRMCNonQualFee = 0.00m;
            this.ERRMCAuthFee = 0.00m;
            this.ERRDiscoverDiscount = 0.00m;
            this.ERRDiscoverNonQualFee = 0.00m;
            this.ERRDiscoverAuthFee = 0.00m;
            this.AgentUID = "";
            this.EmailAgent = false;
            this.EmailMerchant = false;
            this.AgentID = 0;
            this.InterchangePlus = 0.00m;
            this.InterchangePerItem = 0.00m;
            this.PricingType = "";

            this.DebitAccessFee = 0.00m;
            this.DebitTransactionFee = 0.00m;
            this.DebitPercentage = 0.00m;
            this.PINDebitCardChoice = "";

            this.EnableGatewayFees = false;
            this.EnableWirelessFees = false;
            this.SpecialRequests = "";

            this.BuyRateSummary = "";
            this.AgentDBAName = "";

            this._MerchantAppTypeUID = "";
            this._IncludeACH = false;


        }

       

    }
}
