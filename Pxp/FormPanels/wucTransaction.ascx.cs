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

public partial class wucTransaction : System.Web.UI.UserControl
{


    protected void Page_Load(object sender, EventArgs e)
    {
        this.TransID.Text = Request[this.TransID.UniqueID];
    }

    //protected void btnAddRecurring_Click(object sender, EventArgs e)
    //{
    //    UserSessions.CurrentGroup = "Transaction";
    //    UserSessions.CurrentPage = "PostRecurringACH";
    //    UserSessions.CurrentURL = "./FormTransaction/frmAchRecurringPost.aspx?TransID=" + TransID.Text.ToString();
    //    Response.Redirect("~/frmMain.aspx");

    //}
}
