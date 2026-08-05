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

public partial class ucontrol_TestControl : System.Web.UI.UserControl, iAjaxControl
{
    private Dictionary<string, string> _Prms = null;

    public Dictionary<string, string> Prms
    {
        get { return this._Prms; }
        set { this._Prms = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }


    public void AddParams(string key, string val)
    {
        if (this._Prms == null)
        {
            this._Prms = new Dictionary<string, string>();
        }

        if (this._Prms.ContainsKey(key))
        {
            this._Prms[key] = val;
        }
        else
        {
            this._Prms.Add(key, val);
        }

    }

    public void SetParams(object request)
    {
        HttpRequest myReq = (HttpRequest)request;

        foreach (string key in myReq.Form.AllKeys)
        {
            this.AddParams(key, myReq[key]);
        }
    }


    public void ForcePreRender()
    {
        if (this._Prms != null)
        {
            foreach (KeyValuePair<string, string> kvp in this._Prms)
            {
                bl.Items.Add(new ListItem(string.Format("{0}={1}", kvp.Key, kvp.Value)));
            }
        }
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        lbl.Text = "TB contains: " + TextBox1.Text;
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        lbl.Text = "TB contains: " + TextBox1.Text;
    }



    #region iAjaxControl Members


    public void Output(string html)
    {
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Charset = "UTF-8";
        HttpContext.Current.Response.ContentType = "text/html";
        HttpContext.Current.Response.Write(html);
        HttpContext.Current.Response.End();
    }

    #endregion
}
