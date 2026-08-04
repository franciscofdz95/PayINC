using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;

namespace Paysafe.RapidConnect.Auth
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    public partial class CustInfoGrp
    {
        public CustInfoGrp()
        {
 
        }

        public CustInfoGrp(IUMFMerchant Merchant, IUMFTransaction Transaction)
        {
            if (Transaction.AVSEnabled)
            {
                this.aVSBillingAddrField = Transaction.BillingAddress;
                this.aVSBillingPostalCodeField = Transaction.BillingPostalCode;
            }
            this.cHFirstNmField = Transaction.FirstName;
            this.cHLastNmField = Transaction.LastName;
        }

        private string aVSBillingAddrField;

        private string aVSBillingPostalCodeField;

        private string cHFirstNmField;

        private string cHLastNmField;

        private CHFullNmResType cHFullNmResField;

        private bool cHFullNmResFieldSpecified;

        private string dateOfBirthField;

        private string custEmailAddrField;

        private string giftEmailAddrField;

        private string custIPAddrField;

        private string custHostNameField;

        private string custBrwsrNameField;

        private string custANIField;

        private string custANIIIField;

        private string billingAddr2Field;

        private string billingCityField;

        private string billingStateField;

        private string billingCtryField;

        private string custTelNumField;

        private CustTelTypeType custTelTypeField;

        private bool custTelTypeFieldSpecified;

        /// <remarks/>
        public string AVSBillingAddr
        {
            get
            {
                return this.aVSBillingAddrField;
            }
            set
            {
                this.aVSBillingAddrField = value;
            }
        }

        /// <remarks/>
        public string AVSBillingPostalCode
        {
            get
            {
                return this.aVSBillingPostalCodeField;
            }
            set
            {
                this.aVSBillingPostalCodeField = value;
            }
        }

        /// <remarks/>
        public string CHFirstNm
        {
            get
            {
                return this.cHFirstNmField;
            }
            set
            {
                this.cHFirstNmField = value;
            }
        }

        /// <remarks/>
        public string CHLastNm
        {
            get
            {
                return this.cHLastNmField;
            }
            set
            {
                this.cHLastNmField = value;
            }
        }

        /// <remarks/>
        public CHFullNmResType CHFullNmRes
        {
            get
            {
                return this.cHFullNmResField;
            }
            set
            {
                this.cHFullNmResField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CHFullNmResSpecified
        {
            get
            {
                return this.cHFullNmResFieldSpecified;
            }
            set
            {
                this.cHFullNmResFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string DateOfBirth
        {
            get
            {
                return this.dateOfBirthField;
            }
            set
            {
                this.dateOfBirthField = value;
            }
        }

        /// <remarks/>
        public string CustEmailAddr
        {
            get
            {
                return this.custEmailAddrField;
            }
            set
            {
                this.custEmailAddrField = value;
            }
        }

        /// <remarks/>
        public string GiftEmailAddr
        {
            get
            {
                return this.giftEmailAddrField;
            }
            set
            {
                this.giftEmailAddrField = value;
            }
        }

        /// <remarks/>
        public string CustIPAddr
        {
            get
            {
                return this.custIPAddrField;
            }
            set
            {
                this.custIPAddrField = value;
            }
        }

        /// <remarks/>
        public string CustHostName
        {
            get
            {
                return this.custHostNameField;
            }
            set
            {
                this.custHostNameField = value;
            }
        }

        /// <remarks/>
        public string CustBrwsrName
        {
            get
            {
                return this.custBrwsrNameField;
            }
            set
            {
                this.custBrwsrNameField = value;
            }
        }

        /// <remarks/>
        public string CustANI
        {
            get
            {
                return this.custANIField;
            }
            set
            {
                this.custANIField = value;
            }
        }

        /// <remarks/>
        public string CustANIII
        {
            get
            {
                return this.custANIIIField;
            }
            set
            {
                this.custANIIIField = value;
            }
        }

        /// <remarks/>
        public string BillingAddr2
        {
            get
            {
                return this.billingAddr2Field;
            }
            set
            {
                this.billingAddr2Field = value;
            }
        }

        /// <remarks/>
        public string BillingCity
        {
            get
            {
                return this.billingCityField;
            }
            set
            {
                this.billingCityField = value;
            }
        }

        /// <remarks/>
        public string BillingState
        {
            get
            {
                return this.billingStateField;
            }
            set
            {
                this.billingStateField = value;
            }
        }

        /// <remarks/>
        public string BillingCtry
        {
            get
            {
                return this.billingCtryField;
            }
            set
            {
                this.billingCtryField = value;
            }
        }

        /// <remarks/>
        public string CustTelNum
        {
            get
            {
                return this.custTelNumField;
            }
            set
            {
                this.custTelNumField = value;
            }
        }

        /// <remarks/>
        public CustTelTypeType CustTelType
        {
            get
            {
                return this.custTelTypeField;
            }
            set
            {
                this.custTelTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CustTelTypeSpecified
        {
            get
            {
                return this.custTelTypeFieldSpecified;
            }
            set
            {
                this.custTelTypeFieldSpecified = value;
            }
        }
    }
}
