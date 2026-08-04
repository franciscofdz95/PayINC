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

public partial class wucReturnACHReadOnly : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.TransID.Text == null || this.TransID.Text == string.Empty)
            this.TransID.Text = Request[this.TransID.UniqueID];
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        this.Back();
    }

    protected void btnAddRecurring_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormTransaction/frmAchRecurringPost.aspx?TransID=" + TransID.Text.ToString());
    }

    private void Back()
    {
        string url;

        if (Request.QueryString["PostBackURL"] == null)
            url = string.Empty;
        else
            url = Request.QueryString["PostBackURL"].ToString();

        if (!url.Equals(string.Empty))
            Response.Redirect(url);
    }
}
