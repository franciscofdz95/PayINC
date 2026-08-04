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

public partial class FormPanels_wucFooter : System.Web.UI.UserControl
{
	public string PrivacyPolicyUrl
	{
		get { return hlPrivacyPolicy.NavigateUrl; }
		set { hlPrivacyPolicy.NavigateUrl = value; }
	}

	public string TermsOfUseUrl
	{
		get { return hlTermsOfUse.NavigateUrl; }
		set { hlTermsOfUse.NavigateUrl = value; }
	}

	public string ProductName
	{
		get
		{
			if (UserSessions.CurrentPrivateLabel != null && !string.IsNullOrEmpty(UserSessions.CurrentPrivateLabel.PLVTProductName))
				return UserSessions.CurrentPrivateLabel.PLVTProductName;

			return "Payment XP";
		}
	}

    protected void Page_Load(object sender, EventArgs e)
    {
		DataBind();
        if (UserSessions.CurrentFooterMessage != null)
        {
            footerMessage.InnerText = String.Format(UserSessions.CurrentFooterMessage.FooterMessage, DateTime.Now.ToString("yyyy"));
        }
		liCareers.Visible = UserSessions.CurrentPrivateLabel == null;
		liPress.Visible = UserSessions.CurrentPrivateLabel == null;
    }
}
