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
    public partial class StoredValueGrp
    {

        private EschtblTxnType eschtblTxnField;

        private bool eschtblTxnFieldSpecified;

        private string cardClassField;

        private string cardCostField;

        private string fACodeField;

        private string frstTrnNumField;

        private string txnCntField;

        private string txnHstDtlField;

        private string txnRtnField;

        private SVActTypeType sVActTypeField;

        private bool sVActTypeFieldSpecified;

        private string sCVField;

        private string eANField;

        private string promoCodeField;

        private string postDateField;

        /// <remarks/>
        public EschtblTxnType EschtblTxn
        {
            get
            {
                return this.eschtblTxnField;
            }
            set
            {
                this.eschtblTxnField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool EschtblTxnSpecified
        {
            get
            {
                return this.eschtblTxnFieldSpecified;
            }
            set
            {
                this.eschtblTxnFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string CardClass
        {
            get
            {
                return this.cardClassField;
            }
            set
            {
                this.cardClassField = value;
            }
        }

        /// <remarks/>
        public string CardCost
        {
            get
            {
                return this.cardCostField;
            }
            set
            {
                this.cardCostField = value;
            }
        }

        /// <remarks/>
        public string FACode
        {
            get
            {
                return this.fACodeField;
            }
            set
            {
                this.fACodeField = value;
            }
        }

        /// <remarks/>
        public string FrstTrnNum
        {
            get
            {
                return this.frstTrnNumField;
            }
            set
            {
                this.frstTrnNumField = value;
            }
        }

        /// <remarks/>
        public string TxnCnt
        {
            get
            {
                return this.txnCntField;
            }
            set
            {
                this.txnCntField = value;
            }
        }

        /// <remarks/>
        public string TxnHstDtl
        {
            get
            {
                return this.txnHstDtlField;
            }
            set
            {
                this.txnHstDtlField = value;
            }
        }

        /// <remarks/>
        public string TxnRtn
        {
            get
            {
                return this.txnRtnField;
            }
            set
            {
                this.txnRtnField = value;
            }
        }

        /// <remarks/>
        public SVActTypeType SVActType
        {
            get
            {
                return this.sVActTypeField;
            }
            set
            {
                this.sVActTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool SVActTypeSpecified
        {
            get
            {
                return this.sVActTypeFieldSpecified;
            }
            set
            {
                this.sVActTypeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string SCV
        {
            get
            {
                return this.sCVField;
            }
            set
            {
                this.sCVField = value;
            }
        }

        /// <remarks/>
        public string EAN
        {
            get
            {
                return this.eANField;
            }
            set
            {
                this.eANField = value;
            }
        }

        /// <remarks/>
        public string PromoCode
        {
            get
            {
                return this.promoCodeField;
            }
            set
            {
                this.promoCodeField = value;
            }
        }

        /// <remarks/>
        public string PostDate
        {
            get
            {
                return this.postDateField;
            }
            set
            {
                this.postDateField = value;
            }
        }
    }
}
