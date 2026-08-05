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
using System.Collections.Generic;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class web_SecureChargebackForms_frmChargebackAdminSearch : frmBaseSearch
{
    bool SearchButtonPressed = false;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!this.IsPostBack)
        {

            StartDate.Value = DateTime.Today.AddYears(-1);

            this.FormShow();


            this.Search(false);
        }
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.Search(false);
    }

    public override void Search(bool IsOnLoad)
    {

        if (IsOnLoad && this.SearchParameters != null)
        {
            SearchParameter app = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(app, pnlSearch);
        }

        grd.DataBind();

        pnlRecords.Visible = (grd.Rows.Count > 0);
        pnlNoRecords.Visible = !(grd.Rows.Count > 0);



    }

    protected void ods_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();

        if (!string.IsNullOrEmpty(tbMerchantDBA.Text))
        {
            prms.Add("@BusinessDBAName", tbMerchantDBA.Text);
        }

        if (!string.IsNullOrEmpty(tbCaseNumber.Text))
        {
            prms.Add("@CBSequenceNumber", tbCaseNumber.Text);
        }

        //if (ddlDateSearchBy.SelectedIndex > 0)
        //{

        prms.Add("@DateSearchBy", ddlDateSearchBy.SelectedValue);

        if (EndDate.Value != null && Convert.ToString(EndDate.Value) != "")
        {
            prms.Add("@ToDate", EndDate.Value);
        }


        if (StartDate.Value != null && Convert.ToString(StartDate.Value) != "")
        {
            prms.Add("@FromDate", StartDate.Value);
        }
        //}


        if (!string.IsNullOrEmpty(MID.Text))
        {
            prms.Add("@MID", MID.Text.Trim());
        }

        if (!string.IsNullOrEmpty(CBCaseID.Text.Trim()))
        {
            prms.Add("@CBCaseID", CBCaseID.Text.Trim());
        }

        if (!string.IsNullOrEmpty(ZID.Text))
        {
            prms.Add("@ZID", ZID.Text.Trim());
        }

        if ((!string.IsNullOrEmpty(CBCaseStatusID.Text) && CBCaseStatusID.Text != "-1") || SearchButtonPressed)
        {

            if (CBCaseStatusID.Text == "-1")
            {
                prms.Add("@CBCaseStatusID", DBNull.Value);
            }
            else
            {
                prms.Add("@CBCaseStatusID", CBCaseStatusID.Text.Trim());
            }
        }

        if (!string.IsNullOrEmpty(CBReasonCode.Text) && CBReasonCode.Text != "-1")
        {
            prms.Add("@CBReasonCode", CBReasonCode.Text.Trim());
        }

        if (prms.Count > 0)
        {
            //Save search fields in session variable
            SearchParameter objMN = new SearchParameter();
            FormBinding.BindControlsToObject(objMN, pnlSearch);
            this.SearchParameters = objMN;

            prms.Add("@PageSize", cboPageSize.SelectedValue);
            prms.Add("@CurrentPage", this.CurrentPage);
            prms.Add("@SortOrder", this.SortOrder);

        }
        else
        {
            prms.Add("@CBCaseID", -1);
        }

        prms.Add("@RecordType", "B");

        e.InputParameters[0] = prms;

        
        lblRecordCount.Text = DataCBCase.GetChargebackDetailPagingCount(prms, this.PageSize, this.CurrentPage).ToString();


    }

    private IEnumerable<string> ValidateFields()
    {

        if (!string.IsNullOrEmpty(ZID.Text) && !CommonUtility.Util.IsValidInt32(ZID.Text))
        {
            yield return "ZID Must be numeric";
        }

        if (!string.IsNullOrEmpty(CBCaseID.Text) && CommonUtility.Util.IsValidInt32(CBCaseID.Text))
        {
            yield return "CBCaseID Must be numeric";
        }

    }

    private bool isDataValid()
    {
        foreach (string str in this.ValidateFields())
        {
            WucMessage1.AddMessageError(str);
        }

        return (WucMessage1.ErrorCount() == 0) ? true : false;
    }

    private void FormClear()
    {
        this.SearchParameters = null;

        FormHandler.ClearAllControls(this);
    }

    private bool FormDelete()
    {
        return false;
    }

    private void FormShow()
    {
        LookupTableHandler.LoadCBReasonCodes(CBReasonCode, true);
        LookupTableHandler.LoadCBCaseStatus(CBCaseStatusID, true);

    }

    protected void btnClear_Click(object sender, Infragistics.WebUI.WebDataInput.ButtonEventArgs e)
    {
        this.FormClear();



    }

    //protected void btnSearch_Click(object sender, Infragistics.WebUI.WebDataInput.ButtonEventArgs e)
    //{
    //    this.SearchButtonPressed = true;

    //    this.SortOrder = string.Empty;
    //    this.IsKeywordSearch = false;
    //    this.SearchParameters = null;
    //    this.CurrentPage = 1;
    //    this.PageSize = 500;
    //    this.Search(false);
    //    //this.GridView1.DataBind();

    //    this.SearchButtonPressed = false;

    //}

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        switch (e.CommandName.Trim().ToLower())
        {
            case "zid":
                int zid = Convert.ToInt32(e.CommandArgument);

                DataMerchantApp data = DataMerchantApp.GetInstance();
                Hashtable prms = new Hashtable();
                prms.Add("@ID", zid);
                DataSet ds = data.GetMerchantApps(prms);
                if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows.Count == 1)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    MerchantApp ma = data.GetMerchantApp(dr["MerchantAppUID"].ToString());
                    UserSessions.CurrentMerchant = ma;

                    Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
                }

                break;

        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView drv = (DataRowView)e.Row.DataItem;

            if (CommonUtility.Util.if_s(drv["CBReasonCode"]) != "" && CommonUtility.Util.if_s(drv["CBReasonDesc"]) != "")
            {
                Label lr = (Label)e.Row.FindControl("lblReason");
                lr.Text = string.Format("{0} - {1}: {2}", drv["CardTypeID"].ToString(), drv["CBReasonCode"].ToString(), drv["CBReasonDesc"].ToString());
            }

            Literal litRT = (Literal)e.Row.FindControl("RecordType");

            litRT.Text = (litRT.Text == "C") ? "Chargeback" : "Retrieval";

            Label lbCSN = (Label)e.Row.FindControl("lblCSN");

            lbCSN.Text = Convert.ToString((CBCase.eCBCaseStatus)Convert.ToInt32(lbCSN.Text));

            HyperLink hF = (HyperLink)e.Row.FindControl("hypFax");

            int case_status_id = Convert.ToInt32(drv["CBCaseStatusID"]);
            //string record_type = drv["RecordType"].ToString().ToLower();
            string merchant_id = drv["MerchantID"].ToString();
            string cbcaseuid = drv["CBCaseUID"].ToString();



            // TODO: handle retrievals too!! you need to modify the SP: sp_SearchCBCaseQueue_PagingCount

            if (case_status_id == (int)CBCase.eCBCaseStatus.INPROCESS )
            {
                hF.Visible = true;
                string redir = string.Format("{0}web/SecureChargebackForms/frmChargebackAdminDetails.aspx?CBCaseUID={1}&MID={2}&AutoFax=1",
                    WebUtil.GetBaseUrl(),
                    cbcaseuid,
                    merchant_id);

                hF.NavigateUrl = redir;

            }
            else
            {
                hF.Visible = false;
            }

        
        }
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedItem.Value);

        grd.PageSize = this.PageSize;

        grd.PageIndex = this.CurrentPage - 1;
        this.Search(false);
    }

    protected void btnSearch_Click1(object sender, EventArgs e)
    {
        this.SearchButtonPressed = true;
        this.CurrentPage = 1;
        this.Search(false);
        this.SearchButtonPressed = false;
    }

    protected void btnClear_Click1(object sender, EventArgs e)
    {
        this.SearchParameters = null;
        FormHandler.ClearAllControls(this);
        ListHandler.ListFindItem(cboPageSize, this.PageSize.ToString());
        this.Search(false);

    }


    

    protected void btnExport_Click(object sender, EventArgs e)
    {

        DropDownList ddl = (DropDownList)ddlSelectExportFormat;

        if (ddlRange.SelectedValue.ToLower() != "current"
            && CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT)
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
            return;
        }

        string filename_prefix = string.Format("Chargebacks_{0}", CommonUtility.Util.GetDateTimeStamp());



        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":
                this.IsExport = true;

                //GridViewExportUtil.SetVisibleGridColumns(grd, this.column_hide_after_inclusive, true);

                if (ddlRange.SelectedIndex == 0)
                {
                    
                    grd.DataBind();
                    FormHandler.Export2Excel(filename_prefix + ".xls", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    grd.DataBind();
                    FormHandler.Export2Excel(filename_prefix + ".xls", grd);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }

                //GridViewExportUtil.SetVisibleGridColumns(grd, this.column_hide_after_inclusive, false);
                this.IsExport = false;
                grd.DataBind();
                break;
            case "csv":

                this.IsExport = true;

                //GridViewExportUtil.SetVisibleGridColumns(grd, this.column_hide_after_inclusive, true);
                if (ddlRange.SelectedIndex == 0)
                {
                    grd.DataBind();
                    FormHandler.Export2CSV(filename_prefix + ".csv", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    grd.DataBind();
                    FormHandler.Export2CSV(filename_prefix + ".csv", grd);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;

                //GridViewExportUtil.SetVisibleGridColumns(grd, this.column_hide_after_inclusive, false);
                grd.DataBind();
                break;
            case "tab":

                this.IsExport = true;

                //GridViewExportUtil.SetVisibleGridColumns(grd, this.column_hide_after_inclusive, true);
                if (ddlRange.SelectedIndex == 0)
                {
                    grd.DataBind();
                    FormHandler.Export2Tab(filename_prefix + ".txt", grd);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    grd.DataBind();
                    FormHandler.Export2Tab(filename_prefix + ".txt", grd);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                }
                this.IsExport = false;
                //GridViewExportUtil.SetVisibleGridColumns(grd, this.column_hide_after_inclusive, false);
                grd.DataBind();
                break;
            case "pdf":

                this.IsExport = true;

                //GridViewExportUtil.SetVisibleGridColumns(grd, this.column_hide_after_inclusive, false);
                if (ddlRange.SelectedIndex == 0)
                {
                    FormHandler.ExportToPDF(grd, true, filename_prefix);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grd.PageSize = this.PageSize;
                    grd.DataBind();
                    FormHandler.ExportToPDF(grd, true, filename_prefix);
                    this.PageSize = pagesize;
                    grd.PageSize = this.PageSize;
                    grd.DataBind();
                }

                //GridViewExportUtil.SetVisibleGridColumns(grd, this.column_hide_after_inclusive, false);
                this.IsExport = false;

                break;

        }
    }

}
