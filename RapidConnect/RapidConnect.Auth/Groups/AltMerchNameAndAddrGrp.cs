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
    public partial class AltMerchNameAndAddrGrp
    {
        public AltMerchNameAndAddrGrp()
        {
 
        }

        public AltMerchNameAndAddrGrp(IUMFMerchant Merchant, IUMFTransaction Transaction)
        {
            this.merchNameField = Merchant.MerchantName;
            this.merchCityField = Merchant.MerchantCity;
            this.merchStateField = Merchant.MerchantStateCode;
            this.merchPostalCodeField = Merchant.PostalCode;

            //Please add more as needed.
        }

        private string merchNameField;

        private string merchAddrField;

        private string merchCityField;

        private string merchStateField;

        private string merchCntyField;

        private string merchPostalCodeField;

        private string merchCtryField;

        private string merchEmailField;

        /// <remarks/>
        public string MerchName
        {
            get
            {
                return this.merchNameField;
            }
            set
            {
                this.merchNameField = value;
            }
        }

        /// <remarks/>
        public string MerchAddr
        {
            get
            {
                return this.merchAddrField;
            }
            set
            {
                this.merchAddrField = value;
            }
        }

        /// <remarks/>
        public string MerchCity
        {
            get
            {
                return this.merchCityField;
            }
            set
            {
                this.merchCityField = value;
            }
        }

        /// <remarks/>
        public string MerchState
        {
            get
            {
                return this.merchStateField;
            }
            set
            {
                this.merchStateField = value;
            }
        }

        /// <remarks/>
        public string MerchCnty
        {
            get
            {
                return this.merchCntyField;
            }
            set
            {
                this.merchCntyField = value;
            }
        }

        /// <remarks/>
        public string MerchPostalCode
        {
            get
            {
                return this.merchPostalCodeField;
            }
            set
            {
                this.merchPostalCodeField = value;
            }
        }

        /// <remarks/>
        public string MerchCtry
        {
            get
            {
                return this.merchCtryField;
            }
            set
            {
                this.merchCtryField = value;
            }
        }

        /// <remarks/>
        public string MerchEmail
        {
            get
            {
                return this.merchEmailField;
            }
            set
            {
                this.merchEmailField = value;
            }
        }
    }
}
