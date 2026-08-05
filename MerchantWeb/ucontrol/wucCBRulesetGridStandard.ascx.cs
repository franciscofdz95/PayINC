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
using Infragistics.Web.UI.LayoutControls;

public partial class ucontrol_wucCBRulesetGridStandard : System.Web.UI.UserControl
{

    public delegate void GridRowCommandHandler(object sender, GridViewCommandEventArgs e);
    public event GridRowCommandHandler GridRowCommand;


    //public WebDialogWindow EditWindow;
    //public ucontrol_wucCBEditStandard EditControl;

    private Dictionary<string, CBReasonCodes> _diRC = null;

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
            this._diRC = LookupTableHandler.GetCBReasonCodesAll();

            this.RefreshGrid();
        }
    }

    protected void RefreshGrid()
    {
        GridView1.DataSource = DataCBRuleset.SelectCBRulesetStandard(this.MerchantID);
        GridView1.DataBind();
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            CBRulesetStandard objCBRS = (CBRulesetStandard)e.Row.DataItem;

            LinkButton lnkView = (LinkButton)e.Row.FindControl("lnkView");
            lnkView.CommandArgument = objCBRS.RecordUID;


            Label lbRC = (Label)e.Row.FindControl("lblReasonCode");
            lbRC.Text = string.Format("{0} - {1}", objCBRS.CBReasonCodeID, this._diRC[objCBRS.CBReasonCodeID].name);

            Label lbCT = (Label)e.Row.FindControl("lblCardType");
            lbCT.Text = CTCodeToString(objCBRS.CardTypeID);

            //if (!string.IsNullOrEmpty(this._EditUrl))
            //{
            //    blV.NavigateUrl = this.EditUrl + "?Adding=False&UID=" + objCBRS.RecordUID;

            //}
            //else
            //{
            //    GridView1.Columns[0].Visible = false;
            //}
        }
    }

    private string CTCodeToString(int CardTypeID)
    {
        switch (CardTypeID)
        {
            case 1:
                return "Visa";

            case 2:
                return "Mastercard";

            case 4:
                return "Discover";
        }

        return "Unknown";
    }

    //protected void lbImport_Click(object sender, EventArgs e)
    //{
    //    int rowcount = PaymentXP.Facade.ChargebackFacade.CopyParentRuleset(UserSessions.CurrentMerchant.SettlePlatformMid, CBCase.eRulesetType.Standard);

    //    if (rowcount > 0)
    //    {
    //        this.RefreshGrid();
    //    }
    //}

    protected void lblDelete_Click(object sender, EventArgs e)
    {
        LinkButton lb = (LinkButton)sender;

        int myid = Convert.ToInt32(lb.CommandArgument);

        CBRulesetStandard obj = new CBRulesetStandard();
        obj.RecordID = myid;
        DataCBRuleset.DeleteCBRulesetStandard(hidMerchantID.Value, obj);
        
        this.RefreshGrid();

    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {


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
