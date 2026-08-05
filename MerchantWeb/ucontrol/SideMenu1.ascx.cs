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

public partial class SideMenu1 : System.Web.UI.UserControl
{
    public bool ShowReports
    {
        get { return pnlReports.Visible; }
        set { pnlReports.Visible = value; }
    }

    public bool ShowMerchants
    {
        get { return pnlMerchant.Visible; }
        set { pnlMerchant.Visible = value; }
    }

    public bool ShowLinks
    {
        get { return pnlLinks.Visible; }
        set { pnlLinks.Visible = value; }
    }

    public bool ShowChargeback
    {
        get { return pnlChargeback.Visible; }
        set { pnlChargeback.Visible = value; }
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

    protected void Page_Load(object sender, EventArgs e)
    {
        if (UserSessions.CurrentPrivateLabel != null)
        {
            blLinks.Items.Clear();
            blLinks.Items.Add(new ListItem("Main Website", "http://" + UserSessions.CurrentPrivateLabel.PLWebsite.Replace("http://", "").Replace("https://", "").Trim()));
            blLinks.Items.Add(new ListItem("Virtual Terminal", "http://" + UserSessions.CurrentPrivateLabel.VTURL.Replace("http://", "").Replace("https://", "").Trim()));

        }


        string[] str = new string[3];
        str = ConfigurationManager.AppSettings["ID"].ToString().Split(',');

        //NOTE: the logic that handles the visiblity of the chargeback menu should be done in the control that is using this.
        // namely: MasterPageSelect.master.cs

        blAdvReports.Visible = blReports.Visible = UserSessions.CurrentUser.IsCorporateAccount;

        // only show the panel if at least one of the bl's are visible.
        pnlReports.Visible = (blReports.Visible || blAdvReports.Visible) ? true : false;
        blAdvReports.Visible = true;
    }

    protected void handleSelection(string theValue)
    {
        _SetSideMenu = theValue;

        // clear all attributes first
        foreach (ListItem li in blReports.Items)
        {
            li.Attributes.Clear();
        }

        if (pnlReports.Visible)
        {
            foreach (ListItem li in blReports.Items)
            {
                if (li.Text.Trim().ToLower() == theValue.Trim().ToLower())
                {
                    li.Attributes.Add("class", "active");
                    return;
                }
            }
        }

        foreach (ListItem li in blMerchant.Items)
        {
            li.Attributes.Clear();
        }

        if (pnlMerchant.Visible)
        {
            foreach (ListItem li in blMerchant.Items)
            {
                if (li.Text.Trim().ToLower() == theValue.Trim().ToLower())
                {
                    li.Attributes.Add("class", "active");
                    return;
                }
            }
        }

        foreach (ListItem li in blLinks.Items)
        {
            li.Attributes.Clear();
        }

        if (pnlLinks.Visible)
        {
            foreach (ListItem li in blLinks.Items)
            {
                if (li.Text.Trim().ToLower() == theValue.Trim().ToLower())
                {
                    li.Attributes.Add("class", "active");
                    return;
                }
            }
        }

        foreach (ListItem li in blChargeback.Items)
        {
            li.Attributes.Clear();
        }

        if (pnlChargeback.Visible)
        {
            foreach (ListItem li in blChargeback.Items)
            {
                if (li.Text.Trim().ToLower() == theValue.Trim().ToLower())
                {
                    li.Attributes.Add("class", "active");
                    return;
                }
            }
        }
    }
}
