using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    public partial class CardGrp
    {

        public CardGrp()
        {
 
        }

        public CardGrp(IUMFMerchant Merchant, IUMFTransaction Transaction)
        {
            switch (Merchant.MerchantType)
            {
                case MerchantType.Ecommerce:
                    SetEcommCardGrp(Merchant, Transaction);
                    break;
                case MerchantType.Retail:
                    SetRetailCardGrp();
                    break;
            }
        }

        private void SetEcommCardGrp(IUMFMerchant Merchant, IUMFTransaction Transaction)
        {
            this.acctNumField = Transaction.CardNumber;
            this.cardExpiryDateField = Transaction.CardExpMMYY;
            this.cardTypeFieldSpecified = false;
                //DateTime.ParseExact("01" + Transaction.CardExpMMYY, "ddMMyy", CultureInfo.InvariantCulture).ToString("yyyyMMdd"); ;
         
            this.cCVIndFieldSpecified = false;
            this.cCVIndField = CCVIndType.Ntprvd;

            if (Transaction.PaymentType != PymtTypeType.PLDebit)
            {
                this.cardTypeField = Transaction.CardType;
                this.cardTypeFieldSpecified = true;

                if (!String.IsNullOrEmpty(Transaction.CVV))
                {
                    this.cCVDataField = Transaction.CVV;
                    this.cCVIndFieldSpecified = true;
                    this.cCVIndField = CCVIndType.Prvded;
                }
            }

         }


        private void SetRetailCardGrp()
        {
 
        }

        private string acctNumField;

        private string cardActivDateField;

        private string cardExpiryDateField;

        private string track1DataField;

        private string track2DataField;

        private CardTypeType cardTypeField;

        private bool cardTypeFieldSpecified;

        private AVSResultCodeType aVSResultCodeField;

        private bool aVSResultCodeFieldSpecified;

        private CCVIndType cCVIndField;

        private bool cCVIndFieldSpecified;

        private string cCVDataField;

        private CCVResultCodeType cCVResultCodeField;

        private bool cCVResultCodeFieldSpecified;

        private string mVVMAIDField;

        private InfoReqIndType infoReqIndField;

        private bool infoReqIndFieldSpecified;

        /// <remarks/>
        public string AcctNum
        {
            get
            {
                return this.acctNumField;
            }
            set
            {
                this.acctNumField = value;
            }
        }

        /// <remarks/>
        public string CardActivDate
        {
            get
            {
                return this.cardActivDateField;
            }
            set
            {
                this.cardActivDateField = value;
            }
        }

        /// <remarks/>
        public string CardExpiryDate
        {
            get
            {
                return this.cardExpiryDateField;
            }
            set
            {
                this.cardExpiryDateField = value;
            }
        }

        /// <remarks/>
        public string Track1Data
        {
            get
            {
                return this.track1DataField;
            }
            set
            {
                this.track1DataField = value;
            }
        }

        /// <remarks/>
        public string Track2Data
        {
            get
            {
                return this.track2DataField;
            }
            set
            {
                this.track2DataField = value;
            }
        }

        /// <remarks/>
        public CardTypeType CardType
        {
            get
            {
                return this.cardTypeField;
            }
            set
            {
                this.cardTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CardTypeSpecified
        {
            get
            {
                return this.cardTypeFieldSpecified;
            }
            set
            {
                this.cardTypeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public AVSResultCodeType AVSResultCode
        {
            get
            {
                return this.aVSResultCodeField;
            }
            set
            {
                this.aVSResultCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool AVSResultCodeSpecified
        {
            get
            {
                return this.aVSResultCodeFieldSpecified;
            }
            set
            {
                this.aVSResultCodeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public CCVIndType CCVInd
        {
            get
            {
                return this.cCVIndField;
            }
            set
            {
                this.cCVIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CCVIndSpecified
        {
            get
            {
                return this.cCVIndFieldSpecified;
            }
            set
            {
                this.cCVIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string CCVData
        {
            get
            {
                return this.cCVDataField;
            }
            set
            {
                this.cCVDataField = value;
            }
        }

        /// <remarks/>
        public CCVResultCodeType CCVResultCode
        {
            get
            {
                return this.cCVResultCodeField;
            }
            set
            {
                this.cCVResultCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CCVResultCodeSpecified
        {
            get
            {
                return this.cCVResultCodeFieldSpecified;
            }
            set
            {
                this.cCVResultCodeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string MVVMAID
        {
            get
            {
                return this.mVVMAIDField;
            }
            set
            {
                this.mVVMAIDField = value;
            }
        }

        /// <remarks/>
        public InfoReqIndType InfoReqInd
        {
            get
            {
                return this.infoReqIndField;
            }
            set
            {
                this.infoReqIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool InfoReqIndSpecified
        {
            get
            {
                return this.infoReqIndFieldSpecified;
            }
            set
            {
                this.infoReqIndFieldSpecified = value;
            }
        }
    }
}
