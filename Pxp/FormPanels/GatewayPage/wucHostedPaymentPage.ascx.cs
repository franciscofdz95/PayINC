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
    public partial class wucHostedPaymentPage : wucBaseDataEntry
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

            cePage.Visible = false;



            if (!this.IsPostBack)
            {

                switch (UserSessions.CurrentMerchant.ID)
                {
                    case "10012":
                        pnlTools.Visible = false;
                        break;
                }
            }
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            Session["Styling"] = cePage.hdnCSS.Text;

            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "WebHostPreview", "$(document).ready(function() { OpenPreview(); });", true);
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
            cePage.Visible = true;
        }

        public override void FormShow(string ID)
        {
            LoadTheme(LoadedThemeID);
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
            bool ret = true;

            if (LoadedThemeID > 0)
            {

                if (txtThemeName.Text.Trim() == string.Empty)
                {
                    //WucMessage1.AddMessageError("TheemeName is required.");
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
                {
                    InsertLogo(UpdatedTheme);
                }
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
                    //WucMessage1.AddMessageError("Theme Name is required.");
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

            return ret;

        }

        public override void FormNew()
        {
            throw new NotImplementedException();
        }

        public override bool FormDelete()
        {
            throw new NotImplementedException();
        }

        public override bool FormDataCheck()
        {
            throw new NotImplementedException();
        }


        public override void ToggleButtons()
        {
            btnCancel.Enabled = !btnCancel.Enabled;
            btnSave.Enabled = !btnSave.Enabled;
            btnReset.Enabled = !btnReset.Enabled;
            //btnAddTheme.Enabled = !btnAddTheme.Enabled;
            btnEditTheme.Enabled = !btnEditTheme.Enabled;
            gvThemes.Enabled = !btnEditTheme.Enabled;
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
            LoadedThemeID = (int)gvThemes.DataKeys[e.NewSelectedIndex].Value;

            cePage.hdnCSS.Text = string.Empty;

            LoadTheme(LoadedThemeID);

            Session["Styling"] = cePage.hdnCSS.Text;

            pnlEdit.Visible = true;
            cePage.Visible = true;

            EditMode = false;
            ToggleButtons();
            //FormShow(RecordID);
        }

        protected void gvThemes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            MPSLogo CurrentThemeImg;
            MPSTheme CurrentTheme;

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CurrentTheme = e.Row.DataItem as MPSTheme;

                CurrentThemeImg = DataMPSLogo.Instance.GetLogo(CurrentTheme.ThemeUID);

                //Image img = (Image)e.Row.FindControl("imgLogo");

                //if (CurrentThemeImg != null)
                //{
                //    if (CurrentThemeImg.ForeignID > 0)
                //    {
                //        img.Visible = true;
                //    }
                //}

                
                Label lblA = (Label)e.Row.FindControl("lblActive");

                if (lblA != null)
                {
                    if (CurrentTheme.Active)
                    {
                        gvThemes.SelectedIndex = e.Row.RowIndex;
                        lblA.Text = "Active";
                    }
                    else
                    {
                        lblA.Text = "";
                    }
                }
            }
        }

        protected void btnEditTheme_Click(object sender, EventArgs e)
        {
            this.EditMode = true;
            this.ToggleButtons();
            this.FormShow(this.RecordID);

            this.btnAddTheme.Enabled = false;
            btnAddTheme.CssClass = (btnAddTheme.Enabled) ? "button" : "buttondisabled";
        }

        protected void btnAddTheme_Click(object sender, EventArgs e)
        {
            this.Adding = true;
            LoadedThemeID = 0;
            this.ToggleButtons();
            this.FormClear();

            this.btnAddTheme.Enabled = false;
            btnAddTheme.CssClass = (btnAddTheme.Enabled) ? "button" : "buttondisabled";

            cePage.Visible = true;
            pnlEdit.Visible = true;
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

            btnCancel.CssClass = (btnSave.Enabled) ? "button" : "buttondisabled";
            btnSave.CssClass = (btnSave.Enabled) ? "button" : "buttondisabled";
            btnReset.CssClass = (btnReset.Enabled) ? "button" : "buttondisabled";
            //btnAddTheme.CssClass = (btnAddTheme.Enabled) ? "button" : "buttondisabled";
        }

        protected void btnActivateTheme_Click(object sender, EventArgs e)
        {
            DataMPSTheme.Instance.SetActiveTheme(new Guid(UserSessions.CurrentMerchant.MerchantAppUID), LoadedThemeID, UserSessions.CurrentUser.UserID);

            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "ThemeActivated",
                                string.Format("alert('The theme: {0} has been activated');", txtThemeName.Text), true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (this.FormSave())
            {
                //this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
                Response.Redirect("frmGatewayOptions.aspx");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            this.FormCancel();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.FormClear();
        }

        public override void FormCancel()
        {
            this.EditMode = false;
            FormShow(this.RecordID);
            this.Adding = false;
            this.ToggleButtons();

            this.btnAddTheme.Enabled = true;
            btnAddTheme.CssClass = (btnAddTheme.Enabled) ? "button" : "buttondisabled";
        }

    }
}