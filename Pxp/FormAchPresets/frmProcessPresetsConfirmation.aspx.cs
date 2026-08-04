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

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class frmProcessPresetsConfirmation : frmBaseDataEntry
{
	public string ProductName
	{
		get
		{
			if (UserSessions.CurrentPrivateLabel != null && !string.IsNullOrEmpty(UserSessions.CurrentPrivateLabel.PLVTProductName))
				return UserSessions.CurrentPrivateLabel.PLVTProductName;

			return "Payment XP";
		}
	}

    protected void Page_Load(object sender, EventArgs e)
    {    
        if (!this.IsPostBack)
        {
            this.LoadPayments();
        }

		wdwMessage.Header.CaptionText = ProductName;
    }

    private void LoadPayments()
    {
        grd.DataBind();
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
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        throw new Exception("The method or operation is not implemented.");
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

    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        Hashtable prms = new Hashtable();

        prms.Add("@AchID", UserSessions.CurrentMerchant.AchID);
        prms.Add("@AddedBy", UserSessions.CurrentUser.UserID);

        AchTransactionFacade facade = new AchTransactionFacade();
        facade.ProcessWallet(prms);

        wdwMessage.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
    }

    private void Back()
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = string.Empty;
        else
        {
            url = "~/frmError.aspx";

            if (Session["frmProcessPresetsConfirmation_PostBackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmProcessPresetsConfirmation_PostBackURL"].ToString());
                string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                if (SessionValue == QSValue)
                    url = Request.QueryString["PostBackURL"].ToString();                    
            }
        }

        if (!url.Equals(string.Empty))
            Response.Redirect(url);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        this.Back();
    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        this.Back();
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        e.InputParameters[0] = prms;
    }
}
