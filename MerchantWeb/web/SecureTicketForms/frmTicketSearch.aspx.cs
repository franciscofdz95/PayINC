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


public partial class web_SecureTicketForms_frmTicketSearch : frmBaseSearch
{


    // the key used in the viewstate to get our search modes.
    private static string SEARCH_MODES = "search_modes";

    // key used
    //private static string STATUS_UID_LIST = "status_uid_list";

    //private static string IS_LAST_NOTE_INTERNAL = "is_last_note_internal";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (UserSessions.CurrentUser != null && UserSessions.CurrentUser.IsAgent == true)
        {
            // agents cannot edit/view merchant tickets
            Response.Redirect("~/frmNoAccess.aspx");
        }


        this.Master.SetTopMenu = Enums.eTopMenu.Contact;

        if (!IsPostBack)
        {
            this.initialize();
            this.CurrentPage = 1;
            this.HandleSearchMode();
        }

        string myaction = CommonUtility.Util.if_s(Request.QueryString["action"]).ToLower();
        switch (myaction)
        {
            case "open":
                this.Master.SetSideMenu = "Open Tickets";
                break;

            //case "requiring":
            //    this.Master.SetSideMenu = "Requiring Attention";
            //    break;

            case "inprogress":
                this.Master.SetSideMenu = "In Progress";
                break;

            case "closed":
                this.Master.SetSideMenu = "Closed Tickets";
                break;

            case "search":
                this.Master.SetSideMenu = "Search Tickets";
                break;
        }
    }

    private void initialize()
    {
        //Apply security settings
        FormHandler.SetSecurity(this.Page);

        // on default, we always query for open tickets.
        //StatusID.Value = Ticket.TICKET_OPEN;

        //load all dropdownlists

        DropDownList ddlTest = new DropDownList();
        //LookupTableHandler.LoadSubAgents(ddlTest, true, UserSessions.CurrentAgent.AgentID);

        //foreach (ListItem li in ddlTest.Items)
        //{
        //    AgentAgentID.Items.Add(new ListItem(li.Text, li.Value.Split(new char[] { '|' })[0]));
        //}

        LookupTableHandler.MerchantAppStatus(StatusID, false, "Ticket");

        //LookupTableHandler.MerchantAppStatus(ddlStatusID, true, "Ticket");
        //LookupTableHandler.LoadCategories(CategoryID, true);
        //LookupTableHandler.LoadDepartments(DepartmentID, true);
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
        //Added by Amit for PXP-4616
        if (!pnlSearch.Visible)
        {
            if (Request.QueryString["action"] != null)
            {
                string myaction = Request.QueryString["action"].Trim().ToLower();
                switch (myaction)
                {
                    case "open":
                        StatusUIDList.Value = string.Format("{0}", Ticket.TICKET_OPEN);
                        break;

                    case "inprogress":
                        StatusUIDList.Value = string.Format("{0},{1}", Ticket.TICKET_ASSIGNED, Ticket.TICKET_PENDING);
                        break;

                    case "closed":
                        StatusUIDList.Value = Ticket.TICKET_CLOSE;
                        break;

                    default:
                        break;
                }
            }
            StatusID.SelectedValue = "-1";
        }
        //End added for PXP-4616
        grd.DataBind();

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
        prms.Add("@TicketSource", "m");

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
        grd.DataBind();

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
                    litH1.Text = "Open Tickets";
                    Literal1.Text = "These are tickets that you have opened that have yet to be assigned.   Tickets are normally assigned within two hours.";
                    //this.Master.SetSid
                    this.Search(true);
                    break;

                //case "requiring":
                //    pnlSearchBox.Visible = false;
                //    ViewState[SEARCH_MODES] = "requiring";
                //    StatusUIDList.Value = string.Format("{0},{1},{2}", Ticket.TICKET_OPEN, Ticket.TICKET_ASSIGNED, Ticket.TICKET_PENDING);
                //    IsFeedBackRequired.Value = "1";
                //    this.Search(true);
                //    litH1.Text = "Tickets Requiring Attention";
                //    Literal1.Text = "This applies to tickets that you have opened that we have a follow up question for you about.  Until we receive an answer to the follow up question we will not be able to supply you with an answer to the initial question.";
                //    break;

                case "inprogress":
                    pnlSearchBox.Visible = false;
                    ViewState[SEARCH_MODES] = "inprogress";
                    StatusUIDList.Value = string.Format("{0},{1}", Ticket.TICKET_ASSIGNED, Ticket.TICKET_PENDING);
                    this.Search(true);
                    litH1.Text = "Tickets In Progress";
                    Literal1.Text = "This means the ticket you have submitted has been assigned to somebody who is researching the answer.";
                    break;

                case "closed":
                    pnlSearchBox.Visible = false;
                    ViewState[SEARCH_MODES] = "closed";
                    StatusUIDList.Value = Ticket.TICKET_CLOSE;
                    this.Search(true);
                    litH1.Text = "Closed Tickets";
                    Literal1.Text = "This is where you can look up previous tickets that you have submitted that we have provided answers to.";
                    break;

                case "search":
                    // default to search
                    this.FormClear();
                    ViewState[SEARCH_MODES] = "search";
                    this.DisplaySearch(true);
                    litH1.Text = "Search Tickets";
                    Literal1.Text = "This is where you can find all the tickets that you have ever created, whether they are currently Open, Requiring Attention, In Progress or Closed.";
                    break;

                default:

                    break;
            }

            this.Title = litH1.Text;

        }

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.CurrentPage = 1;        
        this.SortOrder = string.Empty;
        this.SearchParameters = null;
        this.Search(false);
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }
}

