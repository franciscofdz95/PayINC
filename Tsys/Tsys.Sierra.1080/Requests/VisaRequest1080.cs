using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Merchant;
using Tsys.Sierra1080.Groups.GroupIII;
using Tsys.Sierra1080.Transaction;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Requests
{
    public class VisaRequest1080 : Request1080
    {
        public VisaRequest1080(ITASMerchant merchant, ITASTransaction trans)
        {
            this._Merchant = merchant;
            this._Transaction = trans;

            this.InitG1Fields();
            this.InitG3Fields();
        }

        protected override void InitG3Fields()
        {
            base.InitG3Fields();

            //add G3 fields required for Visa transactions
            if (!(this._Transaction.TransCode == Fields.TransactionCode.OnlineAuthReversal))
            {
                //g3v034 - card product code support
                this.SetGroup3Field(new G3v034());

                //g3v061 - Spend qualified indicator: This group should be sent on all Visa transactions.
                this.SetGroup3Field(new G3v061());
            }

            if (this._Transaction.TransCode == TransactionCode.CardNotPresent
              || this._Transaction.TransCode == TransactionCode.Purchase)
            {
                //if this is an l2/l3 trans, then add g3v001
                if (this._Transaction.IsCommercialCard)
                {
                    this.SetGroup3Field(new G3v001());
                }
            }

            if(this._Merchant.MerchantType == MerchantType.Ecommerce && this._Transaction.TransCode != Fields.TransactionCode.OnlineAuthReversal)
            {
                //for ecomm, we need to send G3v017 for certification purposes.
                //but i have no idea what a visa xid and cavv is, so maybe we can
                //just send speced filled values? need to confirm with tsys 
                //certification analyst
                // Commented this Out per Gen 2 scripts version 4.2 
                //(Do not send G3v017 if it's not a true 3D secure transaction. )
                //this.SetGroup3Field(new G3v017("A".PadLeft(40, 'A'), "A".PadLeft(40, 'A')));
            }
        }
    }
}
