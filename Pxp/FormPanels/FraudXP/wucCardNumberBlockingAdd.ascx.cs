using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

namespace pxp.FormPanels.FraudXP
{

 
    public partial class wucCardNumberBlockingAdd :wucBaseDataEntry
    {
        private long TransactionID
        {
            get
            {
                if (ViewState["TransactionID"] == null)
                    return 0;
                else
                    return (long)ViewState["TransactionID"];
            }
            set { ViewState["TransactionID"] = value; }
        }

        public delegate void RefreshGridHandler();
        public event RefreshGridHandler RefreshGridCommand;

        public bool IsWhiteList
        {
            get
            {
                if (ViewState["IsWhiteList"] == null)
                    return false;
                else
                    return Convert.ToBoolean(ViewState["IsWhiteList"]);
            }
            set { ViewState["IsWhiteList"] = value; }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LookupHandler.FraudReasons(ReasonID);
            }
        }

        public void SetFraudReason(bool whiteList)
        {
            this.ReasonID.Items.Clear();
            LookupHandler.FraudReasons(ReasonID, IsWhiteList);
        }

        protected void TransID_TextChanged(object sender, EventArgs e)
        {
            long transId;
            this.TransactionID = 0;

            if (long.TryParse(TransID.Text.Trim(), out transId))
            {
                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, transId);

                if (trans != null)
                {
                    CardNumber.Text = trans.CardNumberMask;
                    this.TransactionID = trans.TransID;
                }
                else
                {
                    lblError.Text = "Transaction ID does not exist.";
                }
            }
            else
            {
                lblError.Text = "Please enter a valid Transaction ID.";
            }
        }

        protected void btnAddCardNo_Click(object sender, EventArgs e)
        {
            CreditCardTransaction trans = new CreditCardTransaction();

            if (!trans.ValidateCardNumber(CardNumber.Text))
            {
                //this card is invalid because the user didn't enter in a valid trans id
                //or deleted it from the trans id text box
                

                if (this.TransactionID == 0)
                {
                    long transId;

                    if (!long.TryParse(this.TransID.Text, out transId))
                    {
                        lblError.Text = "Please enter a valid card number.";
                        return;
                    }

                    this.TransactionID = transId;
                }
                
                //so we have a retrievable trans id. lets retrieve it because we're 
                //going to have to anyway and check to see if the card number mask is 
                //the same. if it isn't then we know the user changed the card number
                //and because he did, we gotta make him pay
                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, this.TransactionID);

                if (!CardNumber.Text.Trim().Equals(trans.CardNumberMask))
                {
                    lblError.Text = "Please enter a valid card number.";
                    return;
                }
            }
            
            try
            {
                CreditCardBlock block = new CreditCardBlock();

                block.MerchantID = UserSessions.CurrentMerchant.ID;
                block.UserUpdated = UserSessions.CurrentUser.UserName;

                if (this.TransactionID > 0)
                {
                    block.CardNumber = trans.CardNumber;
                }
                else
                {
                    block.CardNumber = CardNumber.Text.Trim();
                }

                block.IsWhiteList = this.IsWhiteList;
                block.ReasonID = ReasonID.SelectedValue;
                block.ReasonDesc = ReasonDesc.Text;

                int rows = DataAccess.DataRiskDao.InsertCardNumberBlock(block);

                if (rows == -1)
                {
                    lblError.Text = "Could not add Credit Card. Please make sure it is not a duplicate card.";
                    return;
                }
                
            }
            catch 
            {
                //suppress exception
            }

            this.RefreshGridCommand();
                
        }

        public override void FormShow(string ID)
        {
            throw new NotImplementedException();
        }


        public void FormShow(string TransactionID, string CardNumberMask)
        {
            TransID.Text = TransactionID;
            CardNumber.Text = CardNumberMask;
        }
        public override void FormClear()
        {
            CardNumber.Text = string.Empty;
            ReasonID.SelectedIndex = -1;
            ReasonDesc.Text = string.Empty;
            TransID.Text = string.Empty;
            
        }

        public override bool FormSave()
        {
            throw new NotImplementedException();
        }

        public override void FormNew()
        {
            throw new NotImplementedException();
        }

        public override bool FormDelete()
        {
            throw new NotImplementedException();
        }

        public override bool FormDataCheck()
        {
            throw new NotImplementedException();
        }

        public override void FormCancel()
        {
            throw new NotImplementedException();
        }

        public override void ToggleButtons()
        {
            throw new NotImplementedException();
        }
    }
}