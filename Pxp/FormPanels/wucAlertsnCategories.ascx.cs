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
using pxp.FormPanels.GatewayPage;

public partial class wucAlertsnCategories : System.Web.UI.UserControl
{
    
    public string MerchantAppUID
    {
        get { if (ViewState["MerchantAppUID"] != null) return ViewState["MerchantAppUID"].ToString(); else return UserSessions.CurrentMerchant.MerchantAppUID; }
        set { ViewState["MerchantAppUID"] = value; }
    }

    private bool _EditMode = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        this.pnlAlertContacts.UpdateContacts += new pxp.FormPanels.wucContacts.UpdateContactAlerts(pnlAlertContacts_UpdateContacts);
    }

    protected void pnlAlertContacts_UpdateContacts(int alertId, List<int> currentList, List<string> newList, string email, bool applyAll)
    {
        dlgContacts.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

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

                int CategoryID = CommonUtility.Util.if_i(grdCat.DataKeys[e.Row.RowIndex].Values["CategoryID"].ToString(), 0);

                //eluxa [2013-06-06]: Quick Fix to allow merchants to access the alerts page without configuring
                //Fraud XP related alerts if the merchant does not have Fraud XP enabled. We may need to redesign
                //how alerts get displayed based on certain criterias
                Label lblCategory = e.Row.FindControl("lblName") as Label;
                
                //if (lblCategory.Text == "Fraud XP" && !UserSessions.CurrentMerchant.FraudXPOn)
                if (CategoryID == (int)AlertsCategory.FraudXP && !UserSessions.CurrentMerchant.FraudXPOn)
                {
                    e.Row.Visible = false;
                }
                //else if (lblCategory.Text.ToUpper() == "Update XP" && !UserSessions.CurrentMerchant.AccountUpdaterOn)
                else if (CategoryID == (int)AlertsCategory.UpdateXP && !UserSessions.CurrentMerchant.AccountUpdaterOn)
                {
                    e.Row.Visible = false;
                }
                //ckumbaji [02-10-2014]: Quick Fix to allow merchants to access the alerts page without configuring
                //CBMS PLUS related alerts if the merchant does not have CBMS PLUS enabled.
                //else if (lblCategory.Text.ToUpper() == "CBMS PLUS" && !UserSessions.CurrentMerchant.CBRefundOn)
                else if (CategoryID == (int)AlertsCategory.CBMSPlus && !UserSessions.CurrentMerchant.CBRefundOn)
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

                bool enabled = CommonUtility.Util.if_b(DataBinder.Eval(e.Row.DataItem, "Checked"), false);
                string contactEmailIds = ((HiddenField)e.Row.FindControl("hdnUpdateContacts")).Value.Trim();

                LinkButton lnkEmailTo = (LinkButton)e.Row.FindControl("lnkEmailTo");
                lnkEmailTo.CommandArgument = DataBinder.Eval(e.Row.DataItem, "AlertID").ToString() + "," + UserSessions.CurrentMerchant.ID;
                lnkEmailTo.Enabled = this._EditMode;

                e.Row.Cells[3].Style.Add("border-right-width", "0px"); 
                e.Row.Cells[4].Style.Add("border-left-width", "0px"); 

                CheckBox chkEnabled = ((CheckBox)e.Row.FindControl("Ischecked"));

                if(chkEnabled != null)
                {
                    //this code unchecks (disables) the merchant alert in the event we have orphanned contact emails ids
                    if(enabled && contactEmailIds.Equals(""))
                       chkEnabled.Checked = false;
                    else
                       chkEnabled.Checked = enabled;
                }

                       
                int AlertID = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "AlertID"),-1);

                Panel myuniquerecurringtable = (Panel)e.Row.FindControl("myuniquerecurringtable");
                
                //Upcoming Recurring Notifications is a special case where we have 
                if (myuniquerecurringtable != null)
                {                 
                    if (AlertID == (int)Alerts.UpcomingRecurringNotifications)
                    {
                        myuniquerecurringtable.Visible = chkEnabled.Checked;

                        wucGatewayPageURN wucGatewayPageURN1 = (wucGatewayPageURN)e.Row.FindControl("wucGatewayPageURN1");

                        if(wucGatewayPageURN1 != null)
                            wucGatewayPageURN1.FormShow(UserSessions.CurrentMerchant.ID);
                    }
                }
                               
                break;

            case DataControlRowType.Header:

                e.Row.Cells[3].Style.Add("border-right-width", "0px"); 
                e.Row.Cells[4].Style.Add("border-left-width", "0px");

                break;

            default:
                break;
        }
    }

    public void LoadGrid(bool bEnabled)
    {
        this._EditMode = bEnabled;

        Hashtable prms = new Hashtable();
        
        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@IsLoad", false);
        prms.Add("@Visible", true);
        prms.Add("@PortalID", Constants.PAYMENTXP_PORTAL);            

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

                if(alertId > 0)
                    UpdateAlertConfiguration(grdRow, alertId);
            }
        }

        return true;
    }

    private void UpdateAlertConfiguration(GridViewRow grdRow, int alertId)
    {
            int merchantId = CommonUtility.Util.if_i(UserSessions.CurrentMerchant.ID, 0);
        string updateIds = ((HiddenField)grdRow.FindControl("hdnUpdateContacts")).Value.Trim().Replace(";", ",");

        bool enabled = ((CheckBox)grdRow.FindControl("Ischecked")).Checked;

        //DM- 4516 by Chandra
        string[] ContactIds = updateIds.Split(',');


        bool isExists = true;

        if (ContactIds != null && ContactIds.Length > 0)
        {
            foreach (string contact in ContactIds)
            {
                if (!string.IsNullOrWhiteSpace(contact) && !pnlAlertContacts.AlertContacts.Contains(contact))
                {
                    isExists = false; break;
                }
            }
        }

        if (isExists)
        {
            DataAccess.DataMerchantAppDao.UpdateMerchantContactAlerts(alertId, merchantId, updateIds, enabled);
        }
        
        if (alertId == (int)Alerts.UpcomingRecurringNotifications)
        {
            CheckBox chkEnabled = (CheckBox)grdRow.FindControl("Ischecked");
            wucGatewayPageURN wucGatewayPageURN1 = (wucGatewayPageURN)grdRow.FindControl("wucGatewayPageURN1");

            if (wucGatewayPageURN1 != null)
            {
                wucGatewayPageURN1.MerchantEmails = ((Label)grdRow.FindControl("lblEmailTo")).Text.Trim();
                wucGatewayPageURN1.NotificationSelected = chkEnabled.Checked;
                wucGatewayPageURN1.FormSave();
            }

        }

    }

    /// <summary>
    /// checks to see if we have contact emails assigned to enabled merchant alerts. 
    /// returns false if a merchant alert is enabled and has no contact emails assigned
    /// to the merchant alert
    /// </summary>
    /// <returns>returns true if merchant alerts configuration is valid</returns>
    public bool ValidateConfiguration()
    {
        bool istrue = true;

        foreach (GridViewRow row in grdCat.Rows)
        {
            GridView grd = (GridView)row.FindControl("gvAlerts");

            foreach (GridViewRow grdRow in grd.Rows)
            {
                List<string> updateIds = new List<string>(((HiddenField)grdRow.FindControl("hdnUpdateContacts")).Value.Trim().Split(';'));
                bool enabled = ((CheckBox)grdRow.FindControl("Ischecked")).Checked;
                int alertId = CommonUtility.Util.if_i(grd.DataKeys[grdRow.RowIndex].Values["AlertID"].ToString(), -1);

                //if merchant alert is enabled and the first contact email id is not a number or equals 0 then
                //we have an invalid merchant alert configuration
                if (enabled && CommonUtility.Util.if_i(updateIds[0], 0) == 0)
                {
                    wucMessage1.AddMessageError(string.Format("Please assign a contact email address for {0} Alert", grdRow.Cells[0].Text));
                    return false;
                }

                if (enabled && alertId == (int)Alerts.UpcomingRecurringNotifications)
                {
                    wucGatewayPageURN wucGatewayPageURN1 = (wucGatewayPageURN)grdRow.FindControl("wucGatewayPageURN1");
                    string str = string.Empty;

                    if (wucGatewayPageURN1 != null)
                    {
                        str = wucGatewayPageURN1.CheckFormData();

                        if (!string.IsNullOrWhiteSpace(str))
                        {
                            wucMessage1.AddMessageError(str);
                            return false;
                        }
                    }

                }
            }
        }

        return istrue;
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
        pnlAlertContacts.SetDataSource(CommonUtility.Util.if_i(merchantId, 0), CommonUtility.Util.if_i(alertId, 0), Constants.PAYMENTXP_PORTAL, alertContacts);

        dlgContacts.Header.CaptionText = row.Cells[0].Text + " Email Contact Notifications";
        dlgContacts.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

        return;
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

    protected void chkEnable_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkEnable = (CheckBox)sender;
        GridViewRow grdRow = (GridViewRow)((CheckBox)sender).NamingContainer;
        GridView grd = (GridView)grdRow.NamingContainer;

        wucGatewayPageURN wucGatewayPageURN1 = (wucGatewayPageURN)grdRow.FindControl("wucGatewayPageURN1");
        int alertId = CommonUtility.Util.if_i(grd.DataKeys[grdRow.RowIndex].Values["AlertID"].ToString(), -1);

        if (wucGatewayPageURN1 != null && chkEnable != null)
        {
            wucGatewayPageURN1.EnableNotification(chkEnable.Checked);

            Panel myuniquerecurringtable = (Panel)grdRow.FindControl("myuniquerecurringtable");

            //Upcoming Recurring Notifications is a special case where we have 
            if (myuniquerecurringtable != null)
            {
                myuniquerecurringtable.Visible = false;

                if (chkEnable.Checked && alertId == (int)Alerts.UpcomingRecurringNotifications)
                {
                    myuniquerecurringtable.Visible = true;

                    if (wucGatewayPageURN1 != null)
                        wucGatewayPageURN1.FormShow(UserSessions.CurrentMerchant.ID);
                }
            }
        }

    }

}
