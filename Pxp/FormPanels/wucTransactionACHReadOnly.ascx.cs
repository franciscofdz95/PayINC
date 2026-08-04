using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class wucTransactionACHReadOnly : System.Web.UI.UserControl
{
    public delegate void ActionPerformed();

    public event ActionPerformed TransactionOverridden;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (this.TransID.Text == null || this.TransID.Text == string.Empty)
            this.TransID.Text = Request[this.TransID.UniqueID];

        if (this.TransType.Text == null || this.TransType.Text == string.Empty)
            this.TransType.Text = Request[this.TransType.UniqueID];

        if (this.BankAccountType.Text == null || this.BankAccountType.Text == string.Empty)
            this.BankAccountType.Text = Request[this.BankAccountType.UniqueID];

        if (this.PaymentType.Text == null || this.PaymentType.Text == string.Empty)
            this.PaymentType.Text = Request[this.PaymentType.UniqueID];

        
        this.SetRequiredFields();

        if (TransID.Text != "")
        {
            WucEmail1.TransID = Convert.ToInt64(TransID.Text);
            WucEmail1.Amount = Convert.ToDecimal(Amount.Text.Replace("$", ""));
            WucEmail1.ReferenceNumber = ReferenceNumber.Text;
            WucEmail1.CardType = "ACH";

            WucEmail1.initialize();

            ////email receipt to the user if the Email Receipt check box is enabled
            //if (UserSessions.CurrentUser.EmailReceipt)
            //    WucEmail1.SendEmail(UserSessions.CurrentUser.Email);
        }

        if (string.IsNullOrEmpty(CustomerID.Text))
        {
            // no customer id exists, so its a candidate to add to customer vault.
            lnkAddToCV.Visible = true;
        }
        else
        {
            lnkAddToCV.Visible = false;
        }

        // on default, turn off dummy settle.
        lnkDummySettle.Visible = false;

        if (UserSessions.CurrentMerchant != null)
        {
            // turn on dummy settle for test account
            switch (UserSessions.CurrentMerchant.ID)
            {
                case "10012":
                case "10979":
                    lnkDummySettle.Visible = true;
                    break;
            }
        }

        string ach_transtype_id = this.GetTransTypeID();

        switch (ach_transtype_id)
        {
            case "22": // credit checking
            case "32": // credit savings

                lnkRecurring.Visible = false;

                break;

            default:

                lnkRecurring.Visible = true;
                break;

        }

    }

    public void SetRequiredFields()
    {
        if (UserSessions.CurrentMerchant == null)
            return;

        MerchantApp app = UserSessions.CurrentMerchant;
        Type objType = app.GetType();

        /* mdf */
        for (int i = 1; i < 21; i++)
        {
            System.Reflection.PropertyInfo dsp = objType.GetProperty("DisplayMDF" + i.ToString());
            bool bdsp = Convert.ToBoolean(dsp.GetValue(app, null));
            HtmlTableRow pnl = (HtmlTableRow)pnlDetails.FindControl("pnlCustomInfo" + i.ToString());
            pnl.Visible = bdsp;

            System.Reflection.PropertyInfo prop = objType.GetProperty("NameMDF" + i.ToString());
            string str = (prop.GetValue(app, null) == null) ? string.Empty : prop.GetValue(app, null).ToString();

            if (!string.IsNullOrEmpty(str))
            {
                Label lbl = (Label)pnlDetails.FindControl("lblCustomInfo" + i.ToString());
                lbl.Text = str + ":";
            }
        }
    }

    private string GetTransTypeID()
    {
        string transtype = string.Empty;

        if (BankAccountType.Text.ToUpper() == "CHECKING")
            transtype += "2";
        else
            transtype += "3";

        if (PaymentType.Text.ToUpper() == "SALE")
            transtype += "7";
        else
            transtype += "2";

        return transtype;
    }
    
    protected void lnkNew_Click(object sender, EventArgs e)
    {
        string url = "~/FormTransaction/frmPostSale.aspx?TransTypeID=" + this.GetTransTypeID();

        switch (this.GetTransTypeID())
        {
            case "22":
            case "32":
                if (UserSessions.CurrentMerchant.AllowBlindCredits)
                    url = "~/FormTransaction/frmPostBlindCredit.aspx?TransTypeID=" + this.GetTransTypeID();
                else
                    url = "~/FormTransaction/frmPostSale.aspx?TransTypeID=27";
                break;
        }

        Response.Redirect(url);
    }

    protected void lnkRecurring_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormTransaction/frmPostRecurring.aspx?TransTypeID=" + this.GetTransTypeID() + "&TransID=" + TransID.Text.ToString());
    }

    protected void lnkChargeAgain_Click(object sender, EventArgs e)
    {
        string url = "~/FormTransaction/frmPostSale.aspx?TransTypeID=" + this.GetTransTypeID() + "&TransID=" + TransID.Text;

        switch (this.GetTransTypeID())
        {
            case "22":
            case "32":
                if (UserSessions.CurrentMerchant.AllowBlindCredits)
                    url = "~/FormTransaction/frmPostBlindCredit.aspx?TransTypeID=" + this.GetTransTypeID() + "&TransID=" + TransID.Text;
                else
                    url = "~/FormTransaction/frmPostSale.aspx?TransTypeID=27&TransID=" + TransID.Text;
                break;
        }

        Response.Redirect(url);
    }

    protected void lnkEmail_Click(object sender, EventArgs e)
    {
        WucEmail1.TransID = Convert.ToInt64(TransID.Text);
        WucEmail1.Amount = Convert.ToDecimal(Amount.Text.Replace("$", ""));
        WucEmail1.ReferenceNumber = ReferenceNumber.Text;
        WucEmail1.CardType = "ACH";
    }

    protected void lnkBack_Click(object sender, EventArgs e)
    {
        Back();
    }

    private void Back()
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = "~/FormTransaction/frmPostSale.aspx";
        else
        {
            url = "~/frmError.aspx";

            if (Session["frmResponse_PostbackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmResponse_PostbackURL"].ToString());
                string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                if (SessionValue == QSValue)
                    url = Request.QueryString["PostBackURL"].ToString();
            }
        }

        if (!url.Equals(string.Empty))
            Response.Redirect(url);
    }

    protected void lnkAddToCV_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormProfile/frmCustomers.aspx?x=0&CCACH=ACH&TransID=" + TransID.Text.ToString());
    }

    protected void lnkDummySettle_Click(object sender, EventArgs e)
    {
        DataAccess.DataAchTransactionDao.UpdateDummySettle(UserSessions.CurrentMerchant.ID, Convert.ToInt64(TransID.Text));
    }

    public void FormShow(AchTransaction trans)
    {
        this.trResponseMsg.Visible = UserSessions.CurrentMerchant.ACHGuardOn;
        this.trStatus.Visible = UserSessions.CurrentMerchant.ACHGuardOn;

        FormBinding.BindObjectToControls(trans, pnlDetails);

        Amount.Text = Math.Round(trans.Amount, 2).ToString();
        
        lnkOverride.CommandArgument = trans.TransID.ToString();
        lnkOverride.CommandName = "Override";

        if (Convert.ToInt32(trans.TransTypeID).ToString().Substring(0, 1) == "2")
            BankAccountType.Text = "Checking";
        else
            BankAccountType.Text = "Savings";

        if (Convert.ToInt32(trans.TransTypeID).ToString().Substring(1, 1) == "2")
            PaymentType.Text = "Credit";
        else
            PaymentType.Text = "Sale";

        if(((TextBox)WucEmail1.FindControl("txtEmailAddress")) != null)
            ((TextBox)WucEmail1.FindControl("txtEmailAddress")).Text = "";

        lnkReceipt.NavigateUrl = "~/FormTransaction/frmAchReceipt.aspx?TransID=" + trans.TransID.ToString();

        //when the transaction is declined and AchGuard product is enabled for the merchant, show the Override button.
        string actions = trans.Action;
        lnkOverride.Visible = false;

        if (actions.ToUpper().Contains("O") && (trans.StatusID == 19 && (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.ACHGuardOn))) // override
        {
            lnkOverride.Visible = FormHandler.getPageAccess("~/frmReview.aspx"); //check if user has access to Review Transactions page.
        }
    }

	protected void WucEmail1_EmailSucceeded(object sender, EventArgs e)
	{
		tdConfirmation.Visible = true;
        if (((TextBox)WucEmail1.FindControl("txtEmailAddress")) != null)
            ((TextBox)WucEmail1.FindControl("txtEmailAddress")).Text = "";
	}

    protected void lnkOverride_Click(object sender, EventArgs e)
    {
        //override and approve transactions that are declined
        long transId = Convert.ToInt64(lnkOverride.CommandArgument);

        DataAccess.DataAchTransactionDao.OverrideTransactionStatus(UserSessions.CurrentMerchant.ID, transId, CommonUtility.Util.if_i(UserSessions.CurrentUser.UserID, 0));

        if (this.TransactionOverridden != null)
        {
            TransactionOverridden();
        }
    }

}
