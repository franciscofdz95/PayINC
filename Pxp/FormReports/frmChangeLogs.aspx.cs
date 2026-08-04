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
using PaymentXP.BusinessObjects;
using System.Collections.Generic;

public partial class FormReports_frmChangeLogs : frmBaseSearch
{

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3. BIGip cookie name: {4} : value: {5}}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        // set menu properties
        this.Master.SetActiveMenu(WebEnums.eMenu.R_ChangeLogs);
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        this.Form.DefaultButton = this.btnSearch.UniqueID;
        this.SetGridProperties();

        if (!Page.IsPostBack)
        {
            // set search params passed in from the URL
            this.SetGetParams();
            this.Search(true);
            SearchBeginDate.Text = DateTime.Now.AddDays((DateTime.Now.Day * -1) + 1).ToShortDateString();
            SearchEndDate.Text = DateTime.Today.ToShortDateString();
        }
    }

    protected void SetGetParams()
    {
        if (!string.IsNullOrEmpty(Request.QueryString.ToString()))
        {
            // clear old search params
            SearchParameter sp = new SearchParameter();

            string ObjectName = CommonUtility.Util.if_s(Request.QueryString["ObjectName"]);
            string ID = CommonUtility.Util.if_s(Request.QueryString["ID"]);


            if (ID != "" && !string.IsNullOrEmpty(ObjectName))
            {
                if (!string.IsNullOrEmpty(ObjectName))
                {
                    DropDownList ddlObjectName = (DropDownList)pnlSearch.FindControl("ObjectName");
                    if (ddlObjectName.Items.FindByValue(ObjectName) != null)
                    {
                        // found it!
                        ddlObjectName.SelectedValue = ObjectName;
                        sp.ObjectName = ObjectName;
                    }
                }

                if (ID != "")
                {
                    TextBox tbID = (TextBox)pnlSearch.FindControl("ID");
                    tbID.Text = ID.ToString();
                    sp.ID = ID.ToString();
                }

                if (!string.IsNullOrEmpty(Request.QueryString["PostBackURL"]))
                {
                    WucChangeLogs1.PostBackURL = Request.QueryString["PostBackURL"];
                    sp.URL = Request.QueryString["PostBackURL"];
                }

                if (CommonUtility.Util.if_s(Request.QueryString["CustomerID"]) != "")
                {
                    sp.CustomerID = Request.QueryString["CustomerID"].ToString();
                }
            }

            this.SearchParameters = sp;
        }
    }

    protected void SetGridProperties()
    {
        WucChangeLogs1.GridTitle = "Change Logs";

        WucChangeLogs1.DataSourceSelectMethod = "GetChangeLogsPaging";
        WucChangeLogs1.DataSourceSelectCountMethod = "GetChangeLogsPagingCount";


        if (CommonUtility.Util.if_s(Request.QueryString["PostBackURL"]) != "")
        {
            WucChangeLogs1.PostBackURL = CommonUtility.Util.if_s(Request.QueryString["PostBackURL"]);
        }
        else
        {
            SearchParameter sp = (SearchParameter)this.SearchParameters;

            if (sp != null && !string.IsNullOrEmpty(sp.URL))
            {
                WucChangeLogs1.PostBackURL = sp.URL;
            }
        }
    }

    public override void Search(bool IsOnLoad)
    {
        SearchParameter sp = null;
        Hashtable prms = new Hashtable();

        DropDownList ddlObjectName = (DropDownList)pnlSearch.FindControl("ObjectName");
        TextBox tbID = (TextBox)pnlSearch.FindControl("ID");
        TextBox tbChange = (TextBox)pnlSearch.FindControl("Change");
        TextBox tbUserID = (TextBox)pnlSearch.FindControl("UserID");
        TextBox tbFromDate = (TextBox)pnlSearch.FindControl("SearchBeginDate");
        TextBox tbEndDate = (TextBox)pnlSearch.FindControl("SearchEndDate");

        // first, load settings from SearchParamters

        // then load settings from URL String

        // then load setting from FORM

        //Populate search fields

        if (IsOnLoad && this.SearchParameters != null && string.IsNullOrEmpty(Request.QueryString.ToString()))
        {
            sp = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(sp, pnlSearch);

            WucChangeLogs1.DataSourceSelectMethod = "GetChangeLogsPaging";
            WucChangeLogs1.DataSourceSelectCountMethod = "GetChangeLogsPagingCount";

        }

        if (sp == null)
        {
            sp = new SearchParameter();
            this.SearchParameters = sp;
        }


        sp = (SearchParameter)this.SearchParameters;
        //FormBinding.BindObjectToControls(sp, pnlSearch);

        if (!string.IsNullOrEmpty(ddlObjectName.SelectedValue))
        {
            prms["@ObjectName"] = ddlObjectName.SelectedValue;
            sp.ObjectName = ddlObjectName.SelectedValue;
        }

        if (!string.IsNullOrEmpty(tbChange.Text))
        {
            prms["@Change"] = tbChange.Text;
            sp.Change = tbChange.Text;
        }

        if (!string.IsNullOrEmpty(tbID.Text))
        {
            prms["@ID"] = tbID.Text;
            sp.ID = tbID.Text;
        }

        if (!string.IsNullOrEmpty(tbUserID.Text))
        {
            prms["@UserID"] = tbUserID.Text;
            sp.UserID = tbUserID.Text;
        }

        if (!string.IsNullOrEmpty(tbFromDate.Text))
        {
            prms["@FromDate"] = tbFromDate.Text;
            sp.FromDate = tbFromDate.Text;
        }

        if (!string.IsNullOrEmpty(tbEndDate.Text))
        {
            prms["@EndDate"] = tbEndDate.Text;
            sp.EndDate = tbEndDate.Text;
        }

        if (!string.IsNullOrEmpty(WucChangeLogs1.PostBackURL))
        {
            sp.URL = WucChangeLogs1.PostBackURL;
        }


        if (prms.Count > 0)
        {
            prms["@PortalUID"] = UserSessions.PortalUID;
            prms["@DBA"] = UserSessions.CurrentMerchant.BusinessDBAName;
        }

        //if (UserSessions.CurrentUser.IsMerchant)
        //    prms["@HookTableKeyUID"] = UserSessions.CurrentMerchant.MerchantAppUID;


        //if (!string.IsNullOrEmpty(Request.QueryString.ToString()))
        //{
        //    // basically, we want to get rid of the query string because of ghosting effects for the
        //    // textboxes. since we store all the values already in the SP object, it will just set the
        //    // controls for us.
        //    Response.Redirect(string.Format("{0}FormReports/frmChangeLogs.aspx", WebUtil.GetBaseUrl()));
        //}

        WucChangeLogs1.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }

    //protected IEnumerable<string> ValidateFields()
    //{
    //    if (ID.Text.Trim() != "" && !CommonUtility.Util.IsValidInt32(ID.Text))
    //    {
    //        yield return "ID must be numeric";
    //    }


    //}

    protected bool ValidateForm()
    {

        //bool has_errors = false;
        //foreach (string str in this.ValidateFields())
        //{
        //    WucMessage1.AddMessageError(str);
        //    has_errors = true;
        //}

        //return !has_errors;

        if (!CommonUtility.DateTimeUtil.ValidateRangeDates(this.SearchBeginDate.Text, this.SearchEndDate.Text))
        {
            WucMessage1.AddMessageError(CommonUtility.DateTimeUtil.DATERANGE_ERRORMESSAGE);
            return false;
        }
        return true;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (this.ValidateForm())
        {
            this.SearchParameters = new SearchParameter();
            this.Search(false);
        }
    }

    private void FormClear()
    {
        FormHandler.ClearAllControls(pnlSearch);
        this.SearchParameters = null;
        WucChangeLogs1.ClearGrid();
        SearchBeginDate.Text = DateTime.Now.AddDays((DateTime.Now.Day * -1) + 1).ToShortDateString();
        SearchEndDate.Text = DateTime.Today.ToShortDateString();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {

        if (CommonUtility.Util.if_s(WucChangeLogs1.PostBackURL) != "")
        {
            Response.Redirect(WucChangeLogs1.PostBackURL);
        }
    }

}
