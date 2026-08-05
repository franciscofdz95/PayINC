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

public partial class frmNews : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.News;
        if (!this.IsPostBack)
        {
            Hashtable prms = new Hashtable();
            IList<MeritusNews> list = LoadNews();
            string UID = string.Empty;
            MeritusNews news = new MeritusNews();
         
            if (Request["NewsUID"] != null)
                UID = Request["NewsUID"].ToString();

            if (list.Count > 0)
            {
                if (UID.Equals(string.Empty))
                    news = list[0];
                else
                  foreach (MeritusNews ma in list)
                    if (ma.UID.Equals(UID))
                        news = ma;

                lblHTML.Text = news.HTMLContent;
                lblTitle.Text = news.Subject;
            }
        }
    }

    public IList<MeritusNews> LoadNews()
    {
        Hashtable prms = new Hashtable();
        prms.Add("@PortalUID", UserSessions.PortalUID);
        if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
        {
            // we are using a private label
            prms.Add("@ExcludePrivateLabels", 1);
        }
        IList<MeritusNews> list = DataCCBatchDeposits.GetNews(prms);

        lstNews.Items.Clear();

        foreach (MeritusNews item in list)
        {
            string url = "#";

            if (item.HTMLContent.Trim() != string.Empty)
                url = item.URL + "?NewsUID=" + item.UID;

            lstNews.Items.Add(new ListItem(item.Subject, url));
        }

        if (lstNews.Items.Count == 0)
            lblNoNews.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;No News";

        return list;
    }
}
