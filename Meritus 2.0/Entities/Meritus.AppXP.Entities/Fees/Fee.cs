using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Fees
{
    public class Fee : IFee
    {
        protected ILogging _Log = new Log();
        protected bool _IncludeACHFees = false;
        protected PricingType _Pricing = PricingType.None;

        protected decimal _Chargeback = 0;
        protected decimal _ElectronicAVS = 0;
        protected decimal _RetrievalRequest = 0;
        protected decimal _MonthlyMin = 0;
        protected decimal _Application = 0;
        protected decimal _AVSVoiceAuth = 0;
        protected decimal _Annual = 0;
        protected decimal _ACHBatch = 0;
        protected decimal _Statement = 0;
        protected decimal _ReturnItem = 0;
        protected decimal _PCI = 0;
        protected decimal _VoiceAuth = 0;
        protected decimal _VruAru = 0;
        protected decimal _MerchantClub = 0;

        protected decimal _TierQual = 0;
        protected decimal _TierMidQual = 0;
        protected decimal _TierCheckCard = 0;
        protected decimal _TierNonQual = 0;
        protected decimal _TierTrans = 0;
        protected decimal _TierCheckCardTrans = 0;

        protected decimal _InterchangePlus = 0;
        protected decimal _InterchangeTrans = 0;
        protected decimal _InterchangeDisc = 0;
        protected decimal _InterchangeMC = 0;
        protected decimal _InterchangeVisa = 0;

        protected decimal _ERRDiscount = 0;
        protected decimal _ERRCheckCard = 0;
        protected decimal _ERRTrans = 0;
        protected decimal _ERRNonQual = 0;
        protected decimal _ERRCheckCardTrans = 0;

        protected decimal _ACHTrans = 0;
        protected decimal _ACHMonthlyMin = 0;
        protected decimal _ACHDiscount = 0;
        protected decimal _ACHReturn = 0;
        protected decimal _ACHOverDraft = 0;
        protected decimal _ACHStatement = 0;

        protected decimal _GatewayTrans = 0;
        protected decimal _GatewayMonthly = 0;
        protected decimal _GatewaySetup = 0;
        protected decimal _WirelessTrans = 0;
        protected decimal _WirelessMonthly = 0;
        protected decimal _WirelessSetup = 0;

        protected decimal _DebitAuthorization = 0;
        protected decimal _DebitDiscount = 0;
        protected decimal _DebitMonthly = 0;
        protected decimal _DebitNetwork = 0;


        public Fee()
        {

        }

        public Fee(ILogging log)
        {
            this._Log = log;
        }

        #region Properties

        public bool IncludeACHFees
        {
            get
            {
                return this._IncludeACHFees;
            }
            set
            {
                this._IncludeACHFees = value;
            }
        }
        
        public PricingType Pricing
        {
            get
            {
                return this._Pricing;
            }
            set
            {
                this._Pricing = value;
            }
        }

        public decimal Chargeback
        {
            get
            {
                return this._Chargeback;
            }
            set
            {
                this._Chargeback = value;
            }
        }

        public decimal ElectronicAVS
        {
            get
            {
                return this._ElectronicAVS;
            }
            set
            {
                this._ElectronicAVS = value;
            }
        }

        public decimal RetrievalRequest
        {
            get
            {
                return this._RetrievalRequest;
            }
            set
            {
                this._RetrievalRequest = value;
            }
        }

        public decimal MonthlyMin
        {
            get
            {
                return this._MonthlyMin;
            }
            set
            {
                this._MonthlyMin = value;
            }
        }

        public decimal Application
        {
            get
            {
                return this._Application;
            }
            set
            {
                this._Application = value;
            }
        }

        public decimal AVSVoiceAuth
        {
            get
            {
                return this._AVSVoiceAuth;
            }
            set
            {
                this._AVSVoiceAuth = value;
            }
        }

        public decimal Annual
        {
            get
            {
                return this._Annual;
            }
            set
            {
                this._Annual = value;
            }
        }

        public decimal ACHBatch
        {
            get
            {
                return this._ACHBatch;
            }
            set
            {
                this._ACHBatch = value;
            }
        }

        public decimal Statement
        {
            get
            {
                return this._Statement;
            }
            set
            {
                this._Statement = value;
            }
        }

        public decimal ReturnItem
        {
            get
            {
                return this._ReturnItem;
            }
            set
            {
                this._ReturnItem = value;
            }
        }

        public decimal PCI
        {
            get
            {
                return this._PCI;
            }
            set
            {
                this._PCI = value;
            }
        }

        public decimal VoiceAuth
        {
            get
            {
                return this._VoiceAuth;
            }
            set
            {
                this._VoiceAuth = value;
            }
        }

        public decimal VruAru
        {
            get
            {
                return this._VruAru;
            }
            set
            {
                this._VruAru = value;
            }
        }

        public decimal MerchantClub
        {
            get
            {
                return this._MerchantClub;
            }
            set
            {
                this._MerchantClub = value;
            }
        }

        public decimal TierQual
        {
            get
            {
                return this._TierQual;
            }
            set
            {
                this._TierQual = value;
            }
        }

        public decimal TierMidQual
        {
            get
            {
                return this._TierMidQual;
            }
            set
            {
                this._TierMidQual = value;
            }
        }

        public decimal TierCheckCard
        {
            get
            {
                return this._TierCheckCard;
            }
            set
            {
                this._TierCheckCard = value;
            }
        }

        public decimal TierNonQual
        {
            get
            {
                return this._TierNonQual;
            }
            set
            {
                this._TierNonQual = value;
            }
        }

        public decimal TierTrans
        {
            get
            {
                return this._TierTrans;
            }
            set
            {
                this._TierTrans = value;
            }
        }

        public decimal TierCheckCardTrans
        {
            get
            {
                return this._TierCheckCardTrans;
            }
            set
            {
                this._TierCheckCardTrans = value;
            }
        }

        public decimal InterchangePlus
        {
            get
            {
                return this._InterchangePlus;
            }
            set
            {
                this._InterchangePlus = value;
            }
        }

        public decimal InterchangeTrans
        {
            get
            {
                return this._InterchangeTrans;
            }
            set
            {
                this._InterchangeTrans = value;
            }
        }

        public decimal ERRDiscount
        {
            get
            {
                return this._ERRDiscount;
            }
            set
            {
                this._ERRDiscount = value;
            }
        }

        public decimal ERRCheckCard
        {
            get
            {
                return this._ERRCheckCard;
            }
            set
            {
                this._ERRCheckCard = value;
            }
        }

        public decimal ERRTrans
        {
            get
            {
                return this._ERRTrans;
            }
            set
            {
                this._ERRTrans = value;
            }
        }

        public decimal ERRNonQual
        {
            get
            {
                return this._ERRNonQual;
            }
            set
            {
                this._ERRNonQual = value;
            }
        }

        public decimal ERRCheckCardTrans
        {
            get
            {
                return this._ERRCheckCardTrans;
            }
            set
            {
                this._ERRCheckCardTrans = value;
            }
        }

        public decimal ACHTrans
        {
            get
            {
                return this._ACHTrans;
            }
            set
            {
                this._ACHTrans = value;
            }
        }

        public decimal ACHMonthlyMin
        {
            get
            {
                return this._ACHMonthlyMin;
            }
            set
            {
                this._ACHMonthlyMin = value;
            }
        }

        public decimal ACHDiscount
        {
            get
            {
                return this._ACHDiscount;
            }
            set
            {
                this._ACHDiscount = value;
            }
        }

        public decimal ACHReturn
        {
            get
            {
                return this._ACHReturn;
            }
            set
            {
                this._ACHReturn = value;
            }
        }

        public decimal ACHOverDraft
        {
            get
            {
                return this._ACHOverDraft;
            }
            set
            {
                this._ACHOverDraft = value;
            }
        }

        public decimal ACHStatement
        {
            get
            {
                return this._ACHStatement;
            }
            set
            {
                this._ACHStatement = value;
            }
        }

        public decimal GatewayTrans
        {
            get
            {
                return this._GatewayTrans;
            }
            set
            {
                this._GatewayTrans = value;
            }
        }

        public decimal GatewayMonthly
        {
            get
            {
                return this._GatewayMonthly;
            }
            set
            {
                this._GatewayMonthly = value;
            }
        }

        public decimal GatewaySetup
        {
            get
            {
                return this._GatewaySetup;
            }
            set
            {
                this._GatewaySetup = value;
            }
        }

        public decimal WirelessTrans
        {
            get
            {
                return this._WirelessTrans;
            }
            set
            {
                this._WirelessTrans = value;
            }
        }

        public decimal WirelessMonthly
        {
            get
            {
                return this._WirelessMonthly;
            }
            set
            {
                this._WirelessMonthly = value;
            }
        }

        public decimal WirelessSetup
        {
            get
            {
                return this._WirelessSetup;
            }
            set
            {
                this._WirelessSetup = value;
            }
        }

        public decimal DebitAuthorization
        {
            get
            {
                return this._DebitAuthorization;
            }
            set
            {
                this._DebitAuthorization = value;
            }
        }

        public decimal DebitDiscount
        {
            get
            {
                return this._DebitDiscount;
            }
            set
            {
                this._DebitDiscount = value;
            }
        }

        public decimal DebitMonthly
        {
            get
            {
                return this._DebitMonthly;
            }
            set
            {
                this._DebitMonthly = value;
            }
        }

        public decimal DebitNetwork
        {
            get
            {
                return this._DebitNetwork;
            }
            set
            {
                this._DebitNetwork = value;
            }
        }


        //fees available only for Direct sales Sales Partner
        public decimal InterchangeVisa
        {
            get
            {
                return this._InterchangeVisa;
            }
            set
            {
                this._InterchangeVisa = value;
            }
        }

        public decimal InterchangeDisc
        {
            get
            {
                return this._InterchangeDisc;
            }
            set
            {
                this._InterchangeDisc = value;
            }
        }

        public decimal InterchangeMC
        {
            get
            {
                return this._InterchangeMC;
            }
            set
            {
                this._InterchangeMC = value;
            }
        }

        #endregion

        public virtual List<IValidationError> Validate()
        {
            List<IValidationError> errors = new List<IValidationError>();

            if (this._Chargeback < 0)
                errors.Add(new ValidationError(FeeValidationError.Chargeback.GetHashCode(), "Chargeback fee cannot be a negative value."));
            else if (this._Chargeback > 100000000)
                errors.Add(new ValidationError(FeeValidationError.Chargeback.GetHashCode(), "Chargeback fee cannot be greater than 100000000."));

            if (this._ElectronicAVS < 0)
                errors.Add(new ValidationError(FeeValidationError.ElectronicAVS.GetHashCode(), "Electronic AVS fee cannot be a negative value."));
            else if (this._ElectronicAVS > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ElectronicAVS.GetHashCode(), "Electronic AVS fee cannot be greater than 100000000."));

            if (this._RetrievalRequest < 0)
                errors.Add(new ValidationError(FeeValidationError.RetrievalRequest.GetHashCode(), "Retrieval Request fee cannot be a negative value."));
            else if (this._RetrievalRequest > 100000000)
                errors.Add(new ValidationError(FeeValidationError.RetrievalRequest.GetHashCode(), "Retrieval Request fee cannot be greater than 100000000."));

            if (this._MonthlyMin < 0)
                errors.Add(new ValidationError(FeeValidationError.MonthlyMin.GetHashCode(), "Monthly Minimum fee cannot be a negative value."));
            else if (this._MonthlyMin > 100000000)
                errors.Add(new ValidationError(FeeValidationError.MonthlyMin.GetHashCode(), "Monthly Minimum fee cannot be greater than 100000000."));

            if (this._Application < 0)
                errors.Add(new ValidationError(FeeValidationError.Application.GetHashCode(), "Application fee cannot be a negative value."));
            else if (this._Application > 100000000)
                errors.Add(new ValidationError(FeeValidationError.Application.GetHashCode(), "Application fee cannot be greater than 100000000."));

            if (this._AVSVoiceAuth < 0)
                errors.Add(new ValidationError(FeeValidationError.AVSVoiceAuth.GetHashCode(), "AVS Voice Authorization fee cannot be a negative value."));
            else if (this._AVSVoiceAuth > 100000000)
                errors.Add(new ValidationError(FeeValidationError.AVSVoiceAuth.GetHashCode(), "AVS Voice Authorization fee cannot be greater than 100000000."));

            if (this._Annual < 0)
                errors.Add(new ValidationError(FeeValidationError.Annual.GetHashCode(), "Annual fee cannot be a negative value."));
            else if (this._Annual > 100000000)
                errors.Add(new ValidationError(FeeValidationError.Annual.GetHashCode(), "Annual fee cannot be greater than 100000000."));

            if (this._ACHBatch < 0)
                errors.Add(new ValidationError(FeeValidationError.ACHBatch.GetHashCode(), "ACH Batch fee cannot be a negative value."));
            else if (this._ACHBatch > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ACHBatch.GetHashCode(), "ACH Batch fee cannot be greater than 100000000."));

            if (this._ReturnItem < 0)
                errors.Add(new ValidationError(FeeValidationError.ReturnItem.GetHashCode(), "Return Item fee cannot be a negative value."));
            else if (this._ReturnItem > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ReturnItem.GetHashCode(), "Return Item fee cannot be greater than 100000000."));

            if (this._PCI < 0)
                errors.Add(new ValidationError(FeeValidationError.PCI.GetHashCode(), "PCI fee cannot be a negative value."));
            else if (this._PCI > 100000000)
                errors.Add(new ValidationError(FeeValidationError.PCI.GetHashCode(), "PCI fee cannot be greater than 100000000."));

            if (this._VoiceAuth < 0)
                errors.Add(new ValidationError(FeeValidationError.VoiceAuth.GetHashCode(), "Voice Authorization fee cannot be a negative value."));
            else if (this._VoiceAuth > 100000000)
                errors.Add(new ValidationError(FeeValidationError.VoiceAuth.GetHashCode(), "Voice Authorization fee cannot be greater than 100000000."));

            if (this._VruAru < 0)
                errors.Add(new ValidationError(FeeValidationError.VRUARU.GetHashCode(), "VRU/ARU fee cannot be a negative value."));
            else if (this._VruAru > 100000000)
                errors.Add(new ValidationError(FeeValidationError.VRUARU.GetHashCode(), "VRU/ARU fee cannot be greater than 100000000."));

            if (this._MerchantClub < 0)
                errors.Add(new ValidationError(FeeValidationError.MerchantClub.GetHashCode(), "Merchant Club fee cannot be a negative value."));
            else if (this._MerchantClub > 100000000)
                errors.Add(new ValidationError(FeeValidationError.MerchantClub.GetHashCode(), "Merchant Club fee cannot be greater than 100000000."));

            if (this._TierQual < 0)
                errors.Add(new ValidationError(FeeValidationError.TierQual.GetHashCode(), "Qual rate cannot be a negative value."));
            else if (this._TierQual > 100)
                errors.Add(new ValidationError(FeeValidationError.TierQual.GetHashCode(), "Qual rate cannot be greater than 100."));

            if (this._TierMidQual < 0)
                errors.Add(new ValidationError(FeeValidationError.TierMidQual.GetHashCode(), "Mid-Qual surcharge cannot be a negative value."));
            else if (this._TierMidQual > 100)
                errors.Add(new ValidationError(FeeValidationError.TierMidQual.GetHashCode(), "Mid-Qual surcharge cannot be greater than 100."));

            if (this._TierCheckCard < 0)
                errors.Add(new ValidationError(FeeValidationError.TierCheckCard.GetHashCode(), "Check Card rate cannot be a negative value."));
            else if (this._TierCheckCard > 100)
                errors.Add(new ValidationError(FeeValidationError.TierCheckCard.GetHashCode(), "Check Card rate cannot be greater than 100."));

            if (this._TierNonQual < 0)
                errors.Add(new ValidationError(FeeValidationError.TierNonQual.GetHashCode(), "Non-Qual surcharge cannot be a negative value."));
            else if (this._TierNonQual > 100)
                errors.Add(new ValidationError(FeeValidationError.TierNonQual.GetHashCode(), "Non-Qual surcharge cannot be greater than 100."));

            if (this._TierTrans < 0)
                errors.Add(new ValidationError(FeeValidationError.TierTrans.GetHashCode(), "Tier Trans fee cannot be a negative value."));
            else if (this._TierTrans > 100000000)
                errors.Add(new ValidationError(FeeValidationError.TierTrans.GetHashCode(), "Tier Trans fee cannot be greater than 100000000."));

            if (this._TierCheckCardTrans < 0)
                errors.Add(new ValidationError(FeeValidationError.TierCheckCardTrans.GetHashCode(), "Tier Check Card Trans fee cannot be a negative value."));
            else if (this._TierCheckCardTrans > 100000000)
                errors.Add(new ValidationError(FeeValidationError.TierCheckCardTrans.GetHashCode(), "Tier Check Card Trans fee cannot be greater than 100000000."));

            if (this._InterchangePlus < 0)
                errors.Add(new ValidationError(FeeValidationError.InterchangePlus.GetHashCode(), "Interchange Plus rate cannot be a negative value."));
            else if (this._InterchangePlus > 100)
                errors.Add(new ValidationError(FeeValidationError.InterchangePlus.GetHashCode(), "Interchange Plus fee cannot be greater than 100."));

            if (this._InterchangeTrans < 0)
                errors.Add(new ValidationError(FeeValidationError.InterchangeTrans.GetHashCode(), "Interchange Trans fee cannot be a negative value."));
            else if (this._InterchangeTrans > 100000000)
                errors.Add(new ValidationError(FeeValidationError.InterchangeTrans.GetHashCode(), "Interchange Trans fee cannot be greater than 100000000."));

            if (this._ERRDiscount < 0)
                errors.Add(new ValidationError(FeeValidationError.ERRDiscount.GetHashCode(), "ERR Discount rate cannot be a negative value."));
            else if (this._ERRDiscount > 100)
                errors.Add(new ValidationError(FeeValidationError.ERRDiscount.GetHashCode(), "ERR Discount rate cannot be greater than 100."));

            if (this._ERRCheckCard < 0)
                errors.Add(new ValidationError(FeeValidationError.ERRCheckCard.GetHashCode(), "ERR Check Card rate cannot be a negative value."));
            else if (this._ERRCheckCard > 100)
                errors.Add(new ValidationError(FeeValidationError.ERRCheckCard.GetHashCode(), "ERR Check Card rate cannot be greater than 100."));

            if (this._ERRTrans < 0)
                errors.Add(new ValidationError(FeeValidationError.ERRTrans.GetHashCode(), "ERR Trans fee cannot be a negative value."));
            else if (this._ERRTrans > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ERRTrans.GetHashCode(), "ERR Trans fee cannot be greater than 100000000."));

            if (this._ERRNonQual < 0)
                errors.Add(new ValidationError(FeeValidationError.ERRNonQual.GetHashCode(), "ERR Non-Qual rate cannot be a negative value."));
            else if (this._ERRNonQual > 100)
                errors.Add(new ValidationError(FeeValidationError.ERRNonQual.GetHashCode(), "ERR Non-Qual rate cannot be greater than 100."));

            if (this._ERRCheckCardTrans < 0)
                errors.Add(new ValidationError(FeeValidationError.ERRCheckCardTrans.GetHashCode(), "ERR Check Card Trans fee cannot be a negative value."));
            else if (this._ERRCheckCardTrans > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ERRCheckCardTrans.GetHashCode(), "ERR Check Card Trans fee cannot be greater than 100000000."));

            if (this._ACHTrans < 0)
                errors.Add(new ValidationError(FeeValidationError.ACHTrans.GetHashCode(), "ACH Trans fee cannot be a negative value."));
            else if (this._ACHTrans > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ACHTrans.GetHashCode(), "ACH Trans fee cannot be greater than 100000000."));

            if (this._ACHMonthlyMin < 0)
                errors.Add(new ValidationError(FeeValidationError.ACHMonthlyMin.GetHashCode(), "ACH Monthly Minimum fee cannot be a negative value."));
            else if (this._ACHMonthlyMin > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ACHMonthlyMin.GetHashCode(), "Discover Interchange fee cannot be greater than 100000000."));

            if (this._ACHDiscount < 0)
                errors.Add(new ValidationError(FeeValidationError.ACHDiscount.GetHashCode(), "ACH Discount rate cannot be a negative value."));
            else if (this._ACHDiscount > 100)
                errors.Add(new ValidationError(FeeValidationError.ACHDiscount.GetHashCode(), "ACH Discount fee cannot be greater than 100."));

            if (this._ACHReturn < 0)
                errors.Add(new ValidationError(FeeValidationError.ACHReturn.GetHashCode(), "ACH Return fee cannot be a negative value."));
            else if (this._ACHReturn > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ACHReturn.GetHashCode(), "ACH Return fee cannot be greater than 100000000."));

            if (this._ACHOverDraft < 0)
                errors.Add(new ValidationError(FeeValidationError.ACHOverDraft.GetHashCode(), "ACH Over Draft fee cannot be a negative value."));
            else if (this._ACHOverDraft > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ACHOverDraft.GetHashCode(), "ACH Over Draft fee cannot be greater than 100000000."));

            if (this._ACHStatement < 0)
                errors.Add(new ValidationError(FeeValidationError.ACHStatement.GetHashCode(), "ACH Statement fee cannot be a negative value."));
            else if (this._ACHStatement > 100000000)
                errors.Add(new ValidationError(FeeValidationError.ACHStatement.GetHashCode(), "ACH Statement fee cannot be greater than 100000000."));

            if (this._GatewayTrans < 0)
                errors.Add(new ValidationError(FeeValidationError.GatewayTrans.GetHashCode(), "Gateway Trans fee cannot be a negative value."));
            else if (this._GatewayTrans > 100000000)
                errors.Add(new ValidationError(FeeValidationError.GatewayTrans.GetHashCode(), "Gateway Trans fee cannot be greater than 100000000."));

            if (this._GatewayMonthly < 0)
                errors.Add(new ValidationError(FeeValidationError.GatewayMonthly.GetHashCode(), "Gateway Monthly fee cannot be a negative value."));
            else if (this._GatewayMonthly > 100000000)
                errors.Add(new ValidationError(FeeValidationError.GatewayMonthly.GetHashCode(), "Gateway Monthly fee cannot be greater than 100000000."));

            if (this._GatewaySetup < 0)
                errors.Add(new ValidationError(FeeValidationError.GatewaySetup.GetHashCode(), "Gateway Setup fee cannot be a negative value."));
            else if (this._GatewaySetup > 100000000)
                errors.Add(new ValidationError(FeeValidationError.GatewaySetup.GetHashCode(), "Gateway Setup fee cannot be greater than 100000000."));

            if (this._WirelessTrans < 0)
                errors.Add(new ValidationError(FeeValidationError.WirelessTrans.GetHashCode(), "Wireless Trans fee cannot be a negative value."));
            else if (this._WirelessTrans > 100000000)
                errors.Add(new ValidationError(FeeValidationError.WirelessTrans.GetHashCode(), "Wireless Trans fee cannot be greater than 100000000."));

            if (this._WirelessMonthly < 0)
                errors.Add(new ValidationError(FeeValidationError.WirelessMonthly.GetHashCode(), "Wireless Monthly fee cannot be a negative value."));
            else if (this._WirelessMonthly > 100000000)
                errors.Add(new ValidationError(FeeValidationError.WirelessMonthly.GetHashCode(), "Wireless Monthly fee cannot be greater than 100000000."));

            if (this._WirelessSetup < 0)
                errors.Add(new ValidationError(FeeValidationError.WirelessSetup.GetHashCode(), "Wireless Setup fee cannot be a negative value."));
            else if (this._WirelessSetup > 100000000)
                errors.Add(new ValidationError(FeeValidationError.WirelessSetup.GetHashCode(), "Wireless Setup fee cannot be greater than 100000000."));

            if (this._DebitAuthorization < 0)
                errors.Add(new ValidationError(FeeValidationError.DebitAuthorization.GetHashCode(), "Debit Authorization fee cannot be a negative value."));
            else if (this._DebitAuthorization > 100000000)
                errors.Add(new ValidationError(FeeValidationError.DebitAuthorization.GetHashCode(), "Discover Interchange fee cannot be greater than 100000000."));

            if (this._DebitDiscount < 0)
                errors.Add(new ValidationError(FeeValidationError.DebitDiscount.GetHashCode(), "Debit Discount rate cannot be a negative value."));
            else if (this._DebitDiscount > 100)
                errors.Add(new ValidationError(FeeValidationError.DebitDiscount.GetHashCode(), "Debit Discount rate cannot be greater than 100."));

            if (this._DebitMonthly < 0)
                errors.Add(new ValidationError(FeeValidationError.DebitMonthly.GetHashCode(), "Debit Monthly Access Setup fee cannot be a negative value."));
            else if (this._DebitMonthly > 100000000)
                errors.Add(new ValidationError(FeeValidationError.DebitMonthly.GetHashCode(), "Debit Monthly Access Setup fee cannot be greater than 100000000."));

            if (this._DebitNetwork < 0)
                errors.Add(new ValidationError(FeeValidationError.DebitNetwork.GetHashCode(), "Debit Network fee cannot be a negative value."));
            else if (this._DebitNetwork > 100000000)
                errors.Add(new ValidationError(FeeValidationError.DebitNetwork.GetHashCode(), "Debit Network fee cannot be greater than 100000000."));

            return errors;

        }

        /// <summary>
        /// creates a DataTable of all fees. use this method get a DataTable to be used as 
        /// a parameter to insert/update fees in primuspayments database
        /// </summary>
        /// <returns></returns>
        public DataTable GetFeesTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("FeePropertyName", typeof(string));
            table.Columns.Add("FeeValue", typeof(decimal));

            DataRow row = table.NewRow();
            row["FeePropertyName"] = "ACHBatch";
            row["FeeValue"] = this._ACHBatch;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ACHDiscount";
            row["FeeValue"] = this._ACHDiscount;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ACHMonthlyMin";
            row["FeeValue"] = this._ACHMonthlyMin;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ACHOverDraft";
            row["FeeValue"] = this._ACHOverDraft;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ACHReturn";
            row["FeeValue"] = this._ACHReturn;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ACHStatement";
            row["FeeValue"] = this._ACHStatement;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ACHTrans";
            row["FeeValue"] = this._ACHTrans;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "Annual";
            row["FeeValue"] = this._Annual;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "Application";
            row["FeeValue"] = this._Application;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "AVSVoiceAuth";
            row["FeeValue"] = this._AVSVoiceAuth;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "Chargeback";
            row["FeeValue"] = this._Chargeback;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ElectronicAVS";
            row["FeeValue"] = this._ElectronicAVS;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ERRCheckCard";
            row["FeeValue"] = this._ERRCheckCard;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ERRCheckCardTrans";
            row["FeeValue"] = this._ERRCheckCardTrans;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ERRDiscount";
            row["FeeValue"] = this._ERRDiscount;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ERRNonQual";
            row["FeeValue"] = this._ERRNonQual;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ERRTrans";
            row["FeeValue"] = this._ERRTrans;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "GatewayMonthly";
            row["FeeValue"] = this._GatewayMonthly;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "GatewaySetup";
            row["FeeValue"] = this._GatewaySetup;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "GatewayTrans";
            row["FeeValue"] = this._GatewayTrans;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "InterchangePlus";
            row["FeeValue"] = this._InterchangePlus;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "InterchangeTrans";
            row["FeeValue"] = this._InterchangeTrans;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "MonthlyMin";
            row["FeeValue"] = this._MonthlyMin;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "PCI";
            row["FeeValue"] = this._PCI;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "RetrievalRequest";
            row["FeeValue"] = this._RetrievalRequest;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "ReturnItem";
            row["FeeValue"] = this._ReturnItem;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "Statement";
            row["FeeValue"] = this._Statement;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "TierCheckCard";
            row["FeeValue"] = this._TierCheckCard;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "TierCheckCardTrans";
            row["FeeValue"] = this._TierCheckCardTrans;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "TierMidQual";
            row["FeeValue"] = this._TierMidQual;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "TierNonQual";
            row["FeeValue"] = this._TierNonQual;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "TierQual";
            row["FeeValue"] = this._TierQual;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "TierTrans";
            row["FeeValue"] = this._TierTrans;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "VoiceAuth";
            row["FeeValue"] = this._VoiceAuth;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "VruAru";
            row["FeeValue"] = this._VruAru;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "MerchantClub";
            row["FeeValue"] = this._MerchantClub;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "DebitAuthorization";
            row["FeeValue"] = this._DebitAuthorization;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "DebitDiscount";
            row["FeeValue"] = this._DebitDiscount;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "DebitMonthly";
            row["FeeValue"] = this._DebitMonthly;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "DebitNetwork";
            row["FeeValue"] = this._DebitNetwork;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "WirelessMonthly";
            row["FeeValue"] = this._WirelessMonthly;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "WirelessSetup";
            row["FeeValue"] = this._WirelessSetup;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "WirelessTrans";
            row["FeeValue"] = this._WirelessTrans;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "InterchangeVisa";
            row["FeeValue"] = this._InterchangeVisa;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "InterchangeDisc";
            row["FeeValue"] = this._InterchangeDisc;
            table.Rows.Add(row);

            row = table.NewRow();
            row["FeePropertyName"] = "InterchangeMC";
            row["FeeValue"] = this._InterchangeMC;
            table.Rows.Add(row);

            return table;
        }

    }
}
