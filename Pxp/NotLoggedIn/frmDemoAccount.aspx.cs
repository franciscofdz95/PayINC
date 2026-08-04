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
using PaymentXP.Facade;

public partial class NotLoggedIn_DemoAccount : System.Web.UI.Page
{
	public string ProductName
	{
		get
		{
			if (UserSessions.CurrentPrivateLabel != null && !string.IsNullOrEmpty(UserSessions.CurrentPrivateLabel.PLVTProductName))
				return UserSessions.CurrentPrivateLabel.PLVTProductName;

			return "Payment XP";
		}
	}

	//protected void btnSubmit_Click(object sender, EventArgs e)
	//{
		//if (WebCaptcha1.IsValid && IsValid)
		//{
		//	Lead lead = new Lead();
		//	lead.SourceID = "0B6726E1-C17E-4C15-8C3E-773EFA23268C";
		//	lead.Source = "WebSite";
		//	lead.DBAName = txtFullName.Text;
		//	lead.Email = txtEmail.Text;
		//	lead.PhoneNumber = txtPhoneNumber.Text;
		//	lead.DateCreated = DateTime.Now;
		//	lead.StatusID = "410AC5DC-2721-459A-B346-BFB51662E231";

		//	DataAccess.DataLeadDao.InsertLead(lead);

		//	SendEmail();

		//	mvDemoAccount.SetActiveView(vwConfirmation);
		//}
	//}

	protected void Page_Load(object sender, EventArgs e)
	{
		//cbxContact.Text = string.Concat("Yes, I would like someone to contact me to learn more about ", ProductName);
	}

	//private void SendEmail()
	//{
	//	if (WebCaptcha1.IsValid && IsValid)
	//	{
 //           string templateName = "DemoAccountTemplate";

 //           if (cbxContact.Checked)
 //               templateName = "DemoAccountTemplate1";

	//		MPSEmailTemplate Template = DataMPSEmailTemplate.Instance.GetTemplate(templateName);

	//		if (Template != null)
	//		{
	//			string subject = string.Format("New Demo Account Request");
	//			string html = Template.Content;
	//			string to = txtEmail.Text;
 //               string EmailFrom = Constants.ADMIN_PAYMENTXP;
	//			//string bcc = "kjaucian@merituspayment.com"; -- removing as part of the US 11164. She is no longer working at paysafe.

	//			MerchantFacade.SendEmail(subject, "", string.Format(html, txtFullName.Text,
	//																		"10012",
	//																		"Password@3",
 //                                                                           txtPhoneNumber.Text), EmailFrom, to, "", "", new Hashtable(), "", "Admin");
	//		}
	//	}
	//}

	//protected void cvTermsOfUsage_ServerValidate(object sender, ServerValidateEventArgs e)
	//{
		//e.IsValid = cbxTermsOfUsage.Checked;
	//}
}
