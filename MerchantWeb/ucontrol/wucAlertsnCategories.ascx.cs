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

public partial class wucAlertsnCategories : System.Web.UI.UserControl
{


    public string MerchantAppUID
    {
        get { if (ViewState["MerchantAppUID"] != null) return ViewState["MerchantAppUID"].ToString(); else return UserSessions.CurrentMerchant.MerchantAppUID; }
        set { ViewState["MerchantAppUID"] = value; }
    }

    private bool _EditMode = false;

    private SortDirection CurrentSort
    {
        get
        {
            if (ViewState["sortDir"] == null)
            {
                return SortDirection.Ascending;
            }
            return (SortDirection)ViewState["sortDir"];
        }
        set { ViewState["sortDir"] = value; }
    }

    private string CurrentExp
    {
        get
        {
            if (ViewState["sortExp"] == null)
            {
                return "CategoryID";
            }
            return ViewState["sortExp"].ToString();
        }
        set { ViewState["sortExp"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.pnlAlertContacts.UpdateContacts += new wucAlertContacts.UpdateContactAlerts(pnlAlertContacts_UpdateContacts);
    }

    protected void pnlAlertContacts_UpdateContacts(int alertId, List<int> currentList, List<string> newList, string email, bool applyAll)
    {
        dlgAlertContacts.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

        foreach (GridViewRow row in grdCat.Rows)
        {
            GridView grd = (GridView)row.FindControl("gvAlerts");

            foreach (GridViewRow grdRow in grd.Rows)
            {
                if (alertId == CommonUtility.Util.if_i(grd.DataKeys[grdRow.RowIndex].Values["AlertID"].ToString(), 0) || applyAll)
                {
                    Label emails = (Label)grdRow.FindControl("lblEmailTo");
                    emails.Text = email;

                    HiddenField contactEmailIds = (HiddenField)grdRow.FindControl("hdnUpdateContacts");
                    contactEmailIds.Value = string.Join(";", newList.ToArray());

                    if(!applyAll)
                        return;
                }
            }
        }
    }

    protected void grdCat_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                DataSet ds1 = (DataSet)grdCat.DataSource;
                DataRowView dr = (DataRowView)e.Row.DataItem;
                DataView dv = dr.CreateChildView(ds1.Tables[1].ParentRelations["header"]);
                dv.RowFilter = "Name <> ' '";
                ((GridView)e.Row.FindControl("gvAlerts")).DataSource = dv;
                ((GridView)e.Row.FindControl("gvAlerts")).DataBind();
                ((HtmlImage)e.Row.FindControl("img1")).Attributes.Add("onclick", "CollapseExpand('" + ((HtmlGenericControl)e.Row.FindControl("div1")).ClientID + "',null,'" + ((HtmlImage)e.Row.FindControl("img1")).ClientID + "')");

                //ckumbaji [10-09-2013]: Quick Fix to allow merchants to access the alerts page without configuring
                //CBMS PLUS related alerts if the merchant does not have CBMS PLUS enabled.
                Label lblCategory = e.Row.FindControl("lblName") as Label;
                if (lblCategory.Text.ToUpper() == "CBMS PLUS" && !UserSessions.CurrentMerchant.CBRefundOn)
                {
                    e.Row.Visible = false;
                }

                break;
            default:
                break;
        }
    }

    protected void gvAlerts_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                ((CheckBox)e.Row.FindControl("Ischecked")).Checked = CommonUtility.Util.if_b(DataBinder.Eval(e.Row.DataItem, "Checked"), false);

                LinkButton lnkEmailTo = (LinkButton)e.Row.FindControl("lnkEmailTo");
                lnkEmailTo.CommandArgument = DataBinder.Eval(e.Row.DataItem, "AlertID").ToString() + "," + UserSessions.CurrentMerchant.ID;
                lnkEmailTo.Enabled = this._EditMode;

                e.Row.Cells[3].Style.Add("border-right-width", "0px");
                e.Row.Cells[4].Style.Add("border-left-width", "0px");
                break;

            case DataControlRowType.Header:

                e.Row.Cells[3].Style.Add("border-right-width", "0px");
                e.Row.Cells[4].Style.Add("border-left-width", "0px");
                break;

            default:
                break;
        }
    }

    protected void gvAlerts_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });

        string alertId = str[0];
        string merchantId = str[1];

        GridViewRow row = (GridViewRow)(lnk.NamingContainer);
        string alertContacts = ((HiddenField)row.FindControl("hdnUpdateContacts")).Value;
        pnlAlertContacts.SetDataSource(CommonUtility.Util.if_i(merchantId, 0), CommonUtility.Util.if_i(alertId, 0), PaymentXP.BusinessObjects.Constants.MERCHANT_PORTAL, alertContacts);

        dlgAlertContacts.Header.CaptionText = row.Cells[0].Text + " Email Contact Notifications";
        dlgAlertContacts.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

        return;
    }

    public void LoadGrid(bool bEnabled)
    {
        this._EditMode = bEnabled;

        Hashtable prms = new Hashtable();
        
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@IsLoad", false);
        prms.Add("@Visible", true);
        prms.Add("@PortalID", PaymentXP.BusinessObjects.Constants.MERCHANT_PORTAL);
        
        DataSet ds = DataAccess.DataAgentDao.GetMerchantAlerts(prms);
        grdCat.DataSource = ds;
        ds.Relations.Add("header", ds.Tables[0].Columns["CategoryID"], ds.Tables[1].Columns["CategoryID"], true);
        grdCat.DataBind();

        if (grdCat.Rows.Count == 0)
        {
            noData.Visible = true;
            pnlDetail.Visible = false;
        }
        else
        {
            noData.Visible = false;
            pnlDetail.Visible = true;
        }
    }

    public bool FormSave()
    {
        return this.UpdateAlertDetails();
    }

    private bool UpdateAlertDetails()
    {
        foreach (GridViewRow row in grdCat.Rows)
        {
            GridView grd = (GridView)row.FindControl("gvAlerts");

            foreach (GridViewRow grdRow in grd.Rows)
            {
                int alertId = CommonUtility.Util.if_i(grd.DataKeys[grdRow.RowIndex].Values["AlertID"].ToString(), 0);

                if (alertId > 0)
                    UpdateAlertConfiguration(grdRow, alertId);
            }
        }

        return true;
    }

    private void UpdateAlertConfiguration(GridViewRow grdRow, int alertId)
    {
        string updateIds = ((HiddenField)grdRow.FindControl("hdnUpdateContacts")).Value.Trim().Replace(";", ",");
            int merchantId = CommonUtility.Util.if_i(UserSessions.CurrentMerchant.ID, 0);

        bool enabled = ((CheckBox)grdRow.FindControl("Ischecked")).Checked;

        DataAccess.DataMerchantAppDao.UpdateMerchantContactAlerts(alertId, merchantId, updateIds, enabled);

    }

    /// <summary>
    /// checks to see if we have contact emails assigned to enabled merchant alerts. 
    /// returns false if a merchant alert is enabled and has no contact emails assigned
    /// to the merchant alert
    /// </summary>
    /// <returns>returns true if merchant alerts configuration is valid</returns>
    public bool ValidateConfiguration()
    {
        foreach (GridViewRow row in grdCat.Rows)
        {
            GridView grd = (GridView)row.FindControl("gvAlerts");

            foreach (GridViewRow grdRow in grd.Rows)
            {
                List<string> updateIds = new List<string>(((HiddenField)grdRow.FindControl("hdnUpdateContacts")).Value.Trim().Split(';'));
                bool enabled = ((CheckBox)grdRow.FindControl("Ischecked")).Checked;

                //if merchant alert is enabled and the first contact email id is not a number or equals 0 then
                //we have an invalid merchant alert configuration
                if (enabled && CommonUtility.Util.if_i(updateIds[0], 0) == 0)
                {
                    this.lblError.Text = string.Format("Please assign a contact email address for {0} Alert", grdRow.Cells[0].Text);
                    return false;
                }
            }
        }

        return true;
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        LoadGrid(this._EditMode);
        DataTable dataTable = ((DataSet)grdCat.DataSource).Tables[0];
        DataTable dt2 = ((DataSet)grdCat.DataSource).Tables[1];

        if (dataTable != null)
        {
            DataView dataView = new DataView(dataTable);
            DataView dv2 = new DataView(dt2);

            if (CurrentExp != e.SortExpression)
                CurrentSort = SortDirection.Ascending;

            dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(CurrentSort);
            DataSet ds = new DataSet();
            ds.Tables.Add(dataView.ToTable());
            ds.Tables.Add(dv2.ToTable());
            ds.Relations.Add("header", ds.Tables[0].Columns["CategoryID"], ds.Tables[1].Columns["CategoryID"]);
            grdCat.DataSource = ds;
            grdCat.DataBind();
            CurrentExp = e.SortExpression;
        }
    }

    private string ConvertSortDirectionToSql(SortDirection sortDireciton)
    {
        string newSortDirection = String.Empty;
        switch (sortDireciton)
        {
            case SortDirection.Ascending:
                newSortDirection = "ASC";
                CurrentSort = SortDirection.Descending;
                break;
            case SortDirection.Descending:
                newSortDirection = "DESC";
                CurrentSort = SortDirection.Ascending;
                break;
        }
        return newSortDirection;
    }

    

}
