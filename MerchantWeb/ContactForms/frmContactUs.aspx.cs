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


public partial class frmContactUs : System.Web.UI.Page
{
    void Page_PreInit(Object sender, EventArgs e)
    {


    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.Contact;

        if (UserSessions.CurrentPrivateLabel != null)
        {

            Phone.Text = UserSessions.CurrentPrivateLabel.PLPhone;
            Email.Text = UserSessions.CurrentPrivateLabel.PLEmail;

            if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_GUARDIAN)
            {
                Company.Text = @"<b>Guardian Merchant Services</b>
                                    <br />Po Box 785
                                    <br />Solana Beach, CA 92075
                                    ";
            }
            else
            {
                Company.Text = string.Format("<b>{0}</br>{1}</b>", UserSessions.CurrentPrivateLabel.PLCompanyName, UserSessions.CurrentPrivateLabel.PLCompanyAddress);
            }
        }
    }
}
