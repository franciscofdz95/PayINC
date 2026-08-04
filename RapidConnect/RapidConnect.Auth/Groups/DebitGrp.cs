using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public partial class DebitGrp
    {
        
        public DebitGrp()
        {
        }

        public DebitGrp(IUMFMerchant Merchant, IUMFTransaction Transaction)
        {
            this.payeePhoneNumField = Transaction.PLPayeePhoneNumber;
            this.payeeIDField = Transaction.PLPayeeID;
            this.payeeAcctNumField = Transaction.PLPayeeAccountNumber; 
        }

        private string payeePhoneNumField;

        private string payeeAcctNumField;

        private string payeeIDField;

        private string billingIndField;

        private string fPIField;

        /// <remarks/>
        public string PayeePhoneNum
        {
            get
            {
                return this.payeePhoneNumField;
            }
            set
            {
                this.payeePhoneNumField = value;
            }
        }

        /// <remarks/>
        public string PayeeAcctNum
        {
            get
            {
                return this.payeeAcctNumField;
            }
            set
            {
                this.payeeAcctNumField = value;
            }
        }

        /// <remarks/>
        public string PayeeID
        {
            get
            {
                return this.payeeIDField;
            }
            set
            {
                this.payeeIDField = value;
            }
        }

        /// <remarks/>
        public string BillingInd
        {
            get
            {
                return this.billingIndField;
            }
            set
            {
                this.billingIndField = value;
            }
        }

        /// <remarks/>
        public string FPI
        {
            get
            {
                return this.fPIField;
            }
            set
            {
                this.fPIField = value;
            }
        }
    }
}
