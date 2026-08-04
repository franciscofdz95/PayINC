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

using PaymentXP.DataObjects;

public partial class FormPanels_wucOpenACHBatch : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            LoadBatch();
        }
    }

    private void LoadBatch()
    {
        grdOpenACH.DataBind();
        lblNodata.Visible = grdOpenACH.Rows.Count == 0;
        grdOpenACH.Visible = grdOpenACH.Rows.Count != 0;

    }

    protected void odsOpenACHBatch_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        e.InputParameters[0] = prms;


    }

   

}
