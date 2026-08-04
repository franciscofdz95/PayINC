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
using PaymentXP.Facade;
using System.Linq;

public partial class wucCCGrid2 : System.Web.UI.UserControl
{
    private bool AccessReviewTrans
    {
        get
        {
            return FormHandler.getPageAccess("~/frmReview.aspx");
        }
    }

    private bool _AccessPostCredit = true;

    public bool AccessPostCredit
    {
        get { return _AccessPostCredit; }
        set { _AccessPostCredit = value; }
    }
    // Fady Massoud  03/23/2020       
    // PXP-13440
    // Implement Credit Reversal feature in PXP
    private bool _CreditReversal = true;
    public bool CreditReversal
    {
        get { return this._CreditReversal; }
        set { this._CreditReversal = value; }
    }


    private bool _AccessPostsale = true;

    public bool AccessPostsale
    {
        get { return this._AccessPostsale; }
        set { this._AccessPostsale = value; }
    }

    private bool _VoidTransaction = true;

    public bool VoidTransaction
    {
        get { return this._VoidTransaction; }
        set { this._VoidTransaction = value; }
    }

    private bool _ShowAccountColumn = true;

    public bool ShowAccountColumn
    {
        get { return this._ShowAccountColumn; }
        set { this._ShowAccountColumn = value; }
    }

    public bool IsExport
    {
        get
        {
            if (ViewState["IsExport"] == null)
                return false;
            else
                return (bool)ViewState["IsExport"];
        }
        set { ViewState["IsExport"] = value; }
    }

    public string ExportType
    {
        get
        {
            if (ViewState["ExportType"] == null)
                return string.Empty;
            else
                return (string)ViewState["ExportType"];
        }
        set { ViewState["ExportType"] = value; }
    }

    private decimal m_Amount = 0.00M;

    public Hashtable m_Prms
    {
        get
        {
            if (ViewState["m_Prms"] == null)
                return null;
            else
                return (Hashtable)ViewState["m_Prms"];
        }
        set { ViewState["m_Prms"] = value; }
    }

    public int CurrentPage
    {
        get
        {
            if (ViewState["CurrentPage"] == null)
                return 1;
            else
                return (int)ViewState["CurrentPage"];
        }
        set { ViewState["CurrentPage"] = value; }
    }

    public int PageSize
    {
        get
        {
            if (ViewState["PageSize"] == null)
                return 10;
            else
                return (int)ViewState["PageSize"];
        }
        set { ViewState["PageSize"] = value; }
    }

    public SortDirection SortDirectionSearch
    {
        get
        {
            if (ViewState["SortDirectionSearch"] == null)
                return SortDirection.Descending;
            else
                return (SortDirection)ViewState["SortDirectionSearch"];
        }
        set { ViewState["SortDirectionSearch"] = value; }
    }

    public string SortOrder
    {
        get
        {
            if (ViewState["SortOrder"] == null)
                return string.Empty;
            else
                return ViewState["SortOrder"].ToString();
        }
        set { ViewState["SortOrder"] = value; }
    }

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

    public string GridTitle
    {
        set { lblGridTitle.Text = value; }
    }

    private enum eGridType : int
    {
        NOTSET = 0,
        GetCCTransactions = 1,
        GetCCTransVoidCredit = 2,
        GetPayPalTransactions = 3,
        GetPayPalTransVoidCredit = 4,
        AUReportActivity = 5
    }

    private eGridType _GridType
    {
        get { return (eGridType)ViewState["vsGridType"]; }
        set { ViewState["vsGridType"] = Convert.ToInt32(value); }
    }

    public string DataSourceSelectMethod
    {
        get { return odsTransactions.SelectMethod; }
        set
        {
            odsTransactions.SelectMethod = value;

            switch (value)
            {
                case "GetCCTransactionsPaging":
                    this._GridType = eGridType.GetCCTransactions;
                    break;

                case "GetCCTransVoidCreditPaging":
                    this._GridType = eGridType.GetCCTransVoidCredit;
                    break;

                case "GetAUReportActivityPaging":
                    this._GridType = eGridType.AUReportActivity;
                    break;

                default:
                    this._GridType = eGridType.NOTSET;
                    break;
            }

        }
    }

    public string DataSourceSelectCountMethod
    {
        get { return odsTransactions.SelectCountMethod; }
        set { odsTransactions.SelectCountMethod = value; }
    }

    public Unit GridHeight
    {
        set { grd.Height = value; }
    }

    public GridView Grid
    {
        get { return grd; }
    }

    //public string OnlineRefundEnabledCardTypes
    //{
    //    get
    //    {
    //        string _value = ConfigurationManager.AppSettings["OnlineRefundEnabledCardTypes"].ToString();
    //        return string.IsNullOrEmpty(_value) ? string.Empty : _value;
    //    }
    //}

    private string _DisplayType = "";

    public void ToggleColumnDisplay(string type)
    {
        switch (type)
        {
            case "Admin":
                grd.Columns[17].Visible = true;
                grd.Columns[18].Visible = true;

                grd.Columns[7].Visible = false;
                grd.Columns[8].Visible = false;

                this._DisplayType = type.ToLower().Trim();
                break;
        }
    }

    public void SetDataSource(Hashtable prms, int pagesize)
    {
        grd.DataSourceID = "odsTransactions";
        this.CurrentPage = 1;
        this.PageSize = pagesize;
        grd.PageIndex = 0;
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
            m_Prms.Add("@SortOrder", "TRANSID");
        else
            m_Prms["@SortOrder"] = this.SortOrder;

        m_Prms["@SortDirection"] = this.ConvertSortDirectionToSql(this.SortDirectionSearch);

        if (this._GridType == eGridType.GetCCTransactions)
        {
            lblRecordCount.Text = DataGridPaging.GetCCTransactionsPagingRowCount(m_Prms, 0, 0, this.ID).ToString();
        }
        else if (this._GridType == eGridType.GetCCTransVoidCredit)
        {
            lblRecordCount.Text = DataGridPaging.GetCCTransVoidCreditPagingRowCount(m_Prms, 0, 0, this.ID).ToString();
        }
        else if (this._GridType == eGridType.AUReportActivity)
        {
            lblRecordCount.Text = DataGridPaging.GetAUReportActivityCount(m_Prms, 0, 0, this.ID).ToString();
        }

        if (grd != null && grd.Columns != null && grd.Columns.Count > 0)
        {
            // show/hide account column based on preference.
            grd.Columns[5].Visible = this.ShowAccountColumn;
        }

        grd.DataBind();

        pnlRecords.Visible = grd.Rows.Count > 0;
        pnlNoRecords.Visible = grd.Rows.Count == 0;
    }

    public void ClearGrid()
    {
        lblRecordCount.Text = "0";
        grd.DataSource = null;
        pnlRecords.Visible = false;
        pnlNoRecords.Visible = true;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.pnlTransaction.TransactionReleased += new wucTransactionCCReadOnly.ActionPerformed(pnlTransaction_TransactionReleased);
        this.pnlTransaction.TransactionVoided += new wucTransactionCCReadOnly.ActionPerformed(pnlTransaction_TransactionVoided);
        this.pnlTransaction.TransactionOverridden += new wucTransactionCCReadOnly.ActionPerformed(pnlTransaction_TransactionOverridden);
        if (!this.IsPostBack)
        {
            this.CurrentPage = 1;
        }
    }

    private bool DoVoid(CreditCardTransaction trans)
    {
        bool perform = false;
        try
        {

            switch (trans.TransTypeID)
            {
                case TransTypeID.PayPalAuth:
                case TransTypeID.PayPalSale:
                case TransTypeID.PayPalCredit:
                case TransTypeID.PayPalOrder:
                    trans.TransTypeID = TransTypeID.PayPalVoid;
                    break;
                default:
                    trans.TransTypeID = TransTypeID.CCVoid;
                    break;

            }

            long originalTransId = trans.TransID;

            trans.EntryMode = Constant.ENTRYMODE_MANUAL;
            trans.MerchantID = UserSessions.CurrentMerchant.ID;
            trans.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trans.ClerkID = string.Empty;
            trans.ReferenceNumber = string.Empty;
            trans.SourceApp = "VT";

            string clientIp = CommonUtility.WebUtil.GetTrueClientIP(this.Request);
            trans.MerchantIP = clientIp;

            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            ResponseCC response = facade.VoidCaptureTransaction(trans);

            if (response.StatusID != 0)
            {
                string message = "Transaction is pending settlement!";

                if (response.ResponseMessage != string.Empty)
                    message = response.ResponseMessage;

                wucMessage1.AddMessageError("Cannot void Transaction: " + message);
            }
            else
            {
                if (facade.UpdateVoidTransaction(trans, originalTransId, UserSessions.CurrentUser.UserName))
                    wucMessage1.AddMessageSuccess("Transactions was successfully voided");

                perform = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return perform;
    }


    private void pnlTransaction_TransactionVoided()
    {
        this.DecrementCurrentPage();
        this.BindGrid();
        this.dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    private void pnlTransaction_TransactionReleased()
    {
        this.DecrementCurrentPage();
        this.BindGrid();
        this.dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    private void pnlTransaction_TransactionOverridden()
    {
        this.DecrementCurrentPage();
        this.BindGrid();
        this.dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    private void DoSettle(string tranid)
    {
        try
        {
            CreditCardTransaction trxInfo = new CreditCardTransaction();

            if (this._GridType == eGridType.GetCCTransactions)
            {
                trxInfo.TransTypeID = TransTypeID.CCSettle;
            }
            else if (this._GridType == eGridType.GetPayPalTransactions)
            {
                trxInfo.TransTypeID = TransTypeID.PayPalCapture;
            }

            trxInfo.EntryMode = Constant.ENTRYMODE_MANUAL;
            trxInfo.MerchantID = UserSessions.CurrentMerchant.ID;
            trxInfo.MerchantKey = UserSessions.CurrentMerchant.MerchantKey;
            trxInfo.TransID = Convert.ToInt64(tranid);
            trxInfo.ClerkID = string.Empty;
            trxInfo.ReferenceNumber = string.Empty;
            trxInfo.SourceApp = "VT";

            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            ResponseCC response = facade.AddTransaction(trxInfo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }



    protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        m_Amount = 0;
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                Literal liCard = (Literal)e.Row.FindControl("litCard");

                string card_type = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "CardTypeID"));

                string trans_date = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "TransDate"));

                // Fady Massoud  03/23/2020       
                // PXP-13440
                // Implement Credit Reversal feature in PXP
                Label lblTransTypeName = (Label)e.Row.FindControl("lblTransTypeName");
                if (lblTransTypeName.Text == "CreditCardCreditReversal")
                {
                    lblTransTypeName.Text = "Void Credit";
                }
                DateTime dtTransDate = DateTime.MinValue;
                if (CommonUtility.Util.IsValidDateTime(trans_date))
                {
                    dtTransDate = DateTime.Parse(trans_date);
                }

                int status_id = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "StatusID"), -1); // don't use 0. it signifies success.

                if (card_type != "0")
                {
                    liCard.Text = string.Format("<div class='cardlogo LOGO{0}'></div>", card_type);
                }

                string transtype = DataBinder.Eval(e.Row.DataItem, "TransTypeID").ToString();
                decimal amt = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount"));

                if (transtype == "314" || transtype == "326" || transtype == "414")
                {
                    amt = amt * -1;
                }

                e.Row.Cells[6].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", amt);

                //add text style for deviceid when export to excel
                e.Row.Cells[30].Attributes.Add("class", "text");

                //reference number.
                e.Row.Cells[9].Attributes.Add("class", "text");



                HtmlTable objHT = (HtmlTable)e.Row.FindControl("tbCard");
                Label lbPPE = (Label)e.Row.FindControl("lblPayPalEmail");


                Label lbStatus = (Label)e.Row.FindControl("lblStatusName");
                HyperLink hyStatus = (HyperLink)e.Row.FindControl("hypStatusName");

                lbStatus.Visible = true;
                hyStatus.Visible = false;

                if (CreditCardTransactionFacade.IsPayPalTransType(transtype))
                {
                    // we are in a paypal row.
                    objHT.Visible = false;
                    lbPPE.Visible = true;

                    if (lbPPE.Text.Length > 10)
                    {
                        lbPPE.ToolTip = lbPPE.Text;
                        lbPPE.Text = CommonUtility.Util.TruncateText(lbPPE.Text, 10);
                    }

                    // if the status is inprocess, then display a tooltip.
                    if (status_id == Constants.RESULT_INPROCESS)
                    {

                        if (dtTransDate != DateTime.MinValue && dtTransDate >= DateTime.Now.AddHours(-6))
                        {
                            hyStatus.CssClass = "tooltipclean";
                            Literal lit = new Literal();
                            lit.Text = lbStatus.Text;

                            Label lab = new Label();
                            lab.Text = "This Transaction has been initiated in PaymentXP. Once it's been finalized, it will appear as a \"Success\" and will show up in PayPal";

                            hyStatus.Controls.Add(lit);
                            hyStatus.Controls.Add(lab);

                            lbStatus.Visible = false;
                            hyStatus.Visible = true;
                        }
                        else
                        {
                            lbStatus.Text = "Cancelled";
                        }

                    }
                }
                else
                {
                    objHT.Visible = true;
                    lbPPE.Visible = false;
                }





                if (amt < 0)
                    e.Row.Cells[6].ForeColor = System.Drawing.Color.Red;

                this.m_Amount += amt;

                DataRowView drv = (DataRowView)e.Row.DataItem;



                HyperLink hypBN = (HyperLink)e.Row.FindControl("hypBillingName");
                if (this.IsExport)
                {

                    hypBN.Text = drv["BillingName"].ToString();
                    hypBN.CssClass = "fakea";
                }
                else
                {
                    string cust = "";
                    if (drv["CustomerID"].ToString() != "")
                    {

                        // the reason we are using the customerid instead of the customerUID (preferred) is because the UID is not
                        // passed in with the query. and it add it in would require another join, which would make it 
                        // unnecesarily expensive.
                        hypBN.NavigateUrl = string.Format("~/FormProfile/frmCustomers.aspx?x=1&CustomerID={0}",
                            Server.UrlEncode(drv["CustomerID"].ToString())
                            );

                        hypBN.CssClass = "reala";

                        // if customername and customerid is different, then display customerid in parens.
                        if (drv["CustomerID"].ToString().Trim() != drv["BillingName"].ToString().Trim())
                        {
                            cust = "<br />(" + drv["CustomerID"].ToString() + ")";
                        }

                    }
                    else
                    {
                        hypBN.CssClass = "fakea";
                    }

                    hypBN.Text = string.Format("{0}{1}", drv["BillingName"].ToString(), cust);
                }



                string action = string.Empty;
                action = DataBinder.Eval(e.Row.DataItem, "Action").ToString();

                LinkButton lnkTransID = (LinkButton)e.Row.FindControl("lnkTransID");
                lnkTransID.Text = DataBinder.Eval(e.Row.DataItem, "TransID").ToString();
                lnkTransID.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TransID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
                lnkTransID.ToolTip = "Customer ID: " + DataBinder.Eval(e.Row.DataItem, "CustomerID").ToString() + "\n" +
                                     "Customer Name: " + DataBinder.Eval(e.Row.DataItem, "CustomerName").ToString();



                HyperLink hyAN = (HyperLink)e.Row.FindControl("hypAccountNumber");
                Label lbAN = (Label)e.Row.FindControl("lblAccountNumber");
                if (CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "RecurringPaymentID").ToString(), 0) > 0
                    && transtype == "312"  // sale
                    )
                {
                    // transaction was created out of a recurring schedule.


                    hyAN.CssClass = "reala";
                    hyAN.ToolTip = "Transaction was a result of Recurring Payment ID: " + DataBinder.Eval(e.Row.DataItem, "RecurringPaymentID").ToString();
                    hyAN.NavigateUrl = string.Format("~/FormTransaction/frmPostRecurring.aspx?EditMode={0}&TransTypeID={1}&TransID={2}"
                            , "true"
                            , DataBinder.Eval(e.Row.DataItem, "TransTypeID").ToString()
                            , DataBinder.Eval(e.Row.DataItem, "RecurringPaymentID").ToString()
                            );

                    hyAN.Visible = true;
                    lbAN.Visible = false;

                }
                else
                {
                    hyAN.Visible = false;
                    lbAN.Visible = true;
                }

                LinkButton lnk = (LinkButton)e.Row.FindControl("lnk");
                LinkButton lnkCapture = (LinkButton)e.Row.FindControl("lnkCapture");
                LinkButton lnkCaptured = (LinkButton)e.Row.FindControl("lnkCaptured");
                LinkButton lnkCredit = (LinkButton)e.Row.FindControl("lnkCredit");
                LinkButton lnkCreditReversal = (LinkButton)e.Row.FindControl("lnkCreditReversal");
                LinkButton lnkVoid = (LinkButton)e.Row.FindControl("lnkVoid");
                LinkButton lnkAuth = (LinkButton)e.Row.FindControl("lnkAuth");
                LinkButton lnkRelease = (LinkButton)e.Row.FindControl("lnkRelease");
                LinkButton lnkOverride = (LinkButton)e.Row.FindControl("lnkOverride");

                lnk.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TransID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
                lnkCapture.CommandArgument = lnk.CommandArgument;
                lnkCaptured.CommandArgument = lnk.CommandArgument;
                lnkCredit.CommandArgument = lnk.CommandArgument;
                lnkCreditReversal.CommandArgument = lnk.CommandArgument;
                lnkVoid.CommandArgument = lnk.CommandArgument;
                lnkAuth.CommandArgument = lnk.CommandArgument;
                lnkRelease.CommandArgument = lnk.CommandArgument;

                if (lnkOverride != null)
                {
                    lnkOverride.CommandArgument = lnk.CommandArgument;
                    lnkOverride.CssClass = "boxEnabled";
                    lnkOverride.Visible = false;
                }

                lnk.CssClass = "boxEnabled";
                lnkCapture.CssClass = "boxEnabled";
                lnkCaptured.CssClass = "boxEnabled";
                lnkCredit.CssClass = "boxEnabled";
                lnkCreditReversal.CssClass = "boxEnabled";
                lnkVoid.CssClass = "boxEnabled";
                lnkAuth.CssClass = "boxEnabled";
                lnkRelease.CssClass = "boxEnabled";

                lnk.Visible = false;
                lnkCapture.Visible = false;
                lnkCaptured.Visible = false;
                lnkCredit.Visible = false;
                lnkCreditReversal.Visible = false;
                lnkVoid.Visible = false;
                lnkAuth.Visible = false;
                lnkRelease.Visible = false;

                if (action == string.Empty || action.Length > 4)
                {
                    lnk.CssClass = "";
                    e.Row.Cells[0].HorizontalAlign = HorizontalAlign.Left;

                    if (CreditCardTransactionFacade.IsPayPalTransType(transtype))
                    {
                        lnk.Text = (action == string.Empty) ? "" : action.Trim();
                    }
                    else
                    {
                        lnk.Text = (action == string.Empty) ? "N/A" : action.Trim();
                    }

                    lnk.Enabled = false;
                    lnk.ToolTip = action;
                    lnk.Visible = true;
                }
                else
                {
                    if (this.AccessPostsale) //check if user has access to Postsale page
                    {
                        if (action.Contains("S"))//allow capture
                        {
                            lnkCapture.Text = "Capture";
                            lnkCapture.Visible = true;

                            if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                            {
                                lnkCapture.Enabled = true;
                                lnkCapture.OnClientClick = "return confirm('Do you want to capture this transaction? Click OK to capture transaction.');";
                            }
                            else
                            {
                                lnkCapture.Enabled = false;
                                lnkCapture.CssClass = "boxDisabled";
                            }
                        }
                    }

                    if (action.Contains("P")) //has been captured   
                    {
                        lnkCaptured.Text = "Captured";
                        lnkCaptured.Enabled = false;
                        lnkCaptured.CssClass = "boxDisabled";
                        lnkCaptured.Visible = true;
                    }

                    if (this.AccessPostCredit) //check if user has access to PostCredit page
                    {
                        if (action.Contains("C")) //Credit
                        {
                            lnkCredit.Text = "Credit";
                            lnkCredit.Visible = true;

                            if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowCredits)
                            {
                                lnkCredit.Enabled = true;
                                lnkCredit.OnClientClick = "return confirm('Do you want to credit this transaction? Click OK to continue to the next screen.');";
                            }
                            else
                            {
                                lnkCredit.CssClass = "boxDisabled";
                                lnkCredit.Enabled = false;
                            }

                        }
                    }

                    // Fady Massoud  03/23/2020       
                    // PXP-13440
                    // Implement Credit Reversal feature in PXP
                    bool IsReversal = (action.Contains("VP") && !string.IsNullOrEmpty(transtype) && transtype == "314" && (!string.IsNullOrEmpty(card_type) && (card_type == "302" || card_type == "306" || card_type == "305" || card_type == "315"))) ? true : false;
                    if (this.CreditReversal) //check if user has access to PostCredit page
                    {
                        if (IsReversal) //Credit Reversal
                        {
                            lnkCreditReversal.Text = "Void Credit";
                            lnkCreditReversal.Visible = true;

                            if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                            {
                                lnkCreditReversal.Enabled = true;
                                lnkCreditReversal.OnClientClick = "return confirm('Do you want to void this credit transaction? Click OK to void credit transaction.');";
                            }
                            else
                            {
                                lnkCreditReversal.CssClass = "boxDisabled";
                                lnkCreditReversal.Enabled = false;
                            }
                        }
                    }

                    if (this.VoidTransaction) //check if the void transaction page
                    {
                        if (action.Contains("V") && !IsReversal) //void                      
                        {
                            lnkVoid.Text = "Void";
                            lnkVoid.Visible = true;

                            if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                            {
                                lnkVoid.Enabled = true;
                                //PXP-11253 by Satyajit on 11/19/2019 : ability to 'Cancel Credit' refund auth transaction for VISA and DISCOVER only
                                if (action.Contains("VP") && !string.IsNullOrEmpty(transtype) && transtype == "314" && (!string.IsNullOrEmpty(card_type) && (card_type == "302" || card_type == "306")))
                                {
                                    lnkVoid.Text = "Cancel Credit";
                                    lnkVoid.OnClientClick = "return confirm('Do you want to cancel this credit transaction? Click OK to cancel credit transaction.');";
                                }
                                else
                                {
                                    lnkVoid.OnClientClick = "return confirm('Do you want to void this transaction? Click OK to void transaction.');";
                                }
                            }
                            else
                            {
                                lnkVoid.Enabled = false;
                                lnkVoid.CssClass = "boxDisabled";
                            }
                        }
                    }


                    if (action.Contains("A")) //auth (for paypal order)                        
                    {

                        // handle auth
                        lnkAuth.Text = "Auth";
                        lnkAuth.Visible = true;

                        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                        {
                            lnkAuth.Enabled = true;
                            lnkAuth.OnClientClick = "return confirm('Do you want to authorize this transaction? Click OK to continue to the next screen.');";
                        }
                        else
                        {
                            lnkAuth.CssClass = "boxDisabled";
                            lnkAuth.Enabled = false;
                        }
                    }

                    if (this.AccessPostsale) //check if user has access to Postsale page
                    {
                        if (action.Contains("R")) //release                     
                        {
                            lnkRelease.Text = "Release";
                            lnkRelease.Visible = true;

                            if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                            {
                                lnkRelease.Enabled = true;
                                lnkRelease.OnClientClick = "return confirm('Do you want to release this transaction? Click OK to release transaction.');";
                            }
                            else
                            {
                                lnkRelease.Enabled = false;
                                lnkRelease.CssClass = "boxDisabled";
                            }
                        }
                    }

                    //DateTime transDate = CommonUtility.Util.if_date(DataBinder.Eval(e.Row.DataItem, "Trans Date").ToString(), DateTime.MinValue);
                    //TimeSpan span = DateTime.Today - transDate;
                    int days = 0;// transDate != DateTime.MinValue ? span.Days : 0;

                    if (lnkOverride != null)
                    {
                        if (this.AccessReviewTrans && (days >= 0 && days <= Constants.OVERRIDE_RETURN_DAYS)) //check if the review transaction page
                        {
                            if (action.Contains("O")) //void                      
                            {
                                lnkOverride.Text = "Override";
                                lnkOverride.Visible = true;

                                if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.FraudXPOn)
                                {
                                    lnkOverride.Enabled = true;
                                    lnkOverride.OnClientClick = "return confirm('Do you want to override this transaction? Click OK to override the transaction.');";
                                }
                                else
                                {
                                    lnkOverride.Enabled = false;
                                    lnkOverride.CssClass = "boxDisabled";
                                }
                            }
                        }
                    }

                }

                break;


            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Page Total:";
                e.Row.Cells[6].Text = string.Format("{0:#,##0.00;(#,##0.00);0.00}", this.m_Amount); //this.m_Amount.ToString("c");
                e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;

                decimal grand_total = 0.00M;

                if (this._GridType == eGridType.GetCCTransactions)
                {
                    grand_total = Convert.ToDecimal(DataGridPaging.GetCCTransactionsPagingRowTotal(m_Prms, 0, 0, this.ID));
                }
                else if (this._GridType == eGridType.GetCCTransVoidCredit)
                {
                    grand_total = Convert.ToDecimal(DataGridPaging.GetCCTransVoidCreditPagingRowTotal(m_Prms, 0, 0, this.ID));
                }
                else if (this._GridType == eGridType.AUReportActivity)
                {
                    DataView dv = DataGridPaging.GetAUReportActivityStats(this.m_Prms, this.PageSize, this.CurrentPage, "AUActivityReport");

                    if (dv != null && dv.Table != null)
                    {
                        DataTable dt = dv.ToTable();

                        if (dt != null && dt.Rows.Count > 0)
                        {
                            decimal updated_record_amount = Convert.ToDecimal(dt.Rows[0]["AUTransAmount"]);
                            grand_total = updated_record_amount;
                        }
                    }
                }

                if (string.Format("{0:#,##0.00;(#,##0.00);0.00}", grand_total) != e.Row.Cells[6].Text)
                {
                    int colspan = 5;
                    if (!this._ShowAccountColumn)
                    {
                        --colspan;
                    }
                    e.Row.Cells[7].Text = "</td><tr class='footer'><td>Grand Total:</td><td colspan='" + colspan + "'></td><td style='text-align:right;'>" + string.Format("{0:#,##0.00;(#,##0.00);0.00}", grand_total) + "</td><td>";
                }
                break;

        } //end switch
    }

    protected void gvExport_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        int amount_index = 5;
        int refnum_index = 8;
        int authcode_index = 55;

        e.Row.Cells[refnum_index].Attributes.Add("class", "text");
        e.Row.Cells[authcode_index].Attributes.Add("class", "text");

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            string transtype = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TransTypeID"));
            string card_type = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "CardTypeID"));

            // Fady Massoud  03/23/2020       
            // PXP-13440
            // Implement Credit Reversal feature in PXP
            Label lblTransTypeName = (Label)e.Row.FindControl("lblTransTypeName");
            if (lblTransTypeName.Text == "CreditCardCreditReversal")
            {
                lblTransTypeName.Text = "Void Credit";
            }

            Label lbAmount = (Label)e.Row.FindControl("Label1");

            if (transtype == "314" || transtype == "326" || transtype == "414")
            {
                this.m_Amount += (-1 * Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount")));
                lbAmount.Text = string.Format("{0:F2}", (-1 * Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount"))));
            }
            else
            {
                this.m_Amount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount"));
            }

            string action = string.Empty;
            action = DataBinder.Eval(e.Row.DataItem, "Action").ToString();


            LinkButton lnk = (LinkButton)e.Row.FindControl("lnk");
            LinkButton lnkCapture = (LinkButton)e.Row.FindControl("lnkCapture");
            LinkButton lnkCaptured = (LinkButton)e.Row.FindControl("lnkCaptured");
            LinkButton lnkCredit = (LinkButton)e.Row.FindControl("lnkCredit");
            LinkButton lnkCreditReversal = (LinkButton)e.Row.FindControl("lnkCreditReversal");
            LinkButton lnkVoid = (LinkButton)e.Row.FindControl("lnkVoid");
            LinkButton lnkAuth = (LinkButton)e.Row.FindControl("lnkAuth");
            LinkButton lnkRelease = (LinkButton)e.Row.FindControl("lnkRelease");
            LinkButton lnkOverride = (LinkButton)e.Row.FindControl("lnkOverride");

            lnk.CommandArgument = DataBinder.Eval(e.Row.DataItem, "TransID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantID").ToString() + "," + DataBinder.Eval(e.Row.DataItem, "MerchantAppUID").ToString();
            lnkCapture.CommandArgument = lnk.CommandArgument;
            lnkCaptured.CommandArgument = lnk.CommandArgument;
            lnkCredit.CommandArgument = lnk.CommandArgument;
            lnkCreditReversal.CommandArgument = lnk.CommandArgument;
            lnkVoid.CommandArgument = lnk.CommandArgument;
            lnkAuth.CommandArgument = lnk.CommandArgument;
            lnkRelease.CommandArgument = lnk.CommandArgument;

            if (lnkOverride != null)
            {
                lnkOverride.CommandArgument = lnk.CommandArgument;
                lnkOverride.CssClass = "boxEnabled";
                lnkOverride.Visible = false;
                lnkOverride.Text = "";
            }

            lnk.CssClass = "boxEnabled";
            lnkCapture.CssClass = "boxEnabled";
            lnkCaptured.CssClass = "boxEnabled";
            lnkCredit.CssClass = "boxEnabled";
            lnkCreditReversal.CssClass = "boxEnabled";
            lnkVoid.CssClass = "boxEnabled";
            lnkAuth.CssClass = "boxEnabled";
            lnkRelease.CssClass = "boxEnabled";

            lnk.Visible = false;
            lnkCapture.Visible = false;
            lnkCaptured.Visible = false;
            lnkCredit.Visible = false;
            lnkCreditReversal.Visible = false;
            lnkVoid.Visible = false;
            lnkAuth.Visible = false;
            lnkRelease.Visible = false;

            // test
            lnk.Text = "";
            lnkCapture.Text = "";
            lnkCaptured.Text = "";
            lnkCredit.Text = "";
            lnkCreditReversal.Text = "";
            lnkVoid.Text = "";
            lnkAuth.Text = "";
            lnkRelease.Text = "";


            if (action == string.Empty || action.Length > 4)
            {
                lnk.CssClass = "";
                e.Row.Cells[0].HorizontalAlign = HorizontalAlign.Left;

                if (CreditCardTransactionFacade.IsPayPalTransType(transtype))
                {
                    lnk.Text = (action == string.Empty) ? "" : action.Trim();
                }
                else
                {
                    lnk.Text = (action == string.Empty) ? "N/A" : action.Trim();
                }

                lnk.Enabled = false;
                lnk.ToolTip = action;
                lnk.Visible = true;
            }
            else
            {
                if (this.AccessPostsale) //cehck if user has access to Postsale page
                {
                    if (action.Contains("S"))//allow capture
                    {
                        lnkCapture.Text = "Capture";
                        lnkCapture.Visible = true;

                        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                        {
                            lnkCapture.Enabled = true;
                            lnkCapture.OnClientClick = "return confirm('Do you want to capture this transaction? Click OK to capture transaction.');";
                        }
                        else
                        {
                            lnkCapture.Enabled = false;
                            lnkCapture.CssClass = "boxDisabled";
                        }
                    }
                }

                if (action.Contains("P")) //has been captured   
                {
                    lnkCaptured.Text = "Captured";
                    lnkCaptured.Enabled = false;
                    lnkCaptured.CssClass = "boxDisabled";
                    lnkCaptured.Visible = true;
                }


                if (this.AccessPostCredit) //check if user has access to PostCredit page
                {
                    if (action.Contains("C")) //Credit
                    {
                        lnkCredit.Text = "Credit";
                        lnkCredit.Visible = true;

                        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowCredits)
                        {
                            lnkCredit.Enabled = true;
                            lnkCredit.OnClientClick = "return confirm('Do you want to credit this transaction? Click OK to continue to the next screen.');";
                        }
                        else
                        {
                            lnkCredit.CssClass = "boxDisabled";
                            lnkCredit.Enabled = false;
                        }

                    }

                }
                // Fady Massoud  03/23/2020       
                // PXP-13440
                // Implement Credit Reversal feature in PXP
                bool IsReversal = (action.Contains("VP") && !string.IsNullOrEmpty(transtype) && transtype == "314" && (!string.IsNullOrEmpty(card_type) && (card_type == "302" || card_type == "306" || card_type == "305" || card_type == "315"))) ? true : false;
                if (this.CreditReversal) //check if user has access to PostCredit page
                {
                    if (IsReversal) //Credit Reversal
                    {
                        lnkCreditReversal.Text = "Void Credit";
                        lnkCreditReversal.Visible = true;

                        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                        {
                            lnkCreditReversal.Enabled = true;
                            lnkCreditReversal.OnClientClick = "return confirm('Do you want to void this credit transaction? Click OK to void credit transaction.');";
                        }
                        else
                        {
                            lnkCreditReversal.CssClass = "boxDisabled";
                            lnkCreditReversal.Enabled = false;
                        }
                    }
                }

                if (this.VoidTransaction) //check if the void transaction page
                {
                    if (action.Contains("V") && !IsReversal)  // Fady Massoud  03/23/2020      PXP-13440                      
                    {
                        lnkVoid.Text = "Void";
                        lnkVoid.Visible = true;

                        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                        {
                            lnkVoid.Enabled = true;
                            lnkVoid.OnClientClick = "return confirm('Do you want to void this transaction? Click OK to void transaction.');";
                        }
                        else
                        {
                            lnkVoid.Enabled = false;
                            lnkVoid.CssClass = "boxDisabled";
                        }
                    }
                }


                if (action.Contains("A")) //auth (for paypal order)                        
                {

                    // handle auth
                    lnkAuth.Text = "Auth";
                    lnkAuth.Visible = true;

                    if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                    {
                        lnkAuth.Enabled = true;
                        lnkAuth.OnClientClick = "return confirm('Do you want to authorize this transaction? Click OK to continue to the next screen.');";
                    }
                    else
                    {
                        lnkAuth.CssClass = "boxDisabled";
                        lnkAuth.Enabled = false;
                    }


                }

                if (this.AccessPostsale) //check if user has access to Postsale page
                {
                    if (action.Contains("R")) //release                     
                    {
                        lnkRelease.Text = "Release";
                        lnkRelease.Visible = true;

                        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowSales)
                        {
                            lnkRelease.Enabled = true;
                            lnkRelease.OnClientClick = "return confirm('Do you want to release this transaction? Click OK to release transaction.');";
                        }
                        else
                        {
                            lnkRelease.Enabled = false;
                            lnkRelease.CssClass = "boxDisabled";
                        }
                    }
                }


                if (this.AccessReviewTrans && lnkOverride != null) //check if the review transaction page
                {
                    if (action.Contains("O")) //void                      
                    {
                        lnkOverride.Text = "Override";
                        lnkOverride.Visible = true;

                        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.ACHGuardOn)
                        {
                            lnkOverride.Enabled = true;
                            lnkOverride.OnClientClick = "return confirm('Do you want to override this transaction? Click OK to override the transaction.');";
                        }
                        else
                        {
                            lnkOverride.Enabled = false;
                            lnkOverride.CssClass = "boxDisabled";
                        }
                    }
                }

            }

        }
        else if (e.Row.RowType == DataControlRowType.Footer && gvExport.ShowFooter == true)
        {

            int max_col_count = e.Row.Cells.Count;

            if (this._GridType == eGridType.GetCCTransVoidCredit)
            {
                max_col_count = 17;
            }

            e.Row.Cells[0].Text = "Page Total:";
            e.Row.Cells[amount_index].HorizontalAlign = HorizontalAlign.Right;

            decimal grand_total = 0.00M;

            if (this._GridType == eGridType.GetCCTransactions)
            {
                grand_total = Convert.ToDecimal(DataGridPaging.GetCCTransactionsPagingRowTotal(m_Prms, 0, 0, this.ID));
            }
            else if (this._GridType == eGridType.GetCCTransVoidCredit)
            {
                grand_total = Convert.ToDecimal(DataGridPaging.GetCCTransVoidCreditPagingRowTotal(m_Prms, 0, 0, this.ID));
            }

            if (this.ExportType.ToLower() == "pdf")
            {
                e.Row.Cells[amount_index].Text = string.Format("{0:F2}", this.m_Amount);
            }
            else
            {

                //                string snip = "<td></td>";

                //                string fragment = string.Format(@"
                //                {0:F2}</td>{1}
                //            </tr>
                //            <tr>
                //            	<td>Grand Total:</td>
                //            	{2}
                //            	<td>{3:F2}
                //                ", this.m_Amount
                //                    , string.Join(snip, new string[max_col_count - amount_index])  // repeat the snip
                //                    , string.Join(snip, new string[amount_index])
                //                    , grand_total);

                //                e.Row.Cells[amount_index].Text = fragment;

                e.Row.Cells[amount_index].Text = string.Format("{0:C2}", this.m_Amount);
            }



        }


    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
        e.InputParameters[3] = this.ID;
    }

    private void DecrementCurrentPage()
    {
        string page = WebUtil.GetMyPage();

        switch (page)
        {
            case "FRMREVIEW":
            case "FRMVOIDTRANSACTION":
                if (this.grd.Rows.Count == 1 && this.CurrentPage > 1)
                    this.CurrentPage--;
                break;
            case "FRMTRANSACTIONDETAIL":
                if (this.m_Prms.ContainsKey("@StatusID") && this.m_Prms["@StatusID"].ToString() == "33")
                {
                    if (this.grd.Rows.Count == 1 && this.CurrentPage > 1)
                        this.CurrentPage--;
                }

                break;
        }
    }

    protected void grd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        LinkButton lnk = null;

        if (e.CommandSource is LinkButton)
            lnk = (LinkButton)e.CommandSource;
        else
            return;

        string[] str = e.CommandArgument.ToString().Split(new char[] { ',' });

        string tranID = str[0];
        string zid = str[1];
        string merchantappuid = str[2];


        //MIDModification CurrentMID = WebHostFacade.MIDMigrationList.Where(mm => mm.ModifiedZID.Equals(zid)).FirstOrDefault();

        //if (CurrentMID != null)
        //{
        //    FormHandler.SetCurrentMerchant(merchantappuid);
        //}



        //Here we are checking if the current merchant is migrated to Woodforest Bank from Wells or not. If merchant is migrated then get the
        //new ZID of the merchant along with other required merchant information. Once new ZID is received then login to PXP by refering this 
        //new ZID throughout the application. If merchant not migrated then continue to PXP using the same ZID of Wells.

        MerchantApp newapp = null;
        MerchantFacade facade2 = new MerchantFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@OldZID", zid);
        Hashtable htNewApp = facade2.GetMerchantAppNewZID(prms);
        if (htNewApp != null)
        {
            Hashtable prmsAPP = new Hashtable();
            prmsAPP.Add("@UID", htNewApp["UID"].ToString());
            prmsAPP.Add("@ID", htNewApp["NewZID"].ToString());
            newapp = facade2.FillMerchantApp(prmsAPP);
        }

        if (newapp != null)
        {
            FormHandler.SetCurrentMerchant(newapp.MerchantAppUID);
        }
        else
        {
            FormHandler.SetCurrentMerchant(merchantappuid);
        }



        CreditCardTransaction trans = null;

        if (!string.IsNullOrEmpty(tranID))
        {
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            trans = facade.GetCCTransaction(zid, Convert.ToInt64(tranID));

        }

        if (e.CommandName == "TransID")
        {

            if (trans == null)
            {
                return;
            }

            pnlTransaction.FormShow(trans);
            //FormBinding.BindObjectToControls(trans, pnlTransaction);

            //TextBox AuthCode = (TextBox)FormBinding.FindFormControl(pnlTransaction, "AuthCode");
            //if (CommonUtility.Util.if_i(AuthCode.Text, 0) > 0)
            //{
            //    Label lblAuthCode = (Label)FormBinding.FindFormControl(pnlTransaction, "lblAuthCode");
            //    lblAuthCode.Visible = true;
            //    AuthCode.Visible = true;
            //}
            //else
            //{
            //    Label lblAuthCode = (Label)FormBinding.FindFormControl(pnlTransaction, "lblAuthCode");
            //    lblAuthCode.Visible = false;
            //    AuthCode.Visible = false;
            //}

            //TextBox Amount = (TextBox)FormBinding.FindFormControl(pnlTransaction, "Amount");
            //Amount.Text = "$" + Math.Round(trans.Amount, 2).ToString();

            //TextBox status = (TextBox)FormBinding.FindFormControl(pnlTransaction, "StatusName");
            //status.Text = trans.StatusName;

            //if (trans.StatusID == 0)
            //    status.ForeColor = System.Drawing.Color.Green;
            //else
            //    status.ForeColor = System.Drawing.Color.Red;

            //HyperLink lnkReceipt = (HyperLink)FormBinding.FindFormControl(pnlTransaction, "lnkReceipt");
            //lnkReceipt.NavigateUrl = "~/FormTransaction/frmCCReceipt.aspx?TransID=" + trans.TransID.ToString();

            //pnlTransaction.ToggleButtons();


            if (CreditCardTransactionFacade.IsPayPalTransType(trans.TransTypeID))
            {
                dlgTransaction.Header.CaptionText = "PayPal Transaction";
            }
            else
            {
                dlgTransaction.Header.CaptionText = "Credit Card Transaction";
            }

            if (trans.GatewayModeUID.ToUpper().Equals(PaymentXP.BusinessObjects.Constants.GATEWAY_MODE_TEST))
                divTestMode.Visible = true;
            else
                divTestMode.Visible = false;// code changes done for PXP-2889 by koshlendra

            dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            return;
        }

        switch (lnk.Text)
        {
            //PXP-11253 by Satyajit on 11/19/2019 : ability to 'Cancel Credit' refund auth transaction
            //case "Cancel Credit":
            case "Void":
                if (trans != null)
                {
                    if (this.DoVoid(trans))
                    {
                        this.DecrementCurrentPage();
                    }


                    // redirect back to current page regardless of success or fail.
                    Response.Redirect(WebUtil.GetMyUrl(), true);
                }

                break;

            case "Resubmit":
                Session["frmAchResubmit_PostBackURL"] = this.PostBackURL;
                Response.Redirect("~/FormReports/frmAchResubmit.aspx?TransID=" + tranID + "&PostBackURL=" + this.PostBackURL);
                break;

            case "Credit":
                Session["frmRefund_PostBackURL"] = this.PostBackURL;
                Response.Redirect("~/FormReports/frmRefund.aspx?TransID=" + tranID + "&PostBackURL=" + this.PostBackURL);
                break;
            // Fady Massoud  03/23/2020       
            // PXP-13440
            // Implement Credit Reversal feature in PXP
            case "Void Credit":
                ///06/11/2020
                ///Using PXP Online Refund Flag to call CC Reversal vs CC Void
                switch (trans.CardType)
                {
                    case CardType.CT_305_MasterCard_05_16:
                    case CardType.CT_305_MasterCard_15_16:
                    case CardType.CT_305_MasterCard_36_16:
                        if (trans.OnlineRefundEnabledCardTypes.Contains("MC"))
                            trans.IsOnlineRefundAuth = true;
                        break;
                    case CardType.CT_306_VISA_04_16:
                        if (trans.OnlineRefundEnabledCardTypes.Contains("VI"))
                            trans.IsOnlineRefundAuth = true;
                        break;
                    case CardType.CT_302_Discover_06_16:
                        if (trans.OnlineRefundEnabledCardTypes.Contains("DI"))
                            trans.IsOnlineRefundAuth = true;
                        break;
                    default:
                        trans.IsOnlineRefundAuth = false;
                        break;
                }
                if (trans.IsOnlineRefundAuth)
                {
                    if( string.IsNullOrEmpty(this.PostBackURL))
                    {
                          this.DecrementCurrentPage();
                          this.PostBackURL = WebUtil.GetMyUrl();
                    }
                    Session["frmRefundReversal_PostBackURL"] =  this.PostBackURL;
                    Response.Redirect("~/FormReports/frmRefundReversal.aspx?TransID=" + tranID + "&PostBackURL=" + this.PostBackURL);
                }
                else
                {
                    if (trans != null)
                    {
                        if (this.DoVoid(trans))
                        {
                            this.DecrementCurrentPage();
                        }

                        // redirect back to current page regardless of success or fail.
                        Response.Redirect(WebUtil.GetMyUrl(), true);
                    }
                }
                break;

            case "Capture":

                Session["frmCapture_PostBackURL"] = this.PostBackURL;

                if (trans.TransTypeID == TransTypeID.PayPalOrder)
                {
                    Response.Redirect(string.Format("~/FormReports/frmCapture.aspx?TransID={0}&PostBackURL={1}&PPAction={2}"
                        , tranID
                        , this.PostBackURL
                        , "capture"
                        ));
                }
                else
                {
                    Response.Redirect("~/FormReports/frmCapture.aspx?TransID=" + tranID + "&PostBackURL=" + this.PostBackURL);
                }

                //this.DoSettle(tranID);
                break;

            case "Auth":
                Session["frmCapture_PostBackURL"] = this.PostBackURL;
                Response.Redirect(string.Format("~/FormReports/frmCapture.aspx?TransID={0}&PostBackURL={1}&PPAction={2}"
                        , tranID
                        , this.PostBackURL
                        , "auth"
                        ));
                break;

            case "Release":
                if (trans != null)
                {
                    CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                    trans.ReleasedBy = CommonUtility.Util.if_i(UserSessions.CurrentUser.UserID, 0);

                    if (facade.ReleaseTransaction(trans))
                    {
                        this.DecrementCurrentPage();
                        wucMessage1.AddMessageSuccess("Transaction was released. Trans ID " + trans.TransID.ToString());
                    }
                    else
                    {
                        string message = string.Empty;

                        if (trans.TransactionResponse.ResponseMessage != string.Empty)
                            message = trans.TransactionResponse.ResponseMessage;

                        wucMessage1.AddMessageError("Cannot Release Transaction." + message);
                    }

                    Response.Redirect(WebUtil.GetMyUrl());
                }
                break;

            case "Override":

                if (trans != null)
                {
                    CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                    int userID = CommonUtility.Util.if_i(UserSessions.CurrentUser.UserID, 0);

                    if (facade.OverrideTransaction(trans, userID))
                    {
                        this.DecrementCurrentPage();
                        wucMessage1.AddMessageSuccess("Transaction was overridden. Trans ID " + trans.TransID.ToString());
                    }
                    else
                    {
                        string message = string.Empty;

                        if (trans.TransactionResponse.ResponseMessage != string.Empty)
                            message = trans.TransactionResponse.ResponseMessage;

                        wucMessage1.AddMessageError("Cannot override transaction." + message);
                    }

                    Response.Redirect(WebUtil.GetMyUrl());
                }

                break;
        }

        this.BindGrid();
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

    protected void grd_DataBinding(object sender, EventArgs e)
    {
        this.m_Amount = 0;


    }

    protected void gvExport_DataBinding(object sender, EventArgs e)
    {
        this.m_Amount = 0;
    }

    ///////// not used anymore in favor of the new export function: btnExportNew_Click

    //protected void btnExport_Click(object sender, EventArgs e)
    //{

    //    /*
    //     * the export process basically takes the form of:
    //     * 
    //     * 1) determine what type of file format it is
    //     * 
    //     * 2) prep the grid for export ( makes a call to bind)
    //     * 
    //     * 3) export to the right format
    //     * 
    //     * 4) prep the grid for display (ie, revert the grid back to state before export) (makes another call to bind)
    //     * 
    //     * */

    //    DropDownList ddl = ddlSelectExportFormat;

    //    string filename_prefix = (lblGridTitle.Text.Contains("PayPal")) ? "PayPalTransactions" : "CreditCardTransactions";

    //    GridViewExportUtil.SetCustomHeaders(grd);

    //    switch (ddl.SelectedValue.Trim().ToLower())
    //    {
    //        case "excel":
    //            this.IsExport = true;
    //            GridViewExportUtil.ToggleHiddenFields(grd, true);

    //            if (this._GridType == eGridType.GetCCTransVoidCredit)
    //            {
    //                GridViewExportUtil.SetVisibleGridColumns(grd, 18, false);
    //            }

    //            if (ddlRange.SelectedIndex == 0)
    //            {
    //                this.BindGrid();
    //                FormHandler.Export2Excel(filename_prefix + ".xls", grd);
    //            }
    //            else
    //            {
    //                this.CurrentPage = 1;
    //                int pagesize = this.PageSize;
    //                this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
    //                grd.PageSize = this.PageSize;
    //                this.BindGrid();
    //                FormHandler.Export2Excel(filename_prefix + ".xls", grd);
    //                this.PageSize = pagesize;
    //                grd.PageSize = this.PageSize;
    //            }

    //            this.IsExport = false;

    //            GridViewExportUtil.ToggleHiddenFields(grd, false);

    //            if (this._GridType == eGridType.GetCCTransVoidCredit)
    //            {
    //                GridViewExportUtil.SetVisibleGridColumns(grd, 18, true);
    //            }
    //            this.BindGrid();
    //            break;

    //        case "csv":

    //            this.IsExport = true;

    //            GridViewExportUtil.ToggleHiddenFields(grd, true);

    //            if (this._GridType == eGridType.GetCCTransVoidCredit)
    //            {
    //                GridViewExportUtil.SetVisibleGridColumns(grd, 18, false);
    //            }

    //            if (ddlRange.SelectedIndex == 0)
    //            {
    //                this.BindGrid();
    //                if (this._GridType == eGridType.GetCCTransVoidCredit)
    //                {
    //                    FormHandler.Export2CSV(filename_prefix + ".csv", grd, 0, 17);
    //                }
    //                else
    //                {
    //                    FormHandler.Export2CSV(filename_prefix + ".csv", grd);
    //                }

    //            }
    //            else
    //            {
    //                this.CurrentPage = 1;
    //                int pagesize = this.PageSize;
    //                this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
    //                grd.PageSize = this.PageSize;
    //                this.BindGrid();
    //                if (this._GridType == eGridType.GetCCTransVoidCredit)
    //                {
    //                    FormHandler.Export2CSV(filename_prefix + ".csv", grd, 0, 17);
    //                }
    //                else
    //                {
    //                    FormHandler.Export2CSV(filename_prefix + ".csv", grd);
    //                }
    //                this.PageSize = pagesize;
    //                grd.PageSize = this.PageSize;
    //            }

    //            this.IsExport = false;

    //            GridViewExportUtil.ToggleHiddenFields(grd, false);

    //            if (this._GridType == eGridType.GetCCTransVoidCredit)
    //            {
    //                GridViewExportUtil.SetVisibleGridColumns(grd, 18, true);
    //            }

    //            this.BindGrid();

    //            break;

    //        case "tab":

    //            this.IsExport = true;
    //            GridViewExportUtil.ToggleHiddenFields(grd, true);
    //            if (this._GridType == eGridType.GetCCTransVoidCredit)
    //            {
    //                GridViewExportUtil.SetVisibleGridColumns(grd, 18, false);
    //            }

    //            if (ddlRange.SelectedIndex == 0)
    //            {
    //                this.BindGrid();
    //                if (this._GridType == eGridType.GetCCTransVoidCredit)
    //                {
    //                    FormHandler.Export2Tab(filename_prefix + ".txt", grd, 0, 17);
    //                }
    //                else
    //                {
    //                    FormHandler.Export2Tab(filename_prefix + ".txt", grd);
    //                }

    //            }
    //            else
    //            {
    //                this.CurrentPage = 1;
    //                int pagesize = this.PageSize;
    //                this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
    //                grd.PageSize = this.PageSize;
    //                this.BindGrid();

    //                if (this._GridType == eGridType.GetCCTransVoidCredit)
    //                {
    //                    FormHandler.Export2Tab(filename_prefix + ".txt", grd, 0, 17);
    //                }
    //                else
    //                {
    //                    FormHandler.Export2Tab(filename_prefix + ".txt", grd);
    //                }
    //                this.PageSize = pagesize;
    //                grd.PageSize = this.PageSize;
    //            }

    //            this.IsExport = false;
    //            GridViewExportUtil.ToggleHiddenFields(grd, false);

    //            if (this._GridType == eGridType.GetCCTransVoidCredit)
    //            {
    //                GridViewExportUtil.SetVisibleGridColumns(grd, 18, true);
    //            }

    //            this.BindGrid();
    //            break;

    //        case "pdf":

    //            this.IsExport = true;
    //            GridViewExportUtil.ToggleHiddenFields(grd, true);
    //            if (this._GridType == eGridType.GetCCTransVoidCredit)
    //            {
    //                GridViewExportUtil.SetVisibleGridColumns(grd, 18, false);
    //            }

    //            if (ddlRange.SelectedIndex == 0)
    //            {
    //                this.BindGrid();

    //                // this strips out the html for the "Grand Total";
    //                grd.FooterRow.Cells[7].Text = "";

    //                //FormHandler.ExportToPDF(grd, true, "CreditCardTransactions", (this._DisplayType == "admin") ? 10 : 8);
    //                FormHandler.ExportToPDF(grd, true, filename_prefix, 8);
    //            }
    //            else
    //            {
    //                this.CurrentPage = 1;
    //                int pagesize = this.PageSize;
    //                this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
    //                grd.PageSize = this.PageSize;

    //                this.BindGrid();
    //                //FormHandler.ExportToPDF(grd, true, "CreditCardTransactions", (this._DisplayType == "admin") ? 10 : 8);
    //                FormHandler.ExportToPDF(grd, true, filename_prefix, 8);
    //                this.PageSize = pagesize;
    //                grd.PageSize = this.PageSize;
    //            }

    //            this.IsExport = false;
    //            GridViewExportUtil.ToggleHiddenFields(grd, false);

    //            if (this._GridType == eGridType.GetCCTransVoidCredit)
    //            {
    //                GridViewExportUtil.SetVisibleGridColumns(grd, 18, true);
    //            }

    //            this.BindGrid();
    //            break;

    //        default:
    //            // unknown export type!!!
    //            break;
    //    }
    //}


    protected void btnExportNew_Click(object sender, EventArgs e)
    {

        int export_limit = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;

        // for testing:
        //export_limit = CommonUtility.Util.if_i(Request.QueryString["ExportLimit"], export_limit);

        if (ddlRange.SelectedValue.ToLower() != "current"
            && CommonUtility.Util.if_i(lblRecordCount.Text, 0) >= export_limit)
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "Export Alert", "alert('We cannot export more than " + PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT.ToString() + " records at a time.');", true);
            return;
        }

        bool is_mac = WebUtil.IsMacOS(Request.UserAgent);

        GridViewExportUtil.SetCustomHeaders(gvExport);

        DropDownList ddl = ddlSelectExportFormat;

        gvExport.DataSource = odsTransactions;

        string filename_prefix = (lblGridTitle.Text.Contains("PayPal")) ? "PayPalTransactions" : "CreditCardTransactions";

        if (this._GridType == eGridType.GetCCTransVoidCredit)
        {
            GridViewExportUtil.SetVisibleGridColumns(gvExport, 17, false);
        }

        string export_type = ddl.SelectedValue.Trim().ToLower();



        // if you're using a mac, send out the xlsx format.
        if (export_type == "excel" && is_mac)
        {
            export_type = "excelxlsx";
        }

        switch (export_type)
        {
            case "excel":

                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Excel(filename_prefix + ".xls", gvExport);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = export_limit;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Excel(filename_prefix + ".xls", gvExport);
                }

                break;


            case "excelxlsx":

                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.DataBind();

                    GridViewExportUtil.PrepareGridView(gvExport);
                    GridViewExportUtil.ExportV2(filename_prefix + ".xlsx", gvExport);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = export_limit;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();

                    GridViewExportUtil.PrepareGridView(gvExport);
                    GridViewExportUtil.ExportV2(filename_prefix + ".xlsx", gvExport);
                }
                break;

            case "csv":


                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2CSV(filename_prefix + ".csv", gvExport);

                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = export_limit;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2CSV(filename_prefix + ".csv", gvExport);
                }

                break;

            case "tab":

                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Tab(filename_prefix + ".txt", gvExport);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = export_limit;
                    grd.PageSize = this.PageSize;
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Tab(filename_prefix + ".txt", gvExport);
                }
                break;

            case "pdf":

                this.ExportType = "pdf";

                if (ddlRange.SelectedValue.ToLower() == "current")
                {
                    this.BindGrid();
                    gvExport.ShowFooter = true;
                    gvExport.DataBind();
                    this.ExportType = "";
                    FormHandler.ExportToPDF(gvExport, true, filename_prefix, 8);
                }
                else
                {
                    this.CurrentPage = 1;
                    this.PageSize = export_limit;
                    grd.PageSize = this.PageSize;

                    this.BindGrid();
                    gvExport.ShowFooter = true;
                    gvExport.DataBind();
                    this.ExportType = "";
                    FormHandler.ExportToPDF(gvExport, true, filename_prefix, 8);
                }
                break;

            default:
                // unknown export type!!!
                break;
        }

    }

}
