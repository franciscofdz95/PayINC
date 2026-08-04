using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data;
using PaymentXP.Facade;
using System.Web.UI.HtmlControls;


public partial class frmLevelDataTrans : frmBaseSearch
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Form.DefaultButton = this.btnSearch.UniqueID;
        this.Master.SetActiveMenu(WebEnums.eMenu.VT_LevelData);

        if (UserSessions.CurrentMerchant == null || UserSessions.CurrentMerchant.L2L3Data == false)
            Response.Redirect("~/frmNoAccess.aspx");

        TransLevelDataGrid1.DataSourceSelectCountMethod = "GetLevelDataTransPagingRowCount";
        TransLevelDataGrid1.DataSourceSelectMethod = "GetLevelDataTransPaging";

        TransLevelDataGrid1.PostBackURL = "~/FormTransaction/frmLevelDataTrans.aspx";

        this.Form.DefaultButton = this.btnSearch.UniqueID;

        if (!this.IsPostBack)
        {

            if (Request["StartDate"] != null && Request["EndDate"] != null)
            {
                //override save parameter
                SearchParameter prms = new SearchParameter();

                prms.SearchBeginDate = Request["StartDate"].ToString();
                prms.SearchEndDate = Request["EndDate"].ToString();
                this.SearchParameters = prms;
            }
            else
            {
                SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
                SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
            }

            SearchParameter sp = (SearchParameter)this.SearchParameters;

            if (sp != null)          
              this.Search(true);
        }
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter sp;

        //Populate search fields
        if (IsOnLoad && this.SearchParameters != null)
        {
            sp = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(sp, pnlSearch);
        }
        else
        {
            sp = new SearchParameter();
        }

        //hash table is use to store parameters which will be passed to the stored procedure
        Hashtable prms = new Hashtable();
        if (this.SearchParameters != null)
        {
            FormBinding.BindControlsToObject(sp, pnlSearch);
                      
            // save new search params
            this.SearchParameters = sp;

            prms.Add("@BeginPostedDate", SearchBeginDate.Text);
            prms.Add("@EndPostedDate", SearchEndDate.Text);
                      
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
            prms.Add("@CurrentPage", 1);
            prms.Add("@SortOrder", "DateCreated");

            this.LoadTransactions(prms);            
        }
    }
   
    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;

        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
        TransLevelDataGrid1.ClearGrid();

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            this.DateRangeValidator.IsValid = false;
            this.DateRangeValidator.ErrorMessage = CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE;
            return;
        }

        this.SearchParameters = new SearchParameter();
        this.Search(false);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }


    private void LoadTransactions(Hashtable prms)
    {
        TransLevelDataGrid1.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

}
