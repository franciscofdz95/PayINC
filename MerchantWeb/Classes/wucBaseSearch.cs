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
/// Summary description for wucBaseSearch
/// </summary>
public class wucBaseSearch : System.Web.UI.UserControl
{
    public object SearchParameters
    {
        get
        {
            if (HttpContext.Current.Session[this.ClientID + "_SearchParamters"] == null)
                return null;
            else
                return HttpContext.Current.Session[this.ClientID + "_SearchParamters"];
        }
        set { HttpContext.Current.Session[this.ClientID + "_SearchParamters"] = value; }
    }

    public string SortOrder
    {
        get
        {
            if (Session[this.ClientID + "_SortOrder"] == null)
                return string.Empty;
            else
                return Session[this.ClientID + "_SortOrder"].ToString();
        }
        set { Session[this.ClientID + "_SortOrder"] = value; }
    }

    public SortDirection SortDirectionSearch
    {
        get
        {
            if (Session[this.ClientID + "_SortDirectionSearch"] == null)
                return SortDirection.Descending;
            else
                return (SortDirection)Session[this.ClientID + "_SortDirectionSearch"];
        }
        set { Session[this.ClientID + "_SortDirectionSearch"] = value; }
    }

    public int CurrentPage
    {
        get
        {
            if (Session[this.ClientID + "_CurrentPage"] == null)
                return 1;
            else
                return Convert.ToInt32(Session[this.ClientID + "_CurrentPage"]);
        }
        set { Session[this.ClientID + "_CurrentPage"] = value; }
    }

    public int PageSize
    {
        get
        {
            
            if (Session[this.ClientID + "_PageSize"] == null)
                return 10;
            else
                return Convert.ToInt32(Session[this.ClientID + "_PageSize"]);
        }
        set { Session[this.ClientID + "_PageSize"] = value; }
    }


    public string PostBackURL
    {
        get
        {
            if (ViewState["PostBackURL"] == null)
                return string.Empty;
            else
                return ViewState["PostBackURL"].ToString();
        }
        set { ViewState["PostBackURL"] = value; }
    }

    public wucBaseSearch()
    {
        //
        // TODO: Add constructor logic here
        //
    }
}
