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


public partial class frmCheck21 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.Master != null)
        {
            //((HyperLink)this.Master.FindControl("lnkCheck21")).CssClass = "active";
            //this.Master.SetActiveMenu(WebEnums.eMenu.VT_Check21 );
            //((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";
        }

        if (!this.IsPostBack)
        {

            if (!UserSessions.CurrentMerchant.GatewayAllowC21)
                Response.Redirect("~/frmErrorNoAccess.aspx");


            string title = "ZID: " + UserSessions.CurrentMerchant.ID + "<br>";
            title += "<strong>" + UserSessions.CurrentMerchant.BusinessDBAName + "</strong><br>";
            title += UserSessions.CurrentMerchant.BusinessAddress + "," + UserSessions.CurrentMerchant.BusinessAddressLine2 + ", " + UserSessions.CurrentMerchant.BusinessCity + ", " + UserSessions.CurrentMerchant.BusinessState + UserSessions.CurrentMerchant.BusinessZip + "<br>";
            title += UserSessions.CurrentMerchant.BusinessDBAPhone;
            lblTitle.Text = title;

            //RemoteAccess myRemoteAccess = new RemoteAccess();
            //int i = 14;
            
            ////myRemoteAccess.TestChangePassword("MeritusCert", "Mr33REf9rf!", "MTest", "5934890Q2" , "5934890Q3");


            //myRemoteAccess.TestChangePassword("MeritusCert", "Mr33REf9rf!", "MTest", "5934890Q" + i.ToString(), "5934890Q" + (i + 1).ToString());
            //string token = myRemoteAccess.TestLogin("MeritusCert", "Mr33REf9rf!", "MTest", "5934890Q" + (i + 1).ToString());

            //lnkLaunch.NavigateUrl = "https://demo.eftchecks.com/webui/RemoteLogin.aspx?Token=" + token;
            HtmlInputHidden txtTokenHolder = (HtmlInputHidden)this.FindControl("txtTokenHolder");
            txtTokenHolder.Value = UserSessions.GETIToken;

            
            //HtmlInputHidden txtToken = (HtmlInputHidden)this.FindControl("txtToken");

            // Dim txtToken As HtmlInputHidden = CType(Me.FindControl("txtTokenHolder"), HtmlInputHidden)
            //txtToken.Value = token

            //txtTokenHolder.Value = token;
            //HiddenField1.Value = token;


            //HtmlControl t = (HtmlControl)this.FindControl("txtToken");
            //t.Attributes["value"] = token;

            //HtmlControl frame1 = (HtmlControl)this.FindControl("mainFrame");
            //frame1.Attributes["src"] = "https://demo.eftchecks.com/webui/RemoteLogin.aspx?Token=" + token;
        }

        //Token.Value = txtTokenHolder.Value;

    }

    
}
