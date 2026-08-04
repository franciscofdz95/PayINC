using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Net;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Text.RegularExpressions;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using System.Collections.Generic;
using PaymentXP.DataObjects;
using Meritus.AccountUpdater.Services;
using Meritus.AccountUpdater;

public partial class frmCustomers : frmBaseSearch
{

    public string PostBackURL
    {
        get
        {
            if (ViewState["PostBackURL"] == null)
                return string.Empty;
            else
                return ViewState["PostBackURL"].ToString();
        }
        set { ViewState["PostBackURL"] = value; }

    }

    public string DataSourceSelectMethod
    {
        get { return odsTransactions.SelectMethod; }
        set { odsTransactions.SelectMethod = value; }
    }

    public string DataSourceSelectCountMethod
    {
        get { return odsTransactions.SelectCountMethod; }
        set { odsTransactions.SelectCountMethod = value; }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        Customers1.event_editmode += Customers1_event_editmode;
        Customers1.event_formsave += Customers1_event_formsave;
        Customers1.event_customerdeleted += Customers1_event_customerdeleted;

        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        this.DataSourceSelectCountMethod = "GetCustomersPagingRowCount";
        this.DataSourceSelectMethod = "GetCustomersPaging";



        if (!this.IsPostBack)
        {

            Customers1.EditMode = false;
            FormHandler.SetControlEditMode(Customers1, false);

            if (Request["x"] != null && Request["x"].ToString() == "0")
            {
                if (CommonUtility.Util.IsValidInt32(CommonUtility.Util.if_s(Request.QueryString["TransID"]))
                    &&
                        (
                        CommonUtility.Util.if_s(Request.QueryString["CCACH"]).ToLower() == "cc"
                        ||
                        CommonUtility.Util.if_s(Request.QueryString["CCACH"]).ToLower() == "ach"
                        )
                    )
                {
                    // a transaction id was passed in, that means we want to pull customer information
                    // from that transaction and prepopulate it in the fields.

                    // save these for later processing. we dont want to reply on the URL for these values after postback.
                    Customers1.UrlTransID = Request.QueryString["TransID"];
                    Customers1.UrlCCACH = Request.QueryString["CCACH"].ToLower();

                    // first, we gotta verify that it's a transaction id that the merchant owns.
                    this.PopulateCustomerByTransID(Convert.ToInt32(Request.QueryString["TransID"]), Request.QueryString["CCACH"].ToLower());

                    // if we're here, that means its a new customer, so we disable "Add Transaction" Button.
                    Customers1.ButtonAddTrans.Enabled = false;

                }
                else if (CommonUtility.Util.IsValidInt32(CommonUtility.Util.if_s(Request.QueryString["RecurID"]))
                    &&
                        (
                        CommonUtility.Util.if_s(Request.QueryString["CCACH"]).ToLower() == "cc"
                        ||
                        CommonUtility.Util.if_s(Request.QueryString["CCACH"]).ToLower() == "ach"
                        )
                )
                {
                    // a recur id was passed in, that means we want to pull customer information
                    // from that recurring rule and prepopulate it in the fields.

                    // save these for later processing. we dont want to reply on the URL for these values after postback.
                    Customers1.UrlRecurID = Request.QueryString["RecurID"];
                    Customers1.UrlCCACH = Request.QueryString["CCACH"].ToLower();

                    // first, we gotta verify that it's a recurring id that the merchant owns.
                    this.PopulateCustomerByRecurID(Convert.ToInt32(Request.QueryString["RecurID"]), Request.QueryString["CCACH"].ToLower());

                    // if we're here, that means its a new customer, so we disable "Add Transaction" Button.
                    Customers1.ButtonAddTrans.Enabled = false;

                }
                else
                {
                    this.Search(true);
                }

            }
            else if (CommonUtility.Util.if_s(Request.QueryString["CustomerID"]) != "")
            {
                // set search params for that customerid
                txtCustomerID.Text = Request.QueryString["CustomerID"];
                CustomerIDOperator.SelectedValue = "EQUAL";
                this.Search(false);

                // pull form for that customerid
                Hashtable prms2 = new Hashtable();
                prms2.Add("@CustomerID", Request.QueryString["CustomerID"]);
                prms2.Add("@MerchantID", UserSessions.CurrentMerchant.ID.ToString());
                MerchantFacade facade = new MerchantFacade();
                Customer c = this.GetCustomerWrapper(prms2);

                if (c != null && !c.IsDeleted)
                {

                    this.FormShow(c.UID);
                }
                else
                {
                    WucMessage1.AddMessageError("Customer does not exists or has been deleted.");
                }
            }
            else
            {
                this.Search(true);
            }


        }

        if (Request["x"] != null && Request["x"].ToString() == "1")
        {
            // manage customers in customers
            this.Master.SetActiveMenu(WebEnums.eMenu.CV_ManageCustomer);
        }
        else
        {
            this.Master.SetActiveMenu(WebEnums.eMenu.CV_ManageCustomer);

            // add customer in ixp
            this.Master.SetActiveMenu(WebEnums.eMenu.IXP_AddNewCustomer);

        }

        this.Master.pnlMenu.Enabled = true;
    }

    protected void Customers1_event_customerdeleted(bool DeleteResult, string customer_id)
    {
        if (DeleteResult)
        {
            WucMessage1.AddMessageStatus(string.Format("CustomerID={0} has been Deleted", customer_id));
        }
    }

    protected void Customers1_event_formsave(bool SaveResult, string customer_id)
    {
        grd.Enabled = SaveResult;

        if (Customers1.errorlist != null && Customers1.errorlist.Count > 0)
        {
            if (SaveResult)
            {
                foreach (string str in Customers1.errorlist)
                    WucMessage1.AddMessageSuccess(str);
            }
            else
            {
                foreach (string str in Customers1.errorlist)
                    WucMessage1.AddMessageError(str);
            }

            Customers1.errorlist.Clear();
        }
    }

    protected void Customers1_event_editmode(bool IsEditing)
    {
        pnlGrid.Enabled = !IsEditing;
        btnViewReport.Enabled = !IsEditing;
        ddlViewTrans.Enabled = !IsEditing;
    }

    private void SetupDDLTransactions()
    {
        TextBox CustomerID = ((TextBox)Customers1.FindControl("CustomerID"));

        if (CustomerID != null && CustomerID.Text != string.Empty)
        {
            ddlViewTrans.Items.Clear();
            ddlViewTrans.Items.Add(new ListItem("Please Select", ""));
        }

        if (UserSessions.CurrentMerchant.GatewayAllowCC)
        {
            ddlViewTrans.Items.Add(new ListItem("Credit Card Transactions", "cct"));
            ddlViewTrans.Items.Add(new ListItem("Credit Card Recurring", "ccr"));
        }

        if (UserSessions.CurrentMerchant.GatewayAllowACH)
        {
            ddlViewTrans.Items.Add(new ListItem("ACH Transactions", "acht"));
            ddlViewTrans.Items.Add(new ListItem("ACH Recurring", "achr"));
        }

    }

    private void PopulateCustomerByTransID(int trans_id, string CC_ACH)
    {

        TextBox CardExpDate = ((TextBox)Customers1.FindControl("CardExpDate"));
        TextBox CardNumber = ((TextBox)Customers1.FindControl("CardNumber"));
        TextBox AccountNumber = ((TextBox)Customers1.FindControl("AccountNumber"));
        TextBox RoutingNumber = ((TextBox)Customers1.FindControl("RoutingNumber"));
        DropDownList BankAccountType = ((DropDownList)Customers1.FindControl("BankAccountType"));

        switch (CC_ACH.ToLower())
        {
            case "cc":

                DataCreditCardTransaction objDCCT = new DataCreditCardTransaction();
                CreditCardTransaction objCC = objDCCT.GetCCTransaction(UserSessions.CurrentMerchant.ID, (long)trans_id);

                if (objCC != null)
                {
                    Customers1.RawCCNumber = objCC.CardNumber;
                    FormBinding.BindObjectToControls(objCC, Customers1);

                    FormHandler.SetControlEditMode(Customers1, true);
                    Customers1.Adding = true;

                    // some field dont map cleanly, set them here.
                    if (CardExpDate != null)
                    {
                        CardExpDate.Text = objCC.CardExpDateMMYY;
                    }

                    if (CardNumber != null)
                    {
                        CardNumber.Text = objCC.CardNumberMask;
                    }

                    // check for updated cardnumber and updated exp date
                    if (UserSessions.CurrentMerchant.AccountUpdaterOn)
                    {
                        CardAccountService cas = new CardAccountService(new CardAccountRepository());
                        CardAccount updatedAccount = cas.GetUpdateCardAccount(objCC.CardNumber);

                        if (updatedAccount != null)
                        {
                            if (objCC.CardNumber.Trim() != updatedAccount.UpdatedCardNumber
                                || objCC.CardExpDateMMYY.Trim() != updatedAccount.UpdatedCardExp)
                            {
                                // some field dont map cleanly, set them here.
                                if (CardExpDate != null)
                                {
                                    CardExpDate.Text = updatedAccount.UpdatedCardExp;
                                }

                                if (CardNumber != null)
                                {
                                    CardNumber.Text = updatedAccount.UpdatedCardNumberMask;
                                }
                            }
                        }
                    }


                    Customers1.ToggleButtons();
                }
                break;

            case "ach":

                DataAchTransaction objDAT = new DataAchTransaction();
                AchTransaction objAT = objDAT.GetAchTransaction(UserSessions.CurrentMerchant.ID, (long)trans_id);

                if (objAT != null)
                {
                    Customers1.RawAccountNumber = objAT.AccountNumber;
                    FormBinding.BindObjectToControls(objAT, Customers1);
                    FormHandler.SetControlEditMode(Customers1, true);
                    Customers1.Adding = true;

                    // some fields dont map cleanly, set them here.
                    if (AccountNumber != null)
                    {
                        AccountNumber.Text = objAT.MaskedAccountNumber;
                    }

                    if (RoutingNumber != null)
                    {
                        RoutingNumber.Text = objAT.RoutingNumber;
                    }

                    if (BankAccountType != null)
                    {
                        switch (objAT.BankAccountType)
                        {
                            case PaymentXP.BusinessObjects.BankAccountType.Checking:
                                BankAccountType.SelectedValue = "CK";
                                break;

                            case PaymentXP.BusinessObjects.BankAccountType.Saving:
                                BankAccountType.SelectedValue = "SA";
                                break;
                        }
                    }

                    Customers1.ToggleButtons();
                }

                break;
        }
    }

    private void PopulateCustomerByRecurID(int recur_id, string CC_ACH)
    {
        TextBox CardExpDate = ((TextBox)Customers1.FindControl("CardExpDate"));
        TextBox CardNumber = ((TextBox)Customers1.FindControl("CardNumber"));
        TextBox AccountNumber = ((TextBox)Customers1.FindControl("AccountNumber"));
        TextBox RoutingNumber = ((TextBox)Customers1.FindControl("RoutingNumber"));
        DropDownList BankAccountType = ((DropDownList)Customers1.FindControl("BankAccountType"));

        switch (CC_ACH.ToLower())
        {
            case "cc":

                DataCreditCardTransaction objDCCT = new DataCreditCardTransaction();
                CreditCardTransaction objCC = objDCCT.GetCCRecurringTransaction(UserSessions.CurrentMerchant.ID, (long)recur_id);

                if (objCC != null)
                {
                    Customers1.RawCCNumber = objCC.CardNumber;
                    FormBinding.BindObjectToControls(objCC, Customers1);
                    FormHandler.SetControlEditMode(Customers1, true);
                    Customers1.Adding = true;

                    if (CardExpDate != null)
                    {
                        CardExpDate.Text = objCC.CardExpDateMMYY;
                    }

                    if (CardNumber != null)
                    {
                        CardNumber.Text = objCC.CardNumberMask;
                    }

                    // some field dont map cleanly, set them here.
                    // check for updated cardnumber and updated exp date
                    if (UserSessions.CurrentMerchant.AccountUpdaterOn)
                    {
                        CardAccountService cas = new CardAccountService(new CardAccountRepository());
                        CardAccount updatedAccount = cas.GetUpdateCardAccount(objCC.CardNumber);

                        if (updatedAccount != null)
                        {
                            if (objCC.CardNumber.Trim() != updatedAccount.UpdatedCardNumber
                                || objCC.CardExpDateMMYY.Trim() != updatedAccount.UpdatedCardExp)
                            {

                                Customers1.RawCCNumber = updatedAccount.UpdatedCardNumber;

                                if (CardExpDate != null)
                                {
                                    CardExpDate.Text = updatedAccount.UpdatedCardExp;
                                }

                                if (CardNumber != null)
                                {
                                    CardNumber.Text = updatedAccount.UpdatedCardNumberMask;
                                }

                            }
                        }
                    }

                    Customers1.ToggleButtons();

                }
                break;

            case "ach":

                DataAchTransaction objDAT = new DataAchTransaction();
                AchTransaction objAT = objDAT.GetRecurringAchTransaction(UserSessions.CurrentMerchant.ID, (long)recur_id);

                if (objAT != null)
                {
                    Customers1.RawAccountNumber = objAT.AccountNumber;

                    FormBinding.BindObjectToControls(objAT, Customers1);
                    FormHandler.SetControlEditMode(Customers1, true);
                    Customers1.Adding = true;


                    // some fields dont map cleanly, set them here.
                    if (AccountNumber != null)
                    {
                        AccountNumber.Text = objAT.MaskedAccountNumber;
                    }

                    if (RoutingNumber != null)
                    {
                        RoutingNumber.Text = objAT.RoutingNumber;
                    }

                    if (BankAccountType != null)
                    {
                        switch (objAT.BankAccountType)
                        {
                            case PaymentXP.BusinessObjects.BankAccountType.Checking:
                                BankAccountType.SelectedValue = "CK";
                                break;

                            case PaymentXP.BusinessObjects.BankAccountType.Saving:
                                BankAccountType.SelectedValue = "SA";
                                break;
                        }
                    }

                    Customers1.ToggleButtons();
                }

                break;
        }
    }

    public Unit GridHeight
    {
        set { grd.Height = value; }
    }

    public GridView Grid
    {
        get { return grd; }
    }

    public void ToggleColumnDisplay(string type)
    {
        switch (type)
        {
            case "Admin":
                grd.Columns[20].Visible = true;
                grd.Columns[21].Visible = true;

                grd.Columns[7].Visible = false;
                grd.Columns[8].Visible = false;
                break;
        }
    }

    public void SetDataSource(Hashtable prms, int pagesize)
    {
        grd.DataSourceID = "odsTransactions";
        this.CurrentPage = 1;
        this.PageSize = pagesize;
        grd.PageSize = pagesize;
        this.m_Prms = prms;
        BindGrid();
    }

    private void BindGrid()
    {
        if (!m_Prms.ContainsKey("@PageSize"))
            m_Prms.Add("@PageSize", this.PageSize);
        else
            m_Prms["@PageSize"] = this.PageSize;

        if (!m_Prms.ContainsKey("@CurrentPage"))
            m_Prms.Add("@CurrentPage", this.CurrentPage);
        else
            m_Prms["@CurrentPage"] = this.CurrentPage;

        if (!m_Prms.ContainsKey("@SortOrder"))
            m_Prms.Add("@SortOrder", "CustomerID");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        if (!m_Prms.ContainsKey("@IsDeleted"))
            m_Prms.Add("@IsDeleted", this.chkIncludeDeleted.Checked);
        else
            m_Prms["@IsDeleted"] = this.chkIncludeDeleted.Checked;


        if (!m_Prms.ContainsKey("@IsIncludeAccountsRequiringUpdates"))
            m_Prms.Add("@IsIncludeAccountsRequiringUpdates", chkIncludeAccountsRequiringUpdates.Checked);
        else
            m_Prms["@IsIncludeAccountsRequiringUpdates"] = this.chkIncludeAccountsRequiringUpdates.Checked;



        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        int Count = DataGridPaging.GetCustomersPagingRowCount(m_Prms, 0, 0, this.grd.ID);
        lblRecordCount.Text = "Total Records Found: " + Count.ToString();

        grd.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
        grd.SelectedIndex = grd.Rows.Count > 0 ? 0 : -1;
    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "Total Record(s) Found: 0";
        grd.DataSource = null;
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
    }

    /// <summary>
    /// sets params to search
    /// </summary>
    /// <param name="IsOnLoad">IsOnLoad is ignored at the moment</param>
    public void Search(bool IsOnLoad)
    {
        //Populate search fields
        //hash table is use to store parameters which will be passed to the stored procedure

        MerchantFacade facade = new MerchantFacade();
        Hashtable prms = new Hashtable();

        if (txtCustomerID.Text.Trim() != string.Empty)
        {
            prms.Add("@CustomerID", txtCustomerID.Text);
            prms.Add("@CustomerIDOperator", CustomerIDOperator.SelectedItem.Value);
        }

        if (txtCustomerName.Text.Trim() != string.Empty)
        {
            prms.Add("@CustomerName", txtCustomerName.Text);
            prms.Add("@CustomerNameOperator", CustomerNameOperator.SelectedItem.Value);
        }

        if (txtCardNumber.Text.Trim() != string.Empty)
            prms.Add("@CardNumber", txtCardNumber.Text);

        if (txtAccountNumber.Text.Trim() != string.Empty)
            prms.Add("@AccountNumber", txtAccountNumber.Text);

        prms.Add("@IsDeleted", chkIncludeDeleted.Checked);
        prms.Add("@IsIncludeAccountsRequiringUpdates", chkIncludeAccountsRequiringUpdates.Checked);

        prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);

        this.SetDataSource(prms, Convert.ToInt32(cboPageSize.SelectedItem.Value));


        if (grd.Rows.Count > 0)
        {
            grd.SelectedIndex = 0;
            Customers1.RecordID = grd.DataKeys[0].Value.ToString();
            this.FormShow(Customers1.RecordID);
        }

    }


    public void FormShow(string ID)
    {
        MerchantFacade facade = new MerchantFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        prms.Add("@UID", ID);

        Customer cust = this.GetCustomerWrapper(prms);


        if (cust != null)
        {
            // a special case: in the past, if neither of these fields were fileld out, the
            // encrypter would leave "*****" for the account number.
            if (!(cust.AccountNumber == "" && (cust.AccountNumberMask == "*****")))
            {
                if (!MerchantFacade.HasValidEncryptedNumber(cust.AccountNumber, cust.AccountNumberMask))
                {
                    WucMessage1.AddMessageError("ERROR: Invalid Account Number. Please Re-enter Account Number for CustomerID: " + cust.CustomerID);
                }
            }

            // a speical case: in the past, if neiver of these fields were filled out, then
            // encroypter would leave "******" for the card number. // note there are 6 stars, not 5.
            if (!(cust.CardNumber == "" && (cust.CardNumberMask == "******")))
            {
                if (!MerchantFacade.HasValidEncryptedNumber(cust.CardNumber, cust.CardNumberMask))
                {
                    WucMessage1.AddMessageError("ERROR: Invalid Credit Card Number. Please Re-enter Credit Card Number for CustomerID: " + cust.CustomerID);
                }
            }

            if (cust.RoutingNumber.Trim() == "" ^ cust.AccountNumber.Trim() == "")
            {
                if (cust.RoutingNumber.Trim() == "")
                {
                    WucMessage1.AddMessageError("WARNING: Account number entered but Routing number is blank");
                }
                else
                {
                    WucMessage1.AddMessageError("WARNING: Routing number entered but Account number is blank");
                }
            }

            if (cust.CardNumber.Trim() == "" ^ cust.CardExpDate.Trim() == "")
            {
                if (cust.CardNumber.Trim() == "")
                {
                    WucMessage1.AddMessageError("WARNING: Card Expiration Date was entered, but Card Number is blank");
                }
                else
                {
                    WucMessage1.AddMessageError("WARNING: Card Number was entered, but Card Expiration Date is blank");
                }
            }

            Customers1.CurrentObject = cust;
            cust.CloneCustomer(); //clone customer

            FormBinding.BindObjectToControls(cust, Customers1);
            FormHandler.SetControlEditMode(Customers1, Customers1.EditMode);

            Customers1.FormShow(ID);

            Customers1.RecordID = cust.UID;

            lblError.Text = string.Empty;

            if (!Customers1.Adding)
            {
                Customers1.ButtonDelete.CommandArgument = ID;
                Customers1.ButtonDelete.CommandName = "DeleteCustomer";
                Customers1.ButtonReActivate.CommandArgument = ID;
                Customers1.ButtonReActivate.CommandName = "ReActivateCustomer";
            }

            Customers1.ButtonAddTrans.Enabled = true;

            this.SetupDDLTransactions();
        }

    }


    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.Search(false);
    }

    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();

        // every time the page pages for the grid, we select the first customer on the grid.
        grd.SelectedIndex = 0;

        string customer_id = grd.Rows[grd.SelectedIndex].Cells[1].Text;
        string customer_uid = grd.DataKeys[0].Value.ToString();

        Customers1.RecordID = customer_uid;

        Customers1.Adding = false;
        Customers1.FormShow(customer_uid);

    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkUID = (LinkButton)e.Row.FindControl("lnkUID");
            lnkUID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "UID").ToString();

            // the methos is not defined. I have checked other branches as well.
            //e.Row.Attributes.Add("onmouseover", "HideAUHighlightMsg();");

            if ((((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[35].ToString() == "16")
                || (((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[35].ToString() == "24"))
            {
                e.Row.Style["background-color"] = "#ffcccc";
                e.Row.BorderColor = System.Drawing.Color.Red;
                e.Row.BorderWidth = new Unit(2);
                e.Row.ToolTip = "Please contact [ "+((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[4].ToString() +" ] for an account update";
            }
        }
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
        e.InputParameters[3] = this.grd.ID;
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });
        string uid = str[0];

        if (e.CommandName == "UID")
        {
            grd.SelectedIndex = ((GridViewRow)((LinkButton)e.CommandSource).NamingContainer).RowIndex;

            // clear the current customer to force a refresh.

            Customers1._CurrCust = null;
            Customers1.CurrentObject = null;

            Customers1.RecordID = uid;
            Customers1.Adding = false;
            this.FormShow(uid);

        }
    }

    protected void grd_Sorting(object sender, GridViewSortEventArgs e)
    {
        this.CurrentPage = 1;
        this.SortOrder = e.SortExpression;
        this.SortDirectionSearch = e.SortDirection;
        this.BindGrid();
    }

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

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.Search(true);
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtCustomerID.Text = string.Empty;
        txtCustomerName.Text = string.Empty;
        CustomerIDOperator.SelectedIndex = 0;
        CustomerNameOperator.SelectedIndex = 0;
        txtCardNumber.Text = string.Empty;
        txtAccountNumber.Text = string.Empty;

        Response.Redirect(WebUtil.GetMyUrl("x=1"));
    }



    protected void btnViewReport_Click(object sender, EventArgs e)
    {
        string redir = "";

        TextBox CustomerID = ((TextBox)Customers1.FindControl("CustomerID"));

        switch (ddlViewTrans.SelectedValue)
        {
            case "cct":

                if (CustomerID != null)
                {
                    redir = string.Format("{0}FormReports/frmTransactionDetail.aspx?StartDate={1}&CustomerID={2}&type=CC&EndDate={3}&StatusID=-1",
                        WebUtil.GetBaseUrl(),
                        Server.UrlEncode(UserSessions.CurrentMerchant.DateCreated.ToShortDateString()),
                        Server.UrlEncode(CustomerID.Text.Trim()),
                        Server.UrlEncode(DateTime.Now.ToShortDateString())
                        );
                }

                break;

            case "ccr":

                if (CustomerID != null)
                {
                    redir = string.Format("{0}FormReports/frmRecurringDetail.aspx?StartDate={1}&CustomerID={2}&type=CC&EndDate={3}",
                        WebUtil.GetBaseUrl(),
                        Server.UrlEncode(UserSessions.CurrentMerchant.DateCreated.ToShortDateString()),
                        Server.UrlEncode(CustomerID.Text.Trim()),
                        Server.UrlEncode(DateTime.Now.ToShortDateString())
                        );
                }

                break;

            case "acht":

                if (CustomerID != null)
                {
                    redir = string.Format("{0}FormReports/frmTransactionDetail.aspx?StartDate={1}&CustomerID={2}&type=ACH&EndDate={3}&StatusID=-1",
                        WebUtil.GetBaseUrl(),
                        Server.UrlEncode(UserSessions.CurrentMerchant.DateCreated.ToShortDateString()),
                        Server.UrlEncode(CustomerID.Text.Trim()),
                        Server.UrlEncode(DateTime.Now.ToShortDateString())
                        );
                }

                break;

            case "achr":

                if (CustomerID != null)
                {
                    redir = string.Format("{0}FormReports/frmRecurringDetail.aspx?StartDate={1}&CustomerID={2}&type=ACH&EndDate={3}",
                        WebUtil.GetBaseUrl(),
                        Server.UrlEncode(UserSessions.CurrentMerchant.DateCreated.ToShortDateString()),
                        Server.UrlEncode(CustomerID.Text.Trim()),
                        Server.UrlEncode(DateTime.Now.ToShortDateString())
                        );
                }

                break;

            case "cl":

                Customer myc = Customers1._CurrCust;
                Session["frmChangeLogs_PostbackURL"] = WebUtil.GetMyUrl();
                redir = string.Format("{0}FormReports/frmChangeLogs.aspx?ObjectName=Customers&ID={1}&PostBackURL={2}"
                    , WebUtil.GetBaseUrl()
                    , Server.UrlEncode(myc.CustomerID)
                    , Server.UrlEncode(WebUtil.GetMyUrl())
                    );

                break;

        }

        if (redir != "")
        {
            Response.Redirect(redir);
        }

    }

    private Customer GetCustomerWrapper(Hashtable prms)
    {
        Customer c = null;
        MerchantFacade mf = new MerchantFacade();
        c = mf.GetCustomer(prms);
        Customers1._CurrCust = c;
        return c;
    }




}
