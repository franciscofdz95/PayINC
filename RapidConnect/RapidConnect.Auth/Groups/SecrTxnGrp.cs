using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;
using System;
using System.Collections.Generic;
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
    public partial class SecrTxnGrp
    {
        public SecrTxnGrp()
        {
 
        }

        public SecrTxnGrp(IUMFMerchant Merchant, IUMFTransaction Transaction)
        {
            
        }

        private string visaXIDField;

        private string visaSecrTxnADField;

        private string mexVisaXIDField;

        private string mexVisaSecrTxnADField;

        private CAVVResultCodeType cAVVResultCodeField;

        private bool cAVVResultCodeFieldSpecified;

        private string amexXIDField;

        private string amexSecrADField;

        private SafekeyType safekeyField;

        private bool safekeyFieldSpecified;

        private UCAFCollectIndType uCAFCollectIndField;

        private bool uCAFCollectIndFieldSpecified;

        private string mCSecrADField;

        private DiscAuthTypeType discAuthTypeField;

        private bool discAuthTypeFieldSpecified;

        private string discSecDataField;

        private SecDataDowngradeType secDataDowngradeField;

        private bool secDataDowngradeFieldSpecified;

        /// <remarks/>
        public string VisaXID
        {
            get
            {
                return this.visaXIDField;
            }
            set
            {
                this.visaXIDField = value;
            }
        }

        /// <remarks/>
        public string VisaSecrTxnAD
        {
            get
            {
                return this.visaSecrTxnADField;
            }
            set
            {
                this.visaSecrTxnADField = value;
            }
        }

        /// <remarks/>
        public string MexVisaXID
        {
            get
            {
                return this.mexVisaXIDField;
            }
            set
            {
                this.mexVisaXIDField = value;
            }
        }

        /// <remarks/>
        public string MexVisaSecrTxnAD
        {
            get
            {
                return this.mexVisaSecrTxnADField;
            }
            set
            {
                this.mexVisaSecrTxnADField = value;
            }
        }

        /// <remarks/>
        public CAVVResultCodeType CAVVResultCode
        {
            get
            {
                return this.cAVVResultCodeField;
            }
            set
            {
                this.cAVVResultCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CAVVResultCodeSpecified
        {
            get
            {
                return this.cAVVResultCodeFieldSpecified;
            }
            set
            {
                this.cAVVResultCodeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string AmexXID
        {
            get
            {
                return this.amexXIDField;
            }
            set
            {
                this.amexXIDField = value;
            }
        }

        /// <remarks/>
        public string AmexSecrAD
        {
            get
            {
                return this.amexSecrADField;
            }
            set
            {
                this.amexSecrADField = value;
            }
        }

        /// <remarks/>
        public SafekeyType Safekey
        {
            get
            {
                return this.safekeyField;
            }
            set
            {
                this.safekeyField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool SafekeySpecified
        {
            get
            {
                return this.safekeyFieldSpecified;
            }
            set
            {
                this.safekeyFieldSpecified = value;
            }
        }

        /// <remarks/>
        public UCAFCollectIndType UCAFCollectInd
        {
            get
            {
                return this.uCAFCollectIndField;
            }
            set
            {
                this.uCAFCollectIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool UCAFCollectIndSpecified
        {
            get
            {
                return this.uCAFCollectIndFieldSpecified;
            }
            set
            {
                this.uCAFCollectIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string MCSecrAD
        {
            get
            {
                return this.mCSecrADField;
            }
            set
            {
                this.mCSecrADField = value;
            }
        }

        /// <remarks/>
        public DiscAuthTypeType DiscAuthType
        {
            get
            {
                return this.discAuthTypeField;
            }
            set
            {
                this.discAuthTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool DiscAuthTypeSpecified
        {
            get
            {
                return this.discAuthTypeFieldSpecified;
            }
            set
            {
                this.discAuthTypeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string DiscSecData
        {
            get
            {
                return this.discSecDataField;
            }
            set
            {
                this.discSecDataField = value;
            }
        }

        /// <remarks/>
        public SecDataDowngradeType SecDataDowngrade
        {
            get
            {
                return this.secDataDowngradeField;
            }
            set
            {
                this.secDataDowngradeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool SecDataDowngradeSpecified
        {
            get
            {
                return this.secDataDowngradeFieldSpecified;
            }
            set
            {
                this.secDataDowngradeFieldSpecified = value;
            }
        }
    }
}
