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
        //if (!this.IsPostBack)
        //{
        //    MeritusNews news = null;

        //    if (Request["NewsUID"] != null)
        //    {
        //        Hashtable prms = new Hashtable();
        //        prms.Add("@UID", Request["NewsUID"].ToString());
        //        prms.Add("@PortalUID", UserSessions.PortalUID);

        //        if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
        //        {
        //            prms.Add("@ExcludePrivateLabels", 1);
        //        }

        //        IList<MeritusNews> list = DataCCBatchDeposits.GetNews(prms);

        //        if (list.Count > 0)
        //            news = list[0];
        //    }
        //    else
        //    {
        //        if (UserSessions.MeritusNews != null && UserSessions.MeritusNews.Count > 0)
        //        {
        //            news = UserSessions.MeritusNews[0];
        //        }
        //    }

        //    if (news != null)
        //    {
        //        lblHTML.Text = news.HTMLContent;
        //        lblTitle.Text = news.Subject;
        //    }
        //}
    }
}
