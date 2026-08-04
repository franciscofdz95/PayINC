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

public partial class frmCCCapture : frmBaseDataEntry
{
    public string PPAction
    {
        get
        {
            if (ViewState["PPAction"] == null)
            {
                return "";
            }
            else
            {
                return (string)ViewState["PPAction"];
            }
        }
        set { ViewState["PPAction"] = value; }
    }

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

            if (Session["frmCapture_PostBackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmCapture_PostBackURL"].ToString());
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

    protected void btnCapture_Click(object sender, EventArgs e)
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
        this.PPAction = CommonUtility.Util.if_s(Request.QueryString["PPAction"], "capture");

        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
        CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(ID));
        
        FormBinding.BindObjectToControls(trans, pnlDetails);
        txtOriginalAmount.Text = trans.Amount.ToString("#,##0.00");
       
        Amount.Text = trans.Amount.ToString("#,##0.00");
        
        switch (trans.TransTypeID)
        {
            case TransTypeID.PayPalOrder:

                if (this.PPAction == "auth")
                {
                    this.Page.Title = "PayPal Auth";
                    btnBack.Text = "Cancel Auth";
                    btnCapture.Text = "Authorize Order";
                }
                else if (this.PPAction == "capture")
                {
                    this.Page.Title = "PayPal Capture";
                    btnBack.Text = "Cancel Capture";
                    btnCapture.Text = "Capture";
                }

                lblPaymentType.Text = "PayPal";
                pnlPayPal.Visible = true;
                pnlCC.Visible = false;

                break;

            case TransTypeID.PayPalAuth:
                this.Page.Title = "PayPal Capture";
                lblPaymentType.Text = "PayPal";
                pnlPayPal.Visible = true;
                pnlCC.Visible = false;
                break;

            default:
                this.Page.Title = "Credit Card Capture";
                lblPaymentType.Text = "Credit Card";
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

        if (Page.IsValid)
        {

            try
            {
                CreditCardTransaction trans = (CreditCardTransaction)this.CurrentObject;
                FormBinding.BindControlsToObject(trans, pnlDetails);

                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();

                trans.SourceApp = "VT";

                switch (trans.TransTypeID)
                {
                    case TransTypeID.CCAuthorize:
                        trans.TransTypeID = TransTypeID.CCSettle;
                        break;
                    case TransTypeID.PayPalAuth:
                        trans.TransTypeID = TransTypeID.PayPalCapture;
                        break;
                    case TransTypeID.PayPalOrder:
                        if (PPAction == "auth")
                        {
                            trans.SourceApp = "order";
                            trans.TransTypeID = TransTypeID.PayPalAuth;
                        }
                        else if (PPAction == "capture")
                        {
                            trans.TransTypeID = TransTypeID.PayPalCapture;
                        }

                        break;
                }

                trans.EntryMode = Constant.ENTRYMODE_MANUAL;
                trans.MerchantID = UserSessions.CurrentMerchant.ID;
                trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
                trans.UserCreated = UserSessions.CurrentUser.UserName;

                string clientIp = CommonUtility.WebUtil.GetTrueClientIP(this.Request);
                trans.MerchantIP = clientIp;

                trans.Merchant = UserSessions.CurrentMerchant;
                ResponseCC response = facade.AddTransaction(trans);
                // Fady Massoud 03-09-2021
                // Bug PXP-16550 - Capture Display wrong message if transaction is failed
                if (response.TransactionID == "" || response.TransactionID == "0" || response.StatusID != Constant.RESULT_SUCCESS)
                {
                    lblError.Text = "ERROR: " + response.ResponseMessage;
                    CommonUtility.Email.SendEmail("PaymentXP Error - Post Capture", response.ToString(), Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);
                    ret = false;
                }
                else
                {
                    WucMessage1.AddMessageStatus(string.Format("Success. Transaction {0} was successfully captured", trans.TransID.ToString()));

                    if (!string.IsNullOrWhiteSpace(Request["PostBackURL"]))
                    {
                        //PXP-7487 RThakur
                        Back();
                    }
                    else
                        redir = WebUtil.GetBaseUrl() + "FormReports/frmTransactionDetail.aspx";

                    ret = true;
                }
            }
            catch (Exception exc)
            {
                ret = false;
            }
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

        if (this.PPAction == "capture")
        {
            if (Convert.ToDecimal(Amount.Text) < Convert.ToDecimal(0.01) || Convert.ToDecimal(Amount.Text) > 99999)
                error += "Capture Amount must be between 0.01 and 99,999.00<br>";
        }
        else
        {
            if (Convert.ToDecimal(Amount.Text) < Convert.ToDecimal(0.01) || Convert.ToDecimal(Amount.Text) > 99999)
                error += "Credit Amount must be between 0.01 and 99,999.00 <br>";

            if (Convert.ToDecimal(Amount.Text) > Convert.ToDecimal(txtOriginalAmount.Text))
                error += "Credit Amount cannot exceed original sale amount. <br>";
        }

        if (CommonUtility.Validation.IsValidUSAmountFormat(Amount.Text.Replace(",", "")) == false)
        {
            error += "Amount must be 2 decimal places. <br >";
        }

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

    protected string GetCapturePostBack()
    {
        return Page.ClientScript.GetPostBackEventReference(btnCapture, string.Empty);
    }
}
