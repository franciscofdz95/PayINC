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
    public partial class PinlessDebitResponseDetails
    {

        private CommonGrp commonGrpField;

        private BillPayGrp billPayGrpField;

        private CardGrp cardGrpField;

        private AddtlAmtGrp[] addtlAmtGrpField;

        private TAGrp tAGrpField;

        private DebitGrp debitGrpField;

        private RespGrp respGrpField;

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
        public DebitGrp DebitGrp
        {
            get
            {
                return this.debitGrpField;
            }
            set
            {
                this.debitGrpField = value;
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
