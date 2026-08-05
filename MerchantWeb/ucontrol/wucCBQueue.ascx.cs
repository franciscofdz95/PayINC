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
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using System.Text;

public partial class ucontrol_wucCBQueue : wucBaseSearch
{


    public string RecordType
    {
        get
        {
            if (ViewState["RecordType"] == null)
            {
                return "C";
            }
            else
            {
                return (string)ViewState["RecordType"];
            }
        }
        set
        {
            ViewState["RecordType"] = value;
        }
    }

    public decimal GrandTotal
    {
        get
        {
            if (ViewState["GrandTotal"] == null)
                return 0m;
            else
                return (decimal)ViewState["GrandTotal"];
        }
        set { ViewState["GrandTotal"] = value; }
    }

    public bool UseAsQueue
    {
        get
        {
            if (ViewState["UseAsQueue"] == null)
                return false;
            else
                return (bool)ViewState["UseAsQueue"];
        }
        set { ViewState["UseAsQueue"] = value; }
    }

    public string SettlePlatformMID
    {
        get
        {
            if (ViewState["SettlePlatformMID"] == null)
                return "";
            else
                return (string)ViewState["SettlePlatformMID"];
        }
        set { ViewState["SettlePlatformMID"] = value; }
    }

    public CBCase.eCBCaseStatus CBCaseStatus
    {
        get
        {
            if (ViewState["CBCaseStatus"] == null)
                return CBCase.eCBCaseStatus.UNKNOWN;
            else
                return (CBCase.eCBCaseStatus)ViewState["CBCaseStatus"];
        }
        set { ViewState["CBCaseStatus"] = value; }
    }

    public string CBCaseStatusList
    {
        get
        {
            if (ViewState["CBCaseStatusList"] == null)
            {
                return null;
            }
            else
            {
                return (string)ViewState["CBCaseStatusList"];
            }
        }
        set
        {
            ViewState["CBCaseStatusList"] = value;
        }
    }

    public DateTime StartDate
    {
        get
        {
            if (ViewState["StartDate"] == null)
                return DateTime.Parse("1/1/1900");
            else
                return (DateTime)ViewState["StartDate"];
        }
        set { ViewState["StartDate"] = value; }
    }

    public DateTime EndDate
    {
        get
        {
            if (ViewState["EndDate"] == null)
                return DateTime.Today.AddDays(1);
            else
                return (DateTime)ViewState["EndDate"];
        }
        set { ViewState["EndDate"] = value; }
    }

    public bool ShowActions
    {
        get
        {
            if (ViewState["ShowActions"] == null)
                return false;
            else
                return (bool)ViewState["ShowActions"];
        }
        set { ViewState["ShowActions"] = value; }
    }

    public bool ShowRecordType
    {
        get
        {
            if (ViewState["ShowRecordType"] == null)
                return false;
            else
                return (bool)ViewState["ShowRecordType"];
        }
        set { ViewState["ShowRecordType"] = value; }
    }

    public bool ShowRespondBy
    {
        get
        {
            if (ViewState["ShowRespondBy"] == null)
                return false;
            else
                return (bool)ViewState["ShowRespondBy"];
        }
        set { ViewState["ShowRespondBy"] = value; }
    }

    public string RecommendedRespondBy
    {
        get
        {
            if (ViewState["RecommendedRespondBy"] == null)
            {
                return null;
            }
            else
            {
                return (string)ViewState["RecommendedRespondBy"];
            }
        }
        set
        {
            ViewState["RecommendedRespondBy"] = value;
        }
    }

    public bool ShowRecommendedRespondBy
    {
        get
        {
            if (ViewState["ShowRecommendedRespondBy"] == null)
                return false;
            else
                return (bool)ViewState["ShowRecommendedRespondBy"];
        }
        set { ViewState["ShowRecommendedRespondBy"] = value; }
    }
    public int GetTotals
    {
        get
        {
            if (ViewState["GetTotals"] == null)
                return 0;
            else
                return (int)ViewState["GetTotals"];
        }
        set { ViewState["GetTotals"] = value; }
    }
    public bool IsEResponseEnabled
    {
        get
        {
            if (ViewState["IsEResponseEnabled"] != null)
            {
                return (bool)ViewState["IsEResponseEnabled"];
            }
            else
            {
                return false;
            }
        }
        set
        {
            ViewState["IsEResponseEnabled"] = value;
        }
    }
    private int column_actions = 11;

    private int column_hide_after_inclusive = 11;

    private int column_status = 10;

    private int column_cbtype = 4;

    private int column_respond_by = 8;

    private int column_recordtype = 0;

    private int column_recommended_respond_by = 9;


    protected void Page_Load(object sender, EventArgs e)
    {

        this.PageSize = Convert.ToInt32(cboPageSize.SelectedValue);

        if (UserSessions.CurrentMerchant != null)
        {
            this.SettlePlatformMID = this.SettlePlatformMID;

            if (!this.IsPostBack)
            {
                this.CurrentPage = 1;
                grdCCChargebackDetail.Columns[column_actions].Visible = this.ShowActions;
                grdCCChargebackDetail.Columns[column_respond_by].Visible = this.ShowRespondBy;
                grdCCChargebackDetail.Columns[column_recordtype].Visible = this.ShowRecordType;
                grdCCChargebackDetail.Columns[column_recommended_respond_by].Visible = this.ShowRecommendedRespondBy;
                // this.BindGrid();
            }

            grdCCChargebackDetail.PageIndex = 0;
            IsEResponseEnabled = UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.DisputeViaEResponse;
        }
        else
        {
            throw new Exception("CurrentMerchant should exists and it doesn't");
        }


        this.PreRender += new EventHandler(ucontrol_wucCBQueue_PreRender);


    }

    protected void ucontrol_wucCBQueue_PreRender(object sender, EventArgs e)
    {
            //grdCCChargebackDetail.Columns[this.column_recommended_respond_by].Visible = true;
        if (this.UseAsQueue)
        {
            grdCCChargebackDetail.Columns[this.column_status].Visible = false;
            grdCCChargebackDetail.Columns[this.column_cbtype].Visible = false;
        }
    }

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

    public void SetDataSource()
    {
        SetDataSource(new Hashtable(), 10);
    }

    public void SetDataSource(Hashtable prms)
    {
        SetDataSource(prms, 10);
    }

    public void SetDataSource(Hashtable prms, int pagesize)
    {
        if (this.UseAsQueue)
        {
            this.m_Prms = this.SetParamsForQueue();

            if (prms != null && prms.Count > 0)
            {
                foreach (string key in prms.Keys)
                {
                    if (this.m_Prms.ContainsKey(key))
                    {
                        this.m_Prms[key] = prms[key];
                    }
                    else
                    {
                        this.m_Prms.Add(key, prms[key]);
                    }
                }
            }


            this.column_actions = this.column_actions - 1;
            this.column_hide_after_inclusive = this.column_hide_after_inclusive - 1;
        }
        else
        {
            this.m_Prms = prms;
        }

        grdCCChargebackDetail.DataSourceID = "odsChargeBack";

        BindGrid();
    }

    private Hashtable SetParamsForQueue()
    {
        Hashtable prms = new Hashtable();

        prms.Add("@MID", UserSessions.CurrentMerchant.SettlePlatformMid);
        prms.Add("@PageSize", this.PageSize);
        prms.Add("@CurrentPage", this.CurrentPage);

        if (this.SortOrder == string.Empty)
        {
            prms["@SortOrder"] = "ReportDate";
        }
        else
        {
            prms["@SortOrder"] = this.SortOrder;
        }

        prms["@SortDirection"] = SqlUtil.ConvertSortDirectionToSql(this.SortDirectionSearch);

        if (prms.ContainsKey("@DateSearchBy") == false)
            prms.Add("@DateSearchBy", "ReportDate");

        //prms.Add("@FromDate", DateTime.Parse("1/1/1900"));
        //prms.Add("@ToDate", DateTime.Today.AddDays(1));

        //prms.Add("@CBType", 1);

        if (!string.IsNullOrEmpty(this.CBCaseStatusList))
        {
            prms.Add("@CBCaseStatusList", this.CBCaseStatusList);
        }
        else
        {
            if (this.CBCaseStatus == CBCase.eCBCaseStatus.NEW)
            {

                prms.Add("@FromDate", DateTime.Now.AddDays(CBCase.MINIMUM_DAYS_AGO_FOR_NEW).ToShortDateString());

                prms.Add("@CBAmount", 0);
                prms.Add("@AmountOperator", 5); // greater than
            }

            prms.Add("@CBCaseStatusID", (int)this.CBCaseStatus);
        }


        if (!string.IsNullOrEmpty(this.RecordType) && !prms.ContainsKey("@RecordType"))
        {
            prms.Add("@RecordType", this.RecordType);
        }



        return prms;
    }

    private void BindGrid()
    {
        int chargeBackRows = 0;

        this.grdCCChargebackDetail.PageSize = this.PageSize;

        this.m_Prms["@PageSize"] = this.PageSize;
        this.m_Prms["@CurrentPage"] = this.CurrentPage;

        grdCCChargebackDetail.PageIndex = this.CurrentPage - 1;
        grdCCChargebackDetail.PageSize = this.PageSize;

        // get our grid total
        DataTable dtTotals = DataCBCase.GetChargebackDetailTotals(this.m_Prms);

        if (dtTotals != null && dtTotals.Rows.Count == 1)
        {
            if (dtTotals.Rows[0]["CBAmount"] == DBNull.Value)
            {
                this.GrandTotal = 0m;
            }
            else
            {
                if (dtTotals.Rows[0]["GrandTotal"] != DBNull.Value)
                    this.GrandTotal = Convert.ToDecimal(dtTotals.Rows[0]["GrandTotal"]);
            }

        }

        this.grdCCChargebackDetail.DataBind();
        chargeBackRows = DataCBCase.GetChargebackDetailPagingCount(this.m_Prms, this.PageSize, this.CurrentPage);

        this.GetTotals = chargeBackRows;

        this.pnlNoRecords.Visible = !(chargeBackRows > 0);
        this.pnlChargebackDay.Visible = (chargeBackRows > 0);

        lblRecordCount.Text = chargeBackRows.ToString();

    }

    protected void grdCCChargebackDetail_RowDataBoundExportOnly(object sender, GridViewRowEventArgs e)
    {
        int index_casenumber = 3;
        int index_referencenumber = 11;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[index_casenumber].Attributes.Add("class", "text");
            e.Row.Cells[index_referencenumber].Attributes.Add("class", "text");

            string rec_type = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "RecordType"));

            /////// handle display of cbtype column
            Label lbCT = (Label)e.Row.FindControl("lblCBType");
            if (rec_type == "R")
            {
                lbCT.Text = "Ret";
            }


            ////// format amount
            Label link1 = ((Label)e.Row.FindControl("btnAmount"));
            decimal amt = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "CBAmount"));
            link1.ForeColor = (amt < 0) ? System.Drawing.Color.Red : System.Drawing.Color.Green;



            // figure out the ecbt
            CBCase.eCBTypes ecbt = CBCase.eCBTypes.UNKNOWN;
            int cbtypeid = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CBType"));

            if (cbtypeid == 10)
            {
                ecbt = CBCase.eCBTypes.RETRIEVALS;
            }
            else if (cbtypeid == 2)
            {
                ecbt = CBCase.eCBTypes.SECOND_PRESENTMENT;
            }
            else if (cbtypeid == 1 || cbtypeid == 3)
            {

                amt = amt * -1;

                if (cbtypeid == 1)
                {
                    ecbt = CBCase.eCBTypes.FIRST_CB;
                }
                else if (cbtypeid == 3)
                {
                    ecbt = CBCase.eCBTypes.ARBITRATION_CB;
                }
                else
                {
                    ecbt = CBCase.eCBTypes.UNKNOWN;
                }

            }
            else
            {
                ecbt = CBCase.eCBTypes.UNKNOWN;
            }


            // keep this here. 
            link1.Text = amt.ToString("c");


            ////// format respond by date
            Label lbReplyBy = (Label)e.Row.FindControl("lblRespondByDate");
            if (lbReplyBy != null)
            {

                String strRBD = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RespondByDate"));

                DateTime dt = DateTime.MinValue;

                // the reply by date, we pull from the database, but if its not there, then we calculate it on our own.
                if (string.IsNullOrEmpty(strRBD))
                {
                    int days_to_reply = (rec_type == "R") ? CBCase.DEFAULT_DAYS_TO_RESPOND_RR : CBCase.DEFAULT_DAYS_TO_RESPOND_CB;
                    String strRD = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ReportDate"));
                    dt = DateTime.Parse(strRD).AddDays(days_to_reply);
                }
                else
                {
                    dt = DateTime.Parse(strRBD);
                }


                if ((ecbt == CBCase.eCBTypes.FIRST_CB && amt < 0)
                    || (ecbt == CBCase.eCBTypes.RETRIEVALS && amt > 0)
                    )
                {

                    if (dt.Date < DateTime.Now.Date)
                    {
                        // past due.
                        //lbReplyBy.Text = "Past&nbsp;Due";
                        lbReplyBy.Text = dt.ToString("MM/dd/yyyy");
                        lbReplyBy.ToolTip = "Due Date: " + dt.ToString("MM/dd/yyyy");
                        lbReplyBy.Style.Add("color", "red");
                    }
                    else
                    {
                        //lbReplyBy.Text = dt.ToString("MM/dd/yyyy");
                        lbReplyBy.Font.Bold = true;

                        lbReplyBy.Text = CommonUtility.Util.GetFriendlyDateDiffLeft(dt.Date);
                        lbReplyBy.ToolTip = "Due Date: " + dt.ToString("MM/dd/yyyy");
                        lbReplyBy.Style.Add("color", "green");
                    }

                }
                else
                {
                    lbReplyBy.Text = "N/A";
                }

            }
            Label lbRecommendedRespondByDate = (Label)e.Row.FindControl("lblRecommendedRespondByDate");

            if (string.IsNullOrEmpty(lbReplyBy.Text))
            {
                DateTime dtRecommendedRespondByDate = DateTime.MinValue;
                String strReportDate = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ReportDate"));
                dtRecommendedRespondByDate = DateTime.Parse(strReportDate).AddDays(10);
                lbRecommendedRespondByDate.Text = dtRecommendedRespondByDate.ToString("MM/dd/yyyy");
            }
        }

    }

    protected void grdCCChargebackDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                //this.cbTTLAmount = 0.00M;

                // reset our grand total for this grid.
                //this.GrandTotal = 0m;
                break;

            case DataControlRowType.DataRow:

                string rec_type = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "RecordType"));

                DateTime report_date = CommonUtility.Util.if_d(DataBinder.Eval(e.Row.DataItem, "ReportDate"));
                
                Label lbRecType = (Label)e.Row.FindControl("lblRecordType");

                if (lbRecType.Text == "R")
                {
                    lbRecType.Text = "Retrieval";
                }
                else if (lbRecType.Text == "C")
                {
                    lbRecType.Text = "Chargeback";
                }

                string cbcsid = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "CBCaseStatusID"));
                CBCase.eCBCaseStatus ecbs = CBCase.eCBCaseStatus.UNKNOWN;
                ecbs = (CBCase.eCBCaseStatus)Convert.ToInt32(cbcsid);

                string CanFight = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "CanFight")).ToLower();

                Label link1 = ((Label)e.Row.FindControl("btnAmount"));
                //link1.ForeColor = (link1.Text.IndexOf('(') != -1) ? System.Drawing.Color.Red : System.Drawing.Color.Green;

                decimal amt = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "CBAmount"));

                CBCase.eCBTypes ecbt = CBCase.eCBTypes.UNKNOWN;
                int cbtypeid = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CBType"));

                if (cbtypeid == 10)
                {
                    ecbt = CBCase.eCBTypes.RETRIEVALS;
                }
                else if (cbtypeid == 2)
                {
                    ecbt = CBCase.eCBTypes.SECOND_PRESENTMENT;
                }
                else if (cbtypeid == 1 || cbtypeid == 3)
                {

                    amt = amt * -1;

                    if (cbtypeid == 1)
                    {
                        ecbt = CBCase.eCBTypes.FIRST_CB;
                    }
                    else if (cbtypeid == 3)
                    {
                        ecbt = CBCase.eCBTypes.ARBITRATION_CB;
                    }
                    else
                    {
                        ecbt = CBCase.eCBTypes.UNKNOWN;
                    }

                }
                else
                {
                    ecbt = CBCase.eCBTypes.UNKNOWN;
                }


                // handle display of cbtype column
                Label lbCT = (Label)e.Row.FindControl("lblCBType");
                if (rec_type == "R")
                {
                    lbCT.Text = "Ret";
                }

                link1.ForeColor = (amt < 0) ? System.Drawing.Color.Red : System.Drawing.Color.Green;

                link1.Text = amt.ToString("c");


                ////// format respond by date
                Label lbReplyBy = (Label)e.Row.FindControl("lblRespondByDate");


                if (lbReplyBy != null)
                {

                    String strRBD = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RespondByDate"));

                    DateTime dt = DateTime.Parse(strRBD);

                    if ((ecbt == CBCase.eCBTypes.FIRST_CB && amt < 0) || (ecbt == CBCase.eCBTypes.RETRIEVALS && amt > 0))
                    {
                        if (dt.Date < DateTime.Now.Date)
                        {
                            // past due.
                            //lbReplyBy.Text = "Past&nbsp;Due";
                            lbReplyBy.Text = dt.ToString("MM/dd/yyyy");
                            lbReplyBy.ToolTip = "Due Date: " + dt.ToString("MM/dd/yyyy");
                            lbReplyBy.Style.Add("color", "red");
                        }
                        else
                        {
                            //lbReplyBy.Text = dt.ToString("MM/dd/yyyy");
                            lbReplyBy.Font.Bold = true;

                            lbReplyBy.Text = CommonUtility.Util.GetFriendlyDateDiffLeft(dt.Date);
                            lbReplyBy.ToolTip = "Due Date: " + dt.ToString("MM/dd/yyyy");
                            lbReplyBy.Style.Add("color", "green");
                        }

                    }
                    else
                    {
                        lbReplyBy.Text = "N/A";
                    }

                }

                ///////////// Handle Actions
                /////Ani
                // Label lbRecommendedRespondByDate = (Label)e.Row.FindControl("lblRecommendedRespondBy");
                if (!((Control)sender).ClientID.Contains("WucCBQueue1") && !((Control)sender).ClientID.Contains("WucCBQueue8"))
                {
                    if (!string.IsNullOrEmpty(report_date.ToShortDateString()))
                    {
                        string recommendedRespondByDate = DataBinder.Eval(e.Row.DataItem, "RecommendedRespondBy").ToString();// CommonUtility.Util.if_d( report_date.AddDays(10));
                        this.RecommendedRespondBy = recommendedRespondByDate; //.ToString("MM/dd/yyyy");
                                                                              //lbRecommendedRespondByDate.Text = this.RecommendedRespondBy; //recommendedRespondByDate.ToString("MM/dd/yyyy");

                    }
                }


                string CBTypeDescription = DataBinder.Eval(e.Row.DataItem, "CBTypeDescription").ToString();

                int cbcaseid = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "CBCaseID"), 0);
                string cbcaseuid = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "CBCaseUID"), "");

                string cbrc = DataBinder.Eval(e.Row.DataItem, "CBReasonCode").ToString();

                //string rowuid = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "UID"));

                Literal litCBT = (Literal)e.Row.FindControl("litCBTypeDescrition");
                HyperLink hypOpen = (HyperLink)e.Row.FindControl("hypOpenCase");
                LinkButton lbAccept = (LinkButton)e.Row.FindControl("lbAccept");
                Label lbNone = (Label)e.Row.FindControl("lblNone");
                HyperLink hyView = (HyperLink)e.Row.FindControl("hypView");

                Label lbStatus = (Label)e.Row.FindControl("lblCaseStatus");

                Dictionary<int, CBCaseStatus> di = LookupTableHandler.GetCBCaseStatusAll();

                CBReasonCodes objCBR = null;

                if (rec_type == "R")
                {
                    objCBR = LookupTableHandler.GetRRReasonCode(cbrc);

                    hypOpen.NavigateUrl = string.Format("{0}web/SecureChargebackForms/frmChargebackDispute.aspx?CBCaseUID={1}&OpenCase=RR&PostBackURL={2}", WebUtil.GetBaseUrl(), cbcaseuid, Server.UrlEncode(WebUtil.GetMyUrl()));
                    hypOpen.Attributes.Add("OnClick", "return confirm('Are you sure you want to respond this Retrieval Request?')");

                    lbAccept.CommandName = "accept_rr";
                    lbAccept.OnClientClick = "return confirm('Are you sure you want to accept this Retrieval Request and assume responsibility?')";
                }
                else if (rec_type == "C")
                {
                    objCBR = LookupTableHandler.GetCBReasonCode(cbrc);

                    hypOpen.NavigateUrl = string.Format("{0}web/SecureChargebackForms/frmChargebackDispute.aspx?CBCaseUID={1}&OpenCase=CB&PostBackURL={2}", WebUtil.GetBaseUrl(), cbcaseuid, Server.UrlEncode(WebUtil.GetMyUrl()));
                    hypOpen.Attributes.Add("OnClick", "return confirm('Are you sure you want to dispute this chargeback?')");

                    lbAccept.CommandName = "accept_cb";
                    lbAccept.OnClientClick = "return confirm('Are you sure you want to accept this chargeback and assume responsibility?')";
                }

                if (cbcaseid > 0)
                {
                                        if (CBCase.eCBCaseStatus.NEW == ecbs &&
                            (
                                (rec_type == "C" && ecbt == CBCase.eCBTypes.FIRST_CB && amt < 0)
                                || (rec_type == "R")
                            )
                        )
                    {
                        hypOpen.Visible = true;
                        lbAccept.Visible = true;
                        hyView.Visible = false;
                        lbNone.Visible = false;
                    }
                                        else
                    {
                        hypOpen.Visible = false;
                        lbAccept.Visible = false;
                        hyView.Visible = true;
                        lbNone.Visible = false;

                        if (CBCase.eCBCaseStatus.PENDING == ecbs)
                            lbAccept.Visible = true;

                        hyView.NavigateUrl = string.Format("~/web/SecureChargebackForms/frmChargebackDispute.aspx?CBCaseUID={0}&PostBackUrl={1}"
                            , cbcaseuid
                            , Server.UrlEncode(this.PostBackURL)
                            );
                    }

                    if (ecbs == CBCase.eCBCaseStatus.HIDDEN)
                    {
                        lbStatus.Text = "N/A";
                    }
                    else
                    {
                        if (ecbs == CBCase.eCBCaseStatus.INPROCESS)
                        {
                            lbStatus.Text = "Sent to bank";
                        }
                        else
                        {
                            lbStatus.Text = di[(int)ecbs].CBCaseStatusNameNice;
                        }




                    }


                    switch (ecbs)
                    {
                        case CBCase.eCBCaseStatus.NEW:
                        case CBCase.eCBCaseStatus.PENDING:
                        case CBCase.eCBCaseStatus.UNKNOWN:
                        case CBCase.eCBCaseStatus.HIDDEN:
                            // all good
                            break;

                        case CBCase.eCBCaseStatus.ACCEPTED:

                            LinkButton lbReOpen = (LinkButton)e.Row.FindControl("btnReOpenCase");

                            // only display the button if report date is within 60 days. otherwise, it gets hidden from the new queue.
                            if (report_date.AddDays(Math.Abs(CBCase.MINIMUM_DAYS_AGO_FOR_NEW)) >= DateTime.Now)
                            {
                                lbReOpen.Visible = true;
                            }
                            else
                            {
                                lbReOpen.Visible = false;
                            }
                            break;

                        default:

                            if (lbReplyBy != null)
                                lbReplyBy.Text = "";
                            //if (lbRecommendedRespondByDate != null)
                            //    lbRecommendedRespondByDate.Text = string.Empty;

                            break;
                    }
                }
                else
                {
                    // if it does not have a valid CBCaseID

                    // first determine if we can even perform actions on it
                    // 1) it must be of a valid datasourceid
                    // 2) it must be winnable
                    // 3) it must be of cbtype 1
                    // 4) if the case status is unknown,
                    //          then we can fight it
                    //          if it is not, then it is in process



                    bool is_case_winnable = false; // based off reasoncde.
                    bool is_fightable = false; // based off datasourceid and cbtype


                    int icbcsid = CommonUtility.Util.if_i(cbcsid, 0);
                    string datasource_id = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "DataSourceID"));

                    // determining if it's a winnable reasoncode
                    if (objCBR != null && objCBR.IsWinnable)
                    {
                        is_case_winnable = objCBR.IsWinnable;
                    }

                    // determine if its even fightable
                    CBCase objC = new CBCase();
                    objC.DataSourceID = CommonUtility.Util.if_i(datasource_id, 0);
                    objC.CBType = ecbt;
                    objC.CBAmount = amt * -1; // necessary

                    if (rec_type == "R" || ChargebackFacade.IsChargebackFightable(objC))
                    {
                        if (icbcsid > 0)
                        {
                            lbStatus.Text = di[icbcsid].CBCaseStatusNameNice;
                        }
                        else
                        {
                            //if (ecbt == CBCase.eCBTypes.FIRST_CB)
                            //{
                            //    lbStatus.Text = "New";
                            //}
                            //else
                            //{
                            lbStatus.Text = "N/A";
                            //}

                        }

                        is_fightable = true;
                    }
                    else
                    {
                        lbStatus.Text = "N/A";
                        is_fightable = false;
                    }

                    // flip amount back to database value
                    if (is_fightable && is_case_winnable && ecbt == CBCase.eCBTypes.FIRST_CB && CanFight == "y" && (amt * -1) > 0)
                    {
                        lbAccept.Visible = true;
                        hypOpen.Visible = true;
                        lbNone.Visible = false;
                    }
                    else if (is_fightable && is_case_winnable && rec_type == "R" && CanFight == "y")
                    {
                        lbAccept.Visible = true;
                        hypOpen.Visible = true;
                        hypOpen.Text = "Respond";
                        lbNone.Visible = false;
                    }
                    else
                    {
                        lbAccept.Visible = false;
                        hypOpen.Visible = false;
                        lbNone.Visible = true;
                    }
                }


                // setting the case number link
                HyperLink hyp = (HyperLink)e.Row.FindControl("hypCaseNumber");
                if (cbcaseid > 0)
                {

                    if (ecbs == CBCase.eCBCaseStatus.PENDING)
                    {
                        hyp.NavigateUrl = string.Format("~/web/SecureChargebackForms/frmChargebackDispute.aspx?CBCaseUID={0}&PostBackURL={1}", cbcaseuid, Server.UrlEncode(this.PostBackURL));
                    }
                    else
                    {
                        hyp.NavigateUrl = string.Format("~/web/SecureChargebackForms/frmChargebackDetails.aspx?CBCaseUID={0}&PostBackURL={1}", cbcaseuid, Server.UrlEncode(this.PostBackURL));
                    }
                }
                else
                {

                    if (rec_type == "R")
                    {
                        hyp.NavigateUrl = string.Format("~/web/SecureChargebackForms/frmChargebackDetails.aspx?RRUID={0}"
                                , CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "UID")));

                    }
                    else
                    {

                        // i've noticed, on 2nd presentments, there is no case id. so if there is no case id, then we 
                        // replace the hyperlink with the descritpion and point to the page anyway.

                        hyp.NavigateUrl = string.Format("~/web/SecureChargebackForms/frmChargebackDetails.aspx?CBUID={0}"
                                , CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "UID")));

                        if (ecbt == CBCase.eCBTypes.FIRST_CB)
                        {
                            // don't do anything
                        }
                        else if (ecbt == CBCase.eCBTypes.SECOND_PRESENTMENT)
                        {
                            hyp.Text = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "OrigCaseNumber")).Trim();

                            if (string.IsNullOrEmpty(hyp.Text))
                            {
                                hyp.Text = "View";
                            }
                        }
                        else if (ecbt == CBCase.eCBTypes.ARBITRATION_CB)
                        {
                            hyp.Text = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "cbsequencenumber"));

                        }
                    }



                }


                if (!hyp.NavigateUrl.Contains("PostBackURL"))
                {
                    hyp.NavigateUrl += "&PostBackUrl=" + Server.UrlEncode(PostBackURL);
                }

                string CBTransTypeName = DataBinder.Eval(e.Row.DataItem, "CBTransTypeName").ToString();

                if (CBTransTypeName.ToLower().Trim() != "sale")
                {
                    Label lbCBTransTypeName = (Label)e.Row.FindControl("lblCBTransTypeName");
                    lbCBTransTypeName.Text = CBTransTypeName;
                }


                //int CBType = CommonUtility.Util.if_i(DataBinder.Eval(e.Row.DataItem, "CBType").ToString(), 0);

                //if (CBType != 1 && CBType != 0)
                //{

                //    if (litCBT != null)
                //    {
                //        litCBT.Text = string.Format("<div>{0}</div>", CBTypeDescription);
                //    }
                //}


                Label myCN = (Label)e.Row.FindControl("lblCardNumber");

                if (myCN != null)
                {
                    if (myCN.Text.Length > 4)
                    {
                        myCN.Text = string.Format("....{0}", myCN.Text.Substring(myCN.Text.Length - 4, 4));
                    }
                }

                Literal liCard = (Literal)e.Row.FindControl("litCard");

                string card_type = CommonUtility.Util.if_s(DataBinder.Eval(e.Row.DataItem, "CardTypeID"));

                if (card_type != "0")
                {
                    liCard.Text = string.Format("<div style='background-image:url({1}images/vmad.jpg)' class='cardlogo LOGO{0}'></div>", card_type, WebUtil.GetBaseUrl());
                }


                Label hy2 = (Label)e.Row.FindControl("lblCBReasonCode");

                Literal mylit2 = new Literal();
                mylit2.Text = cbrc;
                hy2.Controls.Add(mylit2);

                if (objCBR != null)
                {

                    Label myl2 = new Label();
                    myl2.Text = objCBR.description;
                    hy2.Controls.Add(myl2);
                }

                //PXP-11220 Rohit Thakur >> Start
                if (!string.IsNullOrEmpty(cbrc) && card_type == "2" && ((cbrc.Trim() == "4840") || (cbrc.Trim() == "4863")))
                    hypOpen.Visible = false;
                //PXP-11220 Rohit Thakur >> End
                ///function return the reasoncode is Allocation type or not for Visa cards by koshlendra for PXP-4448 on 26/03/2018 start
                CBReasonCodes cbrcode = new CBReasonCodes();
              
                if (card_type == "1" && rec_type == "C" && ecbt == CBCase.eCBTypes.FIRST_CB && ChargebackFacade.IsVisaAllocationReasoncode(cbrc,Convert.ToInt32(card_type)))
                {
                 lbReplyBy.Text = "N/A";                 
                 lbReplyBy.Style.Add("color", "black"); 
                 lbReplyBy.ToolTip ="Per Visa, Allocation category cases are not eligible for Dispute.";                 
                 hypOpen.Visible = false;
                }
                ///function return the reasoncode is Allocation type or not for Visa cards by koshlendra for PXP-4448 on 26/03/2018 end
                break;



            case DataControlRowType.Footer:

                Label lbGTA = (Label)e.Row.FindControl("lblGTAmount");
                lbGTA.Text = String.Format("{0:c}", this.GrandTotal);
                break;

            default:
                break;




        }
    }

    protected void grdCCChargebackDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //GridViewRow grdRow = null;

        if (!(e.CommandSource is LinkButton))
            return;

        LinkButton lb = (LinkButton)e.CommandSource;

        HiddenField hf = (HiddenField)lb.Parent.FindControl("hidUID");




        switch (e.CommandName)
        {

            //delete
            case "opencase_cb":
                {

                    if (UserSessions.CurrentMerchant.UseCBMS)
                    {
                        string ChargebackUID = e.CommandArgument.ToString();
                        Response.Redirect(string.Format("{0}web/SecureChargebackForms/frmChargebackDispute.aspx?UID={1}&OpenCase=CB", WebUtil.GetBaseUrl(), ChargebackUID));
                    }
                    else
                    {
                        Response.Redirect("~/web/SecureChargebackForms/frmChargebackSignup.aspx");
                    }
                }

                break;

            case "accept_cb":
                {
                    if (UserSessions.CurrentMerchant.UseCBMS)
                    {

                        string ChargebackUID = e.CommandArgument.ToString();

                        CBCase objCB = DataCBCase.GetChargeback(new Guid(ChargebackUID), UserSessions.CurrentMerchant.SettlePlatformMid);

                        if (objCB != null && objCB.CBCaseID > 0)
                        {

                            if (IsEResponseEnabled)
                            {
                                objCB.CBCaseStatusID = CBCase.eCBCaseStatus.PENDINGACCEPTED;
                                DataCBCase.UpdateCBCase(objCB);
                                DataCBCase.InsertCBCaseStatusLog(objCB.CBCaseID, CBCase.eCBCaseStatus.PENDINGACCEPTED, UserSessions.CurrentUser.UID, "Merchant assumes responsibility");
                                WucMessage1.AddMessageStatus("Your case has been set to Merchant Accepts Liability.");
                            }
                            else
                            {
                                // mark it as merchant assumed.
                                objCB.CBCaseStatusID = CBCase.eCBCaseStatus.ACCEPTED;
                                DataCBCase.UpdateCBCase(objCB);
                                DataCBCase.InsertCBCaseStatusLog(objCB.CBCaseID, CBCase.eCBCaseStatus.ACCEPTED, UserSessions.CurrentUser.UID, "Merchant assumes responsibility");
                                WucMessage1.AddMessageStatus("Chargeback Marked as Accepted");
                            
                            }
                        }
                        else
                        {
                            WucMessage1.AddMessageError("Chargeback Case count not be found.");
                        }


                        // refresh our page.
                        Response.Redirect(WebUtil.GetMyUrl());
                    }
                }
                break;

            case "reopen_cb":
                {
                    if (UserSessions.CurrentMerchant.UseCBMS)
                    {

                        string ChargebackUID = e.CommandArgument.ToString();

                        CBCase objCB = DataCBCase.GetChargeback(new Guid(ChargebackUID), UserSessions.CurrentMerchant.SettlePlatformMid);

                        if (objCB != null && objCB.CBCaseID > 0)
                        {
                            objCB.CBCaseStatusID = CBCase.eCBCaseStatus.NEW;
                            DataCBCase.UpdateCBCase(objCB);
                            DataCBCase.InsertCBCaseStatusLog(objCB.CBCaseID, CBCase.eCBCaseStatus.NEW, UserSessions.CurrentUser.UID, "Merchant re-opens case");
                            WucMessage1.AddMessageStatus("Merchant Re-Opens Case");
                        }
                        else
                        {
                            WucMessage1.AddMessageError("Chargeback Case count not be found.");
                        }


                        // refresh our page.
                        Response.Redirect(WebUtil.GetMyUrl());
                    }
                }
                break;

            //delete
            case "opencase_rr":
                {
                    if (UserSessions.CurrentMerchant.UseCBMS)
                    {
                        string RetrievalUID = e.CommandArgument.ToString();
                        Response.Redirect(string.Format("{0}web/SecureChargebackForms/frmChargebackDispute.aspx?UID={1}&OpenCase=RR", WebUtil.GetBaseUrl(), RetrievalUID));
                    }
                    else
                    {
                        Response.Redirect("~/web/SecureChargebackForms/frmChargebackSignup.aspx");
                    }
                }
                break;

            case "accept_rr":
                {
                    if (UserSessions.CurrentMerchant.UseCBMS)
                    {

                        string RetrievalUID = e.CommandArgument.ToString();

                        CBCase objCB = DataCBCase.GetRetrieval(new Guid(RetrievalUID), UserSessions.CurrentMerchant.SettlePlatformMid);

                        if (objCB != null && objCB.CBCaseID > 0)
                        {

                            if (IsEResponseEnabled)
                            {
                                objCB.CBCaseStatusID = CBCase.eCBCaseStatus.PENDINGACCEPTED;
                                DataCBCase.UpdateCBCase(objCB);
                                DataCBCase.InsertCBCaseStatusLog(objCB.CBCaseID, CBCase.eCBCaseStatus.PENDINGACCEPTED, UserSessions.CurrentUser.UID, "Merchant assumes responsibility");
                                WucMessage1.AddMessageStatus("Your case has been set to Merchant Accepts Liability.");
                            }
                            else
                            {
                                // mark it as merchant assumed.
                                objCB.CBCaseStatusID = CBCase.eCBCaseStatus.ACCEPTED;
                                DataCBCase.UpdateCBCase(objCB);
                                DataCBCase.InsertCBCaseStatusLog(objCB.CBCaseID, CBCase.eCBCaseStatus.ACCEPTED, UserSessions.CurrentUser.UID, "Merchant assumes responsibility");
                                WucMessage1.AddMessageStatus("Retrieval Request Marked as Accepted");
                            }
                        }
                        else
                        {
                            WucMessage1.AddMessageError("Retrieval case could not be found");
                        }


                        // refresh our page.
                        Response.Redirect(WebUtil.GetMyUrl());
                    }

                }
                break;

            default:
                break;
        }
    }

    protected void grdCCChargebackDetail_Sorting(object sender, GridViewSortEventArgs e)
    {
        //this.CurrentPage = 1;

        grdCCChargebackDetail.PageIndex = this.CurrentPage;

        this.SortOrder = e.SortExpression;
        this.m_Prms["@SortOrder"] = e.SortExpression;

        this.SortDirectionSearch = e.SortDirection;
        this.m_Prms["@SortDirection"] = SqlUtil.ConvertSortDirectionToSql(this.SortDirectionSearch);

        this.BindGrid();
    }

    protected void odsChargeBack_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = m_Prms;
    }

    protected void grdCCChargebackDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        //this.cbTTLAmount = 0.00M;
        this.CurrentPage = e.NewPageIndex + 1;
        this.BindGrid();
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.CurrentPage = 1;
        this.PageSize = Convert.ToInt32(cboPageSize.SelectedItem.Value);
        grdCCChargebackDetail.PageIndex = 0;
        this.BindGrid();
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

        string filename_prefix = string.Format("Chargebacks_{0}_{1}", UserSessions.CurrentMerchant.ID.ToString(), CommonUtility.Util.GetDateTimeStamp());


        gvExport.DataSource = odsChargeBack;

        switch (ddl.SelectedValue.Trim().ToLower())
        {
            case "excel":




                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Xlsx(filename_prefix + ".xlsx", gvExport, this.column_hide_after_inclusive);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grdCCChargebackDetail.PageSize = this.PageSize;
                    this.BindGrid();


                    gvExport.AllowPaging = true;
                    gvExport.PageSize = 10000;
                    gvExport.DataBind();

                    FormHandler.Export2Xlsx(filename_prefix + ".xlsx", gvExport, this.column_hide_after_inclusive);

                }


                this.BindGrid();
                break;
            case "csv":


                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2CSV(filename_prefix + ".csv", gvExport, this.column_hide_after_inclusive);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grdCCChargebackDetail.PageSize = this.PageSize;
                    this.BindGrid();

                    gvExport.AllowPaging = true;
                    gvExport.PageSize = 10000;
                    gvExport.DataBind();

                    FormHandler.Export2CSV(filename_prefix + ".csv", gvExport, this.column_hide_after_inclusive);

                }

                break;
            case "tab":


                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.Export2Tab(filename_prefix + ".txt", gvExport, this.column_hide_after_inclusive);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grdCCChargebackDetail.PageSize = this.PageSize;
                    this.BindGrid();


                    gvExport.AllowPaging = true;
                    gvExport.PageSize = 10000;
                    gvExport.DataBind();

                    FormHandler.Export2Tab(filename_prefix + ".txt", gvExport, this.column_hide_after_inclusive);

                }

                break;
            case "pdf":



                if (ddlRange.SelectedIndex == 0)
                {
                    this.BindGrid();
                    gvExport.DataBind();
                    FormHandler.ExportToPDF(gvExport, true, filename_prefix, this.column_hide_after_inclusive);
                }
                else
                {
                    this.CurrentPage = 1;
                    int pagesize = this.PageSize;
                    this.PageSize = PaymentXP.BusinessObjects.Constants.MAX_EXPORT_ROW_LIMIT;
                    grdCCChargebackDetail.PageSize = this.PageSize;
                    this.BindGrid();


                    gvExport.AllowPaging = true;
                    gvExport.PageSize = 10000;
                    gvExport.DataBind();

                    FormHandler.ExportToPDF(gvExport, true, filename_prefix, this.column_hide_after_inclusive);

                }



                break;

        }
    }


}
