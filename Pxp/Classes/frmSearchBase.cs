using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections;

/// <summary>
/// Summary description for frmBaseSearch
/// </summary>
public class frmBaseSearch : System.Web.UI.Page
{
    override protected void OnInit(EventArgs e)
    {
        base.OnInit(e);

        if (Context.Session != null)
        {
            if (Session.IsNewSession)
            {
                string szCookieHeader = Request.Headers["Cookie"];
                if ((null != szCookieHeader) && (szCookieHeader.IndexOf("ASP.NET_SessionId") >= 0))
                {
                    Response.Redirect("~/frmLogin.aspx?timeout=1");
                    return;
                }
            }
            if (UserSessions.CurrentUser != null)
            {
                if (UserSessions.CurrentUser.CustomerUID != string.Empty)
                    HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
            }
            else
            {
                Response.Redirect("~/frmLogin.aspx?timeout=1");
                return;
            }

            if (!this.IsPostBack)
                FormHandler.SetSecurity(this);
        }
        else
        {
            Response.Redirect("~/frmLogin.aspx?timeout=1");
        }
    }

    public static frmBaseSearch CurrentSearchPage
    {
        get
        {
            if (HttpContext.Current.Session["CurrentSearchPage"] == null)
                return null;
            else
                return (frmBaseSearch)HttpContext.Current.Session["CurrentSearchPage"];
        }

        set { HttpContext.Current.Session["CurrentSearchPage"] = value; }
    }

    public bool IsKeywordSearch
    {
        get
        {
            if (HttpContext.Current.Session["IsKeywordSearch"] == null)
                return true;
            else
                return Convert.ToBoolean(HttpContext.Current.Session["IsKeywordSearch"]);
        }
        set { HttpContext.Current.Session["IsKeywordSearch"] = Convert.ToBoolean(value); }
    }

    public object SearchParameters
    {
        get
        {
            if (HttpContext.Current.Session[this.Page.ToString() + "_SearchParamters"] == null)
                return null;
            else
                return HttpContext.Current.Session[this.Page.ToString() + "_SearchParamters"];
        }
        set { HttpContext.Current.Session[this.Page.ToString() + "_SearchParamters"] = value; }
    }

    public string SortOrder
    {
        get
        {
            if (HttpContext.Current.Session[this.Page.ToString() + "_SortOrder"] == null)
                return string.Empty;
            else
                return HttpContext.Current.Session[this.Page.ToString() + "_SortOrder"].ToString();
        }
        set { HttpContext.Current.Session[this.Page.ToString() + "_SortOrder"] = value; }
    }

    public int SelectedSearchTabIndex
    {
        get
        {
            if (HttpContext.Current.Session["SelectedSearchTabIndex"] == null)
                return 0;
            else
                return Convert.ToInt32(HttpContext.Current.Session["SelectedSearchTabIndex"]);
        }
        set
        {
            HttpContext.Current.Session["SelectedSearchTabIndex"] = value;
        }
    }

    public virtual void Search(bool IsOnLoad) { ;}

    public int CurrentPage
    {
        get
        {
            if (ViewState[this.Page.ToString() + "_CurrentPage"] == null)
                return 1;
            else
                return Convert.ToInt32(ViewState[this.Page.ToString() + "_CurrentPage"]);
        }
        set { ViewState[this.Page.ToString() + "_CurrentPage"] = value; }
    }

    public int PageSize
    {
        get
        {
            if (ViewState[this.Page.ToString() + "_PageSize"] == null)
                return 10;
            else
                return Convert.ToInt32(ViewState[this.Page.ToString() + "_PageSize"]);
        }
        set { ViewState[this.Page.ToString() + "_PageSize"] = value; }
    }

    public SortDirection SortDirectionSearch
    {
        get
        {
            if (ViewState[this.Page.ToString() + "_SortDirectionSearch"] == null)
                return SortDirection.Descending;
            else
                return (SortDirection)ViewState[this.Page.ToString() + "_SortDirectionSearch"];
        }
        set { ViewState[this.Page.ToString() + "_SortDirectionSearch"] = value; }
    }

    public Hashtable m_Prms
    {
        get
        {
            if (ViewState["m_Prms"] == null)
                return null;
            else
                return (Hashtable)ViewState["m_Prms"];
        }
        set { ViewState["m_Prms"] = value; }
    }
}
