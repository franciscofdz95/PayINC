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
using System.Globalization;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;

public partial class frmRefundReversal : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!this.IsPostBack)
        {
            this.FormShow(Request.QueryString["TransID"]);
            this.SetRequiredFields();
        }
    }

    public void SetRequiredFields()
    {
        ReferenceNumberRequiredVal.Enabled = UserSessions.CurrentMerchant.RequiredReferenceNo;
        ReferenceNumberReqImg.Visible = UserSessions.CurrentMerchant.RequiredReferenceNo;

        pnlReferenceNumber.Visible = UserSessions.CurrentMerchant.DisplayReferenceNo;

        MerchantApp app = UserSessions.CurrentMerchant;
        Type objType = app.GetType();

        /* mdf */
        for (int i = 1; i < 21; i++)
        {
            System.Reflection.PropertyInfo req = objType.GetProperty("RequiredMDF" + i.ToString());
            bool breq = Convert.ToBoolean(req.GetValue(app, null));
            RequiredFieldValidator val = (RequiredFieldValidator)pnlDetails.FindControl("CustomInfo" + i.ToString() + "RequiredVal");
            val.Enabled = breq;


            Image img = (Image)pnlDetails.FindControl("CustomInfo" + i.ToString() + "ReqImg");
            img.Visible = breq;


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
                val.ErrorMessage = "Please enter " + str;
            }
        }

    }

    private void Back()
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = string.Empty;
        else
        {
            url = "~/frmError.aspx";

            if (Session["frmRefundReversal_PostBackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmRefundReversal_PostBackURL"].ToString());
                string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                if (SessionValue == QSValue)
                    url = Request.QueryString["PostBackURL"].ToString();
            }
        }

        if (!url.Equals(string.Empty))
            Response.Redirect(url);

    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        this.Back();
    }

    protected void btnAddRecurring_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormTransaction/frmAchRecurringPost.aspx?TransID=" + TransID.Text.ToString());
    }

    protected void btnRefundReversal_Click(object sender, EventArgs e)
    {
        if (this.FormDataCheck())
            this.FormSave();
    }

    public override Label ErrorDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Label RecordDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel DetailPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel NavigationPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override void FormShow(string ID)
    {
        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
        CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(ID));


        FormBinding.BindObjectToControls(trans, pnlDetails);
        txtOriginalAmount.Text = trans.Amount.ToString("#,##0.00");
        //Amount.Text = trans.Amount.ToString("#,##0.00");

        TotalCreditAmount.Text = trans.TotalCreditAmount.ToString("#,##0.00");

        TotalCreditAmount.Text = Convert.ToDecimal(trans.Amount - trans.TotalCreditAmount).ToString("#,##0.00");
        Amount.Text = trans.TotalCreditAmount.ToString("#,##0.00");

        //lnkReceipt.NavigateUrl = "../FormTransaction/frmAchReceipt.aspx?TransID=" + trans.TransID.ToString();

        switch (trans.TransTypeID)
        {
            //case TransTypeID.PayPalSale:
            //case TransTypeID.PayPalAuth:
            //    this.Page.Title = "PayPal Refund";
            //    lblPaymentType.Text = "PayPal";
            //    pnlPayPal.Visible = true;
            //    pnlCC.Visible = false;
            //    break;
            default:
                this.Page.Title = "Void Credit Card Refund";
              //  lblPaymentType.Text = "Credit Card";
                pnlPayPal.Visible = false;
                pnlCC.Visible = true;
                break;
        }

        this.CurrentObject = trans;

    }

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        string redir = "";

        bool ret = false;

        try
        {
            CreditCardTransaction trans = (CreditCardTransaction)this.CurrentObject;
            FormBinding.BindControlsToObject(trans, pnlDetails);

            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

            //if (trans.TransTypeID == TransTypeID.PayPalAuth || trans.TransTypeID == TransTypeID.PayPalSale)
            //{
            //    trans.TransTypeID = TransTypeID.pa;
            //}
            //else
            //{
                trans.TransTypeID = TransTypeID.CCCreditReversal;
            //}

            trans.EntryMode = Constant.ENTRYMODE_MANUAL;
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.UserCreated = UserSessions.CurrentUser.UserName;
            trans.SourceApp = "VT";
            trans.Merchant = UserSessions.CurrentMerchant;

            string clientIp = CommonUtility.WebUtil.GetTrueClientIP(this.Request);
            trans.MerchantIP = clientIp;

            ResponseCC response = facade.AddTransaction(trans);

            //FormHandler.EmailCustomer(trans.TransID, trans.Amount, "Credit Card", trans.ReferenceNumber, trans.Description, trans.Email);
            //Response.Redirect("~/FormTransaction/frmResponse.aspx?Type=CC&TransID=" + trans.TransID.ToString());


            if (response.TransactionID == "" || response.TransactionID == "0" || response.StatusID != 0)
            {
                lblError.Text = "ERROR: " +  response.ResponseMessage;
                CommonUtility.Email.SendEmail("PaymentXP Error - Post Credit Reversal CC", response.ToString(), Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);
                ret = false;
            }
            else
            {
                WucMessage1.AddMessageSuccess(string.Format("Success. Credit Card Transaction {0} Credit was successfully voided", trans.TransID.ToString()));

                if (!string.IsNullOrEmpty(Request["PostBackURL"]))
                {
                    if (Session["frmRefundReversal_PostBackURL"] != null && Session["frmRefundReversal_PostBackURL"].ToString() == Request.QueryString["PostBackURL"].ToString())
                        redir = Request.QueryString["PostBackURL"].ToString();
                    else
                        redir = "~/frmError.aspx";
                }
                else
                    redir = WebUtil.GetBaseUrl() + "FormTransaction/frmTransactionDetail.aspx";


                ret = true;
            }

            //return true;
        }
        catch (Exception exc)
        {
            ret = false;
            //throw exc;
        }

        if (redir != "" && ret == true)
        {
            Response.Redirect(redir);
        }

        return ret;
    }

    public override void FormNew()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        string error = string.Empty;

        //if (Convert.ToDecimal(Amount.Text) > Convert.ToDecimal(txtOriginalAmount.Text))
        //    error += "Credit Amount cannot exceed original sale amount. <br>";

        if (Convert.ToDecimal(Amount.Text) < Convert.ToDecimal(0.01) || Convert.ToDecimal(Amount.Text) > 99999)
            error += "Credit Amount must be between 0.01 and 99,999.00<br>";

        if (Convert.ToDecimal(TotalCreditAmount.Text) + Convert.ToDecimal(Amount.Text) > Convert.ToDecimal(txtOriginalAmount.Text))
            error += "Credit Amount cannot exceed original sale amount. <br>";


        if (error == string.Empty)
        {
            return true;
        }
        else
        {
            lblError.Text = error;
            return false;
        }
    }

    public override void FormCancel()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void ToggleButtons()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    protected string GetRefundReversalPostBack()
    {
        return Page.ClientScript.GetPostBackEventReference(btnRefundReversal, string.Empty);
    }

}
