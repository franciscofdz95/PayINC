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
    public partial class BillPayGrp
    {
        public BillPayGrp()
        {
        }

        public BillPayGrp(IUMFTransaction Transaction)
        {
            SetBillPymtTxnInd(Transaction);
        }

        private void SetBillPymtTxnInd(IUMFTransaction Transaction)
        {
            if (Transaction.IsRecurring)
            {
                this.billPymtTxnIndField = BillPymtTxnIndType.Recurring;
                this.billPymtTxnIndFieldSpecified = true;
            }

            switch (Transaction.PaymentType)
            {
                case PymtTypeType.PLDebit:
                    if (!Transaction.IsRecurring)
                    {
                        this.billPymtTxnIndField = BillPymtTxnIndType.Single;
                        this.billPymtTxnIndFieldSpecified = true;
                    }
                    break;
            }
        }

        private BillPymtTxnIndType billPymtTxnIndField;

        private bool billPymtTxnIndFieldSpecified;

        private string merchAdviceCodeField;

        /// <remarks/>
        public BillPymtTxnIndType BillPymtTxnInd
        {
            get
            {
                return this.billPymtTxnIndField;
            }
            set
            {
                this.billPymtTxnIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool BillPymtTxnIndSpecified
        {
            get
            {
                return this.billPymtTxnIndFieldSpecified;
            }
            set
            {
                this.billPymtTxnIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string MerchAdviceCode
        {
            get
            {
                return this.merchAdviceCodeField;
            }
            set
            {
                this.merchAdviceCodeField = value;
            }
        }
    }
}
