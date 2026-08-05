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

public partial class web_SecureTicketForms_frmTicketDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (UserSessions.CurrentUser != null && UserSessions.CurrentUser.IsAgent == true)
        {
            // agents cannot edit/view merchant tickets
            Response.Redirect("~/frmNoAccess.aspx");
        }

        this.Master.SetTopMenu = Enums.eTopMenu.Contact;

        if (CommonUtility.Util.if_s(Request.QueryString["adding"]) == "true")
        {
            this.Master.SetSideMenu = "Create New Ticket";
        }
        
    }
}
