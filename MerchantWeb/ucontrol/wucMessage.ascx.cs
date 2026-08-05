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
using System.Collections.Generic;

public partial class ucontrol_wucMessage : System.Web.UI.UserControl
{
    private const string KEY_STATUS = "wuc_message_key_status";
    private const string KEY_ERROR = "wuc_message_key_error";

    private List<string> _liError;
    private List<string> _liStatus;

    public void AddMessageError(string str)
    {
        if (this._liError == null)
        {
            this._liError = new List<string>();
        }

        if (Session[KEY_ERROR + Session.SessionID] != null)
        {
            this._liError = (List<string>)Session[KEY_ERROR + Session.SessionID];
        }

        this._liError.Add(str);


        Session[KEY_ERROR + Session.SessionID] = this._liError;
    }

    public void AddMessageStatus(string str)
    {
        if (this._liStatus == null)
        {
            this._liStatus = new List<string>();
        }

        if (Session[KEY_STATUS + Session.SessionID] != null)
        {
            this._liStatus = (List<string>)Session[KEY_STATUS + Session.SessionID];
        }

        this._liStatus.Add(str);

        Session[KEY_STATUS + Session.SessionID] = this._liStatus;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        blStatus.Items.Clear();
        blError.Items.Clear();

        this.PreRender += new EventHandler(web_Controls_wucMessage_PreRender);
    }

    protected void web_Controls_wucMessage_PreRender(object sender, EventArgs e)
    {
        if (Session[KEY_STATUS + Session.SessionID] != null)
        {
            this._liStatus = (List<string>)Session[KEY_STATUS + Session.SessionID];
            foreach (string str in this._liStatus)
            {
                blStatus.Items.Add(new ListItem(str));
            }
        }

        if (Session[KEY_ERROR + Session.SessionID] != null)
        {
            this._liError = (List<string>)Session[KEY_ERROR + Session.SessionID];
            foreach (string str in this._liError)
            {
                blError.Items.Add(new ListItem(str));
            }
        }

        Session[KEY_STATUS + Session.SessionID] = null;
        Session[KEY_ERROR + Session.SessionID] = null;
    }

    public int ErrorCount()
    {
        int ret = 0;

        List<string> li = (List<string>)Session[KEY_ERROR + Session.SessionID];

        if (li != null)
        {
            ret = li.Count;
        }

        return ret;
    }

    public int StatusCount()
    {
        int ret = 0;

        List<string> li = (List<string>)Session[KEY_STATUS + Session.SessionID];

        if (li != null)
        {
            ret = li.Count;
        }

        return ret;
    }

}
