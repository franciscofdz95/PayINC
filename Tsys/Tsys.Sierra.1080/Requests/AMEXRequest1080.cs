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
    public class AMEXRequest1080 : Request1080
    {
        public AMEXRequest1080(ITASMerchant merchant, ITASTransaction trans)
        {
            this._Merchant = merchant;
            this._Transaction = trans;

            this.InitG1Fields();
            if (this._Transaction.CardType == CardType.CT_307_AMEX_03_15)
                this.InitG3Fields(this._Transaction.CardType);
            else
                this.InitG3Fields();
        }

        protected override void InitG3Fields()
        {
            base.InitG3Fields();
            SetCommonG3Fields();
        }

        protected override void InitG3Fields(CardType cardType)
        {
            base.InitG3Fields(cardType);
            SetCommonG3Fields();
        }

        private void SetCommonG3Fields()
        {
            //add G3 fields required for Amex transactions
            this.SetGroup3Field(new G3v028());
            this.SetGroup3Field(new G3v048());

            //if there's avs data then send the following G3 fields
            if (!string.IsNullOrEmpty(this._Transaction.BillingPostalCode))
            {
                //at the minimum we need the billing postal code
                this.SetGroup3Field(new G3v029(this._Transaction.BillingPostalCode, this._Transaction.BillingAddress));
            }

        }
    }
}
