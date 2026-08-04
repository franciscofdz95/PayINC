using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.ComponentModel;

namespace PaymentXP.WebControls.DataEntry
{
    [ParseChildren(false)]
    [PersistChildren(true)]
    public class LabelField : BaseCompositeControl
    {
        public string CssClass
        {
            get { return ViewState["CssClass"] as string; }
            set { ViewState["CssClass"] = value; }
        }

        public string CssClassLabel
        {
            get { return ViewState["CssClassLabel"] as string; }
            set { ViewState["CssClassLabel"] = value; }
        }

        public string CssClassControls
        {
            get { return ViewState["CssClassControls"] as string; }
            set { ViewState["CssClassControls"] = value; }
        }

        public string Label
        {
            get { return ViewState["Label"] as string; }
            set { ViewState["Label"] = value; }
        }

        public string Caption
        {
            get
            {
                if (ViewState["Caption"] == null)
                    return "Info";

                return (string)ViewState["Caption"];
            }
            set { ViewState["Caption"] = value; }
        }

        public string ToolTipLink
        {
            get { return ViewState["ToolTipLink"] as string; }
            set { ViewState["ToolTipLink"] = value; }
        }

        public override void RenderBeginTag(System.Web.UI.HtmlTextWriter writer)
        {
        }

        protected override void Render(HtmlTextWriter writer)
        {
            writer.Write(string.Format("<div class=\"{0}\">", CssClass));

            if (!string.IsNullOrEmpty(ToolTipLink))
            {
                writer.Write(string.Format("<div class=\"{0}\" tabindex=\"-1\"><a tabindex=\"-1\" href=\"{1}\" name=\"{2}\" id=\"{3}Tip\" class=\"jTip\">{4}</a></div>",
                                            CssClassLabel,
                                            ToolTipLink,
                                            Caption,
                                            ClientID,
                                            Label));
            }
            else
            {
                writer.Write(string.Format("<div class=\"{0}\">{1}</div>",
                                CssClassLabel,
                                Label));
            }
            writer.Write(string.Format("<div class=\"{0}\">", CssClassControls));
            base.Render(writer);
            writer.Write("</div>");
            writer.Write("</div>");
        }

        public override void RenderEndTag(System.Web.UI.HtmlTextWriter writer)
        {
        }

    }
}
