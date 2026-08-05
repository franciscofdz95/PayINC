using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for Enums
/// </summary>
public class Enums
{
    public Enums()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public enum eTopMenu : int
    {
        Home = 1,
        Reports = 2,
        Services = 3,
        Admin = 4,
        Contact = 5,
        About = 6,
        Alerts = 7,
        News = 8,
        Chargeback = 9,
        Products = 10
    }
}
