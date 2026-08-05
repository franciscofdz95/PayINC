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

    public bool IsOnLoad
    {
        get
        {
            if (ViewState["IsOnLoad"] == null)
                return true;
            else
                return Convert.ToBoolean(ViewState["IsOnLoad"]);
        }
        set { ViewState["IsOnLoad"] = Convert.ToBoolean(value); }
    }

    public bool IsKeywordSearch
    {
        get
        {
            if (HttpContext.Current.Session[this.Page.ToString() + "_IsKeywordSearch"] == null)
                return true;
            else
                return Convert.ToBoolean(HttpContext.Current.Session[this.Page.ToString() + "_IsKeywordSearch"]);
        }
        set { HttpContext.Current.Session[this.Page.ToString() + "_IsKeywordSearch"] = Convert.ToBoolean(value); }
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
            if (ViewState[this.Page.ToString() + "_SortOrder"] == null)
                return string.Empty;
            else
                return ViewState[this.Page.ToString() + "_SortOrder"].ToString();
        }
        set { ViewState[this.Page.ToString() + "_SortOrder"] = value; }
    }

    public SortDirection SortDirectionSearch
    {
        get { return (SortDirection)(ViewState[this.Page.ToString() + "_SortDirectionSearch"] ?? SortDirection.Descending); }
        set { ViewState[this.Page.ToString() + "_SortDirectionSearch"] = value; }
    }

    public int CurrentPage
    {
        get { return (int)(ViewState[this.Page.ToString() + "_CurrentPage"] ?? 1); }
        set { ViewState[this.Page.ToString() + "_CurrentPage"] = value; }
    }

    public int PageSize
    {
        get { return (int)(ViewState[this.Page.ToString() + "_PageSize"] ?? 10); }
        set { ViewState[this.Page.ToString() + "_PageSize"] = value; }
    }

    public int SelectedSearchTabIndex
    {
        get { return (int)(HttpContext.Current.Session["SelectedSearchTabIndex"] ?? 0); }
        set { HttpContext.Current.Session["SelectedSearchTabIndex"] = value; }
    }

    public virtual void Search(bool IsOnLoad) { ;}

    public bool IsExport
    {
        get { return (bool)(ViewState["IsExport"] ?? false); }
        set { ViewState["IsExport"] = value; }
    }

    public Hashtable m_Prms
    {
        get { return (Hashtable)(ViewState["m_Prms"] ?? null); }
        set { ViewState["m_Prms"] = value; }
    }
}

