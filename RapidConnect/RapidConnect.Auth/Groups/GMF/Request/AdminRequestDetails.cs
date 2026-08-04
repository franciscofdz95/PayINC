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
    public partial class AdminRequestDetails
    {

        private CommonGrp commonGrpField;

        private AltMerchNameAndAddrGrp altMerchNameAndAddrGrpField;

        private CardGrp cardGrpField;

        private TAGrp tAGrpField;

        private CanDebitGrp canDebitGrpField;

        private HostTotGrp hostTotGrpField;

        private HostTotDetGrp[] hostTotDetGrpField;

        private FileDLGrp fileDLGrpField;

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
    }
}
