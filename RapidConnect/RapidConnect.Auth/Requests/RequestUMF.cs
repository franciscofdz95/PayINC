using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Paysafe.RapidConnect.Auth.Transaction;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Utility;
using System.IO;
using System.Xml.Serialization;
using System.Xml;


namespace Paysafe.RapidConnect.Auth
{
    public abstract class RequestUMF
    {
        public GMFMessageVariants gmfMsgVar = new GMFMessageVariants();

        public CreditRequestDetails creditReq = new CreditRequestDetails();

        public AdminRequestDetails adminReq = new AdminRequestDetails();

        public VoidTOReversalRequestDetails voidToReversalReq = new VoidTOReversalRequestDetails();
        
        public PinlessDebitRequestDetails pinlessdebitReq = new PinlessDebitRequestDetails();

        public IUMFMerchant _Merchant;

        public IUMFTransaction _Transaction;

        public CommonGrp commonGrpField;

        public BillPayGrp billPayGrpField;

        public AltMerchNameAndAddrGrp altMerchNameAndAddrGrpField;

        public CardGrp cardGrpField;

        public PINGrp pINGrpField;

        public AddtlAmtGrp[] addtlAmtGrpField;

        public TAGrp tAGrpField;

        public SecrTxnGrp secrTxnGrpField;

        public VisaGrp visaGrpField;

        public DebitGrp debitGrpField;

        public OrigAuthGrp origAuthGrpField;

        public EcommGrp ecommGrpField;

        public MCGrp mcGrpField;

        public AmexGrp amexGrpField;

        public DSGrp dsGrpField;

        public CustInfoGrp custInfoGrpField;

        public OrderGrp orderGrpField;



        public RequestUMF()
        {

        }

        public RequestUMF(IUMFMerchant merchant, IUMFTransaction trans)
        {
            this._Merchant = merchant;
            this._Transaction = trans;

            this.gmfMsgVar = new GMFMessageVariants();

            SetPaymentTypeGroups(merchant, trans);

            this.InitGroups(merchant, trans);
        }
        
        protected virtual void InitGroups()
        {
 
        }

        protected virtual void InitGroups(IUMFMerchant Merchant, IUMFTransaction Trans)
        {
            this.commonGrpField = new CommonGrp(Merchant,Trans);
            this.cardGrpField = new CardGrp(Merchant, Trans);
            this.custInfoGrpField = new CustInfoGrp(Merchant, Trans);
            this.ecommGrpField = new EcommGrp(Merchant, Trans);
            this.altMerchNameAndAddrGrpField = new AltMerchNameAndAddrGrp(Merchant, Trans);         
            this.addtlAmtGrpField = new AddtlAmtGrp[1];
            this.addtlAmtGrpField[0] = new AddtlAmtGrp(Merchant, Trans);
            
            this.origAuthGrpField = new OrigAuthGrp(Merchant, Trans);
            this.billPayGrpField = new BillPayGrp(Trans);
            this.debitGrpField = new DebitGrp(Merchant, Trans);
            this.orderGrpField = new OrderGrp(Merchant, Trans);
        }

        private void SetPaymentTypeGroups(IUMFMerchant Merchant, IUMFTransaction Trans)
        {
            switch (Trans.PaymentType)
            {
                case PymtTypeType.Credit:
                    switch (Trans.TransTypeID)
                    {
                        case TransactionType.Authorization:
                            this.creditReq = new CreditRequestDetails();
                            break;
                        case TransactionType.Void:
                            this.voidToReversalReq = new VoidTOReversalRequestDetails();
                            break;
        }
                    break;
                case PymtTypeType.PLDebit:
                    switch (Trans.TransTypeID)
                    {
                        case TransactionType.Authorization:
                            this.pinlessdebitReq = new PinlessDebitRequestDetails();
                            break;
                        case TransactionType.Void:
                            this.voidToReversalReq = new VoidTOReversalRequestDetails();
                            break;
                    }
                    break;
                default:
                    switch (Trans.TransTypeID)
                    {
                        case TransactionType.Authorization:
                            this.creditReq = new CreditRequestDetails();
                            break;
                        case TransactionType.Void:
                            this.voidToReversalReq = new VoidTOReversalRequestDetails();
                            break;
                    }
                    break;
            }

        }

        private void SetMerchantTypeGroup(IUMFMerchant Merchant, IUMFTransaction Trans)
        {
            switch(Merchant.MerchantType)
            {
                case MerchantType.Ecommerce:
                    this.ecommGrpField = new EcommGrp(Merchant, Trans);
                    break;
            }
        }

        /* The method will convert the GMF transaction object into an XML string */
        public String GetXMLData()
        {
            string xmlString = null;
            MemoryStream memoryStream = new MemoryStream();
            XmlSerializer xs = new XmlSerializer(this.gmfMsgVar.GetType());
            XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, System.Text.Encoding.UTF8);
            xs.Serialize(xmlTextWriter, this.gmfMsgVar);
            memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
            System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
            xmlString = encoding.GetString(memoryStream.ToArray());
            xmlString = xmlString.Substring(1, xmlString.Length - 1);

            return RCValidator.CleanEmptyTags(xmlString);
        }

        
        public string GetClientRef()
        {
            string clientRef = string.Empty;

            clientRef = this.commonGrpField.STAN + "|" + this.commonGrpField.TPPID;
            clientRef = "00" + clientRef;

            return clientRef;
        }

    }
}
