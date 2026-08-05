using System;

public partial class frmChangePasswordNotification : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lblMessage.Text = "You have " + Request["Days"].ToString() + " days to change your password.";
    }
    protected void btnChangeNow_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/web/SecureAdminForms/frmChangePassword.aspx?Redirect=true&PostBackURL=~/frmLogin.aspx");
    }
    protected void btnChangeLater_Click(object sender, EventArgs e)
    {
        if (UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount)
            Response.Redirect("~/web/SecureHomeForms/frmSelectMerchant.aspx");
        else
            Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
    }
}
