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

/// <summary>
/// Summary description for frmBaseDataEntry
/// </summary>
public abstract class frmBaseDataEntry : System.Web.UI.Page
{
    public abstract Label ErrorDisplay { get;}
    public abstract Label RecordDisplay { get;}
    public abstract Panel DetailPanel { get;}
    public abstract Panel NavigationPanel { get;}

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
                //if (UserSessions.CurrentUser.CustomerUID != string.Empty)
                if (!string.IsNullOrEmpty(UserSessions.CurrentUser.CustomerUID))
                {
                    HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
                }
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

    public bool EditMode
    {
        get
        {
            if (ViewState["EditMode"] == null)
                return false;
            else
                return Convert.ToBoolean(ViewState["EditMode"]);
        }
        set { ViewState["EditMode"] = value; }

    }

    public bool Adding
    {
        get { return Convert.ToBoolean(ViewState["Adding"]); }
        set { ViewState["Adding"] = Convert.ToBoolean(value); }
    }

    public string FieldName
    {
        get { return Convert.ToString(ViewState["FieldName"]); }
        set { ViewState["FieldName"] = Convert.ToString(value); }
    }

    public int RecordIndex
    {
        get
        {
            if (ViewState["RecordIndex"] == null)
                return -1;
            else
                return Convert.ToInt32(ViewState["RecordIndex"]);
        }
        set { ViewState["RecordIndex"] = Convert.ToInt32(value); }
    }

    public string RecordID
    {
        get { return Convert.ToString(ViewState["RecordID"]); }
        set { ViewState["RecordID"] = Convert.ToString(value); }
    }

    public object CurrentObject
    {
        get { return Session[this.Page.ToString() + "_CurrentObject"]; }
        set { Session[this.Page.ToString() + "_CurrentObject"] = value; }
    }

    public object NewObject
    {
        get { return Session[this.Page.ToString() + "_NewObject"]; }
        set { Session[this.Page.ToString() + "_NewObject"] = value; }
    }

    public abstract void FormShow(string ID);

    public abstract void FormClear();

    public abstract bool FormSave();

    public abstract void FormNew();

    public abstract bool FormDelete();

    public abstract bool FormDataCheck();

    public abstract void FormCancel();

    public abstract void ToggleButtons();
}
