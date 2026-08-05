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


public partial class masterheader : System.Web.UI.UserControl
{
    public bool isUserVisible
    {
        get { if (ViewState["isUser"] == null) return false; else return Convert.ToBoolean(ViewState["isUser"]); }
        set { ViewState["isUser"] = value; }
    }

    public bool isSelect
    {
        get { if (ViewState["isSelect"] == null) return true; else return Convert.ToBoolean(ViewState["isSelect"]); }
        set { ViewState["isSelect"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        pnlUser.Visible = isUserVisible;
        if (isSelect && UserSessions.CurrentUser != null && (!UserSessions.CurrentUser.IsMerchant || UserSessions.CurrentUser.IsCorporateAccount))
            lblText.Visible = lnlSelect.Visible = true;
        else
            lblText.Visible = lnlSelect.Visible = false;
        if(UserSessions.CurrentPrivateLabel != null)
        {
            imgLogo.ImageUrl = "~/PrivateLabel/" + UserSessions.CurrentPrivateLabel.PLLogo;
            imgLogo.AlternateText = UserSessions.CurrentPrivateLabel.PLCompanyName;
            imgLogo.Visible = true;
            FormHandler.HideOrDisablePrivateLabelControlInsight(this.Page);
          
        }
        
        if (!this.IsPostBack)
        {
            if (UserSessions.CurrentUser != null)
            {
                pnlUser.Visible = true;
                if (UserSessions.CurrentUser.IsCorporateAccount)
                    lblUserName.Text = "<b>DBA:</b> " + UserSessions.CurrentUser.DBA + "<br><b>User:</b> " + UserSessions.CurrentUser.UserName;
                else
                    lblUserName.Text = "<br><b>User:</b> " + UserSessions.CurrentUser.UserName;
            }
            else
                pnlUser.Visible = false;

        }

		if (UserSessions.CurrentMerchant != null)
		{
			lnlSelect.Text = lnlSelect.Text;
			string title = "MID: " + UserSessions.CurrentMerchant.SettlePlatformMid + "<br>";
			title += "<strong>" + UserSessions.CurrentMerchant.BusinessDBAName + "</strong><br>";
			title += UserSessions.CurrentMerchant.BusinessAddress + ", " + UserSessions.CurrentMerchant.BusinessCity + ", " + UserSessions.CurrentMerchant.BusinessState + " " + UserSessions.CurrentMerchant.BusinessZip + "<br>";
			title += UserSessions.CurrentMerchant.BusinessDBAPhone;
			lblTitle.Text = title;
		}
	}

    protected void lbtnLogOut_Click(object sender, EventArgs e)
    {
        Session.Clear();
        FormsAuthentication.SignOut();
        WebUtil.FillPrivateLabel();
        Response.Redirect("~/frmLogin.aspx");
    }

    protected void lnlSelect_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/web/SecureHomeForms/frmSelectMerchant.aspx");
    }
    protected void lnkLogo_Click(object sender, EventArgs e)
    {
        if (UserSessions.CurrentUser == null)
            Response.Redirect("~/frmLogin.aspx");
        else if (UserSessions.CurrentMerchant != null)
            Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
        else
        {
            if (UserSessions.CurrentUser.IsInternal)
                Response.Redirect("~/web/SecureHomeForms/frmSelectMerchant.aspx");
            else
                Response.Redirect("~/frmLogin.aspx");            
        }
    }
}
