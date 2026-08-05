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

public partial class frmMerchantClub : frmBaseSearch 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.Services;
        this.Master.SetSideMenu = "Merchant Club";

        if (UserSessions.CurrentPrivateLabel != null)
        {
            string txt = lit1.Text;  
            txt = txt.Replace("Paysafe Payment Solutions", UserSessions.CurrentPrivateLabel.PLCompanyName);

            lit1.Text = txt;
        }
    }
}
