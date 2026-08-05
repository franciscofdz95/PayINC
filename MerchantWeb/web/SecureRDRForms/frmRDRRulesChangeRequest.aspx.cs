using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using CBDef;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Zeus;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using PaymentXP.WebControls.Editor;

public partial class frmRDRRulesChangeRequest : frmBaseSearch
{
    private  string _merchantID;
    private string _merchantUID = "";
    private  string _userName;
    private const int _productID = 93;
    private const int _productRDRID = 92;


    protected void Page_Load(object sender, EventArgs e)
    {

        this.Master.SetTopMenu = Enums.eTopMenu.Home;
        this.Master.SetSideMenu = "RDR Rule Change Request";
        wucMerchantProductRuleSetup2.ReadOnlyMode = false;
        wucMerchantProductRuleSetup2.IsSubcribed = true;
        wucMerchantProductRuleSetup2.SendChangesRulesClick += new EventHandler(wucMerchantProductRuleSetup_SendChangesRules);
        if (UserSessions.CurrentMerchant != null)
        {
            _merchantID = UserSessions.CurrentMerchant.ID;
            _userName = UserSessions.CurrentUser.UserName;
            _merchantUID = UserSessions.CurrentMerchant.MerchantAppUID;
        }
        //this.PreRender += new EventHandler(wucMerchantProductRuleSetup_SendChangesRules);
    }

    [WebMethod]
    public static IReadOnlyList<REF_Attribute> GetRuleAttributes()
    {

        return wucRDRProductRulesSetup.GetAttributesRules();
    }

    [WebMethod]
    public static IReadOnlyList<REF_Operator> GetRuleOperators()
    {
        return wucRDRProductRulesSetup.GetOperators();
    }

    [WebMethod]
    public static IReadOnlyList<REF_AttributeUIControlValue> GetRuleControlValues()
    {
        return wucRDRProductRulesSetup.GetAttributeControlValues();
    }

    [WebMethod]
    public static IReadOnlyList<ProductRule> GetRulesByProducID()
    {
        List<ProductRule> _return = new List<ProductRule>();
        if (UserSessions.CurrentMerchant != null)
        {
            _return = wucRDRProductRulesSetup.GetRulesByProducID(ePortals.MERCHANT, _productID, 0, int.Parse(UserSessions.CurrentMerchant.ID), 0, 0);
        }
        return _return;
    }

    [WebMethod]
    public static ProductRuleView SaveAllRules(ProductRuleView rules)
    {
        ProductRuleView _return = rules;
        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentUser != null)
        {
            _return = wucRDRProductRulesSetup.SaveAllRules(rules, UserSessions.CurrentUser.UserName, _productID, ePortals.MERCHANT, int.Parse(UserSessions.CurrentMerchant.ID), 0, 0);
        }
        return _return;
    }

    private void wucMerchantProductRuleSetup_SendChangesRules(object sender, EventArgs e)
    {
        VerifiRequestingEnrollment(UserSessions.CurrentMerchant, _productID, SubscriptionAction.Maintenance);
        string note = string.Format(ConstantFacade.RDR.INSIGHT.NOTE_RULES_CHANGED, _merchantID);
        ProductSubscriptionService.InsertMerchantNote(_merchantUID, ConstantFacade.RDR.INSIGHT.NOTE_TITLE_RULES_CHANGED, note, _userName, null);
        ProductSubscriptionService.SendEmailMerchant(UserSessions.CurrentMerchant, EmailTemplateTypes.RDRSendChangesMerchantTemplate, UserSessions.CurrentUser.UserName, null);
        PanelRuleChangeRequestSubmitted.Visible = true;
        PanelRDRRulesChangeEdit.Visible = false;
        lblMainEmail.Text = UserSessions.CurrentMerchant.BusinessEmailAddress;
        lblMainEmail.ApplyStyle(new Style() { ForeColor = System.Drawing.Color.Blue });
        var item = this.Master.TopMenu.FindControl("lnkProducts") as HyperLink;
        item.CssClass = "active";
    }
    private void VerifiRequestingEnrollment(MerchantApp merchant, int productId, SubscriptionAction subscriptionAction)
    {
        //DM-4168
        var excelPathFile = HttpContext.Current.Server.MapPath(ConstantFacade.RDR.ZEUS_EXCEL_TEMPLATE_PATH);
        string excelFilename = string.Format(ConstantFacade.RDR.INSIGHT.EXCEL_TEMPLATE_FILENAME, subscriptionAction.GetAttribute<ActionAttribute>().ActionText);
        bool isRuleVisible = subscriptionAction != SubscriptionAction.Unenrollment;

        Dictionary<string, byte[]> excelAttach = ProductSubscriptionService.CreateVerifiExcel(merchant, ePortals.MERCHANT, isRuleVisible, productId, excelFilename, excelPathFile);
        if (excelAttach != null && excelAttach.ContainsKey(excelFilename))
        {
            var excelAttachHash = new Hashtable(excelAttach);
            var isSent = ProductSubscriptionService.SendVerifiRequestingEnrollmentEmail(merchant, _productID, UserSessions.CurrentUser.UserName, ePortals.MERCHANT, subscriptionAction, excelAttachHash);

            //Upload document to Zeus
            string filename = String.Format(ConstantFacade.RDR.INSIGHT.EXCEL_FILENAME, merchant.ID, DateTime.Now.ToString("MMddyy_HHmmss"));
            var fu = new MerchantWeb.MDocWS.FileUpload();
            fu.Url = ConfigurationManager.AppSettings["MDocWS.fileupload"];
            byte[] _attach = excelAttach[excelFilename];
            MerchantWeb.MDocWS.UploadResponse resp = fu.UploadFileWithSourceAndUser(_attach, Convert.ToInt32(merchant.ID), merchant.MerchantAppUID, merchant.AgentID, merchant.AgentUID, (int)MDoc.eMDocType.Visa_RDR_Form, filename, ePortals.MERCHANT.ToString().ToLower(), 0, subscriptionAction.ToString(), "", Convert.ToInt32(merchant.ID), (int)MDoc.eMDocSourceID.Merchant, UserSessions.CurrentUser.UserName);

            //DM-2363
            try
            {
                ProductSubscriptionService.InsertProductRuleHistoryClick(Convert.ToInt32(merchant.ID), UserSessions.CurrentUser.UserName, ePortals.MERCHANT, subscriptionAction);
            }
            catch (Exception ex)
            {
                PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.InfoFormat("Merchant Website InsertProductRuleHistoryClick MerchantID:{0} Error:{1}", merchant.ID, ex.Message);
            }
            //DM-2363
        }
    }

}
