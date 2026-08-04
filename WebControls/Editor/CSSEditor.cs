using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;
using System.IO;
using System.Drawing;

namespace PaymentXP.WebControls.Editor
{
    public partial class CSSEditor : BaseCompositeControl
    {
        private Settings settings = new Settings();
        private string m_ButtonName = string.Empty;

        public string ButtonName
        {
            get { if (m_ButtonName != string.Empty) return m_ButtonName; else return "Customize CSS"; }
            set { m_ButtonName = value; }
        }

        public Settings Settings
        {
            get { return settings; }
            set { settings = value; }
        }

        private bool m_IncludeImage = false;
        public bool IncludeImage
        {
            get { return m_IncludeImage; }
            set { m_IncludeImage = value; }
        }

        private StringBuilder PreviewScript = new StringBuilder();

        private IDictionary<string, string> dicCSS;
        public IDictionary<string, string> DicCSS
        {
            get { return dicCSS; }
            set { dicCSS = value; }
        }

        public event LogoUploadingEventHandler LogoUploading;
        public event EventHandler ExtensionFailed;
        public event EventHandler LogoDeleted;

        public bool AllowLogoUpload
        {
            get
            {
                if (ViewState["AllowLogoUpload"] == null)
                    return true;

                return (bool)ViewState["AllowLogoUpload"];
            }
            set { ViewState["AllowLogoUpload"] = value; }
        }

        public bool IncludejQuery
        {
            get
            {
                if (ViewState["IncludejQuery"] == null)
                    return true;

                return (bool)ViewState["IncludejQuery"];
            }
            set { ViewState["IncludejQuery"] = value; }
        }

        public bool IncludejQueryUI
        {
            get
            {
                if (ViewState["IncludejQueryUI"] == null)
                    return true;

                return (bool)ViewState["IncludejQueryUI"];
            }
            set { ViewState["IncludejQueryUI"] = value; }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            EnsureChildControls();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            btnUpload.Attributes["onclick"] = "CSSEditor.saveToHidden();";

            foreach (Setting setting in Settings)
            {
                string DefaultCSS = setting.DefaultCSS.Replace("\n", string.Empty).Replace("\r", string.Empty).Replace("\t", string.Empty).Trim();
                WriteStyleDefaults(setting.CSSSelector, DefaultCSS);
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            Parse(hdnCSS.Text);

            rptInterface.DataSource = settings;
            rptInterface.DataBind();

            phLogoUpload.Visible = AllowLogoUpload;

            if (IncludejQuery)
            {
                RegisterClientScriptResource("PaymentXP.WebControls.Editor.jquery-3.7.1.min.js");
                RegisterClientScriptResource("PaymentXP.WebControls.Editor.jquery-migrate-3.4.0.min.js");
            }

            if (IncludejQueryUI)
                RegisterClientScriptResource("PaymentXP.WebControls.Editor.jquery-ui.1.12.1.min.js");

            RegisterClientScriptResource("PaymentXP.WebControls.Editor.CSSEditor.js");
            RegisterStartupScript("PreviewHTML", PreviewScript.ToString());
        }

        private void Parse(string CSSContent)
        {
            int Index = 0;
            int BracketIndex = 0;
            string Class;
            string Value;

            DicCSS = new Dictionary<string, string>();

            while (BracketIndex >= 0)
            {
                BracketIndex = CSSContent.IndexOf('{', Index);

                if (BracketIndex >= 0)
                {
                    Class = CSSContent.Substring(Index, BracketIndex - Index)
                                    .Replace("\n", string.Empty)
                                    .Replace("\r", string.Empty)
                                    .Trim();

                    Index = BracketIndex + 1;

                    BracketIndex = CSSContent.IndexOf('}', Index);

                    Value = CSSContent.Substring(Index, BracketIndex - Index)
                                    .Replace("\n", string.Empty)
                                    .Replace("\r", string.Empty)
                                    .Trim();

                    Index = BracketIndex + 1;

                    WriteStyleDefaults(Class, Value);
                    DicCSS.Add(Class, Value);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LogoDeleted != null)
                LogoDeleted(sender, e);
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (fuLogo.HasFile)
            {

                if (IsValidExtension(fuLogo.FileName))
                {
                    if (LogoUploading != null)
                        LogoUploading(this, new LogoUploadingEventArgs(fuLogo.PostedFile));
                }
                else
                {
                    if (ExtensionFailed != null)
                        ExtensionFailed(sender, e);
                }
            }
        }

        private bool IsValidExtension(string FileName)
        {
            List<string> Extensions = new List<string>(new string[] { ".jpg", ".jpeg", ".gif", ".png" });

            return Extensions.Contains(Path.GetExtension(FileName).ToLower());
        }

        private void rptInterface_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            string EnabledAttribute = string.Empty;

            if (!Enabled)
                EnabledAttribute = "disabled='disabled'";

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Setting CurrentSetting = (Setting)e.Item.DataItem;

                Literal ltlLabel = (Literal)e.Item.FindControl("ltlLabel");
                Literal ltlValue = (Literal)e.Item.FindControl("ltlValue");
                Literal ltlImages = (Literal)e.Item.FindControl("ltlImages");
                Panel pnlImage = (Panel)e.Item.FindControl("pnlImages");

                if (pnlImage != null)
                    pnlImage.Visible = IncludeImage;
                                
                string color = "";

                if (DicCSS.Count > 0)
                {
                    string[] css = DicCSS[CurrentSetting.CSSSelector].Replace('\t', ' ').Replace('\n', ' ').Trim().Split(';');

                    for (int i = 0; i < css.Length; i++)
                    {
                        if (css[i].IndexOf("background-color") != -1 || css[i].IndexOf("background") != -1)
                        {
                            color = css[i].ToString().Split(':')[1];
                            color = color.Trim();
                        }
                    }
                }

                ltlLabel.Text = CurrentSetting.Label;
                ltlValue.Text = string.Format("<input type='button' class='css-editor-customize' value='{2}' {0} customize='{1}' style='cursor:pointer;' />",
                                                EnabledAttribute,
                                                CurrentSetting.CSSSelector, ButtonName);

                ltlImages.Text = string.Format("<input type='Image' class='{2}' value='white' {0} customize='{1}' style='cursor:pointer;' alt='white' src='../../Images/white.gif' />&nbsp;<input type='Image'  class='{3}' value='gray' {0} customize='{1}' style='cursor:pointer;' alt='gray' src='../../Images/gray.gif' />&nbsp;<input type='Image'  class='{4}' value='red' {0} customize='{1}'  style='cursor:pointer;' alt='red' src='../../Images/red.gif' />&nbsp;<input type='Image'  class='{5}' value='orange' {0} customize='{1}'  style='cursor:pointer;' alt='orange' src='../../Images/orange.gif' />&nbsp;<input type='Image'  class='{6}' value='yellow' {0} customize='{1}'  style='cursor:pointer;' alt='yellow' src='../../Images/yellow.gif' />&nbsp;<input type='Image'  class='{7}' value='green' {0} customize='{1}'  style='cursor:pointer;' alt='green' src='../../Images/green.gif' />&nbsp;<input type='Image'  class='{8}' value='blue' {0} customize='{1}'  style='cursor:pointer;' alt='blue' src='../../Images/blue.gif' />&nbsp;<input type='Image'  class='{9}' value='purple' {0} customize='{1}'  style='cursor:pointer;' alt='purple' src='../../Images/purple.gif' />&nbsp;<input type='Image'  class='{10}' value='black' {0} customize='{1}' style='cursor:pointer;' alt='black' src='../../Images/black.gif' />",
                                                EnabledAttribute,
                                                CurrentSetting.CSSSelector,
                                                color != "white" ? "css-editor-Image" : "css-editor-Image Imageactive",
                                                color != "gray" ? "css-editor-Image" : "css-editor-Image Imageactive",
                                                color != "red" ? "css-editor-Image" : "css-editor-Image Imageactive",
                                                color != "orange" ? "css-editor-Image" : "css-editor-Image Imageactive",
                                                color != "yellow" ? "css-editor-Image" : "css-editor-Image Imageactive",
                                                color != "green" ? "css-editor-Image" : "css-editor-Image Imageactive",
                                                color != "blue" ? "css-editor-Image" : "css-editor-Image Imageactive",
                                                color != "purple" ? "css-editor-Image" : "css-editor-Image Imageactive",
                                                color != "black" ? "css-editor-Image" : "css-editor-Image Imageactive");

                WritePreviewHTML(CurrentSetting.CSSSelector, CurrentSetting.PreviewHTML);
            }
        }

        private void WriteStyleDefaults(string CSSSelector, string Value)
        {
            PreviewScript.AppendFormat("CSSEditor.style[\"{0}\"] = \"{1}\"; ", CSSSelector, Value.Replace(";", ";\\n"));
        }

        private void WritePreviewHTML(string CSSSelector, string PreviewHTML)
        {
            PreviewScript.AppendFormat("CSSEditor.previewHTML[\"{0}\"] = \"{1}\"; ",
                                        CSSSelector,
                                        PreviewHTML.Replace("\n", string.Empty)
                                                    .Replace("\r", string.Empty)
                                                    .Replace("\"", "'"));
        }
    }
}