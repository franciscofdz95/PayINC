using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Paysafe.RapidConnect.Auth.Transaction;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Utility;

namespace Paysafe.RapidConnect.Auth
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    public partial class CommonGrp
    {
        public CommonGrp()
        {
 
        }

        public CommonGrp(IUMFMerchant Merchant,IUMFTransaction Transaction)
        {
            
            string filePath = RCValidator.GetConfigFilePath("RapidConnectConfig");

            SetPaymentType(Transaction);
            this.txnTypeField = Transaction.UMFTransactionType;
            this.TxnTypeSpecified = true;
            this.localDateTimeField = Transaction.LocalDateTime.ToUMFDateTimeFormat();
            this.trnmsnDateTimeField = TimeZoneInfo.ConvertTimeToUtc(Transaction.LocalDateTime, TimeZoneInfo.Local).ToUMFDateTimeFormat();
            this.sTANField = RCValidator.Truncate(Transaction.TransID.ToString(),6); // Override for credits.
            this.refNumField = Transaction.ReferenceNumber;
            this.orderNumField = Transaction.ReferenceNumber;
            this.tPPIDField = RCValidator.GetConfigValue(filePath, "TPPID"); //Paysafe Irvine Value.
            this.termIDField = RCValidator.GetConfigValue(filePath, "TermID"); ; //Paysafe Irvine Value.
            this.MerchID = Merchant.MerchantNumber;
            
            SetPOSEntryMode(Merchant);
            SetPOSCondCode(Merchant);
            
            this.termCatCodeField = TermCatCodeType.Item00;
            this.termCatCodeFieldSpecified = true;

            //Since we are a Gateway pass this as unspecified.
            this.termEntryCapabltField = TermEntryCapabltType.Item10;
            this.termEntryCapabltFieldSpecified = true;
            this.txnAmtField = Transaction.Amount.ToUMFCurrencyFormat();
            this.txnCrncyField = "840";
            
            SetTermLocIndicator(Merchant);
            SetCardCaptureCapabilityIndicator(Merchant);
            this.GroupID = RCValidator.GetConfigValue(filePath,"GroupID");
            this.SettleInd = SettleIndType.Item1;
            this.settleIndFieldSpecified = true;
            this.merchCatCodeField = Merchant.MCC;
                       
            SetNetworkAccInd(Transaction.NetworkAccessInd);
            
            switch(Transaction.TransTypeID)
            {
                case TransactionType.Void:
                    this.reversalIndField = ReversalIndType.Void;
                    this.reversalIndFieldSpecified = true;
                    break;
            }

            switch (Transaction.PaymentType)
            {
                case PymtTypeType.Credit:
                    this.tranInitField = TranInitType.Merchant;
                    this.tranInitFieldSpecified = true;
                    break;
            }
        }

        private void SetNetworkAccInd(string networkAccInd)
        {
            if (!string.IsNullOrWhiteSpace(networkAccInd))
            {
                this.netAccIndFieldSpecified = true;
                switch (networkAccInd.ToUpper())
                {
                    case "C":
                        this.netAccIndField = NetAccIndType.C;
                        break;
                    case "1":
                        this.netAccIndField = NetAccIndType.Item1;
                        break;
                }
            }
        }

        private void SetPOSEntryMode(IUMFMerchant Merchant)
        {
            switch (Merchant.MerchantType)
            {
                case MerchantType.Ecommerce:
                    this.pOSEntryModeField = "010";
                    break;
                case MerchantType.MOTO:
                    break;
                case MerchantType.Retail:
                    break;
            }

        }

        private void SetPaymentType(IUMFTransaction Transaction)
        {
            this.pymtTypeField = Transaction.PaymentType;
            this.pymtTypeFieldSpecified = true;
        }

        private void SetPOSCondCode(IUMFMerchant Merchant)
        {
            this.pOSCondCodeFieldSpecified = true;
            switch (Merchant.MerchantType)
            {
                case MerchantType.Ecommerce:
                    this.POSCondCode = POSCondCodeType.Item59;
                    break;
                case MerchantType.MOTO:
                    this.POSCondCode = POSCondCodeType.Item08;
                    break;
                case MerchantType.Retail:
                    this.POSCondCode = POSCondCodeType.Item00;
                    break;
            }
        }

        private void SetTermLocIndicator(IUMFMerchant Merchant)
        {
            this.termLocIndFieldSpecified = true;
            switch (Merchant.MerchantType)
            {
                case MerchantType.Ecommerce:
                case MerchantType.MOTO:
                    this.termLocIndField = TermLocIndType.Item1;
                     break;
                case MerchantType.Retail:
                    this.POSCondCode = POSCondCodeType.Item00;
                    break;
            }
        }

        private void SetCardCaptureCapabilityIndicator(IUMFMerchant Merchant)
        {
            this.cardCaptCapFieldSpecified = true;
            switch (Merchant.MerchantType)
            {
                case MerchantType.Ecommerce:
                    this.cardCaptCapField = CardCaptCapType.Item0;
                    this.cardCaptCapFieldSpecified = true;
                    break;
                case MerchantType.Retail:
                case MerchantType.MOTO:
                    this.cardCaptCapField = CardCaptCapType.Item0;
                    this.cardCaptCapFieldSpecified = true;
                    break;
            }
        }

        private PymtTypeType pymtTypeField;

        private bool pymtTypeFieldSpecified;

        private ReversalIndType reversalIndField;

        private bool reversalIndFieldSpecified;

        private TxnTypeType txnTypeField;

        private bool txnTypeFieldSpecified;

        private string localDateTimeField;

        private string trnmsnDateTimeField;

        private string sTANField;

        private string refNumField;

        private string orderNumField;

        private string tPPIDField;

        private string termIDField;

        private string merchIDField;

        private string altMerchIDField;

        private string merchCatCodeField;

        private string pOSEntryModeField;

        private POSCondCodeType pOSCondCodeField;

        private bool pOSCondCodeFieldSpecified;

        private TermCatCodeType termCatCodeField;

        private bool termCatCodeFieldSpecified;

        private TermEntryCapabltType termEntryCapabltField;

        private bool termEntryCapabltFieldSpecified;

        private string txnAmtField;

        private string txnCrncyField;

        private TermLocIndType termLocIndField;

        private bool termLocIndFieldSpecified;

        private CardCaptCapType cardCaptCapField;

        private bool cardCaptCapFieldSpecified;

        private ProgramIDType programIDField;

        private bool programIDFieldSpecified;

        private string groupIDField;

        private string pOSIDField;

        private SettleIndType settleIndField;

        private bool settleIndFieldSpecified;

        private string clerkIDField;

        private string supIDField;

        private string sENumField;

        private PLPOSDebitFlgType pLPOSDebitFlgField;

        private bool pLPOSDebitFlgFieldSpecified;

        private string uPCField;

        private NetAccIndType netAccIndField;

        private bool netAccIndFieldSpecified;

        private string merchEchoField;

        private string wltIDField;

        private string cashAdvSerNumField;

        private NonUSMerchType nonUSMerchField;

        private bool nonUSMerchFieldSpecified;

        private string futureField;

        private string devBatchIDField;

        private DigWltIndType digWltIndField;

        private bool digWltIndFieldSpecified;

        private DigWltProgTypeType digWltProgTypeField;

        private bool digWltProgTypeFieldSpecified;

        private TranInitType tranInitField;

        private bool tranInitFieldSpecified;

        private PymntSvcType pymntSvcField;

        private bool pymntSvcFieldSpecified;

        /// <remarks/>
        public PymtTypeType PymtType
        {
            get
            {
                return this.pymtTypeField;
            }
            set
            {
                this.pymtTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool PymtTypeSpecified
        {
            get
            {
                return this.pymtTypeFieldSpecified;
            }
            set
            {
                this.pymtTypeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public ReversalIndType ReversalInd
        {
            get
            {
                return this.reversalIndField;
            }
            set
            {
                this.reversalIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool ReversalIndSpecified
        {
            get
            {
                return this.reversalIndFieldSpecified;
            }
            set
            {
                this.reversalIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public TxnTypeType TxnType
        {
            get
            {
                return this.txnTypeField;
            }
            set
            {
                this.txnTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool TxnTypeSpecified
        {
            get
            {
                return this.txnTypeFieldSpecified;
            }
            set
            {
                this.txnTypeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string LocalDateTime
        {
            get
            {
                return this.localDateTimeField;
            }
            set
            {
                this.localDateTimeField = value;
            }
        }

        /// <remarks/>
        public string TrnmsnDateTime
        {
            get
            {
                return this.trnmsnDateTimeField;
            }
            set
            {
                this.trnmsnDateTimeField = value;
            }
        }

        /// <remarks/>
        public string STAN
        {
            get
            {
                return this.sTANField;
            }
            set
            {
                this.sTANField = value;
            }
        }

        /// <remarks/>
        public string RefNum
        {
            get
            {
                return this.refNumField;
            }
            set
            {
                this.refNumField = value;
            }
        }

        /// <remarks/>
        public string OrderNum
        {
            get
            {
                return this.orderNumField;
            }
            set
            {
                this.orderNumField = value;
            }
        }

        /// <remarks/>
        public string TPPID
        {
            get
            {
                return this.tPPIDField;
            }
            set
            {
                this.tPPIDField = value;
            }
        }

        /// <remarks/>
        public string TermID
        {
            get
            {
                return this.termIDField;
            }
            set
            {
                this.termIDField = value;
            }
        }

        /// <remarks/>
        public string MerchID
        {
            get
            {
                return this.merchIDField;
            }
            set
            {
                this.merchIDField = value;
            }
        }

        /// <remarks/>
        public string AltMerchID
        {
            get
            {
                return this.altMerchIDField;
            }
            set
            {
                this.altMerchIDField = value;
            }
        }

        /// <remarks/>
        public string MerchCatCode
        {
            get
            {
                return this.merchCatCodeField;
            }
            set
            {
                this.merchCatCodeField = value;
            }
        }

        /// <remarks/>
        public string POSEntryMode
        {
            get
            {
                return this.pOSEntryModeField;
            }
            set
            {
                this.pOSEntryModeField = value;
            }
        }

        /// <remarks/>
        public POSCondCodeType POSCondCode
        {
            get
            {
                return this.pOSCondCodeField;
            }
            set
            {
                this.pOSCondCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool POSCondCodeSpecified
        {
            get
            {
                return this.pOSCondCodeFieldSpecified;
            }
            set
            {
                this.pOSCondCodeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public TermCatCodeType TermCatCode
        {
            get
            {
                return this.termCatCodeField;
            }
            set
            {
                this.termCatCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool TermCatCodeSpecified
        {
            get
            {
                return this.termCatCodeFieldSpecified;
            }
            set
            {
                this.termCatCodeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public TermEntryCapabltType TermEntryCapablt
        {
            get
            {
                return this.termEntryCapabltField;
            }
            set
            {
                this.termEntryCapabltField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool TermEntryCapabltSpecified
        {
            get
            {
                return this.termEntryCapabltFieldSpecified;
            }
            set
            {
                this.termEntryCapabltFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string TxnAmt
        {
            get
            {
                return this.txnAmtField;
            }
            set
            {
                this.txnAmtField = value;
            }
        }

        /// <remarks/>
        public string TxnCrncy
        {
            get
            {
                return this.txnCrncyField;
            }
            set
            {
                this.txnCrncyField = value;
            }
        }

        /// <remarks/>
        public TermLocIndType TermLocInd
        {
            get
            {
                return this.termLocIndField;
            }
            set
            {
                this.termLocIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool TermLocIndSpecified
        {
            get
            {
                return this.termLocIndFieldSpecified;
            }
            set
            {
                this.termLocIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public CardCaptCapType CardCaptCap
        {
            get
            {
                return this.cardCaptCapField;
            }
            set
            {
                this.cardCaptCapField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CardCaptCapSpecified
        {
            get
            {
                return this.cardCaptCapFieldSpecified;
            }
            set
            {
                this.cardCaptCapFieldSpecified = value;
            }
        }

        /// <remarks/>
        public ProgramIDType ProgramID
        {
            get
            {
                return this.programIDField;
            }
            set
            {
                this.programIDField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool ProgramIDSpecified
        {
            get
            {
                return this.programIDFieldSpecified;
            }
            set
            {
                this.programIDFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string GroupID
        {
            get
            {
                return this.groupIDField;
            }
            set
            {
                this.groupIDField = value;
            }
        }

        /// <remarks/>
        public string POSID
        {
            get
            {
                return this.pOSIDField;
            }
            set
            {
                this.pOSIDField = value;
            }
        }

        /// <remarks/>
        public SettleIndType SettleInd
        {
            get
            {
                return this.settleIndField;
            }
            set
            {
                this.settleIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool SettleIndSpecified
        {
            get
            {
                return this.settleIndFieldSpecified;
            }
            set
            {
                this.settleIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string ClerkID
        {
            get
            {
                return this.clerkIDField;
            }
            set
            {
                this.clerkIDField = value;
            }
        }

        /// <remarks/>
        public string SupID
        {
            get
            {
                return this.supIDField;
            }
            set
            {
                this.supIDField = value;
            }
        }

        /// <remarks/>
        public string SENum
        {
            get
            {
                return this.sENumField;
            }
            set
            {
                this.sENumField = value;
            }
        }

        /// <remarks/>
        public PLPOSDebitFlgType PLPOSDebitFlg
        {
            get
            {
                return this.pLPOSDebitFlgField;
            }
            set
            {
                this.pLPOSDebitFlgField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool PLPOSDebitFlgSpecified
        {
            get
            {
                return this.pLPOSDebitFlgFieldSpecified;
            }
            set
            {
                this.pLPOSDebitFlgFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string UPC
        {
            get
            {
                return this.uPCField;
            }
            set
            {
                this.uPCField = value;
            }
        }

        /// <remarks/>
        public NetAccIndType NetAccInd
        {
            get
            {
                return this.netAccIndField;
            }
            set
            {
                this.netAccIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool NetAccIndSpecified
        {
            get
            {
                return this.netAccIndFieldSpecified;
            }
            set
            {
                this.netAccIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string MerchEcho
        {
            get
            {
                return this.merchEchoField;
            }
            set
            {
                this.merchEchoField = value;
            }
        }

        /// <remarks/>
        public string WltID
        {
            get
            {
                return this.wltIDField;
            }
            set
            {
                this.wltIDField = value;
            }
        }

        /// <remarks/>
        public string CashAdvSerNum
        {
            get
            {
                return this.cashAdvSerNumField;
            }
            set
            {
                this.cashAdvSerNumField = value;
            }
        }

        /// <remarks/>
        public NonUSMerchType NonUSMerch
        {
            get
            {
                return this.nonUSMerchField;
            }
            set
            {
                this.nonUSMerchField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool NonUSMerchSpecified
        {
            get
            {
                return this.nonUSMerchFieldSpecified;
            }
            set
            {
                this.nonUSMerchFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string Future
        {
            get
            {
                return this.futureField;
            }
            set
            {
                this.futureField = value;
            }
        }

        /// <remarks/>
        public string DevBatchID
        {
            get
            {
                return this.devBatchIDField;
            }
            set
            {
                this.devBatchIDField = value;
            }
        }

        /// <remarks/>
        public DigWltIndType DigWltInd
        {
            get
            {
                return this.digWltIndField;
            }
            set
            {
                this.digWltIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool DigWltIndSpecified
        {
            get
            {
                return this.digWltIndFieldSpecified;
            }
            set
            {
                this.digWltIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public DigWltProgTypeType DigWltProgType
        {
            get
            {
                return this.digWltProgTypeField;
            }
            set
            {
                this.digWltProgTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool DigWltProgTypeSpecified
        {
            get
            {
                return this.digWltProgTypeFieldSpecified;
            }
            set
            {
                this.digWltProgTypeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public TranInitType TranInit
        {
            get
            {
                return this.tranInitField;
            }
            set
            {
                this.tranInitField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool TranInitSpecified
        {
            get
            {
                return this.tranInitFieldSpecified;
            }
            set
            {
                this.tranInitFieldSpecified = value;
            }
        }

        /// <remarks/>
        public PymntSvcType PymntSvc
        {
            get
            {
                return this.pymntSvcField;
            }
            set
            {
                this.pymntSvcField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool PymntSvcSpecified
        {
            get
            {
                return this.pymntSvcFieldSpecified;
            }
            set
            {
                this.pymntSvcFieldSpecified = value;
            }
        }

        public void Validate()
        {
           
        }
    }
}
