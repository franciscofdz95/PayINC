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
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;

public partial class frmNoAccess : System.Web.UI.Page
{
    void Page_PreInit(Object sender, EventArgs e)
    {
        DataMerchantApp objMerchant = new DataMerchantApp();
        bool Validation = objMerchant.GMAValidationCheck(UserSessions.CurrentUser, UserSessions.CurrentMerchant);


        if (UserSessions.CurrentUser != null && UserSessions.CurrentMerchant != null && Validation 
            && WebUtil.IsUserActive(UserSessions.CurrentUser.UserName, ePortals.MERCHANT))
        {
            this.MasterPageFile = "~/MasterPage.master";
        }
        else
        {
            this.MasterPageFile = "~/MasterPageNoMenu.master";
            
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        DataMerchantApp objMerchant = new DataMerchantApp();
        bool Validation = objMerchant.GMAValidationCheck(UserSessions.CurrentUser, UserSessions.CurrentMerchant);
        
        if (!Validation)
            lnlSelect.Visible = true;
    }
    protected void lnlSelect_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/web/SecureHomeForms/frmSelectMerchant.aspx");
    }
}
