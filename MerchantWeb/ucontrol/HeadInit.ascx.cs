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
using System.Text;

public partial class ucontrol_HeadInit : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // we do this to set the pathing to absolute. you run into problems with its relative pathing.
        StringBuilder sb = new StringBuilder();
        string b_url = WebUtil.GetBaseUrl();
        //PXP-12144 Start by Sanidhya Kumar
        sb.Append(String.Format("<script type='text/javascript' src='{0}js/jquery-3.7.1.min.js'></script>{1}", b_url, Environment.NewLine));
        sb.Append(String.Format("<script type='text/javascript' src='{0}js/jquery-migrate-3.4.0.min.js'></script>{1}", b_url, Environment.NewLine));
        //PXP-12144 End by Sanidhya Kumar
        sb.Append(String.Format("<script type='text/javascript' src='{0}js/jquery-ui.1.12.0.custom.min.js'></script>{1}", b_url, Environment.NewLine));
        sb.Append(String.Format("<script type='text/javascript' src='{0}js/Session.js'></script>{1}", b_url, Environment.NewLine));
        sb.Append(String.Format("<link type='text/css' href='{0}css/jquery-ui.1.12.0.custom.css' rel='stylesheet' />{1}", b_url, Environment.NewLine));
        litInclude.Text = sb.ToString();
    }
}
