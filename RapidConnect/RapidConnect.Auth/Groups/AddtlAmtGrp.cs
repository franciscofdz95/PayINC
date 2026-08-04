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
    public partial class AddtlAmtGrp
    {
        public AddtlAmtGrp()
        {
             
        }

        public AddtlAmtGrp(IUMFMerchant Merchant, IUMFTransaction Transaction)
        {
            switch (Transaction.TransTypeID)
            {
                case TransactionType.Void:
                    this.addAmtField = Convert.ToString(Decimal.Round(Transaction.Amount * 100, 0));
                    this.addAmtCrncyField = "840";
                    addAmtTypeField = AddAmtTypeType.TotalAuthAmt;
                    addAmtTypeFieldSpecified = true;
                    break;
                default:
                    this.partAuthrztnApprvlCapabltField = PartAuthrztnApprvlCapabltType.Item0;
                    this.partAuthrztnApprvlCapabltFieldSpecified = true;
                    break;
            }
        }

        private string addAmtField;

        private string addAmtCrncyField;

        private AddAmtTypeType addAmtTypeField;

        private bool addAmtTypeFieldSpecified;

        private string addAmtAcctTypeField;

        private string holdInfoField;

        private PartAuthrztnApprvlCapabltType partAuthrztnApprvlCapabltField;

        private bool partAuthrztnApprvlCapabltFieldSpecified;

        /// <remarks/>
        public string AddAmt
        {
            get
            {
                return this.addAmtField;
            }
            set
            {
                this.addAmtField = value;
            }
        }

        /// <remarks/>
        public string AddAmtCrncy
        {
            get
            {
                return this.addAmtCrncyField;
            }
            set
            {
                this.addAmtCrncyField = value;
            }
        }

        /// <remarks/>
        public AddAmtTypeType AddAmtType
        {
            get
            {
                return this.addAmtTypeField;
            }
            set
            {
                this.addAmtTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool AddAmtTypeSpecified
        {
            get
            {
                return this.addAmtTypeFieldSpecified;
            }
            set
            {
                this.addAmtTypeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string AddAmtAcctType
        {
            get
            {
                return this.addAmtAcctTypeField;
            }
            set
            {
                this.addAmtAcctTypeField = value;
            }
        }

        /// <remarks/>
        public string HoldInfo
        {
            get
            {
                return this.holdInfoField;
            }
            set
            {
                this.holdInfoField = value;
            }
        }

        /// <remarks/>
        public PartAuthrztnApprvlCapabltType PartAuthrztnApprvlCapablt
        {
            get
            {
                return this.partAuthrztnApprvlCapabltField;
            }
            set
            {
                this.partAuthrztnApprvlCapabltField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool PartAuthrztnApprvlCapabltSpecified
        {
            get
            {
                return this.partAuthrztnApprvlCapabltFieldSpecified;
            }
            set
            {
                this.partAuthrztnApprvlCapabltFieldSpecified = value;
            }
        }
    }
}
