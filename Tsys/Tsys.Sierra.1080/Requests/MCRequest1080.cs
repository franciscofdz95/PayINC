using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;
using Tsys.Sierra1080.Groups.GroupIII;
using Tsys.Sierra1080.Merchant;
using Tsys.Sierra1080.Transaction;

namespace Tsys.Sierra1080.Requests
{
    public class MCRequest1080 : Request1080
    {
        public MCRequest1080(ITASMerchant merchant, ITASTransaction trans)
        {
            this._Merchant = merchant;
            this._Transaction = trans;

            this.InitG1Fields();
            this.InitG3Fields();
        }

        protected override void InitG3Fields()
        {
            base.InitG3Fields();

            //add G3 fields required for MC transactions

            //for ecomm, add G3v019 UCAF collection indicator
            //Removed this per Gen2Scripts version 4.2
            //MasterCard - Do not send G3v019 unless it’s a true UCAF transaction. 
            //if(this._Merchant.MerchantType == MerchantType.Ecommerce)
            //{
            //    //this.SetGroup3Field(new G3v019(UCAFIndicator.NotSupported, ""));
            //}

            if (this._Transaction.TransCode == TransactionCode.CardNotPresent
              || this._Transaction.TransCode == TransactionCode.Purchase)
            {
                //if this is an l2/l3 trans, then add g3v001
                if (this._Transaction.IsCommercialCard)
                {
                    this.SetGroup3Field(new G3v001());
                }
            }

            if (this._Transaction.TransCode == TransactionCode.OnlineAuthReversal)
            {
                this.SetGroup3Field(new G3v033(ReversalCode.CNPSuspectFraud));
            }

            //All MC transactions. We pass Undefined Auth always.
            this.SetGroup3Field(new G3v067("U"));
        }
    }
}
