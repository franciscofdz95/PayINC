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
    public partial class VoidTOReversalResponseDetails
    {

        private CommonGrp commonGrpField;

        private AltMerchNameAndAddrGrp altMerchNameAndAddrGrpField;

        private CardGrp cardGrpField;

        private TeleCheckECAGrp teleCheckECAGrpField;

        private TCNFTFGrp tCNFTFGrpField;

        private AddtlAmtGrp[] addtlAmtGrpField;

        private EMVGrp eMVGrpField;

        private TAGrp tAGrpField;

        private TknGrp tknGrpField;

        private object itemField;

        private PrvLblGrp prvLblGrpField;

        private EbtGrp[] ebtGrpField;

        private EWICDetGrp[] eWICDetGrpField;

        private DebitGrp debitGrpField;

        private CanDebitGrp canDebitGrpField;

        private PurchCardlvl2Grp purchCardlvl2GrpField;

        private CustInfoGrp custInfoGrpField;

        private OrderGrp orderGrpField;

        private StoredValueGrp storedValueGrpField;

        private RespGrp respGrpField;

        private OrigAuthGrp origAuthGrpField;

        private FileDLGrp fileDLGrpField;

        private FltGrp fltGrpField;

        private LodgingGrp lodgingGrpField;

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
        public TeleCheckECAGrp TeleCheckECAGrp
        {
            get
            {
                return this.teleCheckECAGrpField;
            }
            set
            {
                this.teleCheckECAGrpField = value;
            }
        }

        /// <remarks/>
        public TCNFTFGrp TCNFTFGrp
        {
            get
            {
                return this.tCNFTFGrpField;
            }
            set
            {
                this.tCNFTFGrpField = value;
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
        public PrvLblGrp PrvLblGrp
        {
            get
            {
                return this.prvLblGrpField;
            }
            set
            {
                this.prvLblGrpField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("EbtGrp")]
        public EbtGrp[] EbtGrp
        {
            get
            {
                return this.ebtGrpField;
            }
            set
            {
                this.ebtGrpField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("EWICDetGrp")]
        public EWICDetGrp[] EWICDetGrp
        {
            get
            {
                return this.eWICDetGrpField;
            }
            set
            {
                this.eWICDetGrpField = value;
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
        public PurchCardlvl2Grp PurchCardlvl2Grp
        {
            get
            {
                return this.purchCardlvl2GrpField;
            }
            set
            {
                this.purchCardlvl2GrpField = value;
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
        public FltGrp FltGrp
        {
            get
            {
                return this.fltGrpField;
            }
            set
            {
                this.fltGrpField = value;
            }
        }

        /// <remarks/>
        public LodgingGrp LodgingGrp
        {
            get
            {
                return this.lodgingGrpField;
            }
            set
            {
                this.lodgingGrpField = value;
            }
        }
    }
}
