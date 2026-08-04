using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

public partial class frmAUTokenDetails : frmBaseSearch
{

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!this.IsPostBack)
        {
            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

            if (this.SearchParameters != null)
            {
                SearchParameter app = (SearchParameter)this.SearchParameters;
                FormBinding.BindObjectToControls(app, pnlSearch);

                this.Search(true);
            }
            else
            {
                this.btnReset_Click(null, null);

                // default to 30 days on first load.
                DateRange.SelectedValue = "0";
                this.ddlTimeFrame_SelectedIndexChanged(null, null);
            }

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

            if (SourceID.Text != string.Empty)
            {             
               prms.Add("@AUSourceObjectID", SourceID.Text);
            }

            //if (Source.SelectedIndex > 0)
            prms.Add("@AUSourceID", DataLayer.Int2Field(Source.SelectedValue));

            if (TokenID.Text.Trim() != string.Empty)
                prms.Add("@CardTokenID", TokenID.Text);

            if (AccountName.Text != string.Empty)
                prms.Add("@AccountName", AccountName.Text);

            if (CardTokenID.Text != string.Empty)
                prms.Add("@CardNumber", CardTokenID.Text);

            prms.Add("@CurrentPage", 1);
            prms.Add("@SortOrder", "SourceObjectID");
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            this.LoadTokens(prms);

        }
    }

    private void LoadTokens(Hashtable prms)
    {
        grdToken.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;

        SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
        SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
                
        grdToken.ClearGrid();

        DateRange.SelectedIndex = 0;
        Source.SelectedIndex = 0;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //validate search parameters
        long val;
        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            this.WucMessage1.AddMessageError(CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE);
            return;
        }
        if (!this.CardTokenID.Text.Equals("") && !long.TryParse(this.CardTokenID.Text, out val))
        {
            this.WucMessage1.AddMessageError("Invalid Account Number: Account Number must be a numerical value.");
            return;
        }

        if (!this.TokenID.Text.Equals("") && !long.TryParse(this.TokenID.Text, out val))
        {
            this.WucMessage1.AddMessageError("Invalid Token ID: Token ID must be a numerical value.");
            return;
        }

        this.SearchParameters = new SearchParameter();
        this.Search(false);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }

    protected void ddlTimeFrame_SelectedIndexChanged(object sender, EventArgs e)
    {

        switch (DateRange.SelectedValue)
        {
            case "1":
                // last 30 days
                SearchBeginDate.Text = DateTime.Now.AddDays(-30).ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();
                break;

            case "2":
                // last 60 days
                SearchBeginDate.Text = DateTime.Now.AddDays(-60).ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();
                break;

            case "3":
                // last 90 days
                SearchBeginDate.Text = DateTime.Now.AddDays(-90).ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();
                break;

            case "4":
                // last month
                DateTime dtLastMonth = DateTime.Now.AddMonths(-1);
                SearchBeginDate.Text = new DateTime(dtLastMonth.Year, dtLastMonth.Month, 1).ToShortDateString();
                SearchEndDate.Text = new DateTime(dtLastMonth.Year, dtLastMonth.Month, DateTime.Now.AddDays(DateTime.Now.Day * -1).Day).ToShortDateString();
                break;

            case "5":
                // month to date
                SearchBeginDate.Text = DateTime.Now.AddDays((DateTime.Now.Day * -1) + 1).ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();
                break;

            case "6":
                // from beginning
                SearchBeginDate.Text = UserSessions.CurrentMerchant.DateCreated.ToShortDateString();
                SearchEndDate.Text = DateTime.Now.ToShortDateString();
                break;

            default:
                // month to date
                SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
                SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
                break;
        }

    }


}
