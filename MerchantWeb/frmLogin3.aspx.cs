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

using PaymentXP.Facade;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class frmLogin3 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (!this.IsPostBack)
        {
            //Response.Write("<script type='text/javascript'>if (top!=self) top.location = 'frmLogin.aspx';</script>");

            //txtLoginID.Text = "10534";
            //txtPassword.TextMode = TextBoxMode.SingleLine;
            //txtPassword.Text = "Password@1";
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        //Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");

        #region

        //FormsAuthentication.SetAuthCookie(txtLoginID.Text, false);

        UserFacade facade = new UserFacade();

        User user = facade.GetUserLogin(txtLoginID.Text, txtPassword.Text, "76411203-7F8E-4FC1-9CDC-9CF0C8084611", Request.UserHostAddress);

        if (user == null)           
            Response.Write("*** Invalid Username ***");
        else
        {
            UserSessions.CurrentUser = user;
            
            FormsAuthentication.SetAuthCookie(txtLoginID.Text, false);

            if (user.IsMerchant) // Figure out if user is a merchant
            {
                DataMerchantApp merchantdao = DataAccess.DataMerchantAppDao;
                MerchantApp app = merchantdao.GetMerchantApp(user.HookTableKeyUID);

                // test purpose
                //app.SettlePlatformMid = "465610000000778";

                UserSessions.CurrentMerchant = app;
            }

            if (user.PwdChangeDays > 0 && user.PwdChangeDays < 11)
            {
                Response.Redirect("~/web/SecureAdminForms/frmChangePasswordNotification.aspx?Days=" + user.PwdChangeDays.ToString());
            }                
            else if (user.PwdChangeDays <= 0)
            {
                Response.Redirect("~/web/SecureAdminForms/frmChangePassword.aspx?Redirect=true");
            }                
            else
            {
                if (UserSessions.CurrentUser.IsInternal && UserSessions.CurrentMerchant == null)
                {
                    if (!facade.IPAddressHasAccess(Request.UserHostAddress))
                    {                        
                        return;
                    }

                    Response.Redirect("~/web/SecureHomeForms/frmSelectAgent.aspx");
                }
                else
                    Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");                  
            }
        }

        #endregion
    }
}
