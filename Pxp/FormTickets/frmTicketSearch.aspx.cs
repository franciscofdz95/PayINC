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
using PaymentXP.DataObjects;

public partial class FormTickets_frmTicketSearch : frmBaseSearch
{


    // the key used in the viewstate to get our search modes.
    private static string SEARCH_MODES = "search_modes";

    // key used
    //private static string STATUS_UID_LIST = "status_uid_list";

    //private static string IS_LAST_NOTE_INTERNAL = "is_last_note_internal";

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        if (UserSessions.CurrentUser != null && UserSessions.CurrentUser.IsAgent == true)
        {
            // agents cannot edit/view merchant tickets
            Response.Redirect("~/frmNoAccess.aspx");
        }


        if (!IsPostBack)
        {
            this.initialize();

            this.CurrentPage = 1;

            this.HandleSearchMode();
          
        }

        this.handle_titles();


    }

    private void handle_titles()
    {
        if (Request.QueryString["action"] != null)
        {
            string myaction = Request.QueryString["action"].Trim().ToLower();

            switch (myaction)
            {
                case "open":
                    Page.Title = "Open Tickets";
                    break;

                case "requiring":
                    Page.Title = "Tickets Requiring Attention";
                    break;

                case "inprogress":
                    Page.Title = "Tickets In Progress";

                    break;

                case "closed":
                    Page.Title = "Closed Tickets";
                    break;

                case "search":
                    Page.Title = "Search Tickets";
                    break;

                default:

                    break;
            }
        }
    }

    private void initialize()
    {
        //Apply security settings
        FormHandler.SetSecurity(this.Page);
        
        LookupHandler.MerchantAppStatus(StatusID, false, "Ticket");

        ListHandler.ListFindItem(cboPageSize, this.PageSize.ToString());

    }

    public override void Search(bool IsOnLoad)
    {
        //Populate search fields        
        if (IsOnLoad && this.SearchParameters != null)
        {
            SearchParameter Ticket = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(Ticket, pnlSearch);
        }
        try
        {
            grd.DataBind();
        }
        catch (Exception ex)
        { 
        }
        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
    }

    protected void btnAdd_Click(object sender, Infragistics.WebUI.WebDataInput.ButtonEventArgs e)
    {
        Dictionary<string, string> diP = new Dictionary<string, string>();
        diP.Add("Adding", "true");
        diP.Add("PostBackURL", "~/web/SecureTicketForms/frmTicketSearch.aspx");
        string url = "~/web/SecureTicketForms/frmTicketDetail.aspx" + CommonUtility.Util.DictToUrl(diP, true);
        Response.Redirect(url);
    }

    protected void odsTickets_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        Hashtable prms = new Hashtable();
        SearchParameter ticket = null;


        if (StatusID.SelectedValue != "" && StatusID.SelectedValue != "-1")
        {
            prms.Add("@StatusUID", StatusID.SelectedValue);
        }

        if (TicketID.Text != string.Empty)
        {
            prms.Add("@TicketID", TicketID.Text);
        }

        // force it to only look for merchant tickets.
        prms.Add("@TicketSource", "x");

        // force it to only look for this business dba
        prms.Add("@DBAName", UserSessions.CurrentMerchant.BusinessDBAName.Trim());

        if (Priority.SelectedIndex > 0)
        {
            prms.Add("@Priority", Priority.SelectedItem.Value);
        }

        if (IsFeedBackRequired.Value.Trim() != "" && IsFeedBackRequired.Value == "1")
        {
            prms.Add("@IsFeedBackRequired", IsFeedBackRequired.Value.Trim());
        }

        if (StatusUIDList.Value.Trim() != "")
        {
            prms.Add("@StatusUIDList", StatusUIDList.Value.Trim());
        }

        //If procedure is called for the first time pass a dummy parameter to initial the grid
        if (prms.Count > 0)
        {
            //Save search fields in session variable
            ticket = new SearchParameter();
            FormBinding.BindControlsToObject(ticket, pnlSearch);
            this.SearchParameters = ticket;
        }
        else
        {
            prms.Add("@TicketID", 0);
        }

        //user is passed as a parameter to determine whether the user is an agent or manager
        //User user = UserSessions.CurrentUser;
        //prms.Add("@UserName", user.UserName);

        prms.Add("@PageSize", this.PageSize);
        prms.Add("@CurrentPage", this.CurrentPage);

        prms["@SortOrder"] = (this.SortOrder == string.Empty) ? "TicketID" : this.SortOrder;
        prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        grd.PageSize = this.PageSize;
        grd.PageIndex = this.CurrentPage - 1;

        e.InputParameters[0] = prms;

        lblRecordCount.Text = DataTicket.GetTicketsPagingCount(prms, 0, 0).ToString();
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string url = string.Empty;
        switch (e.CommandName)
        {
            case "ID":
                LinkButton btn = (LinkButton)e.CommandSource;
                if (btn.Text == "0")
                {
                    return;
                }
                else
                {
                    Hashtable prms = new Hashtable();
                    prms.Add("@UID", e.CommandArgument.ToString());
                    Ticket ticket = DataAccess.DataTicketDao.GetTicket(prms);
                    UserSessions.CurrentTicket = ticket;

                    Dictionary<string, string> diParams = new Dictionary<string, string>();
                    diParams.Add("Adding", "false");
                    diParams.Add("PostBackURL", "~/web/SecureTicketForms/frmTicketSearch.aspx");
                    diParams.Add("TicketID", btn.Text.Trim());
                    url = "frmTicketDetail.aspx" + CommonUtility.Util.DictToUrl(diParams, true);

                    Response.Redirect(url);
                }
                break;
        }
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                DataRowView drv = (DataRowView)e.Row.DataItem;

                // handle the ID button
                LinkButton btn = (LinkButton)e.Row.FindControl("lbtnTicketID");
                btn.Text = drv["TicketID"].ToString();
                btn.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TicketUID").ToString();

                // handle the date created field
                Label lbCr = (Label)e.Row.FindControl("lblDateCreated");
                if (drv["DateCreated"] != null && drv["DateCreated"].ToString() != "")
                {
                    DateTime dtTemp = new DateTime();
                    dtTemp = DateTime.Parse(drv["DateCreated"].ToString());
                    //lbCr.Text = CommonUtility.Util.GetFriendlyDateDiff(dtTemp);
                    lbCr.Text = dtTemp.ToString();
                    lbCr.ToolTip = dtTemp.ToString();
                }

                // handle the date modified field
                Label lbMod = (Label)e.Row.FindControl("lblDateModified");
                if (drv["DateModified"] != null && drv["DateModified"].ToString() != "")
                {
                    DateTime dtTemp = new DateTime();
                    dtTemp = DateTime.Parse(drv["DateModified"].ToString());
                    //lbMod.Text = CommonUtility.Util.GetFriendlyDateDiff(dtTemp);
                    lbMod.Text = dtTemp.ToString();
                    lbMod.ToolTip = dtTemp.ToString();
                }

                break;

            case DataControlRowType.Footer:
                break;
            default:
                break;
        }
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedItem.Value);
        this.Search(false);
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.Search(false);
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.Search(false);
    }

    private void FormClear()
    {
        this.SearchParameters = null;
        FormHandler.ClearAllControls(this);

        grd.DataSource = null;
        ListHandler.ListFindItem(cboPageSize, this.PageSize.ToString());
        this.Search(false);

        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
    }

    // note: this could me moved to a global class.
    private int ConvertSortDirectionToSql(SortDirection direction)
    {
        int newSortDirection;
        switch (direction)
        {
            case SortDirection.Descending:
                newSortDirection = 1;
                this.SortDirectionSearch = SortDirection.Descending;
                break;

            default:
                newSortDirection = 0;
                this.SortDirectionSearch = SortDirection.Ascending;
                break;
        }
        return newSortDirection;
    }

    private void DisplaySearch(bool IsSearchOn)
    {
        pnlSearchBox.Visible = IsSearchOn;
        //        StatusID.Visible = !IsSearchOn;
    }

    private void HandleSearchMode()
    {
        if (Request.QueryString["action"] != null)
        {
            string myaction = Request.QueryString["action"].Trim().ToLower();

            switch (myaction)
            {
                case "open":

                    pnlSearchBox.Visible = false;
                    ViewState[SEARCH_MODES] = "open";
                    StatusUIDList.Value = string.Format("{0}", Ticket.TICKET_OPEN);
                    this.SearchParameters = null;
                    litHelp.Text = "These are tickets that you have opened that have yet to be assigned.   Tickets are normally assigned within two hours.";
                    Page.Title = "Open Tickets";

                    this.SearchParameters = null;
                    this.Search(true);
                    break;

                case "requiring":
                    pnlSearchBox.Visible = false;
                    ViewState[SEARCH_MODES] = "requiring";
                    StatusUIDList.Value = string.Format("{0},{1},{2}", Ticket.TICKET_OPEN, Ticket.TICKET_ASSIGNED, Ticket.TICKET_PENDING);
                    IsFeedBackRequired.Value = "1";
                    litHelp.Text = "This applies to tickets that you have opened that we have a follow up question for you about.  Until we receive an answer to the follow up question we will not be able to supply you with an answer to the initial question.";

                    this.SearchParameters = null;
                    this.Search(true);
                    Page.Title = "Tickets Requiring Attention";
                    break;

                case "inprogress":
                    pnlSearchBox.Visible = false;
                    ViewState[SEARCH_MODES] = "inprogress";
                    StatusUIDList.Value = string.Format("{0},{1}", Ticket.TICKET_ASSIGNED, Ticket.TICKET_PENDING);
                    litHelp.Text = "This means the ticket you have submitted has been assigned to somebody who is researching the answer.";
                    
                    this.SearchParameters = null;
                    this.Search(true);
                    Page.Title = "Tickets In Progress";

                    break;

                case "closed":
                    pnlSearchBox.Visible = false;
                    ViewState[SEARCH_MODES] = "closed";
                    StatusUIDList.Value = Ticket.TICKET_CLOSE;
                    litHelp.Text = "This is where you can look up previous tickets that you have submitted that we have provided answers to.";
                    
                    this.SearchParameters = null;
                    this.Search(true);
                    Page.Title = "Closed Tickets";
                    break;

                case "search":
                    // default to search
                    this.FormClear();
                    ViewState[SEARCH_MODES] = "search";
                    litHelp.Text = "This is where you can find all the tickets that you have ever created, whether they are currently Open, Requiring Attention, In Progress or Closed.";
                    this.DisplaySearch(true);
                    Page.Title = "Search Tickets";
                    break;

                default:

                    break;
            }
        }

    }

    protected void btnSearch_Click1(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        grd.PageIndex = this.CurrentPage - 1;
        this.SortOrder = string.Empty;
        this.IsKeywordSearch = false;
        this.SearchParameters = null;
        this.Search(false);
    }

    protected void btnClear_Click1(object sender, EventArgs e)
    {
        this.FormClear();
    }
}


