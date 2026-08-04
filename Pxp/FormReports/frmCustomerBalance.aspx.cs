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
using System.Data.SqlClient;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class frmCustomerBalance : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //((HyperLink)this.Master.FindControl("lnkCustomerBalance")).CssClass = "active";

        this.Master.SetActiveMenu(WebEnums.eMenu.R_CustomerBalance );

        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        if (!this.IsPostBack)
        {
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

        //hash table is use to store parameters which will be passed to the stored procedure

        Hashtable prms = new Hashtable();
        if (CustomerID.Text.Trim() != string.Empty)
            prms.Add("@CustomerID", CustomerID.Text);

        if (CustomerName.Text.Trim() != string.Empty)
            prms.Add("@CustomerName", CustomerName.Text);

        if (prms.Count > 0)
        {
            prms.Add("@AchID", UserSessions.CurrentMerchant.AchID);

            sp = new SearchParameter();
            FormBinding.BindControlsToObject(sp, pnlSearch);
            this.SearchParameters = sp;

            AchMerchantFacade facade = new AchMerchantFacade();
            DataSet ds = facade.GetCustomerBalance(prms);

            DataView dv = ds.Tables[0].DefaultView;
            grd.DataSource = dv;
            grd.DataBind();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.SearchParameters = new SearchParameter();
        this.Search(false);
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;
        grd.DataSource = null;
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string amount = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Balance")).ToString("###,###0.00");
            HyperLink lnk = (HyperLink)e.Row.FindControl("lnkSelect");

            e.Row.Cells[3].Text = amount;

            if (e.Row.Cells[3].Text.IndexOf("-") == -1)
                e.Row.Cells[3].ForeColor = System.Drawing.Color.Green;
            else
                e.Row.Cells[3].ForeColor = System.Drawing.Color.Red;
            lnk.NavigateUrl = "~/FormReports/frmCustomerStatement.aspx?CustomerID=" + DataBinder.Eval(e.Row.DataItem, "CustomerID").ToString() + "&CustomerName=" + DataBinder.Eval(e.Row.DataItem, "CustomerName").ToString();
        }
    }
}
