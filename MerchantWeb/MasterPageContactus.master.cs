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

public partial class MasterPageContactus : System.Web.UI.MasterPage
{
    public Enums.eTopMenu SetTopMenu
    {
        get { return TopMenu1.SetTopMenu; }
        set { TopMenu1.SetTopMenu = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }
}
