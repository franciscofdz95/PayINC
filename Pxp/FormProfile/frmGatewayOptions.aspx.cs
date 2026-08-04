using System;
using System.Data;
//using System.Drawing;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Globalization;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using PaymentXP.WebControls.Editor;
using System.IO;
using System.Collections.Generic;
using PaymentXP.BusinessObjects.PayPal;



public partial class frmGatewayOptions : frmBaseDataEntry
{
    public int LoadedThemeID
    {
        get
        {
            if (Session["LoadedTheme"] == null)
                return 0;

            return (int)Session["LoadedTheme"];
        }
        set { Session["LoadedTheme"] = value; }
    }

    private byte[] TempLogo
    {
        get { return Session["Logo"] as byte[]; }
        set { Session["Logo"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        //Application Styling for ASP.NET Controls
        Infragistics.WebUI.Shared.AppStyling.AppStylingManager.Settings.EnableAppStyling = true;
        Infragistics.WebUI.Shared.AppStyling.AppStylingManager.Settings.StyleSetName = "Default";

        //((HyperLink)this.Master.FindControl("lnkRiskSettings")).CssClass = "active";
        this.Master.SetActiveMenu(WebEnums.eMenu.P_GatewayOptions);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        btnPreview.Attributes["onclick"] = "CSSEditor.saveToHidden();";
        btnSave.Attributes["onclick"] = "CSSEditor.saveToHidden();";

        cePage.Settings.Add(new Setting("Header", "#Header", "<div id=\"Header\">Header</div>", string.Empty));
        cePage.Settings.Add(new Setting("Body", "#Content", "<div id=\"Content\">Body</div>", string.Empty));
        cePage.Settings.Add(new Setting("Sides", "#InnerContent", "<div id=\"InnerContent\">Sides</div>", @"width: 700px;
																											border-right: solid 1px #22659a;
																											border-left: solid 1px #22659a;
																				 							border-bottom: solid 1px #22659a;
																											margin-left: auto;
																											margin-right: auto;
																											text-align: left;
																											padding: 10px;"));
        cePage.Settings.Add(new Setting("Section Headers", ".SectionHeader", "<div class=\"SectionHeader\">Section Header</div>", @"padding-bottom: 3px;
																																	border-bottom: solid 2px #1993BE;
																																	font: bold 14pt 'Century Gothic';
																																	color: #1993BE;
																																	clear: both;"));
        cePage.Settings.Add(new Setting("Section Titles", ".SectionTitle", "<div class=\"SectionTitle\">Section Titles</div>", string.Empty));
        cePage.Settings.Add(new Setting("Section Body", ".SectionBody", "<div class=\"SectionBody\">Section Body</div>", @"padding-top: 10px;
																														margin-bottom: 20px;"));
        cePage.Settings.Add(new Setting("Labels", ".Label", "<div class=\"Label\">Labels</div>", @"	width: 175px;
																									float: left;
																									background: #fafafa;
																									margin-bottom: 1px;
																									padding: 3px;
																									color: #606060;
																									font-size: 10pt;"));
        cePage.Settings.Add(new Setting("Fields", ".Field", "<div class=\"Field\">Fields</div>", @"	width: 300px;
																									float: left;
																									background: #fafafa;
																									color: #666;
																									padding: 3px;
																									margin-bottom: 1px;"));
        cePage.Settings.Add(new Setting("Textboxes", ".Field input", "<div class=\"Field\"><input type=\"text\" /></div>", string.Empty));
        cePage.Settings.Add(new Setting("Buttons", ".button", "<button class=\"button\">Button</button>", @"cursor: pointer;
																											background: #41a65f;
																											color: #fff;
																											font-weight: bold;
																											border: none;
																											padding: 5px 10px;"));

        phExtensionFailed.Visible = false;

        // on the options page, run the logic to select the panel on initial run.
        //  this.DropDownList1_SelectedIndexChanged(null, null);

        if (!this.IsPostBack)
        {

            bool perform = false;

            perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;

            if (perform == false)
                Response.Redirect("~/frmNoAccess.aspx");

            LookupHandler.LoadGatewayMode(GatewayModeUID);
            LookupHandler.LoadHour(SettlementSchedule);
            SettlementSchedule.Items.Add(new ListItem("Manual", "Manual"));

            this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);

            UserSessions.CurrentMerchant.Clone();

            UserSessions.CurrentMerchant.CloneMerchantApp();

            //switch (UserSessions.CurrentMerchant.ID)
            //{
            //    case "10012":
            //        Panel1.Visible = false;
            //        pnlTools.Visible = false;
            //        break;
            //}


            //hypChangeLogs.NavigateUrl = string.Format("{0}FormReports/frmChangeLogs.aspx?ObjectName=GatewayOptions&UID={1}&PostBackURL={2}"
            //        , WebUtil.GetBaseUrl()
            //        , Server.UrlEncode(UserSessions.CurrentMerchant.MerchantAppUID)
            //        , Server.UrlEncode(WebUtil.GetMyUrl())
            //        );


            //hypChangeLogs.NavigateUrl = string.Format("{0}FormReports/frmChangeLogs.aspx?ObjectName=GatewayOptions&ID={1}&PostBackURL={2}"
            //        , WebUtil.GetBaseUrl()
            //        , Server.UrlEncode(UserSessions.CurrentMerchant.ID.ToString())
            //        , Server.UrlEncode(WebUtil.GetMyUrl())
            //        );


            // rfvThemeName.Enabled = true;

        }
    }

    protected void btnPreview_Click(object sender, EventArgs e)
    {
        Session["Styling"] = cePage.hdnCSS.Text;

        Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "WebHostPreview", "$(document).ready(function() { OpenPreview(); });", true);
    }

    public string GetSelectedListItems(ListControl lst)
    {
        string selected = string.Empty;
        foreach (ListItem item in lst.Items)
        {
            if (item.Selected)
                selected += item.Value;
        }

        return selected;
    }

    public string SetSelectedListItems(ListControl lst, string selected)
    {

        for (int i = 0; i < selected.Length; i++)
        {
            ListItem item = lst.Items.FindByValue(selected.Substring(i, 1));
            if (item != null)
                item.Selected = true;
        }

        return selected;
    }

    public override Label ErrorDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Label RecordDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel DetailPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel NavigationPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    protected void cePage_LogoDeleted(object sender, EventArgs e)
    {
        //TempLogo = null;

        MPSTheme LoadedTheme = DataMPSTheme.Instance.GetTheme(new Guid(UserSessions.CurrentMerchant.MerchantAppUID), LoadedThemeID);

        if (LoadedTheme != null)
            DataMPSLogo.Instance.DeleteLogo(LoadedTheme.ThemeUID);
        else
            TempLogo = null;
    }

    protected void cePage_LogoUploading(object sender, LogoUploadingEventArgs e)
    {
        using (BinaryReader Reader = new BinaryReader(e.PostedFile.InputStream))
        {
            TempLogo = Reader.ReadBytes((int)e.PostedFile.InputStream.Length);
        }
    }

    protected void cePage_ExtensionFailed(object sender, EventArgs e)
    {
        phExtensionFailed.Visible = true;
    }

    private void ShowHostedPaymentKey()
    {
        HostedPaymentToken merchantToken = DataToken.SelectHostedPaymentToken(Convert.ToInt32(UserSessions.CurrentMerchant.ID), null);

        if (merchantToken != null)
        {
            this.lblHPTokenText.Visible = merchantToken.IsActive;
            this.lblHostedPaymentToken.Visible = merchantToken.IsActive;
            //PXP-13089 by Satyajit on 02/14/2020
            if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.ID != null && Convert.ToInt32(UserSessions.CurrentMerchant.ID) == 10012)
            {
                this.lblHostedPaymentToken.Text = "Please contact Paysafe for testing credentials";
                this.MerchantKey.Text = "Please contact Paysafe for testing credentials";
            }
            else
            {
                this.lblHostedPaymentToken.Text = merchantToken.Token;
            }         
            if (merchantToken.IsMobileActive)
                ddlPages.Items.Insert(ddlPages.Items.Count - 1, new ListItem("Mobile Hosted Page", "9"));
        }
    }

    public override void FormShow(string ID)
    {
        LoadTheme(LoadedThemeID);
        wucRTSettings.LoadFXPSettings();
        MerchantApp app = UserSessions.CurrentMerchant;

        FormBinding.BindObjectToControls(app, pnlSettings);

        FormHandler.SetControlEditMode(pnlSettings, this.EditMode);
        URLPostback.Text = app.URLPostback;
        URLSilentPost.Text = app.URLSilentPost;


        // show this page initially and bind data.
        pnlPXPPostSalePage.Visible = true;
        wucGatewayPagePXP1.FormShow("");

        // hide this initially.
        pnlCustomerHostedPage.Visible = false;
        pnlHostedPaymentPage.Visible = false;

        // Fady Massoud 02/20/2018
        //PXP-4287 Truvision Integration #Part 4 -- Add ability in Zeus to access Mobile Hosted page
        pnlMobileHostedPage.Visible = false;


        // 3 -> Options tab
        if (WebTab1.SelectedIndex == 3)
        {
            this.DropDownList1_SelectedIndexChanged(null, null);
        }

        //load default logo image for preview
        if (UserSessions.CurrentMerchant != null)
        {
            //get your preview logo here
            Hashtable prms = new Hashtable();
            prms.Add("@ForeignUID", UserSessions.CurrentMerchant.MerchantAppUID);

            MPSLogo merchantlogo = DataMPSLogo.Instance.GetLogo(prms);

            if (merchantlogo.ForeignID == -1)
            {
                //no logo, display default pxp logo
                this.imgLogo.ImageUrl = "~/images/logodarkblue.gif";
            }
            else
            {
                this.imgLogo.ImageUrl = "data:image/jpg;base64," + Convert.ToBase64String(merchantlogo.LogoContent);
            }
        }

        this.wucRTSettings.Visible = UserSessions.CurrentMerchant.FraudXPOn;

        this.HandlePayPalPermissionsPanels();
        ShowHostedPaymentKey();
    }

    private void LoadTheme(int LoadedThemeID)
    {
        if (LoadedThemeID > 0)
        {
            MPSTheme LoadedTheme = DataMPSTheme.Instance.GetTheme(new Guid(UserSessions.CurrentMerchant.MerchantAppUID), LoadedThemeID);

            if (LoadedTheme != null)
            {
                txtThemeName.Text = LoadedTheme.Name;
                cePage.hdnCSS.Text = LoadedTheme.CSS;

                MPSLogo Logo = DataMPSLogo.Instance.GetLogo(LoadedTheme.ThemeUID);

                if (Logo != null)
                    TempLogo = Logo.LogoContent;
                else
                    TempLogo = null;
            }
        }
    }

    public override void FormClear()
    {
        txtThemeName.Text = string.Empty;
        cePage.hdnCSS.Text = string.Empty;
        TempLogo = null;

    }

    public override bool FormSave()
    {
        bool ret = false;
        MerchantFacade facade = new MerchantFacade();

        if (WebTab1.SelectedIndex == 0)
        {
            if (this.FormDataCheck())
            {
                UserSessions.CurrentMerchant.UserUpdated = UserSessions.CurrentUser.UserName;//Code added for PXP-15943

                if (this.UpdateMerchantAppTransDB())
                {
                    UserSessions.CurrentMerchant.CloneMerchantApp();

                    FormBinding.BindControlsToObject(UserSessions.CurrentMerchant, pnlSettings);

                    facade.UpdateMerchantAppPXP(UserSessions.CurrentMerchant);

                    UserSessions.CurrentMerchant.URLPostback = URLPostback.Text;
                    UserSessions.CurrentMerchant.URLSilentPost = URLSilentPost.Text;

                    wucRTSettings.SaveSettings();

                    SaveMerchantLogo();

                    string changes = UserSessions.CurrentMerchant.GetChangedValues();

                    if (!string.IsNullOrEmpty(changes))
                    {
                        DataUser.GetInstance().InsertChangeLog(
                            UserSessions.CurrentMerchant.BusinessDBAName
                            , UserSessions.CurrentUser.UserName
                            , UserSessions.CurrentMerchant.MerchantAppUID
                            , Convert.ToInt32(UserSessions.CurrentMerchant.ID)
                            , "GatewayOptions"
                            , changes, Constants.PORTAL_PAYMENTXP);
                    }


                    ret = true;
                    FormHandler.SetCurrentMerchant(UserSessions.CurrentMerchant.MerchantAppUID);

                    // after set the current merchant, we clone it again.
                    UserSessions.CurrentMerchant.CloneMerchantApp();

                }
            }
        }
        else if (WebTab1.SelectedIndex == 1)
        {
            if (LoadedThemeID > 0)
            {

                if (txtThemeName.Text.Trim() == string.Empty)
                {
                    WucMessage1.AddMessageError("TheemeName is required.");
                    return false;
                }

                Hashtable Parameters = new Hashtable();

                MPSTheme theme = new MPSTheme();
                theme.ThemeID = LoadedThemeID;
                theme.Name = txtThemeName.Text;
                theme.ForeignUID = new Guid(UserSessions.CurrentMerchant.MerchantAppUID);
                theme.ForeignID = Convert.ToInt32(UserSessions.CurrentMerchant.ID);
                theme.CSS = cePage.hdnCSS.Text;
                theme.UserUpdated = UserSessions.CurrentUser.UserID;
                theme.DateUpdated = DateTime.Now;

                DataMPSTheme.Instance.UpdateTheme(theme);

                txtThemeName.Text = string.Empty;

                MPSTheme UpdatedTheme = DataMPSTheme.Instance.GetTheme(new Guid(UserSessions.CurrentMerchant.MerchantAppUID), LoadedThemeID);
                MPSLogo Logo = DataMPSLogo.Instance.GetLogo(UpdatedTheme.ThemeUID);

                if (Logo == null)
                    InsertLogo(UpdatedTheme);
                else if (TempLogo != null)
                {
                    Parameters = new Hashtable();

                    Parameters.Add("@ForeignUID", UpdatedTheme.ThemeUID);
                    Parameters.Add("@LogoContent", TempLogo);

                    DataMPSLogo.Instance.UpdateLogo(Parameters);
                }
            }
            else
            {
                if (txtThemeName.Text.Trim() == string.Empty)
                {
                    WucMessage1.AddMessageError("Theme Name is required.");
                    return false;
                }

                MPSTheme NewTheme = new MPSTheme();

                NewTheme.ForeignUID = new Guid(UserSessions.CurrentMerchant.MerchantAppUID);
                NewTheme.ForeignID = int.Parse(UserSessions.CurrentMerchant.ID);
                NewTheme.ForeignType = "Merchant";
                NewTheme.Name = txtThemeName.Text;
                NewTheme.CSS = cePage.hdnCSS.Text;
                NewTheme.UserCreated = UserSessions.CurrentUser.UserID;
                NewTheme.DateCreated = DateTime.Now;

                DataMPSTheme.Instance.AddTheme(NewTheme);

                InsertLogo(NewTheme);
            }

            ret = true;
        }
        else if (WebTab1.SelectedIndex == 3)
        {
            // call managegateaypage here



        }

        if (ret)
        {
            this.Adding = false;
            this.EditMode = false;
            this.ToggleButtons();
        }

        return ret;
    }

    private void InsertLogo(MPSTheme NewTheme)
    {
        if (TempLogo != null)
        {
            MPSTheme InsertedTheme = DataMPSTheme.Instance.GetTheme(NewTheme.ForeignUID, NewTheme.ThemeID);
            MPSLogo NewLogo = new MPSLogo();

            NewLogo.ForeignUID = InsertedTheme.ThemeUID;
            NewLogo.ForeignID = InsertedTheme.ThemeID;
            NewLogo.LogoContent = TempLogo;
            NewLogo.ForeignType = "MerchantTheme";

            DataMPSLogo.Instance.AddLogo(NewLogo);
        }
    }

    protected void gvThemes_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        gvThemes.SelectedIndex = e.NewSelectedIndex;
        LoadedThemeID = (int)gvThemes.DataKeys[e.NewSelectedIndex].Value;

        cePage.hdnCSS.Text = string.Empty;

        LoadTheme(LoadedThemeID);

        Session["Styling"] = cePage.hdnCSS.Text;

        EditMode = true;
        ToggleButtons();
        FormShow(RecordID);

    }

    protected void gvThemes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        MPSLogo CurrentThemeImg;
        MPSTheme CurrentTheme;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CurrentTheme = e.Row.DataItem as MPSTheme;

            CurrentThemeImg = DataMPSLogo.Instance.GetLogo(CurrentTheme.ThemeUID);

            Image img = (Image)e.Row.FindControl("imgLogo");

            if (CurrentThemeImg != null)
            {
                if (CurrentThemeImg.ForeignID > 0)
                {
                    img.Visible = true;
                }
            }

            if (CurrentTheme.Active)
                gvThemes.SelectedIndex = e.Row.RowIndex;
        }
    }

    public override void FormNew()
    {
        this.FormClear();
        this.Adding = true;
        this.EditMode = true;
        this.ToggleButtons();
        //cePage.DeleteButton.Visible = false;
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        return this.wucRTSettings.FormDataCheck(this.WucMessage1);
    }

    public override void FormCancel()
    {
        this.EditMode = false;
        FormShow(this.RecordID);
        this.Adding = false;
        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
        btnEdit2.Enabled = !btnEdit2.Enabled;
        btnCancel.Enabled = btnCancel2.Enabled = !btnCancel.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
        btnReset.Enabled = btnReset2.Enabled = !btnReset.Enabled;
        btnAddTheme.Enabled = !btnAddTheme.Enabled;
        //btnEditTheme.Enabled = !btnEditTheme.Enabled;
        gvThemes.Enabled = !gvThemes.Enabled;
        btnSave2.Enabled = !btnSave2.Enabled;

        this.fuLogo.Enabled = !btnEdit2.Enabled;
        this.btnUpload.Enabled = !btnEdit2.Enabled;
    }

    protected void btnEditTheme_Click(object sender, EventArgs e)
    {
        this.EditMode = true;
        this.ToggleButtons();
        this.FormShow(this.RecordID);
    }

    protected void btnAddTheme_Click(object sender, EventArgs e)
    {
        this.Adding = true;
        LoadedThemeID = 0;
        this.ToggleButtons();
        this.FormClear();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        this.EditMode = true;
        this.ToggleButtons();
        this.FormShow(this.RecordID);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        this.FormCancel();
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        this.FormNew();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (this.FormSave())
        {
            //this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
            Response.Redirect("frmGatewayOptions.aspx");
        }
    }

    private void SaveMerchantLogo()
    {
        string[] imgToken = this.imgLogo.ImageUrl.Split(',');

        if (this.imgLogo.ImageUrl != "~/images/logodarkblue.gif" //default logo
            && imgToken.Length > 1 //base 64 image string in 2nd token
            && CommonUtility.Util.IsBase64String(imgToken[1])) //check to see if the 2nd token is a valid base 64 string
        {
            byte[] myData = Convert.FromBase64String(imgToken[1]);

            //need to figure out whether i gotta insert or update the logo
            //for the merchant. we should prolly just create one sp that
            //just figures out whether or not the logo needs to be inserted
            //or updated for the merchant id
            Hashtable prms = new Hashtable();
            prms.Add("@ForeignUID", UserSessions.CurrentMerchant.MerchantAppUID);

            MPSLogo merchantlogo = DataMPSLogo.Instance.GetLogo(prms);

            if (merchantlogo.ForeignID == -1)
            {
                //insert it
                merchantlogo.ForeignUID = new Guid(UserSessions.CurrentMerchant.MerchantAppUID);
                merchantlogo.ForeignID = int.Parse(UserSessions.CurrentMerchant.ID);
                merchantlogo.ForeignType = "MerchantLogo";
                merchantlogo.LogoContent = myData;

                DataMPSLogo.Instance.AddLogo(merchantlogo);
            }
            else
            {
                //update it
                prms.Add("@LogoContent", myData);
                DataMPSLogo.Instance.UpdateLogo(prms);
            }
        }
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        txtThemeName.Enabled = this.EditMode || this.Adding;
        cePage.Enabled = btnPreview.Enabled = this.EditMode || this.Adding;

        btnActivateTheme.Enabled = !this.EditMode;

        if (UserSessions.CurrentMerchant != null)
        {
            gvThemes.DataSource = DataMPSTheme.Instance.GetThemes(new Guid(UserSessions.CurrentMerchant.MerchantAppUID));
            gvThemes.DataBind();
        }

        //gvThemes.Columns[0].Visible = !(this.EditMode || this.Adding);

        ///btnAddTheme.Visible = WebTab1.SelectedIndex == 1;

        //if (this.EditMode || this.Adding)
        //    phStyle.Controls.Add(new LiteralControl(".igtab_THText { display: none; }"));


        btnEdit2.CssClass = btnEdit2.Enabled ? "button" : "buttondisabled";
        btnCancel.CssClass = btnCancel2.CssClass = (btnSave.Enabled) ? "button" : "buttondisabled";
        btnSave.CssClass = btnSave2.CssClass = (btnSave.Enabled) ? "button" : "buttondisabled";
        btnReset.CssClass = btnReset2.CssClass = (btnReset.Enabled) ? "button" : "buttondisabled";
        btnAddTheme.CssClass = (btnAddTheme.Enabled) ? "button" : "buttondisabled";

        if (UserSessions.CurrentMerchant != null)
        {

            if (Convert.ToInt32(UserSessions.CurrentMerchant.ID.Trim().ToString()) == Convert.ToInt32(ConfigurationManager.AppSettings["DemoAccount"].Trim().ToString()))
            {
                FormHandler.DisableRequiredControlsDemo(this.Panel1, false);
            }
        }
    }

    private bool UpdateMerchantAppTransDB()
    {
        try
        {
            DataRisk data = DataAccess.DataRiskDao;
            Hashtable prms = new Hashtable();

            prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);

            //prms.Add("@ReceiptEmailCustomer", ReceiptEmailCustomer.Checked);
            //prms.Add("@ReceiptEmailMerchant", ReceiptEmailMerchant.Checked);

            //prms.Add("@RequiredName", RequiredName.Checked);
            //prms.Add("@RequiredAddress", RequiredAddress.Checked);
            //prms.Add("@RequiredCity", RequiredCity.Checked);
            //prms.Add("@RequiredState", RequiredState.Checked);
            //prms.Add("@RequiredZipcode", RequiredZipcode.Checked);
            //prms.Add("@RequiredCountry", RequiredCountry.Checked);
            //prms.Add("@RequiredPhone", RequiredPhone.Checked);
            //prms.Add("@RequiredEmail", RequiredEmail.Checked);
            //prms.Add("@RequiredCVV", RequiredCVV.Checked);
            //prms.Add("@RequiredIP", RequiredIP.Checked);

            //prms.Add("@RequiredReferenceNo", RequiredReferenceNo.Checked);
            //prms.Add("@RequiredOrderDesc", RequiredOrderDesc.Checked);
            //prms.Add("@RequiredPurchaseNo", RequiredPurchaseNo.Checked);
            //prms.Add("@RequiredShippingAmt", RequiredShippingAmt.Checked);
            //prms.Add("@RequiredTaxAmt", RequiredTaxAmt.Checked);
            //prms.Add("@RequiredMDF1", RequiredMDF1.Checked);
            //prms.Add("@RequiredMDF2", RequiredMDF2.Checked);
            //prms.Add("@RequiredMDF3", RequiredMDF3.Checked);
            //prms.Add("@RequiredMDF4", RequiredMDF4.Checked);
            //prms.Add("@RequiredMDF5", RequiredMDF5.Checked);
            //prms.Add("@RequiredMDF6", RequiredMDF6.Checked);
            //prms.Add("@RequiredMDF7", RequiredMDF7.Checked);
            //prms.Add("@RequiredMDF8", RequiredMDF8.Checked);
            //prms.Add("@RequiredMDF9", RequiredMDF9.Checked);
            //prms.Add("@RequiredMDF10", RequiredMDF10.Checked);
            //prms.Add("@RequiredMDF11", RequiredMDF11.Checked);
            //prms.Add("@RequiredMDF12", RequiredMDF12.Checked);
            //prms.Add("@RequiredMDF13", RequiredMDF13.Checked);
            //prms.Add("@RequiredMDF14", RequiredMDF14.Checked);
            //prms.Add("@RequiredMDF15", RequiredMDF15.Checked);
            //prms.Add("@RequiredMDF16", RequiredMDF16.Checked);
            //prms.Add("@RequiredMDF17", RequiredMDF17.Checked);
            //prms.Add("@RequiredMDF18", RequiredMDF18.Checked);
            //prms.Add("@RequiredMDF19", RequiredMDF19.Checked);
            //prms.Add("@RequiredMDF20", RequiredMDF20.Checked);
            //prms.Add("@DisplayAddress", DisplayAddress.Checked);
            //prms.Add("@DisplayCity", DisplayCity.Checked);
            //prms.Add("@DisplayCountry", DisplayCountry.Checked);
            //prms.Add("@DisplayCVV", DisplayCVV.Checked);
            //prms.Add("@DisplayEmail", DisplayEmail.Checked);
            ////prms.Add("@DisplayIP", DisplayIP.Checked);
            //prms.Add("@DisplayName", DisplayName.Checked);
            //prms.Add("@DisplayPhone", DisplayPhone.Checked);
            //prms.Add("@DisplayState", DisplayState.Checked);
            //prms.Add("@DisplayZipcode", DisplayZipcode.Checked);
            //prms.Add("@DisplayReferenceNo", DisplayReferenceNo.Checked);
            //prms.Add("@DisplayOrderDesc", DisplayOrderDesc.Checked);
            //prms.Add("@DisplayPurchaseNo", DisplayPurchaseNo.Checked);
            //prms.Add("@DisplayShippingAmt", DisplayShippingAmt.Checked);
            //prms.Add("@DisplayTaxAmt", DisplayTaxAmt.Checked);
            //prms.Add("@DisplayMDF1", DisplayMDF1.Checked);
            //prms.Add("@DisplayMDF2", DisplayMDF2.Checked);
            //prms.Add("@DisplayMDF3", DisplayMDF3.Checked);
            //prms.Add("@DisplayMDF4", DisplayMDF4.Checked);
            //prms.Add("@DisplayMDF5", DisplayMDF5.Checked);
            //prms.Add("@DisplayMDF6", DisplayMDF6.Checked);
            //prms.Add("@DisplayMDF7", DisplayMDF7.Checked);
            //prms.Add("@DisplayMDF8", DisplayMDF8.Checked);
            //prms.Add("@DisplayMDF9", DisplayMDF9.Checked);
            //prms.Add("@DisplayMDF10", DisplayMDF10.Checked);
            //prms.Add("@DisplayMDF11", DisplayMDF11.Checked);
            //prms.Add("@DisplayMDF12", DisplayMDF12.Checked);
            //prms.Add("@DisplayMDF13", DisplayMDF13.Checked);
            //prms.Add("@DisplayMDF14", DisplayMDF14.Checked);
            //prms.Add("@DisplayMDF15", DisplayMDF15.Checked);
            //prms.Add("@DisplayMDF16", DisplayMDF16.Checked);
            //prms.Add("@DisplayMDF17", DisplayMDF17.Checked);
            //prms.Add("@DisplayMDF18", DisplayMDF18.Checked);
            //prms.Add("@DisplayMDF19", DisplayMDF19.Checked);
            //prms.Add("@DisplayMDF20", DisplayMDF20.Checked);
            //prms.Add("@NameMDF1", NameMDF1.Text);
            //prms.Add("@NameMDF2", NameMDF2.Text);
            //prms.Add("@NameMDF3", NameMDF3.Text);
            //prms.Add("@NameMDF4", NameMDF4.Text);
            //prms.Add("@NameMDF5", NameMDF5.Text);
            //prms.Add("@NameMDF6", NameMDF6.Text);
            //prms.Add("@NameMDF7", NameMDF7.Text);
            //prms.Add("@NameMDF8", NameMDF8.Text);
            //prms.Add("@NameMDF9", NameMDF9.Text);
            //prms.Add("@NameMDF10", NameMDF10.Text);
            //prms.Add("@NameMDF11", NameMDF11.Text);
            //prms.Add("@NameMDF12", NameMDF12.Text);
            //prms.Add("@NameMDF13", NameMDF13.Text);
            //prms.Add("@NameMDF14", NameMDF14.Text);
            //prms.Add("@NameMDF15", NameMDF15.Text);
            //prms.Add("@NameMDF16", NameMDF16.Text);
            //prms.Add("@NameMDF17", NameMDF17.Text);
            //prms.Add("@NameMDF18", NameMDF18.Text);
            //prms.Add("@NameMDF19", NameMDF19.Text);
            //prms.Add("@NameMDF20", NameMDF20.Text);
            prms.Add("@URLSilentPost", URLSilentPost.Text);
            prms.Add("@URLPostback", URLPostback.Text);
            prms.Add("@SearchField", SearchField.Text);
            //prms.Add("@DisplayShippingInfo", DisplayShippingInfo.Checked);

            return data.UpdateMerchantAppTransDB(prms) > 0;
        }
        catch (Exception exc)
        {
            WucMessage1.AddMessageError(exc.Message);
            throw exc;
        }
    }


    protected void grdAuth_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                CheckBox chkEnable = (CheckBox)e.Row.FindControl("chkEnabled");
                chkEnable.Checked = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "EnableAuth").ToString());
                chkEnable.Enabled = false;

                break;
            default:
                break;
        }
    }

    //protected void WebTab1_SelectedIndexChanged(object sender, Infragistics.Web.UI.LayoutControls.TabSelectedIndexChangedEventArgs e)
    //{
    //    rfvThemeName.Enabled = e.NewIndex == 1;
    //}

    private void HandlePayPalPermissionsPanels()
    {
        pnlPayPalSignup.Visible = false;
        pnlPayPal.Visible = false;
        pnlPayPalSetup.Visible = false;

        if (UserSessions.CurrentMerchant.GatewayAllowPayPal)
        {
            if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.PayPalPermToken))
            {
                pnlPayPal.Visible = true;
                lblPayPalMessage.Text = string.Format("Permissions have successfully been setup for the PayPal account associated with <b>{0}</b>", UserSessions.CurrentMerchant.PayPalEmail);
            }
            else
            {
                pnlPayPalSetup.Visible = true;
            }
        }
        else
        {
            pnlPayPalSignup.Visible = true;
        }
    }

    protected void lbPayPalReg_Click(object sender, EventArgs e)
    {

        Dictionary<string, string> diHeaders = new Dictionary<string, string>();

        diHeaders.Add("X-PAYPAL-SECURITY-USERID", ConfigurationManager.AppSettings["PayPal_APIUsername"]);
        diHeaders.Add("X-PAYPAL-SECURITY-PASSWORD", ConfigurationManager.AppSettings["PayPal_APIPassword"]);
        diHeaders.Add("X-PAYPAL-SECURITY-SIGNATURE", ConfigurationManager.AppSettings["PayPal_APISignature"]);
        diHeaders.Add("X-PAYPAL-APPLICATION-ID", "APP-80W284485P519543T");  // from the document
        //webRequest.Headers.Add("X-PAYPAL-DEVICE-IPADDRESS", "");
        diHeaders.Add("X-PAYPAL-REQUEST-DATA-FORMAT", "NV");
        diHeaders.Add("X-PAYPAL-RESPONSE-DATA-FORMAT", "NV");
        // diHeaders.Add("X-PAYPAL-SANDBOX-EMAIL-ADDRESS", "wnguy_1332281119_biz_api1.merituspayment.com");  // use this only when doint testing.

        string pp_endpoint = "";

        if (ConfigurationManager.AppSettings["PayPal_Environment"] == "sandbox")
        {
            pp_endpoint = "https://svcs.sandbox.paypal.com/Permissions/RequestPermissions";
        }
        else
        {
            pp_endpoint = "https://svcs.paypal.com/Permissions/RequestPermissions";
        }

        Dictionary<string, string> di = new Dictionary<string, string>();

        // NOTE: during testing, when we send this to paypal, paypal actually tries to resolve the url. if you send
        // in a localhost domain, it will error out.

        // on LIVE
        //string returnURL = WebUtil.GetBaseUrl() + "NotLoggedIn/frmPayPalPermissionsReturn.aspx?MerchantAppUID=" + UserSessions.CurrentMerchant.MerchantAppUID;

        // on LOCALHOST
        //string returnURL = "https://www.paymentxp.com/?MerchantAppUID=" + UserSessions.CurrentMerchant.MerchantAppUID;

        // on MPSNAVY
        string returnURL = "http://206.82.220.222/PaymentXP/NotLoggedIn/frmPayPalPermissionsReturn.aspx?MerchantAppUID=" + UserSessions.CurrentMerchant.MerchantAppUID;

        Dictionary<string, string> diPerms = new Dictionary<string, string>();
        diPerms.Add("scope(0)", "EXPRESS_CHECKOUT");
        diPerms.Add("scope(1)", "AUTH_CAPTURE");
        diPerms.Add("scope(2)", "BILLING_AGREEMENT");
        diPerms.Add("scope(3)", "REFERENCE_TRANSACTION");
        diPerms.Add("scope(4)", "TRANSACTION_DETAILS");
        diPerms.Add("scope(5)", "TRANSACTION_SEARCH");
        diPerms.Add("scope(6)", "REFUND");
        diPerms.Add("scope(7)", "ACCESS_BASIC_PERSONAL_DATA");
        diPerms.Add("callback", returnURL);

        string myparams = CommonUtility.Util.DictToUrl(diPerms, false);

        PayPalLogger.LogNVP(myparams);
        string myreturn = CommonUtility.HttpHandler.HttpPost(pp_endpoint, myparams, diHeaders);
        PayPalLogger.LogNVP(myreturn);

        Dictionary<string, string> diReturn = CommonUtility.Util.UrlToDict(myreturn);

        if (diReturn.ContainsKey("token"))
        {

            string paypal_url = "";

            if (ConfigurationManager.AppSettings["PayPal_Environment"] == "sandbox")
            {
                paypal_url = "https://www.sandbox.paypal.com/cgi-bin/webscr";
            }
            else
            {
                paypal_url = "https://www.paypal.com/cgi-bin/webscr";
            }

            string redir_url = paypal_url + "?cmd=_grant-permission&request_token=" + diReturn["token"];



            Response.Redirect(redir_url);
        }
        else
        {
            string from = Constants.GLOBAL_EMAIL_FROM_ADDRESS;

            if (UserSessions.CurrentPrivateLabel != null)
                from = UserSessions.CurrentPrivateLabel.PLEmail;

            MerchantFacade.SendEmail("Failed Permissions PayPal", CommonUtility.Util.DictToUrl(diReturn), CommonUtility.Util.DictToUrl(diReturn), from, Constants.DEVELOPERS_EMAIL, "", "", new Hashtable(), UserSessions.CurrentMerchant.MerchantAppUID, "stol");
        }


    }

    protected void lbPayPalCancel_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.PayPalEmail) && !string.IsNullOrEmpty(UserSessions.CurrentMerchant.PayPalPermToken))
        {
            // cancel permissions with paypal and with paymentxp

            Dictionary<string, string> diHeaders = new Dictionary<string, string>();

            diHeaders.Add("X-PAYPAL-SECURITY-USERID", ConfigurationManager.AppSettings["PayPal_APIUsername"]);
            diHeaders.Add("X-PAYPAL-SECURITY-PASSWORD", ConfigurationManager.AppSettings["PayPal_APIPassword"]);
            diHeaders.Add("X-PAYPAL-SECURITY-SIGNATURE", ConfigurationManager.AppSettings["PayPal_APISignature"]);
            diHeaders.Add("X-PAYPAL-APPLICATION-ID", "APP-80W284485P519543T");  // from the document
            //webRequest.Headers.Add("X-PAYPAL-DEVICE-IPADDRESS", "");
            diHeaders.Add("X-PAYPAL-REQUEST-DATA-FORMAT", "NV");
            diHeaders.Add("X-PAYPAL-RESPONSE-DATA-FORMAT", "NV");
            diHeaders.Add("X-PAYPAL-SANDBOX-EMAIL-ADDRESS", "wnguy_1332281119_biz_api1.merituspayment.com");  // use this only when doint testing.

            string pp_endpoint = "";

            if (ConfigurationManager.AppSettings["PayPal_Environment"] == "sandbox")
            {
                pp_endpoint = "https://svcs.sandbox.paypal.com/Permissions/CancelPermissions";
            }
            else
            {
                pp_endpoint = "https://svcs.paypal.com/Permissions/CancelPermissions";
            }

            Dictionary<string, string> di = new Dictionary<string, string>();


            string mytoken = UserSessions.CurrentMerchant.PayPalPermToken;

            string myparams = string.Format("token={0}&requestEnvelope.errorLanguage=en_US", mytoken);

            // log request
            PayPalLogger.LogNVP(myparams);

            string myreturn = CommonUtility.HttpHandler.HttpPost(pp_endpoint, myparams, diHeaders);

            // log response
            PayPalLogger.LogNVP(myreturn);

            Dictionary<string, string> diReturn = CommonUtility.Util.UrlToDict(myreturn);

            if (diReturn.ContainsKey("responseEnvelope.ack"))
            {
                if (diReturn["responseEnvelope.ack"] == "Success")
                {
                    // success


                    Hashtable prms = new Hashtable();

                    prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
                    prms.Add("@PayPalEmail", "");
                    prms.Add("@PayPalPermToken", "");
                    prms.Add("@GatewayAllowPayPal", false);

                    if (PaymentXP.DataObjects.DataRisk.GetInstance().UpdateMerchantAppTransDB(prms) > 0)
                    {
                        UserSessions.CurrentMerchant.PayPalPermToken = "";
                        UserSessions.CurrentMerchant.PayPalEmail = "";
                        UserSessions.CurrentMerchant.GatewayAllowPayPal = false;

                        WucMessage1.AddMessageStatus("PayPal processing has been cancelled");
                    }
                }
                else
                {
                    // fail
                }
            }
            else
            {
                // fail
            }
        }
        else
        {
            // only cancel permissions with pxp. not setup with paypal yet.
            Hashtable prms = new Hashtable();

            prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
            prms.Add("@PayPalEmail", "");
            prms.Add("@PayPalPermToken", "");
            prms.Add("@GatewayAllowPayPal", false);

            if (PaymentXP.DataObjects.DataRisk.GetInstance().UpdateMerchantAppTransDB(prms) > 0)
            {
                UserSessions.CurrentMerchant.PayPalPermToken = "";
                UserSessions.CurrentMerchant.PayPalEmail = "";
                UserSessions.CurrentMerchant.GatewayAllowPayPal = false;

                WucMessage1.AddMessageStatus("PayPal Processing has been cancelled");
            }
        }

        Response.Redirect(WebUtil.GetMyUrl());

    }

    protected void btnEnablePayPal_Click(object sender, EventArgs e)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        prms.Add("@GatewayAllowPayPal", true);

        if (PaymentXP.DataObjects.DataRisk.GetInstance().UpdateMerchantAppTransDB(prms) > 0)
        {
            UserSessions.CurrentMerchant.GatewayAllowPayPal = true;
        }

        WucMessage1.AddMessageStatus("PayPal processing has been enabled. Please setup permissions");
        Response.Redirect(WebUtil.GetMyUrl());
    }

    protected void btnActivateTheme_Click(object sender, EventArgs e)
    {
        DataMPSTheme.Instance.SetActiveTheme(new Guid(UserSessions.CurrentMerchant.MerchantAppUID), LoadedThemeID, UserSessions.CurrentUser.UserID);

        Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "ThemeActivated",
                            string.Format("alert('The theme: {0} has been activated');", txtThemeName.Text), true);
    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        byte[] myData;

        if (this.IsValidLogo(out myData))
        {
            //resize and display in preview only is image dimensions 
            //are not 300w x 40h
            using (MemoryStream ms = new MemoryStream(myData))
            {
                System.Drawing.Image returnImage = System.Drawing.Image.FromStream(ms);
                System.Drawing.Bitmap newImage = new System.Drawing.Bitmap(300, 40);

                using (System.Drawing.Graphics gr = System.Drawing.Graphics.FromImage(newImage))
                {
                    gr.DrawImage(returnImage, new System.Drawing.Rectangle(0, 0, 300, 40));

                    using (MemoryStream ms1 = new MemoryStream())
                    {
                        newImage.Save(ms1, System.Drawing.Imaging.ImageFormat.Jpeg);
                        this.imgLogo.ImageUrl = "data:image/jpg;base64," + Convert.ToBase64String(ms1.ToArray());
                    }

                    this.WucMessage1.AddMessageStatus("Please click Save to apply Gateway logo.");
                    this.lblLogoNote.Text = "Please click Save to Apply Gateway logo.";
                }
            }
        }
    }

    /// <summary>
    /// Validates the uploaded file is valid. This might be overkill but we'll validate
    /// the file extension, the mime type and file header bytes
    /// </summary>
    /// <returns></returns>
    private bool IsValidLogo(out byte[] content)
    {
        if (fuLogo.PostedFile != null && fuLogo.PostedFile.ContentLength > 0)
        {
            HttpPostedFile logo = fuLogo.PostedFile;
            int nFileLen = logo.ContentLength;

            content = new byte[nFileLen];
            logo.InputStream.Read(content, 0, nFileLen);

            //check file extension for upload
            string fileName = fuLogo.PostedFile.FileName;
            string fileExtension = System.IO.Path.GetExtension(fileName).Replace(".", string.Empty).ToLower();

            List<string> validFileExtensions = new List<string>() { "gif", "png", "jpg", "jpeg" };

            if (!validFileExtensions.Contains(fileExtension))
            {
                //not valid file extension
                this.WucMessage1.AddMessageError("Only .jpg, .jpeg, .gif, .png formats are accepted for Gateway Logos.");
                return false;
            }

            //check mime type now
            List<string> validMimes = new List<string>() { "image/png", "image/jpeg", "image/gif" };
            string mimeType = fuLogo.PostedFile.ContentType.ToLower();

            if (validMimes.Contains(mimeType))
            {
                //check byte header for each file
                switch (mimeType)
                {
                    case "image/png":

                        if (content[0] == 137)
                            return true;

                        break;

                    case "image/jpeg":

                        if (content.Length > 2 && content[0] == 255 && content[1] == 216)
                            return true;

                        break;

                    case "image/gif":

                        if (content.Length > 3 && content[0] == 71 && content[1] == 73 && content[2] == 70)
                            return true;

                        break;

                    default:
                        break;
                }
            }

            this.WucMessage1.AddMessageError("Invalid image file: only .jpg, .jpeg, .gif, .png formats are accepted for Gateway Logos.");

            return false;
        }


        this.WucMessage1.AddMessageError("Please upload a Gateway logo.");
        content = new byte[0];

        return false;
    }

    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlPXPPostSalePage.Visible = false;
        pnlCustomerHostedPage.Visible = false;
        pnlHostedPaymentPage.Visible = false;

        // Fady Massoud 01/23/2017 PXP-4124 Truvision Integration # Create Mobile friendly page
        pnlMobileHostedPage.Visible = false;


        switch (Convert.ToInt32(ddlPages.SelectedValue))
        {
            case (int)eGatewayPage.PXPPostSalePage:
                pnlPXPPostSalePage.Visible = true;
                wucGatewayPagePXP1.FormShow("");
                break;

            case (int)eGatewayPage.CustomerHostedPage:
                pnlCustomerHostedPage.Visible = true;
                wucGatewayPageCHP1.FormShow("");
                break;

            case (int)eGatewayPage.HostedPaymentPage:
                pnlHostedPaymentPage.Visible = true;
                wucGatewayPageHPP1.FormShow("");
                break;

            // Fady Massoud 01/23/2017 PXP-4124 Truvision Integration # Create Mobile friendly page
            case (int)eGatewayPage.MobileHostedPage:
                pnlMobileHostedPage.Visible = true;
                wucGatewayPageMHP1.FormShow("");
                break;
        }


    }





}
