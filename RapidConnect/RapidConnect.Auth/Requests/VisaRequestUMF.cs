using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth
{
    public class VisaRequestUMF : RequestUMF
    {

        public VisaRequestUMF()
        {
 
        }

        public VisaRequestUMF(IUMFMerchant Merchant, IUMFTransaction Trans): base(Merchant,Trans)
        {
            this.InitGroups();
         
        }

        protected override void InitGroups()
        {
            base.InitGroups();
            base.visaGrpField = new VisaGrp(this._Merchant,this._Transaction);
            
            switch(_Transaction.PaymentType)
            {
                case PymtTypeType.Credit:
                    {
                        switch (_Transaction.TransTypeID)
                        {
                            case TransactionType.Void:
                                SetCreditVoidGroups();
                                break;
                            case TransactionType.Authorization:
                    SetCreditSaleGroups();
                    break;
                        }
                    }
                    break;
                case PymtTypeType.PLDebit:
                    {
                        switch (_Transaction.TransTypeID)
                        {
                            case TransactionType.Void:
                                SetCreditVoidGroups();
                                break;
                            case TransactionType.Authorization:
                                SetPinLessDebitGroups();
                                break;
                        }
                    }
                    break;
            }
        }

        private void SetCreditSaleGroups()
        {
            this.creditReq.CommonGrp = this.commonGrpField;
            this.creditReq.CardGrp = this.cardGrpField;
            this.creditReq.AddtlAmtGrp = this.addtlAmtGrpField;
            this.creditReq.EcommGrp = this.ecommGrpField;
            this.creditReq.AltMerchNameAndAddrGrp = this.altMerchNameAndAddrGrpField;
            this.creditReq.CustInfoGrp = this.custInfoGrpField;
            this.creditReq.Item = this.visaGrpField;
            this.creditReq.BillPayGrp = this.billPayGrpField;
            
            this.gmfMsgVar.Item = this.creditReq;
        }
        
        private void SetCreditVoidGroups()
        {
            this.voidToReversalReq.CommonGrp = this.commonGrpField;
            this.voidToReversalReq.CardGrp = this.cardGrpField;
            this.voidToReversalReq.AddtlAmtGrp = this.addtlAmtGrpField;
            this.voidToReversalReq.EcommGrp = this.ecommGrpField;
            this.voidToReversalReq.AltMerchNameAndAddrGrp = this.altMerchNameAndAddrGrpField;
            this.voidToReversalReq.OrigAuthGrp = this.origAuthGrpField;

            this.voidToReversalReq.Item = this.visaGrpField;

            this.gmfMsgVar.Item = this.voidToReversalReq;
        }

        private void SetPinLessDebitGroups()
        {
            this.pinlessdebitReq.CommonGrp = this.commonGrpField;
            this.pinlessdebitReq.BillPayGrp = this.billPayGrpField;
            this.pinlessdebitReq.AltMerchNameAndAddrGrp = this.altMerchNameAndAddrGrpField;
            this.pinlessdebitReq.CardGrp = this.cardGrpField;
            this.pinlessdebitReq.EcommGrp = this.ecommGrpField;
            //this.pinlessdebitReq.DebitGrp = this.debitGrpField;

            this.gmfMsgVar.Item = this.pinlessdebitReq;
        }
        
    }
}
