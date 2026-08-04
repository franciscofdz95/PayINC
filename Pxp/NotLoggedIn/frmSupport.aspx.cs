using System;
using System.Collections;
using PaymentXP.Facade;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class frmSupport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //wucCaptcha.FormName = this.GetType().BaseType.Name.ToUpper();
        //wucCaptcha.PortalID = Constants.PAYMENTXP_PORTAL;
        if (UserSessions.CurrentPrivateLabel != null)
        {
            lblCompanyName.Text = UserSessions.CurrentPrivateLabel.PLCompanyName;
            lblPhone.Text = UserSessions.CurrentPrivateLabel.PLPhone;
            lnkEmail.Text = UserSessions.CurrentPrivateLabel.PLEmail;
            lnkEmail.NavigateUrl = "mailto:" + UserSessions.CurrentPrivateLabel.PLEmail;
        }
        else
        {
            lblAddress.Text = "2600 Michelson Dr. Suite 1600<br>Irvine, CA 92612";
        }
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        //if (wucCaptcha.IsValid() && IsValid)
        //{
        //    MPSEmailTemplate Template = DataMPSEmailTemplate.Instance.GetTemplate("ContactTemplate");

        //    if (Template != null)
        //    {
        //        string subject = string.Format("Contact Form Submission");
        //        string html = Template.Content;
        //        string to = string.Concat(ddlInquiry.SelectedValue, ";");
        //        string bcc = "; Irvine.IT@paysafe.com";
        //        string EmailFrom = Constants.ADMIN_PAYMENTXP;
        //        //Remove meritus related email for PXP-7378 by Anuj kumar
        //        if (UserSessions.CurrentPrivateLabel != null)
        //        {
        //            to = UserSessions.CurrentPrivateLabel.PLEmail;
        //            bcc = string.Concat(ddlInquiry.SelectedValue, "; Irvine.IT@paysafe.com");
        //        }

        //        MerchantFacade.SendEmail(subject, "", string.Format(html, DateTime.Now.ToShortDateString(),
        //                                                                    txtFullName.Text,
        //                                                                    txtDBA.Text,
        //                                                                    txtEmail.Text,
        //                                                                    txtPhone.Text,
        //                                                                    ddlBusinessType.SelectedItem.Text,
        //                                                                    txtAdditionalComments.Text), EmailFrom, to, "", bcc, new Hashtable(), "", "Admin");

        //        mvContact.SetActiveView(vwConfirm);
        //    }
        //}
    }
}
