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
using PaymentXP.DataObjects;

public partial class MasterPageLogin : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // PXP-10181 RThakur Dynamic Footer Message
        UserSessions.CurrentFooterMessage = null;
        UserSessions.CurrentFooterMessage = DataApp.Instance.GetPortalFooterMessage(2);
        if (UserSessions.CurrentFooterMessage != null)
        {
            footerMessage.InnerText = String.Format(UserSessions.CurrentFooterMessage.FooterMessage, DateTime.Now.ToString("yyyy"));
        }
    }

    //Added for PXP-6982
    protected void lnkLogo_Click(object sender, EventArgs e)
    {
        if (UserSessions.CurrentMerchant != null)
            Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
        else
            Response.Redirect("~/frmLogin.aspx");
    }

}
