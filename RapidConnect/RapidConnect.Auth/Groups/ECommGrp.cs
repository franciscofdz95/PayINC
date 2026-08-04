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
    public partial class EcommGrp
    {
        public EcommGrp()
        {
 
        }

        public EcommGrp(IUMFMerchant Merchant, IUMFTransaction Trans)
        {
            this.ecommTxnIndField = EcommTxnIndType.Item03;
            this.EcommTxnIndSpecified = true;

            switch (Trans.TransTypeID)
            {
                case TransactionType.Authorization:
            this.custSvcPhoneNumberField = Merchant.PhoneNumber;
                    this.ecommURLField = Merchant.URL;
                    break;
            }
        }

        private EcommTxnIndType ecommTxnIndField;

        private bool ecommTxnIndFieldSpecified;

        private string custSvcPhoneNumberField;

        private string ecommURLField;

        private string mCSNField;

        private string mCSCField;

        /// <remarks/>
        public EcommTxnIndType EcommTxnInd
        {
            get
            {
                return this.ecommTxnIndField;
            }
            set
            {
                this.ecommTxnIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool EcommTxnIndSpecified
        {
            get
            {
                return this.ecommTxnIndFieldSpecified;
            }
            set
            {
                this.ecommTxnIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string CustSvcPhoneNumber
        {
            get
            {
                return this.custSvcPhoneNumberField;
            }
            set
            {
                this.custSvcPhoneNumberField = value;
            }
        }

        /// <remarks/>
        public string EcommURL
        {
            get
            {
                return this.ecommURLField;
            }
            set
            {
                this.ecommURLField = value;
            }
        }

        /// <remarks/>
        public string MCSN
        {
            get
            {
                return this.mCSNField;
            }
            set
            {
                this.mCSNField = value;
            }
        }

        /// <remarks/>
        public string MCSC
        {
            get
            {
                return this.mCSCField;
            }
            set
            {
                this.mCSCField = value;
            }
        }
    }
   
}
