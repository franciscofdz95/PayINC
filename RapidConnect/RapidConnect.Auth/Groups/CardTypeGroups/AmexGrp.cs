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
    public partial class AmexGrp
    {
        public AmexGrp()
        {
        }

        public AmexGrp(IUMFMerchant Merchant, IUMFTransaction Trans)
        {
            switch (Trans.TransTypeID)
            {
                case TransactionType.Void:
                    this.amExPOSDataField = Trans.POSData;
                    this.amExTranIDField = Trans.CardTransID;   
                break;
            }
        }

        private string amExPOSDataField;

        private string amExTranIDField;

        private GdSoldCdType gdSoldCdField;

        private bool gdSoldCdFieldSpecified;

        private ReAuthIndType reAuthIndField;

        private bool reAuthIndFieldSpecified;

        /// <remarks/>
        public string AmExPOSData
        {
            get
            {
                return this.amExPOSDataField;
            }
            set
            {
                this.amExPOSDataField = value;
            }
        }

        /// <remarks/>
        public string AmExTranID
        {
            get
            {
                return this.amExTranIDField;
            }
            set
            {
                this.amExTranIDField = value;
            }
        }

        /// <remarks/>
        public GdSoldCdType GdSoldCd
        {
            get
            {
                return this.gdSoldCdField;
            }
            set
            {
                this.gdSoldCdField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool GdSoldCdSpecified
        {
            get
            {
                return this.gdSoldCdFieldSpecified;
            }
            set
            {
                this.gdSoldCdFieldSpecified = value;
            }
        }

        /// <remarks/>
        public ReAuthIndType ReAuthInd
        {
            get
            {
                return this.reAuthIndField;
            }
            set
            {
                this.reAuthIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool ReAuthIndSpecified
        {
            get
            {
                return this.reAuthIndFieldSpecified;
            }
            set
            {
                this.reAuthIndFieldSpecified = value;
            }
        }
    }
}
