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

public partial class web_SecureChargebackForms_frmChargebackSearch : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        this.Master.SetTopMenu = Enums.eTopMenu.Chargeback;
        this.Master.SetSideMenu = "Case Search";

        this.Page.Title = "Case Search";
        string strFaxNumberText = WebUtil.GetFaxNumber(ChargebackFacade.GetDataSourceIDByMerchantID(UserSessions.CurrentMerchant.SettlePlatformMid));
        if (!string.IsNullOrEmpty(strFaxNumberText))
        {
            //code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-4-2018 start
            lblFaxNumber.Text = strFaxNumberText;
            //code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-4-2018 end    
            //PXP-13245 by Satyajit on 6/10/2020
            lblMDRFaxNumber.Text = strFaxNumberText;
        }
        WucCBQueue1.SettlePlatformMID = UserSessions.CurrentMerchant.SettlePlatformMid;
        WucCBQueue1.ShowRespondBy = true;
        WucCBQueue1.PostBackURL = WebUtil.GetMyUrl();

        if (!this.IsPostBack)
        {
            this.init_controls();
        }

        if (this.SearchParameters != null && !this.Page.IsPostBack)
        {
            SearchParameter app = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(app, pnlSearch);

            this.Search(true);
        }

        //if (!this.IsPostBack)
        //{
        //    this.LoadChargebackDetail(UserSessions.CurrentMerchant.SettlePlatformMid);
        //}
    }

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        // TOL: todo: add set params here.
    }

    protected void init_controls()
    {
        LookupTableHandler.LoadCBCaseStatus(CaseStatus, true);
        CaseStatus.Items.RemoveAt(5); // index 5 sould be "sent to bank";

        LookupTableHandler.LoadComboCBReasonCodes(ReturnReasonCode, false);
        AmountOperator.SelectedIndex = 2; // set to equals on init load

        LookupTableHandler.LoadComboRRReasonCodes(RRReasonCode, false);

        SearchBeginDate.Value = (new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1));
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.CurrentPage = 1;

        SearchParameter app = new SearchParameter();
        FormBinding.BindControlsToObject(app, pnlSearch);
        this.SearchParameters = app;

        this.Search(false);
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }

    private void FormClear()
    {
        this.SearchParameters = null;
        FormHandler.ClearAllControls(this);

        // reset to normal:
        AmountOperator.SelectedValue = "3"; // "equals"
        AuthCode.Text = "";

        this.Search(false);
    }

    public override void Search(bool IsOnLoad)
    {
        if (IsOnLoad && this.SearchParameters != null)
        {
            SearchParameter app = (SearchParameter)this.SearchParameters;
            FormBinding.BindObjectToControls(app, pnlSearch);
        }


        Hashtable prms = new Hashtable();
        prms.Add("@MID", UserSessions.CurrentMerchant.SettlePlatformMid);

        if (!string.IsNullOrEmpty(CaseStatus.SelectedValue) && Convert.ToInt32(CaseStatus.SelectedValue) > 0)
        {

            if (CaseStatus.SelectedValue == Convert.ToString((int)CBCase.eCBCaseStatus.INPROCESS))
            {
                prms.Add("@CBCaseStatusList",
                    string.Format("{0},{1}",
                        Convert.ToString((int)CBCase.eCBCaseStatus.INPROCESS),
                        Convert.ToString((int)CBCase.eCBCaseStatus.SENTTOBANK)));
            }
            else
            {
                prms.Add("@CBCaseStatusID", Convert.ToInt32(CaseStatus.SelectedValue));
            }

        }

        if (this.ChargebackType.SelectedValue == "R") // retrievals
        {
            prms.Add("@RecordType", "R");

        }
        else if (this.ChargebackType.SelectedValue == "-1") // all
        {
            prms.Add("@RecordType", "B"); // B for both

        }
        else // a chargback type 1,2,3
        {
            prms.Add("@RecordType", "C");
            prms.Add("@CBType", this.ChargebackType.SelectedValue);
        }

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

        if (CaseNumber.Text.Trim() != "")
        {
            prms.Add("@CBSequenceNumber", CaseNumber.Text.Trim());
        }

        if (ReturnReasonCode.SelectedValue != "")
        {
            string crc = ReturnReasonCode.SelectedValue;

            if (crc != "-1")
            {
                prms.Add("@CBReasonCode", crc);
            }
        }

        if (RRReasonCode.SelectedValue != "")
        {
            string rrc = RRReasonCode.SelectedValue;

            if (rrc != "-1")
            {
                prms.Add("@RRReasonCode", rrc);
            }
        }

        if (AmountOperator.SelectedValue != "")
        {
            prms.Add("@AmountOperator", Convert.ToInt32(AmountOperator.SelectedValue));
        }

        prms["@SortDirection"] = SqlUtil.ConvertSortDirectionToSql(this.SortDirectionSearch);

        prms.Add("@AuthCode", string.IsNullOrEmpty(this.AuthCode.Text.Trim()) ? null : this.AuthCode.Text.Trim());

        prms.Add("@ReferenceNumber", string.IsNullOrEmpty(this.ReferenceNumber.Text.Trim()) ? null : this.ReferenceNumber.Text.Trim());

        prms.Add("@CardNoLastFour", string.IsNullOrEmpty(this.Last4CC.Text.Trim()) ? null : this.Last4CC.Text.Trim());
        prms.Add("@CBAmount", string.IsNullOrEmpty(this.wceTransAmount.Text.Trim()) ? null : this.wceTransAmount.Text.Trim());

        if (this.CardType.SelectedIndex != 0)
        {
            prms.Add("@CardTypeList", this.CardType.SelectedValue);
        }

        //if (this.ddlTransType.SelectedIndex != 0)
        //    prms.Add("@CBTransType", this.ddlTransType.SelectedValue);

        prms.Add("@DateSearchBy", SearchBy.SelectedValue);
        prms.Add("@FromDate", Convert.ToDateTime(this.SearchBeginDate.Value));
        prms.Add("@ToDate", Convert.ToDateTime(this.SearchEndDate.Value));

        //prms.Add("@CBCaseID", CommonUtility.Util.GetNumbersFromString(CBCaseID.Text));

        WucCBQueue1.PostBackURL = WebUtil.GetMyUrl();
        WucCBQueue1.SetDataSource(prms, this.PageSize);

    }

}