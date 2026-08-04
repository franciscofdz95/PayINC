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

public partial class wucTransactionCCRecurringReadOnly : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.TransID.Text == null || this.TransID.Text == string.Empty)
            this.TransID.Text = Request[this.TransID.UniqueID];

        if (this.CustomerID.Text == null || this.CustomerID.Text == string.Empty)
            this.CustomerID.Text = Request[this.CustomerID.UniqueID];

        if (this.CustomerName.Text == null || this.CustomerName.Text == string.Empty)
            this.CustomerName.Text = Request[this.CustomerName.UniqueID];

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
                    url = Request.QueryString["PostBackURL"].ToString();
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
        Response.Redirect("~/FormProfile/frmCustomers.aspx?x=0&CCACH=CC&RecurID=" + TransID.Text.ToString());
    }
}
