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

public partial class FormHome_frmHome : System.Web.UI.Page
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
        Session["frmChangePassword_PostBackURL"] = "~/FormProfile/frmProfile.aspx";
		lblPageTitle.Text = string.Concat("Welcome to ", ProductName);
    }
}
