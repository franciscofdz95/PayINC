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
using System.Globalization;
using System.Collections.Generic;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;

public partial class frmCorporateSummaryReport : frmBaseSearch
{

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);

        UserSessions.CurrentURL = Request.RawUrl;
        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {
            if (!FormHandler.CheckUserAccess(CommonUtility.WebUtil.GetTrueClientIP(this.Request)))
            {
                Response.Redirect("~/frmLogin.aspx");
            }

            DateTime working_date = DateTime.Today;

            if (working_date.Day == 1)
            {
                wdcFromDate.Value = working_date;
            }
            else
            {
                wdcFromDate.Value = working_date.AddDays(-1 * working_date.Day + 1);
            }

            wdcToDate.Value = DateTime.Today;

            //if (UserSessions.CurrentUser.IsCorporateAccount)
            //    LookupTableHandler.LoadMerchantMIDs(SettlePlatformMid, UserSessions.CurrentUser.HookTableKeyUID, true);
            //else if (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == "CABA4669-7C78-484E-988B-DBCEAA5FC026")
            //    LookupTableHandler.LoadMerchantMIDs(SettlePlatformMid, UserSessions.CurrentMerchant.MerchantAppUID, true);
        }

        //((MasterPageSelect)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
        ((MasterPageSelect)this.Master).SetSideMenu = "Corporate Summary";
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter app;

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();

        //If procedure is called for the first time pass a dummy parameter to initial the grid

        if (this.SearchParameters != null)
        {
            app = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(app, pnlSearch);
        }

        if (wdcFromDate.Value != null)
            prms.Add("@StartDate", Convert.ToDateTime(wdcFromDate.Value).ToShortDateString());

        if (wdcToDate.Value != null)
            prms.Add("@EndDate", Convert.ToDateTime(wdcToDate.Value).ToShortDateString());

        if (UserSessions.CurrentUser.IsCorporateAccount)
            prms.Add("@ParentUID", UserSessions.CurrentUser.HookTableKeyUID);
        else if (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == "CABA4669-7C78-484E-988B-DBCEAA5FC026")
            prms.Add("@ParentUID", UserSessions.CurrentMerchant.MerchantAppUID);

        //if (SettlePlatformMid.SelectedIndex > 0)
        //    prms.Add("@SettlePlatformMid", SettlePlatformMid.SelectedValue);

        if (prms.Count > 0)
        {
            app = new SearchParameter();
            FormBinding.BindControlsToObject(app, pnlSearch);
            this.SearchParameters = app;
            wucCorporateSummary.SetDataSource(prms);
            wucCorporateSummary1.SetDataSource(prms);
            wucCorporateSummary2.SetDataSource(prms);
            wucCorporateSummary3.SetDataSource(prms);
            wucCorporateSummary4.SetDataSource(prms);
        }
        else
        {
            wucCorporateSummary.ClearGrid();
            wucCorporateSummary1.ClearGrid();
            wucCorporateSummary2.ClearGrid();
            wucCorporateSummary3.ClearGrid();
            wucCorporateSummary4.ClearGrid();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        SearchParameters = null;       
        this.Search(false);
        pnlNoRecords.Visible = (wucCorporateSummary.RecordCount == 0);
        pnlRecords.Visible = (wucCorporateSummary.RecordCount > 0);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        FormHandler.ClearAllControls(pnlSearch);
        pnlNoRecords.Visible = true;
        pnlRecords.Visible = false;

        DateTime working_date = DateTime.Now;

        if (working_date.Day == 1)
        {
            wdcFromDate.Value = working_date;
        }
        else
        {
            wdcFromDate.Value = working_date.AddDays(-1 * working_date.Day + 1);
        }

        wdcToDate.Value = DateTime.Today;
    }

}
