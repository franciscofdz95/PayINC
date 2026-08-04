using Paysafe.RapidConnect.Auth;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth
{
    public class MCRequestUMF: RequestUMF
    {
        public MCRequestUMF()
        {
 
        }

        public MCRequestUMF(IUMFMerchant Merchant, IUMFTransaction Trans)
            : base(Merchant, Trans)
        {
            this.InitGroups();
        }

        protected override void InitGroups()
        {
            base.InitGroups();
            base.mcGrpField = new MCGrp(this._Merchant, this._Transaction);

            switch (_Transaction.PaymentType)
            {
                case PymtTypeType.Credit:
                    switch (_Transaction.TransTypeID)
                    {
                        case TransactionType.Void:
                            SetCreditVoidGroups();
                            break;
                        case TransactionType.Authorization:
                            SetCreditSaleGroups();
                            break;
                    }
                    break;
                case PymtTypeType.PLDebit:
                    //SetPinLessDebitGroups();
                    break;
                default:
                    SetCreditSaleGroups();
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
            this.creditReq.Item = this.mcGrpField;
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
            this.voidToReversalReq.Item = this.mcGrpField;

            this.gmfMsgVar.Item = this.voidToReversalReq;
        }
    }
}
