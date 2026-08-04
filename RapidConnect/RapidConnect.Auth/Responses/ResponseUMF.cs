using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;

namespace Paysafe.RapidConnect.Auth
{
    public enum ResponseType
    {
        Credit = 1,

        PinLessDebit = 2,

        Void = 3,

        Admin = 4,

        Reject = 5
    }

    public class ResponseUMF
    {

        //private CommonGrp commonGrp;

        //private BillPayGrp billPayGrp;

        //private CardGrp cardGrp;

        //private MEXCardGrp mEXCardGrp;

        //private AddtlAmtGrp[] addtlAmtGrp;

        //private EMVGrp eMVGrp;

        //private TAGrp tAGrp;

        //private TknGrp tknGrp;

        //private EcommGrp ecommGrp;

        //private SecrTxnGrp secrTxnGrp;

        //private CustInfoGrp custInfoGrp;

        //private SAGrp sAGrp;

        //private RespGrp respGrp;

        //private CardInfoRespGrp cardInfoRespGrp;

        //private OrigAuthGrp origAuthGrp;

        //private FileDLGrp fileDLGrp;

        //private FraudMitRespGrp fraudMitRespGrp;

        //private CanDebitGrp canDebitGrp;

        //private StoredValueGrp storedValueGrp;

        //private HostTotGrp hostTotGrp;

        //private HostTotDetGrp[] hostTotDetGrp;
        
        //private TLGrp[] tLGrp;

        //private RctTxtDetGrp[] rctTxtDetGrp;

        //private HostDiscDetGrp[] hostDiscDetGrp;
        
        //private AltMerchNameAndAddrGrp altMerchNameAndAddrGrp;

        //private TeleCheckECAGrp teleCheckECAGrp;

        //private TCNFTFGrp tCNFTFGrp;

        //private PrvLblGrp prvLblGrp;

        //private EbtGrp[] ebtGrp;

        //private EWICDetGrp[] eWICDetGrp;

        //private DebitGrp debitGrp;

        //private PurchCardlvl2Grp purchCardlvl2Grp;

        //private OrderGrp orderGrp;

        //private FltGrp fltGrp;

        //private LodgingGrp lodgingGrp;
        
        //private MCGrp mcGrp;

        //private AmexGrp amexGrp;

        //private DSGrp dsGrp;

        //private VisaGrp visaGrp;


        public CommonGrp CommonGrp{ set; get; }

        public BillPayGrp BillPayGrp{ set; get; }

        public CardGrp CardGrp{ set; get; }

        public MEXCardGrp MEXCardGrp{ set; get; }

        public AddtlAmtGrp[] AddtlAmtGrp{ set; get; }

        public EMVGrp EMVGrp{ set; get; }

        public TAGrp TAGrp{ set; get; }

        public TknGrp TknGrp { set; get; }

        public EcommGrp EcommGrp{ set; get; }

        public SecrTxnGrp SecrTxnGrp { set; get; }
       
        public CustInfoGrp CustInfoGrp{ set; get; }

        public SAGrp SAGrp{ set; get; }

        public RespGrp RespGrp{ set; get; }

        public CardInfoRespGrp CardInfoRespGrp{ set; get; }

        public OrigAuthGrp OrigAuthGrp{ set; get; }

        public FileDLGrp FileDLGrp{ set; get; }

        public FraudMitRespGrp FraudMitRespGrp{ set; get; }

        public CanDebitGrp CanDebitGrp{ set; get; }

        public StoredValueGrp StoredValueGrp{ set; get; }

        public HostTotGrp HostTotGrp{ set; get; }

        public HostTotDetGrp[] HostTotDetGrp{ set; get; }

        public TLGrp[] TLGrp{ set; get; }

        public RctTxtDetGrp[] RctTxtDetGrp{ set; get; }

        public HostDiscDetGrp[] HostDiscDetGrp{ set; get; }

        public AltMerchNameAndAddrGrp AltMerchNameAndAddrGrp{ set; get; }

        public TeleCheckECAGrp TeleCheckECAGrp{ set; get; }

        public TCNFTFGrp TCNFTFGrp{ set; get; }

        public PrvLblGrp PrvLblGrp{ set; get; }

        public EbtGrp[] EbtGrp{ set; get; }

        public EWICDetGrp[] EWICDetGrp{ set; get; }

        public DebitGrp DebitGrp{ set; get; }

        public PurchCardlvl2Grp PurchCardlvl2Grp{ set; get; }

        public OrderGrp OrderGrp{ set; get; }

        public FltGrp FltGrp{ set; get; }

        public LodgingGrp LodgingGrp{ set; get; }

        public MCGrp MCGrp{ set; get; }

        public AmexGrp AmexGrp{ set; get; }

        public DSGrp DSGrp{ set; get; }

        public VisaGrp VisaGrp{ set; get; }

        public ResponseUMF()
        {
          

        }
        
        protected virtual void InitGroups()
        {
 
        }




    }
}
