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




public partial class ucontrol_TopMenu : System.Web.UI.UserControl
{
    private Enums.eTopMenu _SetTopMenu;

    public Enums.eTopMenu SetTopMenu
    {
        get { return _SetTopMenu; }
        set
        {
            this._SetTopMenu = value;
            this.SetActiveMenu();
        }
    }

    private bool _ShowPublic = false;

    public bool ShowPublic
    {
        get { return _ShowPublic; }
        set
        {
            _ShowPublic = value;
            this.SetPublicMenuSet();
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.SetPublicMenuSet();

        // TODO: hide the lnkAdmin if current user does not have access to the page.

        //if (UserSessions.CurrentUser != null)
        //{

        //    if (UserSessions.CurrentUser.IsInternal == false && UserSessions.CurrentUser.IsSuperUser == false)
        //    {
        //        // disable link if you dont have the access.
        //        lnkAdmin.NavigateUrl = "";
        //    }
        //}

         
    }

    private void SetPublicMenuSet()
    {
        //liAbout.Visible = this._ShowPublic;
        liAlerts.Visible = !this._ShowPublic;
        liNews.Visible = !this._ShowPublic;
        //liContact.Visible = this._ShowPublic;


        liHome.Visible = !this._ShowPublic;
        liProducts.Visible = !this._ShowPublic;
        liServices.Visible = !this._ShowPublic;
        liAdmin.Visible = !this._ShowPublic;
        liSecureContact.Visible = !this._ShowPublic;

    }

    private void SetActiveMenu()
    {
        // first, we clear all attributes
        liHome.Attributes.Clear();
        liProducts.Attributes.Clear();
        liServices.Attributes.Clear();
        liAdmin.Attributes.Clear();
        liSecureContact.Attributes.Clear();

       // liAbout.Attributes.Clear();
        liNews.Attributes.Clear();
        liAlerts.Attributes.Clear();
        //liContact.Attributes.Clear();

        switch (this._SetTopMenu)
        {
            case Enums.eTopMenu.Home:
                liHome.Attributes.Add("class", "active");
                break;

            case Enums.eTopMenu.Products:
                liProducts.Attributes.Add("class", "active");
                break;

            case Enums.eTopMenu.Services:
                liServices.Attributes.Add("class", "active");
                break;

            case Enums.eTopMenu.Admin:
                liAdmin.Attributes.Add("class", "active");
                break;

            case Enums.eTopMenu.Contact:
                //if (this._ShowPublic)
                //{
                //    liContact.Attributes.Add("class", "active");
                //}
                //else
                //{
                    liSecureContact.Attributes.Add("class", "active");
                //}
                break;

            //case Enums.eTopMenu.About:
            //    liAbout.Attributes.Add("class", "active");
            //    break;

            case Enums.eTopMenu.News:
                liNews.Attributes.Add("class", "active");
                break;

            case Enums.eTopMenu.Alerts:
                liAlerts.Attributes.Add("class", "active");
                break;
        }
    }
}
