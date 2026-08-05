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
using PaymentXP.Facade;
using PaymentXP.DataObjects;


public partial class ucontrol_SideMenu : System.Web.UI.UserControl
{
    public bool ShowCBMS
    {
        get { return pnlChargeback.Visible; }
        set { pnlChargeback.Visible = value; }
    }


    public bool ShowCBMSPlus
    {
        get { return pnlCBRefundReports.Visible; }
        set { pnlCBRefundReports.Visible = value; }
    }

    public bool ShowAdvReports
    {
        get { return pnlAdvancedReports.Visible; }
        set { pnlAdvancedReports.Visible = value; }
    }

    public bool ShowReports
    {
        get { return pnlReports.Visible; }
        set { pnlReports.Visible = value; }
    }

    public bool ShowServices
    {
        get { return pnlServices.Visible; }
        set { pnlServices.Visible = value; }
    }

    public bool ShowLinks
    {
        get { return pnlLinks.Visible; }
        set { pnlLinks.Visible = value; }
    }

    public bool ShowTickets
    {
        get { return pnlTickets.Visible; }
        set { pnlTickets.Visible = value; }
    }

    public bool ShowSupport
    {
        get { return pnlSupport.Visible; }
        set { pnlSupport.Visible = value; }
    }

    public bool ShowAdmin
    {
        get { return pnlAdmin.Visible; }
        set { pnlAdmin.Visible = value; }
    }

    private string _SetSideMenu = "";

    public string SetSideMenu
    {
        get { return _SetSideMenu; }
        set
        {
            this.handleSelection(value);
        }
    }
    public bool ShowRDR
    {
        get { return panelRDR.Visible;  }
        set { panelRDR.Visible = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (UserSessions.CurrentPrivateLabel != null)
        {
            blLinks.DisplayMode = BulletedListDisplayMode.HyperLink;
            blLinks.Items.Clear();
            blLinks.Items.Add(new ListItem("Main Website", "http://" + UserSessions.CurrentPrivateLabel.PLWebsite.Replace("http://", "").Replace("https://", "").Trim()));
            if (!UserSessions.CurrentPrivateLabel.UID.ToUpper().Equals(PrivateLabel.PRIVATELABEL_OPTIMALPAYMENTS))
            {
                blLinks.Items.Add(new ListItem("Virtual Terminal", "http://" + UserSessions.CurrentPrivateLabel.VTURL.Replace("http://", "").Replace("https://", "").Trim()));
            }
            // wipe out everything except merchant forms.
            blServices.Items.Clear();
            blServices.Items.Add(new ListItem("Merchant Forms", "~/web/SecureServiceForms/frmApplications.aspx"));
            FormHandler.HideOrDisablePrivateLabelControlInsight(this.Page);

        }
        else
        {

            this.SetInterlinkPermissions();

        }

        string[] str = new string[3];
        str = ConfigurationManager.AppSettings["ID"].ToString().Split(',');

        if (blReports.Items.Count > 0)
        {
            ListItem item = blReports.Items.FindByValue("~/web/SecureReportForms/frmPxpDailyBatchSummary.aspx");

            if (item != null)
            {
                Hashtable prms = new Hashtable();
                prms.Add("@HookTableKeyUID", UserSessions.CurrentMerchant.MerchantAppUID);

                UserFacade facade3 = new UserFacade();
                User user = facade3.GetUser(prms);

                if (user != null && user.UserPortals != null)
                {
                    foreach (UserPortal portal in user.UserPortals)
                    {
                        if (portal.PortalID.ToUpper() == PaymentXP.BusinessObjects.Constants.PORTAL_PAYMENTXP.ToUpper())
                        {
                            if (!portal.Enabled)
                                blReports.Items.RemoveAt(blReports.Items.IndexOf(item));
                        }
                    }
                }
                else
                {
                    blReports.Items.RemoveAt(blReports.Items.IndexOf(item));
                }
                //Ani: DM-5984
                var liBatchDepositDetailsRpt = blReports.Items.FindByValue("~/web/SecureReportForms/frmBatchDepositDetails.aspx");
                if (!UserSessions.CurrentMerchant.BillingMethodUID.ToUpper().Equals(Constants.BILLING_METHOD_COMBINED))
                {
                    blReports.Items.Remove(liBatchDepositDetailsRpt);
                }
            }
        }

        if (UserSessions.CurrentMerchant != null)
        {

            blAdvReports.Visible = (this.ShowAdvReports && (UserSessions.CurrentMerchant.UseAdvancedReporting || UserSessions.CurrentUser.IsInternal)) ? true : false;

            if (ShowCBMS)
            {
                // only enable cbms if global flag is on, and either merchant has it enabled, or you're an internal user.
                if (CommonUtility.Util.if_b(ConfigurationManager.AppSettings["EnableAdminCBMS"], false)
                        && (UserSessions.CurrentMerchant.UseCBMS || UserSessions.CurrentUser.IsInternal))
                {
                    UserSessions.CurrentMerchant.UseCBMS = true;
                    pnlChargeback.Visible = true;
                }
                else
                {
                    UserSessions.CurrentMerchant.UseCBMS = false;
                    pnlChargeback.Visible = false;
                }

            }

            // only enable cbms plus if global flag is on, and either merchant has it enabled, or you're an internal user.
            if ((UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.CBRefundOn) || UserSessions.CurrentUser.IsInternal)
            {
                UserSessions.CurrentMerchant.CBRefundOn = true;
                pnlCBRefundReports.Visible = true;
            }
            else
            {
                UserSessions.CurrentMerchant.CBRefundOn = false;
                pnlCBRefundReports.Visible = false;
            }

            if (blAdvReports.Visible)
            {
                UserSessions.CurrentMerchant.UseAdvancedReporting = true;

                if (UserSessions.CurrentUser.IsInternal == false)
                {
                    if (blAdvReports.Items.Count > 0)
                    {
                        ListItem item = blAdvReports.Items.FindByValue("~/web/SecureAdvancedReportForms/frmChargebackMonitor.aspx");
                        if (item != null)
                            blAdvReports.Items.RemoveAt(blAdvReports.Items.IndexOf(item));
                    }
                }
            }
            // DM-3314.- Validate if the Merchat is subscribed to RDR Set Up
            if (UserSessions.CurrentMerchant.IsRDRSubscribed)
            {
                panelRDR.Visible = true;
                handleSelection(_SetSideMenu);
                if (UserSessions.CurrentUser != null)
                {
                    // DM-4250 Begin
                    bool perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;
                    if (!perform && blRDR.Items != null && blRDR.Items.Count > 1)
                    { 
                        blRDR.Items.RemoveAt(1);
                    }
                    // DM-4250 End
                }
            }

            var liFraudDisputeFee = blReports.Items.FindByValue("~/web/SecureReportForms/frmFraudDisputeFeeDetail.aspx");
            if (!UserSessions.CurrentMerchant.IsDMAllocation && liFraudDisputeFee != null)
            {
                blReports.Items.Remove(liFraudDisputeFee);
            }
        }

        if (UserSessions.CurrentUser != null && UserSessions.CurrentUser.IsAgent == true)
        {
            pnlTickets.Visible = false;

            Agent agent = DataAccess.DataAgentDao.GetAgent(UserSessions.CurrentUser.AgentUID);

            blAdvReports.Visible = (this.ShowAdvReports && (blAdvReports.Visible || agent.AgentGroupID == (int)SalesPartnerGroupID.MidMarket)) ? true : false;
        
        }

        pnlAdvancedReports.Visible = (blAdvReports.Visible);//|| blAReports.Visible);    

        if (!UserFacade.ShowAdvancedReporting(UserSessions.CurrentUser, UserSessions.CurrentMerchant, ePortals.MERCHANT))
        {
            pnlAdvancedReports.Visible = false;
        }
    }

    private void SetInterlinkPermissions()
    {
        ListItem liVT = null;

        blLinks.DisplayMode = BulletedListDisplayMode.LinkButton;

        blLinks.Click += blLinks_Click;

        foreach (ListItem li in blLinks.Items)
        {
            if (li.Text == "Virtual Terminal")
            {
                liVT = li;
            }
        }

        if (liVT != null)
        {

            if (UserSessions.CurrentMerchant != null)
            {
                MerchantApp app = UserSessions.CurrentMerchant;
                app.SubscribedPortals = DataMerchantApp.GetInstance().GetSubscribedPortals(app, false);
                bool hasPXPAccess = app.HasAccessToPortal(PaymentXP.BusinessObjects.Constants.PORTAL_PAYMENTXP);

                //modified by Chandra for PXP-8272 
                liVT.Enabled = hasPXPAccess && UserSessions.CurrentUser.HasAccessToPortal(PaymentXP.BusinessObjects.Constants.PORTAL_PAYMENTXP);

                //modified by Chandra for PXP-8418
                if (app.IsNutraMerchant)
                {
                    blLinks.Items.RemoveAt(blLinks.Items.IndexOf(liVT));
                }
            }
            else
            {
                liVT.Enabled = false;

            }

            liVT.Attributes["style"] = "none";
        }        


    }

    protected void blLinks_Click(object sender, BulletedListEventArgs e)
    {

        switch (e.Index)
        {
            case 0:  // merituspayment
                //URL Changed By Ali For PXP-8056
                Response.Redirect("http://www.paysafe.com", true);
                break;

            case 1:  // virtual terminal
                //Code changes doen for PXP-16666 by koshlendra start              
                if (UserSessions.CurrentUser.HasAccessToPortal(PaymentXP.BusinessObjects.Constants.PORTAL_PAYMENTXP))
                {
                    string url = LogonTokenFacade.BuildTransferUrl(ConfigurationManager.AppSettings["PaymentXpPortalLoginUrl"], UserSessions.CurrentUser, this.Request, UserSessions.CurrentMerchant);

                    //2. open new window for the transfer url
                    Page.ClientScript.RegisterClientScriptBlock(Page.GetType(), Guid.NewGuid().ToString(), CommonUtility.JSScriptProvider.BuildOpenWindowScript(url, "pxpWindow"), true);

                    //Response.Redirect(WebUtil.GetMyUrl(), false);
                }
                //Code changes doen for PXP-16666 by koshlendra end
                break;
        }


    }

    protected void handleSelection(string theValue)
    {
        _SetSideMenu = theValue;
        bool _activePage = false;
        // clear all attributes first
        foreach (ListItem li in blReports.Items)
        {
            li.Attributes.Clear();
        }

        foreach (ListItem li in blServices.Items)
        {
            li.Attributes.Clear();
        }

        foreach (ListItem li in blTickets.Items)
        {
            li.Attributes.Clear();
        }

        foreach (ListItem li in blAdmin.Items)
        {
            li.Attributes.Clear();
        }

        foreach (ListItem li in blSupport.Items)
        {
            li.Attributes.Clear();
        }

        foreach (ListItem li in blAdvReports.Items)
        {
            li.Attributes.Clear();
        }

        foreach (ListItem li in blChargeback.Items)
        {
            li.Attributes.Clear();
        }

        foreach (ListItem li in blCBRefundReports.Items)
        {
            li.Attributes.Clear();
        }
        foreach (ListItem li in blRDR.Items)
        {
            li.Attributes.Clear();
        }
        if (panelRDR.Visible)
        {
            _activePage = SetActiveClassMenu(blRDR.Items);
        }
        if (pnlReports.Visible && !_activePage)
        {
            _activePage = SetActiveClassMenu(blReports.Items);
        }

        if (pnlAdvancedReports.Visible && !_activePage)
        {
            _activePage = SetActiveClassMenu(blAdvReports.Items);
        }

        if (pnlServices.Visible && !_activePage)
        {
            _activePage = SetActiveClassMenu(blServices.Items);
        }

        if (pnlTickets.Visible && !_activePage)
        {
            _activePage = SetActiveClassMenu(blTickets.Items);
        }

        if (pnlAdmin.Visible && !_activePage)
        {
            _activePage = SetActiveClassMenu(blAdmin.Items);
        }

        if (pnlSupport.Visible && !_activePage)
        {
            _activePage = SetActiveClassMenu(blSupport.Items);
        }

        if (pnlChargeback.Visible && !_activePage)
        {
            SetActiveClassMenu(blChargeback.Items);
        }

        //We will need to check the CBRefundOn flag from sessions, 
        //as this is set before setting the  visibility of the CBMS Plus panel.
        if (UserSessions.CurrentMerchant != null)
        {
            if (UserSessions.CurrentMerchant.CBRefundOn)
            {
                SetActiveClassMenu(blCBRefundReports.Items); 
            }
        }
    }
    private bool SetActiveClassMenu(ListItemCollection collection)
    {
        foreach (ListItem li in collection)
        {
            if (li.Text.Trim().ToLower() == _SetSideMenu.Trim().ToLower())
            {
                li.Attributes.Add("class", "active");
                return true;
            }
        }
        return false;
    }
}
