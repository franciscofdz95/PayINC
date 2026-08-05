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
using PaymentXP.Facade;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using Infragistics.WebUI.WebDataInput;
using System.Collections.Generic;
using System.Linq;

public partial class ucontrol_wucTicket : System.Web.UI.UserControl
{
    public bool AlertEnable
    {
        get
        {
            if (ViewState["AlertEnable"] == null)
            {
                return false;
            }
            else
            {
                return Convert.ToBoolean(ViewState["AlertEnable"]);
            }
        }
        set { ViewState["AlertEnable"] = value; }
    }

    public bool EditMode
    {
        get
        {
            if (ViewState["EditMode"] == null)
            {
                return false;
            }
            else
            {
                return Convert.ToBoolean(ViewState["EditMode"]);
            }
        }
        set { ViewState["EditMode"] = value; }

    }

    public bool Adding
    {
        get
        {
            if (ViewState["Adding"] != null)
            {
                return Convert.ToBoolean(ViewState["Adding"]);
            }
            else
            {
                return true;
            }
        }
        set { ViewState["Adding"] = Convert.ToBoolean(value); }
    }

    public string UID
    {
        get { return Convert.ToString(ViewState["UID"]); }
        set { ViewState["UID"] = Convert.ToString(value); }
    }

    public Label ErrorDisplay
    {
        get { return lblError; }
    }

    public Panel DetailPanel
    {
        get { return pnlDetail; }
    }

    public Panel NavigationPanel
    {
        get { return null; }
    }

    override protected void OnInit(EventArgs e)
    {
        base.OnInit(e);
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        this.always_init();

        if (!IsPostBack)
        {
            this.initialize();

            //load agent alerts
            AgentAlerts objAlerts = null;

            if(UserSessions.CurrentMerchant.AgentAlerts == null)
                UserSessions.CurrentMerchant.AgentAlerts = DataAccess.DataAgentDao.LoadAgentAlerts(UserSessions.CurrentMerchant.AgentID);

            if (UserSessions.CurrentMerchant.AgentAlerts.TryGetValue(Alerts.MerchantTickets.GetHashCode(), out objAlerts) && objAlerts.Checked)
            {
                AlertEnable = true;
            }
        }

        pnlClosed.Visible = false;

        if (this.Adding == false)
        {
            if (UserSessions.CurrentTicket != null && UserSessions.CurrentTicket.StatusID.ToUpper().Trim() == Ticket.TICKET_CLOSE)
            {
                pnlClosed.Visible = true;

                Description.ReadOnly = true;
                btnAddNotes.Enabled = false;
                btnClear.Enabled = false;
            }
            else
            {
                pnlClosed.Visible = false;

                Description.ReadOnly = false;
                btnAddNotes.Enabled = true;
                btnClear.Enabled = true;
            }
        }
    }

    protected void always_init()
    {

        btnAddNotes.Attributes.Add("onClick", "Check('" + Description.ClientID + "')");


        if (CommonUtility.Util.if_s(Request.QueryString["adding"]).ToLower() == "true")
        {
            this.Adding = true;
            litTitle.Text = "Create New Ticket";

            //btnSave.Text = "Submit";
        }
        else
        {
            this.Adding = false;
            litTitle.Text = "Edit Ticket";
            //btnSave.Text = "Save";
        }

        lblError.Text = "";

        //Set Security on the page
        FormHandler.SetSecurity(this.Page);

        if (UserSessions.CurrentUser == null)
        {
            Response.Redirect("~/frmLogin.aspx");
        }
    }

    protected void initialize()
    {
        FillDropDown();

        lblEmailText.Text = UserSessions.CurrentUser.Email;

        if (CommonUtility.Util.if_s(Request.QueryString["TicketID"]) != "")
        {
            Hashtable ht = new Hashtable();
            ht.Add("@TicketID", Request.QueryString["TicketID"]);

            ht.Add("@TicketSource", "m");
            Ticket t = DataAccess.DataTicketDao.GetTicket(ht);

            if (t != null)
            {
                UserSessions.CurrentTicket = t;
            }
        }

        //set Adding flag
        if (this.Adding)
        {
            this.FormNew();
            this.pnlAuxInfo.Visible = false;
        }
        else
        {
            DataTicket objDTicket = new DataTicket();
            bool Validation = objDTicket.GMATicketValidationCheck(UserSessions.CurrentUser, UserSessions.CurrentTicket);
            if (!Validation)
            {
                HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
            }




            //PaymentXP.DataObjects.DataMerchantApp ObjDataMerchantApp = new DataMerchantApp();
            //List<int> AdditionalofficeAccess = ObjDataMerchantApp.GetMerchantOfficeAccess(UserSessions.CurrentTicket.ZID);
            //List<CommonUtility.Util.Offices> MerchantOfficeSearch = new List<CommonUtility.Util.Offices>();
            //foreach (int loop in AdditionalofficeAccess)
            //{
            //    MerchantOfficeSearch.Add((CommonUtility.Util.Offices)loop);

            //}
            //if ((!UserSessions.CurrentUser.Office.Equals(CommonUtility.Util.Offices.LosAngeles) &&
            //    (((CommonUtility.Util.Offices)UserSessions.CurrentTicket.OfficeID).Equals(CommonUtility.Util.Offices.LosAngeles)))

            //       && (MerchantOfficeSearch.Find(x => x.Equals(UserSessions.CurrentUser.Office)) == 0)

            //    )
            //{
            //    HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");

            //}



            
            this.UID = (UserSessions.CurrentTicket == null) ? string.Empty : UserSessions.CurrentTicket.TicketUID;
            if (!string.IsNullOrEmpty(this.UID))
            {
                this.FormShow(this.UID);
            }


        }
    }

    protected void btnAddNotes_Click(object sender, EventArgs e)
    {
        if (this.AddNotes())
        {
            Ticket ticket = UserSessions.CurrentTicket;

            if (ticket.TicketClone == null)
                ticket.CloneTicket();

            Description.Text = string.Empty;
            this.LoadNotes();
        
            FormHandler.LogTicketFormChanges(string.Empty, ticket.TicketUID, ticket.TicketID, ticket.TicketClone, ticket, "Notes Added");

        }
        else
        {
            WucMessage1.AddMessageError("Please enter notes.");
        }
    }

    protected void btnClearNotes_Click(object sender, EventArgs e)
    {
        Description.Text = string.Empty;
    }

    protected void grdTicketNotes_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdTicketNotes.PageIndex = e.NewPageIndex;
        this.BindNotes();
    }

    protected void grdTicketNotes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                TicketNotes tn = (TicketNotes)e.Row.DataItem;

                DateTime dtTemp = DateTime.Parse(tn.DateCreated.ToString());
                ((Label)e.Row.FindControl("labDateCreated")).Text = dtTemp.ToString(); //CommonUtility.Util.GetFriendlyDateDiff(dtTemp);
                ((Label)e.Row.FindControl("labDateCreated")).ToolTip = dtTemp.ToString();
                ((Literal)e.Row.FindControl("litBody")).Text = tn.Description;

                Panel p = (Panel)e.Row.FindControl("pnlBlock");

                p.CssClass = "ticketitem";

                if (tn.IsInternal == false)
                {
                    // external ticket
                    p.CssClass = "ticketitem external";
                    ((Literal)e.Row.FindControl("litUserCreated")).Text = tn.UserCreated;
                }
                else
                {
                    p.CssClass = "ticketitem";

                    if (UserSessions.CurrentPrivateLabel != null)
                    {
                        ((Literal)e.Row.FindControl("litUserCreated")).Text = UserSessions.CurrentPrivateLabel.PLCompanyName;
                    }
                    else
                    {
                        ((Literal)e.Row.FindControl("litUserCreated")).Text = "Paysafe";
                    }
                }

                ((Label)e.Row.FindControl("lblFeedBackRequired")).Visible = tn.IsFeedBackRequired;


                break;

            default:
                break;
        }
    }

    public void FormNew()
    {
        this.FormClear();
        this.Adding = true;
        this.EditMode = true;
        FormHandler.SetControlEditMode(pnlDetail, this.EditMode);
        this.ToggleButtons();
        FillDropDown();
        //StatusID.Enabled = false;
        //btnAgentSelect.Enabled = true;

        //btnCancel.Enabled = false;

        btnAddNotes.Enabled = false;
        btnClear.Enabled = false;
        Description.Enabled = false;
        grdTicketNotes.DataSourceID = "";
        grdTicketNotes.DataBind();
        //Merch.Enabled = false;
        //if (StatusID != null)
        //{
        //    ListHandler.ListFindItem(StatusID, Ticket.TICKET_OPEN); // open status
        //}

        pnlAuxInfo.Visible = false;

        pnlTN.Visible = false;
        pnlSH.Visible = false;



        //Panel p = (Panel)pnlDetail.FindControl("pnlStatus");
        //p.Visible = false;

    }

    public void FormShow(string UID)
    {

        btnSubmit.Visible = false;
        this.EditMode = true;

        DataTicket data = DataAccess.DataTicketDao;
        Ticket ticket = new Ticket();
        Hashtable prms = new Hashtable();
        prms.Add("@UID", UID);
        ticket = data.GetTicket(prms, true);

        pnlAuxInfo.Visible = true;
        pnlTN.Visible = true;
        pnlSH.Visible = true;

        FormBinding.BindObjectToControls(ticket, pnlDetail);
        FormHandler.SetControlEditMode(pnlDetail, this.EditMode);


        if (CommonUtility.Util.if_i(ticket.DepartmentID, 0) > 0)
        {
            // the categories are dynamic, so we have to manually handle them.

            // load categories
            this.DepartmentID_SelectedIndexChanged(DepartmentID, null);

            if (CommonUtility.Util.if_i(ticket.ParentID, 0) > 0)
            {
                if (ParentID.Items.FindByValue(ticket.ParentID.ToString()) != null)
                {
                    ParentID.SelectedValue = ticket.ParentID;
                    this.ParentID_SelectedIndexChanged(ParentID, null);

                    if (CommonUtility.Util.if_i(ticket.CategoryID, 0) > 0)
                    {
                        if (CategoryID.Items.FindByValue(ticket.CategoryID.ToString()) != null)
                        {
                            CategoryID.SelectedValue = ticket.CategoryID;
                            this.CategoryID_SelectedIndexChanged(CategoryID, null);
                        }
                    }
                }
            }
        }


        //this.Solution.ReadOnly = true;

        //btnAgentSelect.Enabled = this.EditMode;

        Description.Enabled = this.EditMode;

        UserSessions.CurrentTicket = ticket;
        lblError.Text = string.Empty;
        BindNotes();

        if (this.Adding == false)
        {
            //edit
            LoadStatusHistory();

            //Panel p = (Panel)pnlDetail.FindControl("pnlStatus");
            //p.Visible = true;

        }
        else
        {
            //add
            //Panel p = (Panel)pnlDetail.FindControl("pnlStatus");
            //p.Visible = false;
        }

        //if (string.IsNullOrEmpty(BusinessDBAName.Text) || UserSessions.CurrentUser.IsAgent)
        //{
        //    Merch.Enabled = false;
        //}
        //else
        //{
        //    Merch.Enabled = true;
        //}

        pnlSolution.Visible = (Solution.Text.Trim() == "") ? false : true;

        // on edit mode, we want to lock these down:


        Priority.Enabled = false;
        Problem.Enabled = false;
        DepartmentID.Enabled = false;
        ParentID.Enabled = false;
        CategoryID.Enabled = false;
    }

    protected void DepartmentID_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)sender;

        if (ddl.SelectedValue != "-1" && ddl.SelectedValue != "")
        {
            int department_id = Convert.ToInt32(ddl.SelectedValue);
            LookupTableHandler.LoadCategories(ParentID, false, department_id);

            pnlCategory.Visible = true;           

        }
        else
        {
            pnlCategory.Visible = false;
        }

        ParentID.SelectedValue = "-1";
    }

    protected void ParentID_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)sender;

        if (ddl.SelectedValue != "-1" && ddl.SelectedValue != "")
        {
            int category_id = Convert.ToInt32(ddl.SelectedValue);
            LookupTableHandler.LoadSubCategories(CategoryID, false, Convert.ToInt32(DepartmentID.SelectedValue), category_id);
            pnlSubCategory.Visible = true;
        }
        else
        {
            pnlSubCategory.Visible = false;
        }

        CategoryID.SelectedValue = "-1";
        lbCategoryDescription.Text = "";
    }

    protected void CategoryID_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)sender;

        Hashtable htParams = new Hashtable();
        int category_id = CommonUtility.Util.if_i(ddl.SelectedValue, 0);
        if (category_id > 0)
        {
            htParams.Add("@CategoryID", category_id.ToString());
            DataTicketCategories data = DataAccess.DataTicketCategoriesDao;

            IList<TicketCategories> list = data.GetTicketCategories(htParams);

            if (list.Count > 0)
            {
                lbCategoryDescription.Text = list[0].CategoryDescription;
            }
        }
        else
        {
            lbCategoryDescription.Text = "";
        }

    }

    private void LoadStatusHistory()
    {
        LookupTableHandler.LoadTicketStatusHistory(statusHistory, UserSessions.CurrentTicket.StatusHistory);
        statusHistory.Enabled = true;


    }

    public void FormClear()
    {

        FormHandler.ClearAllControls(pnlDetail);
    }

    public void FormCancel()
    {
        this.EditMode = false;
        FormShow(this.UID);
        this.Adding = false;
        this.ToggleButtons();
    }

    private void FormClose()
    {
        string url = string.Empty;

        if (Request.QueryString["PostBackURL"] != null)
            url = Convert.ToString(Request.QueryString["PostBackURL"]);

        if (!url.Equals(string.Empty))
        {
            Response.Redirect(url);
        }

    }

    public bool FormSave()
    {
        //bool send = true;
        string sendTo = string.Empty;
        string userId = string.Empty;

        string ticketText = string.Empty;

        if (!this.FormDataCheck())
        {
            return false;
        }

        try
        {
            Ticket ticket = null;
            string OrigStatusID = string.Empty;

            if (this.Adding)
            {
                ticket = new Ticket();
            }
            else
            {
                ticket = (Ticket)UserSessions.CurrentTicket;
                OrigStatusID = ticket.StatusID;
                ticket.CloneTicket();
            }

            FormBinding.BindControlsToObject(ticket, pnlDetail);
            ticket.CategoryID = CategoryID.SelectedValue;
            ticket.ParentID = ParentID.SelectedValue;
  
            DataTicket data = DataAccess.DataTicketDao;
            User user = UserSessions.CurrentUser;
            ticket.UserModified = user.UserName;
            string body = string.Empty;

            int rows = 0;
            if (!this.Adding)
            {
                // EDITING
                // MERCHANTS CANT CLOSE TICKETS.

                rows = data.UpdateTicket(ticket);

                userId = ticket.UserID;

                FormHandler.LogTicketFormChanges(string.Empty, ticket.TicketUID, ticket.TicketID, ticket.TicketClone, ticket, string.Empty);

                if (this.AddNotes())
                {
                    Description.Text = string.Empty;
                    FormHandler.LogTicketFormChanges(string.Empty, ticket.TicketUID, ticket.TicketID, ticket.TicketClone, ticket, "Notes Added");
                }

                UserSessions.CurrentTicket = ticket;

            }
            else
            {
                // ADD NEW
                ticket.TicketSource = "m"; // "m" for merchant portal.
                ticket.DateCreated = DateTime.Now;

                ticket.UserCreated = user.UserName;
                ticket.UserCreatedUserUID = user.UID;

                ticket.StatusID = Ticket.TICKET_OPEN;
                ticket.Status = "Open"; // we hardcode this just for display purposes. the statusid = set to ticket_open;

                ticket.MerchantAppUID = UserSessions.CurrentMerchant.MerchantAppUID.ToUpper();

                ticket.AgentUID = string.IsNullOrEmpty(UserSessions.CurrentMerchant.AgentUID) ? null : UserSessions.CurrentMerchant.AgentUID;

                ticket.ParentID = ParentID.SelectedItem.Value;                

                ticket.DepartmentID = DepartmentID.SelectedItem.Value;
                ticket.Department = DepartmentID.SelectedItem.Text;

                ticket.CategoryID = CategoryID.SelectedItem.Value;
                ticket.Category = CategoryID.SelectedItem.Text;

                ticket.Problem = Problem.Text;

                if (!string.IsNullOrEmpty(UserSessions.PrivateLabelUID))
                {
                    ticket.PrivateLabelUID = UserSessions.PrivateLabelUID;
                }

                // check GMA merchant
                if (UserSessions.CurrentMerchant.Office == CommonUtility.Util.Offices.LosAngeles)
                {
                    ticket.OfficeID = CommonUtility.Util.Offices.LosAngeles.GetHashCode();
                }
                else
                {
                    ticket.OfficeID = CommonUtility.Util.Offices.Irvine.GetHashCode();
                }

                data.InsertTicket(ticket);

                if (ticket.TicketUID != "-1")
                {
                    // new ticket succesfully saved.

                    UserSessions.CurrentTicket = ticket;
                    this.UID = ticket.TicketUID;

                    // send email to both parties.
                    PaymentXP.Facade.TicketNotification.NewTicketCreated(ticket.TicketUID, AlertEnable);

                    WucMessage1.AddMessageStatus("Your ticket has been received, and you should have a response within 24 to 48 hours");
                    
                    Dictionary<string, string> diParams = new Dictionary<string, string>();
                    diParams.Add("adding", "false");
                    diParams.Add("TicketID", ticket.TicketID.PadLeft(6, '0'));
                    string redir = WebUtil.GetMyUrl(diParams, true);

                    // add to merchant notes.
                    this.AddMerchantNotes();

                    Response.Redirect(redir);

                }
            }



            ToggleButtons();
            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    public bool FormDataCheck()
    {

        lblError.Text = "";


        if (DepartmentID.SelectedIndex == 0)
        {
           WucMessage1.AddMessageError("Please select a department.");
        }

        if (ParentID.SelectedIndex == 0)
        {
             WucMessage1.AddMessageError("Please select a category.");
        }

        if (CategoryID.SelectedIndex == 0)
        {
             WucMessage1.AddMessageError("Please select a sub-category.");
        }

        if (Priority.SelectedValue == "")
        {
             WucMessage1.AddMessageError("Priority Required");
        }
        else if (Problem.Text.Trim() == "")
        {
             WucMessage1.AddMessageError("Problem Required");
        }


        return ( WucMessage1.ErrorCount() == 0) ? true : false;

    }

    private bool AgentHasValidEmail(string AgentUID)
    {
        bool ret = false;
        DataAgent da = DataAccess.DataAgentDao;

        Agent objA = da.GetAgent(AgentUID);
        if (objA != null)
        {
            if (CommonUtility.Util.IsValidEmail(objA.NotificationEmails) || CommonUtility.Util.IsValidEmail(objA.Email))
            {
                ret = true;
            }
        }

        return ret;
    }

    public bool AddNotes()
    {
        if (Description.Text.Trim() == string.Empty)
        {
            return false;
        }

        try
        {
            TicketNotes notes = new TicketNotes();
            DataTicketNotes data = DataAccess.DataTicketNotesDao;

            notes.DateCreated = DateTime.Now;
            notes.Description = Description.Text.Trim();

            User user = UserSessions.CurrentUser;
            notes.UserCreated = user.UserName;

            notes.TicketID = UserSessions.CurrentTicket.TicketID;

            notes.IsInternal = UserSessions.CurrentUser.IsInternal;
            notes.ViewMerchant = true;

            data.InsertTicketNotes(notes);

            // always turn this flag false.
            DataTicket dataT = DataAccess.DataTicketDao;
            dataT.UpdateTicket_IsFeedBackRequired(UserSessions.CurrentTicket.TicketUID, false);


            UserSessions.CurrentTicket.IsLastNoteInternal = (UserSessions.CurrentUser.IsInternal) ? "1" : "0";

            PaymentXP.Facade.TicketNotification.TicketNoteCreated(UserSessions.CurrentTicket.TicketUID, Description.Text.Trim(), AlertEnable, true, false);

            this.AddMerchantNotes();

            return true;
        }
        catch (Exception exc)
        {
            throw exc;
        }
    }

    private void AddMerchantNotes()
    {

        string subject = string.Empty;

        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.MerchantAppUID))
        {
            if (this.Adding)
            {
                subject = string.Format("Department: {0}\nCategory: {1}\nSubcategory: {2}\nProblem"
                , DepartmentID.SelectedItem.Text.ToString()
                , ParentID.SelectedItem.Text.Trim()
                , CategoryID.SelectedItem.Text.Trim()
                );

                PaymentXP.Facade.TicketNotification.AddMerchantNoteProblem(
                    UserSessions.CurrentTicket.TicketID
                    , UserSessions.CurrentMerchant.MerchantAppUID
                    , UserSessions.CurrentUser.UserName
                    , Problem.Text.Trim()
                    , subject
                    );
            }
            else
            {
                subject = string.Format("Department: {0}\nCategory: {1}\nSubcategory: {2}\nNote"
                , DepartmentID.SelectedItem.Text.ToString()
                , ParentID.SelectedItem.Text.Trim()
                , CategoryID.SelectedItem.Text.Trim()
                );

                PaymentXP.Facade.TicketNotification.AddMerchantNoteNote(
                    UserSessions.CurrentTicket.TicketID
                    , UserSessions.CurrentMerchant.MerchantAppUID
                    , UserSessions.CurrentUser.UserName
                    , UserSessions.CurrentUser.UserName + ": " + Description.Text.Trim()   
                    , subject
                    );
            }
        }
    }

    private void LoadNotes()
    {
        DataTicketNotes data = DataAccess.DataTicketNotesDao;
        //DataSet ds = data.GetTicketNotes(null, UserSessions.CurrentTicket.TicketID, null, true);
        //grdTicketNotes.DataSource = ds;

        // we pass the params as a hash so that we can pull the notes as a List<> object.
        Hashtable htParms = new Hashtable();
        htParms.Add("@UID", null);
        htParms.Add("@TicketID", UserSessions.CurrentTicket.TicketID);
        htParms.Add("@TicketNoteID", null);
        htParms.Add("@SortDirection", false);

        // we want to htmlencode the user input first before displaying on screen.
        IList<TicketNotes> li = data.GetTicketNotes(htParms);
        li = li.Where(x => x.ViewMerchant.Equals(true)).ToList();
        foreach (TicketNotes tn in li)
        {
            tn.Description = HttpUtility.HtmlDecode(tn.Description);
        }

        grdTicketNotes.DataSource = li;
        grdTicketNotes.DataBind();
    }

    private void BindNotes()
    {
        IList<TicketNotes> li = UserSessions.CurrentTicket.TicketNotes.Where(x => x.ViewMerchant.Equals(true)).ToList();
        grdTicketNotes.DataSource = li;
        grdTicketNotes.DataBind();
    }

    public void ToggleButtons()
    {
        //btnEdit.Enabled = !btnEdit.Enabled;
        ////btnAdd.Enabled = !btnAdd.Enabled;
        //btnSave.Enabled = !btnSave.Enabled;
        //btnRefresh.Enabled = !btnRefresh.Enabled;
        //btnCancel.Enabled = !btnCancel.Enabled;


    }

    private void FillDropDown()
    {


        LookupTableHandler.LoadMerchantTicketDepartments(DepartmentID, false);
        DepartmentID.Enabled = true;

    }

    protected void lbReopen_Click(object sender, EventArgs e)
    {
        Ticket t = UserSessions.CurrentTicket;

        if (t.TicketClone == null)
            t.CloneTicket();

        // get status of last ticket.

        DataTicket dataT = DataAccess.DataTicketDao;

        List<string> li = dataT.GetTicketStatusHistory_LatestNotClosed(Convert.ToInt32(t.TicketID));

        if (li.Count == 2)
        {
            t.StatusID = li[0];
            t.UserID = li[1];
        }
        else
        {
            t.StatusID = Ticket.TICKET_OPEN;

            // set the UserID to nothing.
            t.UserID = null;
        }

        // set who modified it.
        t.UserModified = UserSessions.CurrentUser.UserName;

        // hide this panel.
        pnlClosed.Visible = false;

        // save it.
        dataT.UpdateTicket(t);

        FormHandler.LogTicketFormChanges(string.Empty, t.TicketUID, t.TicketID, t.TicketClone, t, string.Empty);

        // send notification emails to departmenthead saying that ticket has been reopened.
        PaymentXP.Facade.TicketNotification.TicketReOpened(t.TicketUID, AlertEnable);

        // might not me necessary because its by reference.
        UserSessions.CurrentTicket = t;

        // add current solution to notes.
        DataTicketNotes dataTN = DataAccess.DataTicketNotesDao;
        TicketNotes notes = new TicketNotes();
        notes.DateCreated = DateTime.Now;
        notes.Description = "PREVIOUS SOLUTION: " + t.Solution;
        notes.UserCreated = UserSessions.CurrentUser.UserName;
        notes.TicketID = UserSessions.CurrentTicket.TicketID;
        notes.IsInternal = UserSessions.CurrentUser.IsInternal;
        notes.IsFeedBackRequired = false;
        dataTN.InsertTicketNotes(notes);

        FormShow(t.TicketUID);

        Description.ReadOnly = false;
        btnAddNotes.Enabled = true;
        btnClear.Enabled = true;

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (this.FormSave())
        {
            // note: form save redirect on successful save.

            this.Adding = false;
            this.EditMode = true;
            this.FormShow(this.UID);
        }
    }

}


