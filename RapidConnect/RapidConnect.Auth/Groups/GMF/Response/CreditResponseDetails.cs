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
    public partial class CreditResponseDetails
    {

        private CommonGrp commonGrpField;

        private BillPayGrp billPayGrpField;

        private CardGrp cardGrpField;

        private MEXCardGrp mEXCardGrpField;

        private AddtlAmtGrp[] addtlAmtGrpField;

        private EMVGrp eMVGrpField;

        private TAGrp tAGrpField;

        private TknGrp tknGrpField;

        private EcommGrp ecommGrpField;

        private SecrTxnGrp secrTxnGrpField;

        private object itemField;

        private CustInfoGrp custInfoGrpField;

        private SAGrp sAGrpField;

        private RespGrp respGrpField;

        private CardInfoRespGrp cardInfoRespGrpField;

        private OrigAuthGrp origAuthGrpField;

        private FileDLGrp fileDLGrpField;

        private FraudMitRespGrp fraudMitRespGrpField;

        /// <remarks/>
        public CommonGrp CommonGrp
        {
            get
            {
                return this.commonGrpField;
            }
            set
            {
                this.commonGrpField = value;
            }
        }

        /// <remarks/>
        public BillPayGrp BillPayGrp
        {
            get
            {
                return this.billPayGrpField;
            }
            set
            {
                this.billPayGrpField = value;
            }
        }

        /// <remarks/>
        public CardGrp CardGrp
        {
            get
            {
                return this.cardGrpField;
            }
            set
            {
                this.cardGrpField = value;
            }
        }

        /// <remarks/>
        public MEXCardGrp MEXCardGrp
        {
            get
            {
                return this.mEXCardGrpField;
            }
            set
            {
                this.mEXCardGrpField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("AddtlAmtGrp")]
        public AddtlAmtGrp[] AddtlAmtGrp
        {
            get
            {
                return this.addtlAmtGrpField;
            }
            set
            {
                this.addtlAmtGrpField = value;
            }
        }

        /// <remarks/>
        public EMVGrp EMVGrp
        {
            get
            {
                return this.eMVGrpField;
            }
            set
            {
                this.eMVGrpField = value;
            }
        }

        /// <remarks/>
        public TAGrp TAGrp
        {
            get
            {
                return this.tAGrpField;
            }
            set
            {
                this.tAGrpField = value;
            }
        }

        /// <remarks/>
        public TknGrp TknGrp
        {
            get
            {
                return this.tknGrpField;
            }
            set
            {
                this.tknGrpField = value;
            }
        }

        /// <remarks/>
        public EcommGrp EcommGrp
        {
            get
            {
                return this.ecommGrpField;
            }
            set
            {
                this.ecommGrpField = value;
            }
        }

        /// <remarks/>
        public SecrTxnGrp SecrTxnGrp
        {
            get
            {
                return this.secrTxnGrpField;
            }
            set
            {
                this.secrTxnGrpField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("AmexGrp", typeof(AmexGrp))]
        [System.Xml.Serialization.XmlElementAttribute("DSGrp", typeof(DSGrp))]
        [System.Xml.Serialization.XmlElementAttribute("MCGrp", typeof(MCGrp))]
        [System.Xml.Serialization.XmlElementAttribute("VisaGrp", typeof(VisaGrp))]
        public object Item
        {
            get
            {
                return this.itemField;
            }
            set
            {
                this.itemField = value;
            }
        }

        /// <remarks/>
        public CustInfoGrp CustInfoGrp
        {
            get
            {
                return this.custInfoGrpField;
            }
            set
            {
                this.custInfoGrpField = value;
            }
        }

        /// <remarks/>
        public SAGrp SAGrp
        {
            get
            {
                return this.sAGrpField;
            }
            set
            {
                this.sAGrpField = value;
            }
        }

        /// <remarks/>
        public RespGrp RespGrp
        {
            get
            {
                return this.respGrpField;
            }
            set
            {
                this.respGrpField = value;
            }
        }

        /// <remarks/>
        public CardInfoRespGrp CardInfoRespGrp
        {
            get
            {
                return this.cardInfoRespGrpField;
            }
            set
            {
                this.cardInfoRespGrpField = value;
            }
        }

        /// <remarks/>
        public OrigAuthGrp OrigAuthGrp
        {
            get
            {
                return this.origAuthGrpField;
            }
            set
            {
                this.origAuthGrpField = value;
            }
        }

        /// <remarks/>
        public FileDLGrp FileDLGrp
        {
            get
            {
                return this.fileDLGrpField;
            }
            set
            {
                this.fileDLGrpField = value;
            }
        }

        /// <remarks/>
        public FraudMitRespGrp FraudMitRespGrp
        {
            get
            {
                return this.fraudMitRespGrpField;
            }
            set
            {
                this.fraudMitRespGrpField = value;
            }
        }
    }
}
