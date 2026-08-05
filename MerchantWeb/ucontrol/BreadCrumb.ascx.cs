using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class ucontrol_BreadCrumb : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.PreRender += new EventHandler(ucontrol_BreadCrumb_PreRender);
        
    }

    protected void ucontrol_BreadCrumb_PreRender(object sender, EventArgs e)
    {
        if (Session["BreadCrumbs"] != null)
        {
            Stack stack = (Stack)Session["BreadCrumbs"];

            HyperLink link;

            int count = 0;

            object[] links = stack.ToArray();

            for (int i = links.Length - 1; i >= 0; i--)
            {
                link = (HyperLink)links[i];
                if (i == 0)
                {
                    link.Enabled = false;
                    link.ForeColor = System.Drawing.Color.Gray;
                    if (link.Text == "Search ")
                        link.NavigateUrl = string.Empty;
                }
                else
                {
                    link.Enabled = true;
                    //link.ForeColor = System.Drawing.Color.FromArgb(21, 87, 148);
                }
                link.Font.Underline = false;
                link.CssClass = "breadcrumb";
                this.pnlBreadCrumb.Controls.Add(link);

                count++;

                if (i > 0)
                {
                    Label lbl = new Label();
                    lbl.Text = "  >  ";
                    this.pnlBreadCrumb.Controls.Add(lbl);
                }
            }
        }
    }

    public void SetBreadCrumbHome()
    {
        Session["BreadCrumbs"] = null;

        HyperLink link = null;

        // home link
        link = new HyperLink();
        link.Text = "Home";
        link.NavigateUrl = "~/web/SecureHomeForms/frmHome.aspx";

        Stack stack = new Stack();
        stack.Push(link);
        Session["BreadCrumbs"] = stack;
    }

    public void SetBreadCrumb(string key, string text, string aspxPage, string datetype)
    {
        HyperLink link = null;

        // home link
        link = new HyperLink();
        link.Text = text;
        link.NavigateUrl = aspxPage;

        if (Session["BreadCrumbs"] != null)
        {
            // check if the link already exist on the stack

            Stack stack = (Stack)Session["BreadCrumbs"];

            object[] links = stack.ToArray();

            HyperLink curLink;

            int pop = 0;

            bool justPush = false;

            for (int i = links.Length - 1; i >= 0; i--)
            {
                curLink = (HyperLink)links[i];

                if (curLink.NavigateUrl.Contains("&dt=" + datetype + "&"))  // we already have this datetype in stack, therefore pop it out.
                {
                    pop = i;

                    if (i == 0)
                    {
                        pop = 1;  // pop the existing datatype and push the new one.
                        justPush = true;
                    }

                    break;
                }
            }

            for (int j = 0; j < pop; j++)
                stack.Pop();

            if (pop == 0 || justPush)  // we did not find duplicate entry in stack!            
                stack.Push(link);
        }
    }
}