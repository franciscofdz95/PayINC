using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.WebControls.Editor;

namespace pxp.FormPanels.GatewayPage
{

    public partial class wucGatewayPageWHP : wucBaseDataEntry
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


        protected void Page_Load(object sender, EventArgs e)
        {

            //Application Styling for ASP.NET Controls
            Infragistics.WebUI.Shared.AppStyling.AppStylingManager.Settings.EnableAppStyling = true;
            Infragistics.WebUI.Shared.AppStyling.AppStylingManager.Settings.StyleSetName = "Default";

            if (!string.IsNullOrEmpty(Request.Form[cePage.hdnCSS.UniqueID]))
                cePage.hdnCSS.Text = Request.Form[cePage.hdnCSS.UniqueID];

            btnSave.Attributes["onclick"] = "CSSEditor.saveToHidden();";
            btnPreview.Attributes["onclick"] = "CSSEditor.saveToHidden();";

            cePage.Settings.Add(new Setting("Header", "#Header", "<div id=\"Header\">Header</div>", @"font-family: Segoe UI, Verdana, Arial, Sans-Serif;"));
            cePage.Settings.Add(new Setting("Body", "#Content", "<div id=\"Content\">Body</div>", string.Empty));
            cePage.Settings.Add(new Setting("Sides", "#InnerContent", "<div id=\"InnerContent\">Sides</div>", @" width: 700px;
            																											border-right: solid 1px #22659a;
            																											border-left: solid 1px #22659a;
            																				 							border-bottom: solid 1px #22659a;
            																											margin-left: auto;
            																											margin-right: auto;
            																											text-align: left;
            																											padding: 10px;"));
            cePage.Settings.Add(new Setting("Section Headers", ".SectionHeader", "<div class=\"SectionHeader\">Section Header</div>", @" padding-bottom: 3px;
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
            cePage.Settings.Add(new Setting("Buttons", ".button", "<input type=\"Button\" class=\"button\" value=\"Button\" />",
                                               @"	background: #41a65f;													
													color: #fff;
                                                    font-weight: bold;
													border: none;
                                                    cursor: pointer;                                                    
                                                    padding: 5px 10px;"));


            phExtensionFailed.Visible = false;

            if (!Page.IsPostBack)
            {                
                
                switch (UserSessions.CurrentMerchant.ID)
                {
                    case "10012":
                        //Panel1.Visible = false;
                        //pnlTools.Visible = false;
                        break;
                }

            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {

            txtThemeName.Enabled = this.EditMode || this.Adding;
            cePage.Enabled = btnPreview.Enabled = this.EditMode || this.Adding;

            if (UserSessions.CurrentMerchant != null)
            {
                gvThemes.DataSource = DataMPSTheme.Instance.GetThemes(new Guid(UserSessions.CurrentMerchant.MerchantAppUID));
                gvThemes.DataBind();

                if (gvThemes.SelectedIndex < 0)
                {
                    gvThemes.SelectedIndex = 0;

                    if (gvThemes.DataKeys.Count > 0)
                    {
                        LoadedThemeID = (int)gvThemes.DataKeys[0].Value;
                        LoadTheme(LoadedThemeID);
                    }
                }

            }


            btnActivateTheme.Enabled = !btnSave.Enabled;
                        
            btnCancel.CssClass = (btnSave.Enabled) ? "button" : "buttondisabled";
            btnSave.CssClass = (btnSave.Enabled) ? "button" : "buttondisabled";
            btnReset.CssClass = (btnReset.Enabled) ? "button" : "buttondisabled";
            btnAddTheme.CssClass = (btnAddTheme.Enabled) ? "button" : "buttondisabled";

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

                    //MPSLogo Logo = DataMPSLogo.Instance.GetLogo(LoadedTheme.ThemeUID);

                    //if (Logo != null)
                    //    TempLogo = Logo.LogoContent;
                    //else
                    //    TempLogo = null;
                }
            }
        }

        protected void btnAddTheme_Click(object sender, EventArgs e)
        {
            this.Adding = true;
            LoadedThemeID = 0;
            this.ToggleButtons();
            this.FormClear();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (FormSave())
            {
                EditMode = false;

                ToggleButtons();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            FormShow("");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Adding = false;
            EditMode = false;
            //FormHandler.ClearAllControls(pnlEdit);
            FormClear();
            ToggleButtons();

        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            Session["Styling"] = cePage.hdnCSS.Text;

            if (!Page.ClientScript.IsStartupScriptRegistered("Preview"))
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Preview", "OpenPreview();", true);
        }

        public override void ToggleButtons()
        {
            btnActivateTheme.Enabled = !btnActivateTheme.Enabled;
            gvThemes.Enabled = !gvThemes.Enabled;
            btnAddTheme.Enabled = !btnAddTheme.Enabled;
            btnSave.Enabled = !btnSave.Enabled;
            btnCancel.Enabled = !btnCancel.Enabled;
            cePage.Enabled = !cePage.Enabled;

        }
        
        public override void FormClear()
        {

            if (this.Adding)
            {
                txtThemeName.Text = string.Empty;
                cePage.hdnCSS.Text = string.Empty;
                //TempLogo = null;
            }
            else
            {
                if (LoadedThemeID > 0)
                {
                    cePage.hdnCSS.Text = string.Empty;

                    LoadTheme(LoadedThemeID);

                    Session["Styling"] = cePage.hdnCSS.Text;

                    EditMode = true;
                    ToggleButtons();
                    FormShow(RecordID);
                }
                else
                {
                    txtThemeName.Text = string.Empty;
                    cePage.hdnCSS.Text = string.Empty;
                   // TempLogo = null;
                }
            }

        }

        public override bool FormSave()
        {
            MPSTheme theme = null;

            if (Page.IsValid)
            {
                if (this.Adding)
                    theme = new MPSTheme();
                else
                {
                    theme = (MPSTheme)this.CurrentObject;
                }

                if (!this.Adding)
                {
                    theme.ForeignUID = new Guid(UserSessions.CurrentMerchant.MerchantAppUID);
                    theme.ForeignID = CommonUtility.Util.if_i(UserSessions.CurrentMerchant.ID,0);
                    theme.ForeignType = "Agent";
                    theme.Name = txtThemeName.Text;
                    theme.CSS = cePage.hdnCSS.Text;
                    theme.UserUpdated = UserSessions.CurrentUser.UserID;
                    theme.DateUpdated = DateTime.Now;

                    if (!DataMPSTheme.Instance.UpdateTheme(theme))
                    {
                        theme.UserUpdated = null;
                        theme.DateUpdated = null;
                        theme.UserCreated = UserSessions.CurrentUser.UserID;
                        theme.DateCreated = DateTime.Now;
                        DataMPSTheme.Instance.AddTheme(theme);
                    }

                    this.LoadTheme(LoadedThemeID);
                }
                else
                {
                    theme.ForeignUID = new Guid(UserSessions.CurrentMerchant.MerchantAppUID);
                    theme.ForeignID = CommonUtility.Util.if_i(UserSessions.CurrentMerchant.ID, 0);
                    theme.ForeignType = "Agent";
                    theme.Name = txtThemeName.Text;
                    theme.CSS = cePage.hdnCSS.Text;
                    theme.UserCreated = UserSessions.CurrentUser.UserID;
                    theme.DateCreated = DateTime.Now;

                    DataMPSTheme.Instance.AddTheme(theme);

                    Adding = false;

                    this.LoadTheme(LoadedThemeID);
                    this.FormShow(string.Empty);

                }

                return true;
            }

            return false;
        }

        public override void FormNew()
        {
            Adding = true;
            EditMode = true;
            FormClear();
            ToggleButtons();
        }

        public override void FormShow(string ID)
        {
            LoadTheme(LoadedThemeID);
            cePage.hdnCSS.Text = string.Empty;

            MPSTheme LoadedTheme = DataMPSTheme.Instance.GetTheme(new Guid(UserSessions.CurrentMerchant.MerchantAppUID), LoadedThemeID);

            if (LoadedTheme != null)
            {
                this.CurrentObject = LoadedTheme;
                txtThemeName.Text = LoadedTheme.Name;
                cePage.hdnCSS.Text = LoadedTheme.CSS;
            }

            //FormHandler.SetControlEditMode(pnlEdit, this.EditMode);

            Session["Styling"] = cePage.hdnCSS.Text;

            EditMode = true;
            Adding = false;
        }

        public override bool FormDelete()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override bool FormDataCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override void FormCancel()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        protected void lstThemes_SelectedIndexChanged(object sender, EventArgs e)
        {
            FormShow(string.Empty);
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            this.ToggleButtons();
            this.EditMode = true;
        }

        protected void btnActivateTheme_Click(object sender, EventArgs e)
        {
            DataMPSTheme.Instance.SetActiveTheme(new Guid(UserSessions.CurrentMerchant.MerchantAppUID), LoadedThemeID, UserSessions.CurrentUser.UserID);

            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "ThemeActivated",
                                string.Format("alert('The theme: {0} has been activated');", txtThemeName.Text), true);
        }
        
        protected void cePage_ExtensionFailed(object sender, EventArgs e)
        {
           phExtensionFailed.Visible = true;
        }

        protected void cePage_LogoDeleted(object sender, EventArgs e)
        {
            //TempLogo = null;

            //MPSTheme LoadedTheme = DataMPSTheme.Instance.GetTheme(new Guid(UserSessions.CurrentMerchant.MerchantAppUID), LoadedThemeID);

            //if (LoadedTheme != null)
            //    DataMPSLogo.Instance.DeleteLogo(LoadedTheme.ThemeUID);
            //else
            //    TempLogo = null;
        }

        protected void cePage_LogoUploading(object sender, LogoUploadingEventArgs e)
        {
            //using (BinaryReader Reader = new BinaryReader(e.PostedFile.InputStream))
            //{
            //    TempLogo = Reader.ReadBytes((int)e.PostedFile.InputStream.Length);
            //}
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

                //if (CurrentTheme.Active)
                //    gvThemes.SelectedIndex = e.Row.RowIndex;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.FormClear();
        }

    }
}