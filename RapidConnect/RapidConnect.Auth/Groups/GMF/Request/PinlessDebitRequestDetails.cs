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
    public partial class PinlessDebitRequestDetails
    {

        private CommonGrp commonGrpField;

        private BillPayGrp billPayGrpField;

        private AltMerchNameAndAddrGrp altMerchNameAndAddrGrpField;

        private CardGrp cardGrpField;

        private TAGrp tAGrpField;

        private EcommGrp ecommGrpField;

        private DebitGrp debitGrpField;

        private CustInfoGrp custInfoGrpField;

        private OrderGrp orderGrpField;

        private FraudMitGrp fraudMitGrpField;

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
        public AltMerchNameAndAddrGrp AltMerchNameAndAddrGrp
        {
            get
            {
                return this.altMerchNameAndAddrGrpField;
            }
            set
            {
                this.altMerchNameAndAddrGrpField = value;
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
        public OrderGrp OrderGrp
        {
            get
            {
                return this.orderGrpField;
            }
            set
            {
                this.orderGrpField = value;
            }
        }

        /// <remarks/>
        public FraudMitGrp FraudMitGrp
        {
            get
            {
                return this.fraudMitGrpField;
            }
            set
            {
                this.fraudMitGrpField = value;
            }
        }
    }
}
