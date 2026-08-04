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
    public partial class VoidTOReversalRequestDetails
    {

        private CommonGrp commonGrpField;

        private BillPayGrp billPayGrpField;

        private AltMerchNameAndAddrGrp altMerchNameAndAddrGrpField;

        private PFGrp pFGrpField;

        private CardGrp cardGrpField;

        private MEXCardGrp mEXCardGrpField;

        private CheckGrp checkGrpField;

        private TeleCheckECAGrp teleCheckECAGrpField;

        private TCNFTFGrp tCNFTFGrpField;

        private PINGrp pINGrpField;

        private AddtlAmtGrp[] addtlAmtGrpField;

        private EMVGrp eMVGrpField;

        private TAGrp tAGrpField;

        private TknGrp tknGrpField;

        private EcommGrp ecommGrpField;

        private SecrTxnGrp secrTxnGrpField;

        private object itemField;

        private PrvLblGrp prvLblGrpField;

        private EbtGrp ebtGrpField;

        private EWICDetGrp[] eWICDetGrpField;

        private DebitGrp debitGrpField;

        private CanDebitGrp canDebitGrpField;

        private PurchCardlvl2Grp purchCardlvl2GrpField;

        private PurchCardlvl3Grp[] purchCardlvl3GrpField;

        private CustInfoGrp custInfoGrpField;

        private OrderGrp orderGrpField;

        private StoredValueGrp storedValueGrpField;

        private SAGrp sAGrpField;

        private OrigAuthGrp origAuthGrpField;

        private DCCGrp dCCGrpField;

        private ProdCodeGrp prodCodeGrpField;

        private ProdCodeDetGrp[] prodCodeDetGrpField;

        private FltGrp fltGrpField;

        private LodgingGrp lodgingGrpField;

        private AutoRentalGrp autoRentalGrpField;

        private MnySndGrp mnySndGrpField;

        private RestGrp restGrpField;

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
        public PFGrp PFGrp
        {
            get
            {
                return this.pFGrpField;
            }
            set
            {
                this.pFGrpField = value;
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
        public CheckGrp CheckGrp
        {
            get
            {
                return this.checkGrpField;
            }
            set
            {
                this.checkGrpField = value;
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
        public PINGrp PINGrp
        {
            get
            {
                return this.pINGrpField;
            }
            set
            {
                this.pINGrpField = value;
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
        public EbtGrp EbtGrp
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
        [System.Xml.Serialization.XmlElementAttribute("PurchCardlvl3Grp")]
        public PurchCardlvl3Grp[] PurchCardlvl3Grp
        {
            get
            {
                return this.purchCardlvl3GrpField;
            }
            set
            {
                this.purchCardlvl3GrpField = value;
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
        public DCCGrp DCCGrp
        {
            get
            {
                return this.dCCGrpField;
            }
            set
            {
                this.dCCGrpField = value;
            }
        }

        /// <remarks/>
        public ProdCodeGrp ProdCodeGrp
        {
            get
            {
                return this.prodCodeGrpField;
            }
            set
            {
                this.prodCodeGrpField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("ProdCodeDetGrp")]
        public ProdCodeDetGrp[] ProdCodeDetGrp
        {
            get
            {
                return this.prodCodeDetGrpField;
            }
            set
            {
                this.prodCodeDetGrpField = value;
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

        /// <remarks/>
        public AutoRentalGrp AutoRentalGrp
        {
            get
            {
                return this.autoRentalGrpField;
            }
            set
            {
                this.autoRentalGrpField = value;
            }
        }

        /// <remarks/>
        public MnySndGrp MnySndGrp
        {
            get
            {
                return this.mnySndGrpField;
            }
            set
            {
                this.mnySndGrpField = value;
            }
        }

        /// <remarks/>
        public RestGrp RestGrp
        {
            get
            {
                return this.restGrpField;
            }
            set
            {
                this.restGrpField = value;
            }
        }
    }
}
