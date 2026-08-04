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
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using System.Collections.Generic;

public partial class FormPanels_wucMainMenu : System.Web.UI.UserControl
{
    public Panel pnlMenu
    {
        get { return panelMenu; }
        set { panelMenu = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        DrawMenu();
        Session["frmChangePassword_PostBackURL"] = "~/FormProfile/frmProfile.aspx";        
    }

    public void DrawMenu()
    {
        if (UserSessions.CurrentMerchant == null)
        {
            panelMenu.Enabled = false;
        }
        else
        {
            panelMenu.Enabled = true;

            pnlFraudXP.Visible = UserSessions.CurrentMerchant.FraudXPOn;

            //disable invoice xp per mark's request
            pnlInvoiceXP.Visible = false;
            pnlBatchUpload.Visible = UserSessions.CurrentMerchant.UploadBatch;
            lnkLevelOptions.Visible = UserSessions.CurrentMerchant.L2L3Data;
            lnkLevelData.Visible = UserSessions.CurrentMerchant.L2L3Data;
            pnlAccountUpdater.Visible = UserSessions.CurrentMerchant.AccountUpdaterOn;

            // disable for everybody for now
            pnlACHGuard.Visible = UserSessions.CurrentMerchant.ACHGuardOn;

            //eluxa [2013-06-06]: disabled code below because the merchant should be able to access
            //the alert page even if they do not have Fxp on because there are other merchant alerts
            //that do not apply to fxp that need to be accessed.
            //lnkAlerts.Visible = UserSessions.CurrentMerchant.FraudXPOn;

            if (UserSessions.CurrentMerchant.AllowBlindCredits == false)
            {
                lnkBlindCredit.Style.Add("display", "none");
            }

            if (UserSessions.CurrentMerchant.GatewayAllowC21 == false)
            {
                lnkCheck21.Style.Add("display", "none");
            }

            if (!UserSessions.CurrentMerchant.GatewayAllowACH)
            {

                lnkACHStatement.Style.Add("display", "none");

                lnkReturnList.Style.Add("display", "none");

                //lnkACHJournal.Style.Add("display", "none");

                //lnkManagePresets.Style.Add("display", "none");

                //lnkProcessPresets.Style.Add("display", "none");

                //lnkPresetHistory.Style.Add("display", "none");

            }

            ///this page is available only for Internal users or superusers.
            bool perform = false;

            perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;

            if (perform == false)
            {
                lnkAddUser.Style.Add("display", "none");
            }

            this.SetInterlinkPermissions();

            // show/hide AuthOnly link for merchants that are in the list.
            List<string> liAuthOnly = CommonUtility.Util.Explode(CommonUtility.Util.if_s(ConfigurationManager.AppSettings["ZID_LIST_AuthOnlyPage"]), new char[] {','});
            lnkAuthOnly.Visible = liAuthOnly.Contains(UserSessions.CurrentMerchant.ID);
            
            // Hide Change Password page for 10012
            if (Convert.ToInt32(UserSessions.CurrentMerchant.ID.Trim()) == Convert.ToInt32(ConfigurationManager.AppSettings["DemoAccount"].Trim().ToString()))
            {
                this.lnkChangePassword.Visible = false;
            }

        }
    }

    private void SetInterlinkPermissions()
    {
        // we only want the single sign on to work for non-private label.
        if (string.IsNullOrWhiteSpace(UserSessions.PrivateLabelUID))
        {
            if (UserSessions.CurrentMerchant != null && UserSessions.CurrentUser != null)
            {
                UserSessions.CurrentMerchant.SubscribedPortals = DataMerchantApp.GetInstance().GetSubscribedPortals(UserSessions.CurrentMerchant, false);
                //interlinkInsight.Enabled = UserSessions.CurrentMerchant.HasAccessToPortal(Constants.PORTAL_MERCHANT) && UserSessions.CurrentUser.HasAccessToPortal(Constants.PORTAL_MERCHANT);

                bool ok_merchant = UserSessions.CurrentMerchant.HasAccessToPortal(Constants.PORTAL_MERCHANT);

                bool ok_user = UserSessions.CurrentUser.HasAccessToPortal(Constants.PORTAL_MERCHANT);

                interlinkInsight.Enabled = ok_merchant && ok_user;
            }
            else
            {
                interlinkInsight.Enabled = false;
            }

            // if the link is disabled, then disable the entire List Item.
            lnkinterlinkInsight.Visible = interlinkInsight.Enabled;

            interlinkInsight.CssClass = (!interlinkInsight.Enabled) ? "disabledText" : interlinkInsight.CssClass;
        }

    }

    protected void lbMerchantReports_Click(object sender, EventArgs e)
    {
        //1. Build Tokenized TransferUrl
        string url = LogonTokenFacade.BuildTransferUrl(ConfigurationManager.AppSettings["MerchantPortalLoginUrl"], UserSessions.CurrentUser, this.Request, UserSessions.CurrentMerchant);

        //2. open new window for the transfer url
        Page.ClientScript.RegisterClientScriptBlock(Page.GetType(), Guid.NewGuid().ToString(), CommonUtility.JSScriptProvider.BuildOpenWindowScript(url, "insightWindow"), true);

    }


    public void SetActiveMenu(WebEnums.eMenu eM)
    {
        switch (eM)
        {
            #region VIRTUAL_TERMINAL

            case WebEnums.eMenu.VT:
                ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.VT_PostSale:
                ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkSales.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.VT_AuthOnly:
                ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkAuthOnly.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.VT_PostCredit:
                ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkCredit.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.VT_VoidTransaction:
                ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkVoid.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.VT_PostRecurring:
                ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkRecurring.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.VT_Check21:
                ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkCheck21.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.VT_PostBlindCredit:
                ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkBlindCredit.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.VT_LevelData:
                ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkLevelData.Attributes.Add("class", "active");
                break;

            //case WebEnums.eMenu.VT_Review:
            //    ((HtmlGenericControl)pnlVirtualTerminal.FindControl("virtual_terminal")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    lnkReview.Attributes.Add("class", "active");
            //    break;

            #endregion

            #region CUSTOMER_VAULT

            case WebEnums.eMenu.CV:
                ((HtmlGenericControl)pnlCustomerVault.FindControl("customer_vault")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.CV_ManageCustomer:
                ((HtmlGenericControl)pnlCustomerVault.FindControl("customer_vault")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkManageCustomers.Attributes.Add("class", "active");
                break;

            #endregion

            #region FRAUD_XP

            case WebEnums.eMenu.FXP:
                ((HtmlGenericControl)pnlFraudXP.FindControl("fraud_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.FXP_Review:
                ((HtmlGenericControl)pnlFraudXP.FindControl("fraud_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkReview.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.FXP_AdvancedFilters:
                ((HtmlGenericControl)pnlFraudXP.FindControl("fraud_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkAdvancedFilters.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.FXP_IPGeolocation:
                ((HtmlGenericControl)pnlFraudXP.FindControl("fraud_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkIPGeolocation.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.FXP_StatusSummary:
                ((HtmlGenericControl)pnlReports.FindControl("fraud_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkTransStatus.Attributes.Add("class", "active");
                break;

            //case WebEnums.eMenu.FXP_DeviceReputation:
            //    ((HtmlGenericControl)pnlFraudXP.FindControl("fraud_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    lnkDeviceReputation.Attributes.Add("class", "active");
            //    break;

            //case WebEnums.eMenu.FXP_RulesEngine:
            //    ((HtmlGenericControl)pnlFraudXP.FindControl("fraud_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    lnkRuleEngine.Attributes.Add("class", "active");
            //    break;

            #endregion

            #region REPORTS
            case WebEnums.eMenu.R:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.R_TransactionDetail:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkTransactionDetail.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_BatchSummary:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkBatchSummary.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_RecurringDetail:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkRecurringDetail.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_ACHReturnList:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkReturnList.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_ACHStatement:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkACHStatement.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_ACHSummary:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkACHSummary.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_StatusSummary:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkStatusSummary.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_DeclineSummary:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkDeclineSummary.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_DeclineRecyclerSummary:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkDeclineRecycler.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_ChangeLogs:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkChangeLogs.Attributes.Add("class", "active");
                break;

            //case WebEnums.eMenu.R_ACHJournal:
            //    ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    lnkACHJournal.Attributes.Add("class", "active");
            //    break;

            //case WebEnums.eMenu.R_CustomerBalance:
            //    ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    lnkCustomerBalance.Attributes.Add("class", "active");
            //    break;

            case WebEnums.eMenu.R_ExpiringCards:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkExpiringCards.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.R_InterlinkInsight:
                ((HtmlGenericControl)pnlReports.FindControl("reports")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkinterlinkInsight.Attributes.Add("class", "active");
                break;

            #endregion

            #region INVOICE_XP

            case WebEnums.eMenu.IXP:
                ((HtmlGenericControl)pnlInvoiceXP.FindControl("invoice_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.IXP_AddNewCustomer:
                ((HtmlGenericControl)pnlInvoiceXP.FindControl("invoice_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkCustomers.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.IXP_ManageInventory:
                ((HtmlGenericControl)pnlInvoiceXP.FindControl("invoice_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkManageInventory.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.IXP_ManageInvoice:
                ((HtmlGenericControl)pnlInvoiceXP.FindControl("invoice_xp")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkManageInvoice.Attributes.Add("class", "active");
                break;

            #endregion

            //#region ACH_PRESETS

            //case WebEnums.eMenu.AP:
            //    ((HtmlGenericControl)pnlACHPresets.FindControl("ach_presets")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    break;

            //case WebEnums.eMenu.AP_ManagePresets:
            //    ((HtmlGenericControl)pnlACHPresets.FindControl("ach_presets")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    lnkManagePresets.Attributes.Add("class", "active");
            //    break;

            //case WebEnums.eMenu.AP_ProcessPresets:
            //    ((HtmlGenericControl)pnlACHPresets.FindControl("ach_presets")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    lnkProcessPresets.Attributes.Add("class", "active");
            //    break;

            //case WebEnums.eMenu.AP_PresetHistory:
            //    ((HtmlGenericControl)pnlACHPresets.FindControl("ach_presets")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    lnkPresetHistory.Attributes.Add("class", "active");
            //    break;

            //#endregion

            #region BATCH_UPLOAD

            case WebEnums.eMenu.BU:
                ((HtmlGenericControl)pnlBatchUpload.FindControl("batch_upload")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.BU_BatchUpload:
                ((HtmlGenericControl)pnlBatchUpload.FindControl("batch_upload")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkBatchUpload.Attributes.Add("class", "active");
                break;


            #endregion

            #region PROFILE

            case WebEnums.eMenu.P:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.P_Profile:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkProfile.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.P_GatewayOptions:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkRiskSettings.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.P_ChangePassword:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkChangePassword.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.P_AddUser:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkAddUser.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.P_ReceiptOptions:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkReceiptOptions.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.P_BillRetry:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                alnkBillRetry.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.FXP_BasicFilters:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkBasicFilters.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.P_Alerts:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkAlerts.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.P_LevelOptions:
                ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkLevelOptions.Attributes.Add("class", "active");
                break;

            //case WebEnums.eMenu.P_QuickBooks:
            //    ((HtmlGenericControl)pnlProfile.FindControl("profile")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    lnkQuickBooks.Attributes.Add("class", "active");
            //    break;

            #endregion


            #region ACHGUARD

            case WebEnums.eMenu.AG_ACHGuardFilters:
                ((HtmlGenericControl)pnlProfile.FindControl("ACHGuard")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkACHFilters.Attributes.Add("class", "active");
                break;

            #endregion

            #region SUPPORT

            case WebEnums.eMenu.S:
                ((HtmlGenericControl)pnlSupport.FindControl("support")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.S_FAQ:
                ((HtmlGenericControl)pnlSupport.FindControl("support")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkFAQ.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.S_ContactSupport:
                ((HtmlGenericControl)pnlSupport.FindControl("support")).Attributes["class"] = "toggle_heading mhead forceopen";
                lnkSupport.Attributes.Add("class", "active");
                break;

            #endregion

            #region TICKETS

            case WebEnums.eMenu.T:
                ((HtmlGenericControl)pnlTickets.FindControl("tickets")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.T_CreateNewTicket:
                ((HtmlGenericControl)pnlTickets.FindControl("tickets")).Attributes["class"] = "toggle_heading mhead forceopen";
                HyperLink5.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.T_OpenTickets:
                ((HtmlGenericControl)pnlTickets.FindControl("tickets")).Attributes["class"] = "toggle_heading mhead forceopen";
                HyperLink1.Attributes.Add("class", "active");
                break;

            //case WebEnums.eMenu.T_RequiringAttention:
            //    ((HtmlGenericControl)pnlTickets.FindControl("tickets")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    HyperLink6.Attributes.Add("class", "active");
            //    break;

            case WebEnums.eMenu.T_InProgress:
                ((HtmlGenericControl)pnlTickets.FindControl("tickets")).Attributes["class"] = "toggle_heading mhead forceopen";
                HyperLink2.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.T_ClosedTickets:
                ((HtmlGenericControl)pnlTickets.FindControl("tickets")).Attributes["class"] = "toggle_heading mhead forceopen";
                HyperLink3.Attributes.Add("class", "active");
                break;

            case WebEnums.eMenu.T_SearchTickets:
                ((HtmlGenericControl)pnlTickets.FindControl("tickets")).Attributes["class"] = "toggle_heading mhead forceopen";
                HyperLink4.Attributes.Add("class", "active");
                break;

            #endregion

            #region ACCOUNT_UPDATER

            case WebEnums.eMenu.AU:
                ((HtmlGenericControl)pnlTickets.FindControl("accountupdater")).Attributes["class"] = "toggle_heading mhead forceopen";
                break;

            case WebEnums.eMenu.AU_TokenDetails:
                ((HtmlGenericControl)pnlTickets.FindControl("accountupdater")).Attributes["class"] = "toggle_heading mhead forceopen";
                alnkAUTokenDetails.Attributes.Add("class", "active");
                break;

            //case WebEnums.eMenu.AU_ActivityReport:
            //    ((HtmlGenericControl)pnlTickets.FindControl("accountupdater")).Attributes["class"] = "toggle_heading mhead forceopen";
            //    hypAUActivityReport.Attributes.Add("class", "active");
            //    break;

            #endregion
        }
    }


}
