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
    public partial class AdminResponseDetails
    {

        private CommonGrp commonGrpField;

        private CardGrp cardGrpField;

        private AddtlAmtGrp[] addtlAmtGrpField;

        private TAGrp tAGrpField;

        private CanDebitGrp canDebitGrpField;

        private StoredValueGrp storedValueGrpField;

        private RespGrp respGrpField;

        private HostTotGrp hostTotGrpField;

        private HostTotDetGrp[] hostTotDetGrpField;

        private FileDLGrp fileDLGrpField;

        private TLGrp[] tLGrpField;

        private RctTxtDetGrp[] rctTxtDetGrpField;

        private HostDiscDetGrp[] hostDiscDetGrpField;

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
        public CanDebitGrp CanDebitGrp
        {
            get
            {
                return this.canDebitGrpField;
            }
            set
            {
                this.canDebitGrpField = value;
            }
        }

        /// <remarks/>
        public StoredValueGrp StoredValueGrp
        {
            get
            {
                return this.storedValueGrpField;
            }
            set
            {
                this.storedValueGrpField = value;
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
        public HostTotGrp HostTotGrp
        {
            get
            {
                return this.hostTotGrpField;
            }
            set
            {
                this.hostTotGrpField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("HostTotDetGrp")]
        public HostTotDetGrp[] HostTotDetGrp
        {
            get
            {
                return this.hostTotDetGrpField;
            }
            set
            {
                this.hostTotDetGrpField = value;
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
        [System.Xml.Serialization.XmlElementAttribute("TLGrp")]
        public TLGrp[] TLGrp
        {
            get
            {
                return this.tLGrpField;
            }
            set
            {
                this.tLGrpField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("RctTxtDetGrp")]
        public RctTxtDetGrp[] RctTxtDetGrp
        {
            get
            {
                return this.rctTxtDetGrpField;
            }
            set
            {
                this.rctTxtDetGrpField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("HostDiscDetGrp")]
        public HostDiscDetGrp[] HostDiscDetGrp
        {
            get
            {
                return this.hostDiscDetGrpField;
            }
            set
            {
                this.hostDiscDetGrpField = value;
            }
        }
    }
}