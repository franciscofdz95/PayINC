using System;
using PaymentXP.BusinessObjects;

public partial class frmChangePasswordNotification : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lblMessage.Text = "You have " + Request["Days"].ToString() + " days to change your password.";
    }
    protected void btnChangeNow_Click(object sender, EventArgs e)
    {
        Session["frmChangePassword_PostBackURL"] = "~/frmLogin.aspx";
        Response.Redirect("~/FormProfile/frmChangePassword.aspx?Redirect=true&PostBackURL=~/frmLogin.aspx");
    }
    protected void btnChangeLater_Click(object sender, EventArgs e)
    {
        if (UserSessions.CurrentMerchant == null || UserSessions.CurrentUser.IsCorporateAccount)
            Response.Redirect("~/FormProfile/frmSelectMerchant.aspx");
        else
            Response.Redirect("~/FormHome/frmDesktop.aspx");

    }
}
