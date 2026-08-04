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
public partial class frmAchRefund : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Form.DefaultButton = btnRefund.UniqueID;
        if (!this.IsPostBack)
        {
            this.FormShow(Request.QueryString["TransID"]);
            SetRequiredFields();
        }

        if (this.txtOriginalAmount.Text.Trim() == string.Empty)
            this.txtOriginalAmount.Text = Request[this.txtOriginalAmount.UniqueID];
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
            url = "~/FormReports/frmTransactionDetail.aspx";
        else
        {
            url = "~/frmError.aspx";

            if (Session["frmAchRefund_PostBackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmAchRefund_PostBackURL"].ToString());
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
        //UserSessions.SelectedNode = "Post Recurring ACH";
        Response.Redirect("~/FormTransaction/frmAchRecurringPost.aspx?TransID=" + TransID.Text.ToString());
    }
    protected void btnRefund_Click(object sender, EventArgs e)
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
        AchTransactionFacade facade = new AchTransactionFacade();
        AchTransaction trans = facade.GetAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(ID));

        

        FormBinding.BindObjectToControls(trans, pnlDetails);
        NextProcessDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
        txtOriginalAmount.Text = trans.Amount.ToString("#,##0.00");


        TotalCreditAmount.Text = Convert.ToDecimal(trans.Amount - trans.TotalCreditAmount).ToString("#,##0.00");

        Amount.Text = trans.TotalCreditAmount.ToString("#,##0.00");


        //lnkReceipt.NavigateUrl = "../FormTransaction/frmAchReceipt.aspx?TransID=" + trans.TransID.ToString();

        if (trans.TransTypeID.ToString().Substring(0, 1) == "2")
            lblBankAccountType.Text = "Checking";
        else
            lblBankAccountType.Text = "Savings";

        if (Convert.ToInt32(trans.TransTypeID).ToString().Substring(1, 1) == "2")
            lblPaymentType.Text = "Credit";
        else
            lblPaymentType.Text = "Sale";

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
            AchTransaction trans = (AchTransaction)this.CurrentObject;
            FormBinding.BindControlsToObject(trans, pnlDetails);

            AchTransactionFacade facade = new AchTransactionFacade();

            if (lblPaymentType.Text == "Sale")
                trans.TransactionType = TransactionType.Sale;
            else
                trans.TransactionType = TransactionType.Refund;

            if (lblBankAccountType.Text == "Checking")
                trans.BankAccountType = BankAccountType.Checking;
            else
                trans.BankAccountType = BankAccountType.Saving;

            trans.OriginID = 16;
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.UserCreated = UserSessions.CurrentUser.UserName;
            trans.Merchant = UserSessions.CurrentMerchant;

            bool perform = facade.AddTransactionCredit(trans);

            if (perform && trans.TransactionResponse.TransID != "-1")
            {
                //FormHandler.EmailCustomer(trans.TransID, trans.Amount, "ACH", trans.ReferenceNumber, trans.Description, trans.Email);
                //Response.Redirect("~/FormTransaction/frmResponse.aspx?Type=ACH&TransID=" + trans.TransID.ToString());

                WucMessage1.AddMessageStatus(string.Format("Success. ACH Transaction {0} was successfully refunded", trans.TransID.ToString()));
                if (!string.IsNullOrEmpty(Request["PostBackURL"]))
                {
                    if (Session["frmAchRefund_PostBackURL"] != null && Session["frmAchRefund_PostBackURL"].ToString() == Request["PostBackURL"].ToString())
                        redir = Request["PostBackURL"];
                    else
                        redir = "~/frmError.aspx";
                    
                }
                else
                    redir = WebUtil.GetBaseUrl() + "FormTransaction/frmPostCredit.aspx";

                ret = true;
            }
            else
            {
                lblError.Text = "There was an error refunding this transactions.";
                ret = false;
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

        if (Convert.ToDecimal(Amount.Text) == 0 || Convert.ToDecimal(Amount.Text) > 99999)
            error += "Credit Amount must be between 0.01 and 99,999. <br>";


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
}
