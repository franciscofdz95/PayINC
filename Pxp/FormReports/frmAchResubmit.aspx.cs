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
public partial class frmAchResubmit : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {   
        this.Form.DefaultButton = btnRefund.UniqueID;
        if (!this.IsPostBack)
        {
            this.FormShow(Request.QueryString["TransID"]);
        }
    }

    private void Back()
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = "~/FormReports/frmReturnList.aspx";
        else
        {
            url = "~/frmError.aspx";

            if (Session["frmAchResubmit_PostBackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmAchResubmit_PostBackURL"].ToString());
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

        this.CurrentObject = trans;
        //lnkReceipt.NavigateUrl = "../FormTransaction/frmAchReceipt.aspx?TransID=" + trans.TransID.ToString();

        if (Convert.ToInt32(trans.TransTypeID).ToString().Substring(0, 1) == "2")
            cboBankAccountType.SelectedIndex = 0; //checking
        else
            cboBankAccountType.SelectedIndex = 1; //savings


        if (Convert.ToInt32(trans.TransTypeID).ToString().Substring(1,1) == "2")
            lblPaymentType.Text = "Credit";
        else
            lblPaymentType.Text = "Sale";
    }

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        try
        {
            AchTransaction trans = (AchTransaction)this.CurrentObject;
            FormBinding.BindControlsToObject(trans, pnlDetails);

            AchTransactionFacade facade = new AchTransactionFacade();

            if (lblPaymentType.Text == "Sale")
                trans.TransactionType = TransactionType.Sale;
            else
                trans.TransactionType = TransactionType.Refund;

            if (cboBankAccountType.SelectedIndex == 0)
                trans.BankAccountType = BankAccountType.Checking;
            else
                trans.BankAccountType = BankAccountType.Saving;

            trans.OriginID = 16;
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.UserCreated = UserSessions.CurrentUser.UserName;

            if (facade.AddTransactionResubmit(trans))
            {
                string url = string.Empty;
                if (Request["PostBackURL"] != null)
                {
                    if (Session["frmAchResubmit_PostBackURL"] != null && Session["frmAchResubmit_PostBackURL"].ToString() == Request.QueryString["PostBackURL"].ToString())
                        url = Request.QueryString["PostBackURL"].ToString();
                    else
                        url = "~/frmError.aspx";
                }

                //FormHandler.EmailCustomer(trans.TransID, trans.Amount, "ACH", trans.ReferenceNumber, trans.Description,trans.Email);
                Response.Redirect("~/FormTransaction/frmResponse.aspx?Type=ACH&TransID=" + trans.TransID.ToString());
            }

            return true;
        }
        catch (Exception exc)
        {
            return false;
            throw exc;
        }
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
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormCancel()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void ToggleButtons()
    {
        throw new Exception("The method or operation is not implemented.");
    }
    protected void btnRefund_Click(object sender, EventArgs e)
    {
        this.FormSave();
    }
}
