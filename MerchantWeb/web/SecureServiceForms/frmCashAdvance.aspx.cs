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

public partial class frmCashAdvance : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.Services;
        this.Master.SetSideMenu = "Cash Advance";

        if (UserSessions.CurrentPrivateLabel != null)
        {
            company.Text = UserSessions.CurrentPrivateLabel.PLCompanyName;
        }
        else
            company.Text = "Paysafe";
    }
}
