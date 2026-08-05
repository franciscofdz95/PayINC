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
using PaymentXP.Facade;
using PaymentXP.BusinessObjects;

public partial class web_SecureChargebackForms_frmChargebackRuleset : System.Web.UI.Page
{
    override protected void OnInit(EventArgs e)
    {
        base.OnInit(e);
    }

    protected void WucCBRulesetGridAVS1_GridRowCommand(object sender, GridViewCommandEventArgs e)
    {

        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string recorduid = e.CommandArgument.ToString();

        WucCBEditAVS1.UID = recorduid;
        WucCBEditAVS1.FormShow(recorduid);

        WebDialogWindow3.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

    }

    //protected void WucCBRulesetGridPricePoint1_GridRowCommand(object sender, GridViewCommandEventArgs e)
    //{

    //    LinkButton lnk = null;

    //    if (e.CommandSource is LinkButton)
    //        lnk = (LinkButton)e.CommandSource;
    //    else
    //        return;

    //    string recorduid = e.CommandArgument.ToString();

    //    WucCBEditPricePoint1.UID = recorduid;
    //    WucCBEditPricePoint1.Adding = false;
    //    WucCBEditPricePoint1.FormShow(recorduid);


    //    WebDialogWindow2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

    //}


    public void WucCBRulesetGridStandard1_GridRowCommand(object sender, GridViewCommandEventArgs e)
    {

        string recorduid = e.CommandArgument.ToString();
        
        WucCBEditStandard1.FormShow(recorduid);
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

    }


    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Chargeback;
        this.Master.SetSideMenu = "Response Templates";

        this.always_init();

        if (!Page.IsPostBack)
        {
            this.initialize();
        }
        WucCBRulesetGridStandard1.GridRowCommand += new ucontrol_wucCBRulesetGridStandard.GridRowCommandHandler(WucCBRulesetGridStandard1_GridRowCommand);
        WucCBRulesetGridAVS1.GridRowCommand += new ucontrol_wucCBRulesetGridAVS.GridRowCommandHandler(WucCBRulesetGridAVS1_GridRowCommand);
    }

    protected void always_init()
    {

        bool hasErrors = true;
        if (UserSessions.CurrentMerchant == null)
        {
            WucMessage1.AddMessageError("Please select a merchant first");
        }
        else if (string.IsNullOrEmpty(UserSessions.CurrentMerchant.SettlePlatformMid))
        {
            WucMessage1.AddMessageError("Merchant must have a valid MID");
        }
        else if (UserSessions.CurrentMerchant != null && !string.IsNullOrEmpty(UserSessions.CurrentMerchant.SettlePlatformMid))
        {
            WucCBRulesetGridStandard1.MerchantID = UserSessions.CurrentMerchant.SettlePlatformMid;
            WucCBRulesetGridStandard1.EditUrl = "~/web/SecureChargebackForms/frmChargebackRulesetEditStandard.aspx";

            WucCBRulesetGridAVS1.MerchantID = UserSessions.CurrentMerchant.SettlePlatformMid;
            WucCBRulesetGridAVS1.EditUrl = "~/web/SecureChargebackForms/frmChargebackRulesetEditAVS.aspx";

            //WucCBRulesetGridPricePoint1.MerchantID = UserSessions.CurrentMerchant.SettlePlatformMid;
            //WucCBRulesetGridPricePoint1.EditUrl = "~/web/SecureChargebackForms/frmChargebackRulesetEditPricePoint.aspx";

            hasErrors = false;
        }
        else
        {
            WucMessage1.AddMessageError("Unknown Error.");
        }

        if (hasErrors)
        {
            pnlGrids.Visible = false;

        }

    }

    protected void initialize()
    {

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        Button b = (Button)sender;

        switch (b.CommandName)
        {
            case "AddStandard":
                Response.Redirect("~/web/SecureChargebackForms/frmChargebackRulesetEditStandard.aspx?Adding=true");
                break;

            case "AddAVS":
                Response.Redirect("~/web/SecureChargebackForms/frmChargebackRulesetEditAvs.aspx?Adding=true");
                break;

            case "AddPricePoint":
                Response.Redirect("~/web/SecureChargebackForms/frmChargebackRulesetEditPricePoint.aspx?Adding=true");
                break;

        }
    }


    //protected void ButtonAddPricePoint_Click(object sender, EventArgs e)
    //{
    //    Button b = (Button)sender;

    //    string recorduid = "";

    //    WucCBEditPricePoint1.UID = recorduid;

    //    WucCBEditPricePoint1.Adding = true;
    //    WucCBEditPricePoint1.EditMode = true;
    //    WucCBEditPricePoint1.FormShow(recorduid);
    //    WucCBEditPricePoint1.ToggleButtons2(ucontrol_wucCBEditPricePoint.eButtonMode.Edit);


    //    WebDialogWindow2.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
    //}

}
