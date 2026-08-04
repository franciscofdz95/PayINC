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

//
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;

public partial class wucTransactionPreset : System.Web.UI.UserControl
{
    override protected void OnInit(EventArgs e)
    {
        WucCustomers1.GridRowCommand += new wucCustomers.GridRowCommandHandler(GridRowCommand);
        base.OnInit(e);
    }

    private void GridRowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string uid = str[0];

        MerchantFacade facade = new MerchantFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        prms.Add("@UID", uid);
        Customer cust = facade.GetCustomer(prms);
        FormBinding.BindObjectToControls(cust, pnlDetails);
        AccountNumber.Text = cust.AccountNumberMask;
        Email.Text = cust.BillingEmail;        
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    public void SetPresetPanel()
    {
        imgAmountInfo.Visible = false;
        imgAmountRequired.Visible = false;
        //lblAmountInfo.Visible = false;
        Amount.Visible = false;
        lblAmount.Visible = false;
        valAmountReq.Enabled = false;
        valAmountValid.Enabled = false;
        imgNextProcessDateInfo.Visible = false;
        imgNextProcessDateRequired.Visible = false;
        NextProcessDate.Visible = false;
        lblNextProcessDate.Visible = false;
        imgNextProcessDate.Visible = false;
        valProcessDateReq.Enabled = false;
        valProcessDateValid.Enabled = false;
        lblEmail.Visible = false;
        Email.Visible = false;
        imgEmailInfo.Visible = false;
        lblSendEmail.Visible = false;
        SendEmail.Visible = false;
    }

    public void SetRecurringPanel()
    {
        imgNextProcessDateInfo.Visible = false;
        imgNextProcessDateRequired.Visible = false;
        NextProcessDate.Visible = false;
        lblNextProcessDate.Visible = false;
        imgNextProcessDate.Visible = false;
        valProcessDateReq.Enabled = false;
        valProcessDateValid.Enabled = false;

        lblSendEmail.Visible = false;
        SendEmail.Visible = false;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.CustomerID.Text == null || this.CustomerID.Text == string.Empty)
            this.CustomerID.Text = Request[this.CustomerID.UniqueID];

        if (this.CustomerName.Text == null || this.CustomerName.Text == string.Empty)
            this.CustomerName.Text = Request[this.CustomerName.UniqueID];

        if (!this.IsPostBack)
        {
            WucCustomers1.SetDataSource(new Hashtable(), 10);

            NextProcessDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
        }
    }

    public string ValidateData()
    {
        string error = string.Empty;
        if (NextProcessDate.Text != string.Empty)
        {
            if (valProcessDateReq.Enabled && Convert.ToDateTime(NextProcessDate.Text) < DateTime.Today)
                error += "Process Date must be a present date. <br>";
        }
        return error;
    }

    protected void btnLookupCustomer_Click(object sender, EventArgs e)
    {
        WebDialogWindow1.Modal = true;
        WebDialogWindow1.InitialLocation = Infragistics.Web.UI.LayoutControls.DialogWindowPosition.Centered;
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
    }
   
}
