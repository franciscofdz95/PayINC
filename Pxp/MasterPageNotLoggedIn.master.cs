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

public partial class MasterPageNotLoggedIn : System.Web.UI.MasterPage
{

    public bool DefaultMenuVisible
    {
        get { return this.pnlMenu.Visible; }
        set { this.pnlMenu.Visible = value; }
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        LiteralControl lc1 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "scripts/Global.js"));
        LiteralControl lc2 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "js/jquery-3.7.1.min.js"));
        LiteralControl lc4 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "js/jquery-migrate-3.4.0.min.js"));
        LiteralControl lc3 = new LiteralControl(string.Format("<script type='text/javascript' src='{0}'></script>", WebUtil.GetBaseUrl() + "jquerycssmenu.js"));

        string css_template = string.Format("<link href='{0}{{0}}' type='text/css' rel='stylesheet' />", WebUtil.GetBaseUrl());

        ph.Controls.Add(new LiteralControl(string.Format(css_template, "css/normalize.css")));

        ph.Controls.Add(lc1);
        ph.Controls.Add(lc2);
        ph.Controls.Add(lc4);
        ph.Controls.Add(lc3);

        if (UserSessions.CurrentPrivateLabel == null)
        {
            WebUtil.FillPrivateLabel();
        }

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (UserSessions.CurrentPrivateLabel != null)
        {
            imgLogo.ImageUrl = "~/PrivateLabel/" + UserSessions.CurrentPrivateLabel.PLLogo;
            imgLogo.Visible = true;

            if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_SECUREDACH.ToUpper())
            {
                imgLogo.Height = new Unit("63px");
                ucFooter.PrivacyPolicyUrl = "~/NotLoggedIn/frmSecuredACHPrivacyPolicy.aspx";
                ucFooter.TermsOfUseUrl = "~/NotLoggedIn/frmSecuredACHTermsOfUse.aspx";
            }
            else if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_AVANTUSMERCHANTSOLUTIONS.ToUpper())
            {
                ucFooter.PrivacyPolicyUrl = "~/NotLoggedIn/frmAmcardPrivacyPolicy.aspx";
                ucFooter.TermsOfUseUrl = "~/NotLoggedIn/frmAmcardTermsOfUse.aspx";
            }
            else if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_BLUEDOG.ToUpper())
            {
                ucFooter.PrivacyPolicyUrl = "~/NotLoggedIn/frmBlueDogPrivacyPolicy.aspx";
                ucFooter.TermsOfUseUrl = "~/NotLoggedIn/frmBlueDogTermsOfUse.aspx";
            }
            else if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_MCALLISTER.ToUpper())
            {
                ucFooter.PrivacyPolicyUrl = "~/NotLoggedIn/frmMcAllisterPrivacyPolicy.aspx";
                ucFooter.TermsOfUseUrl = "~/NotLoggedIn/frmMcAllisterTermsOfUse.aspx";
            }
        }

        switch (Request.QueryString["selected"])
        {
            case "Products":
                h5Products.Attributes["class"] = "selected";
                break;
            case "Services":
                h5Services.Attributes["class"] = "selected";
                break;
            case "Resources":
                h5Resources.Attributes["class"] = "selected";
                break;
        }

        switch (Request.QueryString["item"])
        {
            case "Payment Gateway":
                hlPaymentGateway.CssClass = "selected-sub-item";
                break;
            case "Recurring Billing":
                hlRecurringBilling.CssClass = "selected-sub-item";
                break;
            case "Tokenization":
                hlTokenization.CssClass = "selected-sub-item";
                break;
            case "Customer Vault":
                hlCustomerVault.CssClass = "selected-sub-item";
                break;
            case "Fraud XP":
                hlFraudProtection.CssClass = "selected-sub-item";
                break;
            case "Reporting":
                hlReporting.CssClass = "selected-sub-item";
                break;
            case "Global Processing":
                hlGlobalProcessing.CssClass = "selected-sub-item";
                break;
            case "Risk Management":
                hlRiskManagement.CssClass = "selected-sub-item";
                break;
            case "PCI DSS Compliance":
                hlPCIDDSCompliance.CssClass = "selected-sub-item";
                break;
            case "Client Services":
                hlClientServices.CssClass = "selected-sub-item";
                break;
            case "Contact Us":
                hlContactUs.CssClass = "selected-sub-item";
                break;
            case "Developers":
                hlDevelopers.CssClass = "selected-sub-item";
                break;
            case "Chargeback Management":
                hlCBMS.CssClass = "selected-sub-item";
                break;
            case "Update XP":
                hlUpdateXP.CssClass = "selected-sub-item";
                break;
            //case "PayPal":
            //    hlPayPal.CssClass = "selected-sub-item";
            //    break;
        }
    }
}
