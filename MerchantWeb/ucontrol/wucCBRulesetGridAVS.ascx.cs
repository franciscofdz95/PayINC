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
using System.Collections.Generic;

public partial class ucontrol_wucCBRulesetGridAVS : System.Web.UI.UserControl
{
    public delegate void GridRowCommandHandler(object sender, GridViewCommandEventArgs e);
    public event GridRowCommandHandler GridRowCommand;

    public string _EditUrl = "";

    public string EditUrl
    {
        get { return this._EditUrl; }
        set
        {
            this._EditUrl = value;
            if (!String.IsNullOrEmpty(this._EditUrl))
            {
                GridView1.Columns[0].Visible = true;
            }
            else
            {
                GridView1.Columns[0].Visible = false;
            }
        }
    }

    public string MerchantID
    {
        get { return hidMerchantID.Value; }
        set { hidMerchantID.Value = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            this.RefreshGrid();
        }
    }

    protected void RefreshGrid()
    {
        GridView1.DataSource = DataCBRuleset.SelectCBRulesetAVS(this.MerchantID);
        GridView1.DataBind();
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            CBRulesetAVS objCBAVS = (CBRulesetAVS)e.Row.DataItem;

            LinkButton lnkView = (LinkButton)e.Row.FindControl("lnkView");
            lnkView.CommandArgument = objCBAVS.RecordUID;


            Dictionary<string, string> di = DataGridPaging.GetAVSResponseCodes();

            Label lbAC = (Label)e.Row.FindControl("lblAVSCode");


            if (lbAC != null)
            {
                if (di != null && !string.IsNullOrEmpty(lbAC.Text) && di.ContainsKey(lbAC.Text))
                {
                    lbAC.Text = di[lbAC.Text];
                }
            }

        }
    }

    //protected void lbImport_Click(object sender, EventArgs e)
    //{
    //    int rowcount = PaymentXP.Facade.ChargebackFacade.CopyParentRuleset(UserSessions.CurrentMerchant.SettlePlatformMid, CBCase.eRulesetType.AVS);

    //    if (rowcount > 0)
    //    {
    //        this.RefreshGrid();
    //    }
    //}

    protected void lblDelete_Click(object sender, EventArgs e)
    {
        LinkButton lb = (LinkButton)sender;

        int myid = Convert.ToInt32(lb.CommandArgument);

        CBRulesetAVS obj = new CBRulesetAVS();
        obj.RecordID = myid;
        DataCBRuleset.DeleteCBRulesetAVS(hidMerchantID.Value, obj);

        this.RefreshGrid();
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //LinkButton lnk = null;

        //if (e.CommandSource is LinkButton)
        //    lnk = (LinkButton)e.CommandSource;
        //else
        //    return;

        //string recorduid = e.CommandArgument.ToString();

        //WucCBEditAVS1.UID = recorduid;
        //WucCBEditAVS1.FormShow(recorduid);

        //WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;


        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string recorduid = e.CommandArgument.ToString();

        if (this.GridRowCommand != null)
        {
            this.GridRowCommand(GridView1, e);
        }
    }
}
