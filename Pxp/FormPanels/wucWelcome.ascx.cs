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

public partial class FormPanels_wucWelcome : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack && UserSessions.CurrentUser != null && UserSessions.CurrentMerchant != null)
        {
            lblWelcome.Text = string.Format("Welcome {0}", UserSessions.CurrentUser.UserName);
            litWelcome2.Text = string.Format("DBA: {0} | ZID: {1}", CommonUtility.Util.TruncateText( UserSessions.CurrentMerchant.BusinessDBAName, 35), UserSessions.CurrentMerchant.ID);
            litWelcome3.Text = CommonUtility.Formatting.FormatAddress(
                UserSessions.CurrentMerchant.BusinessLegalName,
                UserSessions.CurrentMerchant.BusinessAddress,
                UserSessions.CurrentMerchant.BusinessAddressLine2,
                UserSessions.CurrentMerchant.BusinessCity,
                UserSessions.CurrentMerchant.BusinessState,
                UserSessions.CurrentMerchant.BusinessZip,
                CommonUtility.Formatting.eAddressFormatBreaks.htmlbr);
        }
    }
}
