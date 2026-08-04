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
using PaymentXP.BusinessObjects;

public partial class FormPanels_wucOpenCCBatch : System.Web.UI.UserControl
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
        grdOpenCC.DataBind();
        lblNodata.Visible = grdOpenCC.Rows.Count == 0;
        grdOpenCC.Visible = grdOpenCC.Rows.Count != 0;

    }
    protected void odsOpenCCBatch_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        e.InputParameters[0] = prms;

    }
    protected void grdOpenCC_Init(object sender, EventArgs e)
    {
        if (UserSessions.CurrentMerchant != null)
        {
            grdOpenCC.Columns[6].Visible = UserSessions.CurrentMerchant.SettlementSchedule.ToUpper() == "MANUAL";
        }
    }
    protected void grdOpenCC_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        CreditCardTransaction trans = new CreditCardTransaction();
        trans.Merchant = UserSessions.CurrentMerchant;

        DataAccess.DataCreditCardTransactionDao.CloseBatch(trans);
        LoadBatch();
    }
}
