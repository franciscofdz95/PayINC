using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class wucMeritusNews : System.Web.UI.UserControl
{
    private int _OnlyShowLast = 9999;

    public int OnlyShowLast
    {
        get { return this._OnlyShowLast; }
        set { this._OnlyShowLast = value; }
    }

	public string CssClass
	{
		get { return pnlNews.CssClass; }
		set { pnlNews.CssClass = value; }
	}

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            this.LoadNews();
        }
    }

    public void LoadNews()
    {
        if (HttpContext.Current.Session == null) //no not remove
            return;

        if (UserSessions.CurrentNews == null)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@PortalUID", UserSessions.PortalUID);
            prms.Add("@PageSize", this._OnlyShowLast);
            prms.Add("@SortOrder", "NewsDate");
            prms.Add("@CurrentPage", 1);
            prms.Add("@SortDirection", 1);
            prms.Add("@OnlyShowActive", 1);

            UserSessions.CurrentNews = DataMeritusNews.GetInstance().GetMeritusNews_Paging(prms);
        }

        rptNews.Visible = false;
        lblNoNews.Visible = false;

        if (UserSessions.CurrentNews != null && UserSessions.CurrentNews.Count > 0)
        {
            rptNews.Visible = true;

            rptNews.DataSource = UserSessions.CurrentNews;
            rptNews.DataBind();
        }
        else
        {
            lblNoNews.Visible = true;
        }
    }
}
