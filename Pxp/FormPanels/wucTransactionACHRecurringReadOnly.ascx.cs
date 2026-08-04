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

public partial class wucTransactionACHRecurringReadOnly : System.Web.UI.UserControl
{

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

    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        string url = "~/FormTransaction/frmPostRecurring.aspx?TransTypeID=" + this.GetTransTypeID();

        Response.Redirect(url);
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


    private void Back()
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = string.Empty;
        else
        {
            url = "~/frmError.aspx";

            if (Session["frmResponse_PostbackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmResponse_PostbackURL"].ToString());
                string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                if (SessionValue == QSValue)
                    url = Request.QueryString["PostBackURL"].ToString() + "?TransTypeID=" + this.GetTransTypeID();
            }                
        }

        if (!url.Equals(string.Empty))
            Response.Redirect(url);
    }

    protected void lnkNew_Click(object sender, EventArgs e)
    {
        this.Back();
    }

    protected void lnkAddRecurring_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormProfile/frmCustomers.aspx?x=0&CCACH=ACH&RecurID=" + TransID.Text.ToString());
    }
}
