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
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System.Collections.Generic;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucCardNumberBlocking : wucBaseDataEntry
    {
        public bool IsWhiteList
        {
            get
            {
                if (ViewState["IsWhiteList"] == null)
                    return false;
                else
                    return Convert.ToBoolean(ViewState["IsWhiteList"]);
            }
            set 
            { 
                ViewState["IsWhiteList"] = value;
            }

        }

        private int CurrentPage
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

        private int PageSize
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

        private Hashtable m_Prms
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

        override protected void OnInit(EventArgs e)
        {
            wucCardNumberBlockingAdd1.RefreshGridCommand += new wucCardNumberBlockingAdd.RefreshGridHandler(RefreshGrid);
            base.OnInit(e);
        }

        private void RefreshGrid()
        {
            dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            this.FormShow("");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsWhiteList)
            {
                pnlRuleOption.Visible = false;
                lblTitle.Text = "Credit Card Number Whitelist";
                lblFXPDesc.Text = "Credit Card Number Whitelist add credit card numbers to the allow list.";
                //lblMyMess.Text = "Credit Cards that are allowed:";
                dlgTransaction.Header.CaptionText = "Add Credit Card to Whitelist";
            }
            else
            {
                lblTitle.Text = "Credit Card Number Blacklist";
                lblFXPDesc.Text = "Credit Card Number Blacklist credit card numbers to the block list.";
                //lblMyMess.Text = "Credit Cards that are currently being blocked:";
                dlgTransaction.Header.CaptionText = "Add Credit Card to Blacklist";
            }

            lblError.Visible = false;

            if (!IsPostBack)
                this.FormShow("");
            
            this.handleGlobalEnable();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            btnAddCard.CssClass = btnAddCard.Enabled ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        }

        protected void handleGlobalEnable()
        {

            if (UserSessions.CurrentMerchant.FraudFilters != null && UserSessions.CurrentMerchant.FraudFilters.Count > 0)
            {
                string key = this.IsWhiteList ? "CardNumberWhiteList" : "IsCardNumberBlocked";

                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey(key))
                {
                    pnlIsCardNumberBlocked.Visible = UserSessions.CurrentMerchant.FraudFilters[key].GlobalEnabled;
                }
            }

            this.Visible = pnlIsCardNumberBlocked.Visible;
        }

        public override void FormClear()
        {
            throw new NotImplementedException();
        }

        public override void FormShow(string ID)
        {
            this.BindGrid();

            string key = this.IsWhiteList ? "CardNumberWhiteList" : "IsCardNumberBlocked";

            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters[key], this.ddlIsCardNumberBlocked, this.lbIsCardNumberBlocked, null, this.EditMode);
        }

        public override bool FormSave()
        {
            bool ret = false;
            
            if (this.IsWhiteList)
            {
                ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.CardNumberWhiteList, Operator.Equal, "1", 0, CommonUtility.Util.if_b(lbIsCardNumberBlocked.CommandArgument, false), UserSessions.CurrentUser.UserName);
            }
            else
            {
                ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.IsCardNumberBlocked, Operator.Equal, "1", this.ddlIsCardNumberBlocked, CommonUtility.Util.if_b(lbIsCardNumberBlocked.CommandArgument, false), UserSessions.CurrentUser.UserName);
            }
            
            return ret;
        }

        private void SaveLog(string DifferenceLog)
        {
            if (!string.IsNullOrEmpty(DifferenceLog))
            {
                DataUser.GetInstance().InsertChangeLog(UserSessions.CurrentMerchant.BusinessDBAName
                    , UserSessions.CurrentUser.UserName
                    , UserSessions.CurrentMerchant.MerchantAppUID
                    , Convert.ToInt32(UserSessions.CurrentMerchant.ID)
                    , "FraudXP"
                    , DifferenceLog
                    , UserSessions.PortalUID
                    );
            }
        }

        public override void FormNew()
        {
            throw new NotImplementedException();
        }

        public override bool FormDelete()
        {
            throw new NotImplementedException();
        }

        protected IEnumerable<string> ValidateFormItems()
        {
            yield return "";
        }

        public override bool FormDataCheck()
        {
            int error_count = 0;

            foreach (string str in this.ValidateFormItems())
            {
                if (str != "")
                {
                    wucMessage1.AddMessageError(str);
                    error_count++;
                }
            }

            return (error_count > 0) ? false : true;

        }

        public override void FormCancel()
        {
            throw new NotImplementedException();
        }

        public override void ToggleButtons()
        {
            lbIsCardNumberBlocked.Enabled = this.EditMode;
            btnAddCard.Enabled = this.EditMode;
            btnAddCard.CssClass = this.EditMode ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        }

        //////////////////////////////////

        protected void btnAddCard_Click(object sender, EventArgs e)
        {
            wucCardNumberBlockingAdd1.FormClear();
            wucCardNumberBlockingAdd1.IsWhiteList = this.IsWhiteList;
            wucCardNumberBlockingAdd1.SetFraudReason(wucCardNumberBlockingAdd1.IsWhiteList);
            dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void lbIsCardNumberBlocked_Click(object sender, EventArgs e)
        {
            lbIsCardNumberBlocked.CommandArgument = (!CommonUtility.Util.if_b(lbIsCardNumberBlocked.CommandArgument, false)).ToString();
            lbIsCardNumberBlocked.CssClass = (CommonUtility.Util.if_b(lbIsCardNumberBlocked.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }

        protected void odsCardBlocking_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters[0] = this.m_Prms;
            e.InputParameters[3] = this.ID;
        }

        protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.CurrentPage = e.NewPageIndex + 1;
            this.BindGrid();
        }

        public void SetDataSource()
        {
            if (m_Prms == null)
                this.m_Prms = new Hashtable();

            if (!m_Prms.ContainsKey("@MerchantID"))
                m_Prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
            else
                m_Prms["@MerchantID"] = UserSessions.CurrentMerchant.ID;

            if (!m_Prms.ContainsKey("@IsWhiteList"))
                m_Prms.Add("@IsWhiteList", this.IsWhiteList);
            else
                m_Prms["@IsWhiteList"] = this.IsWhiteList;

            this.CurrentPage = 1;
            
            grd.PageIndex = 0;
            grd.PageSize = this.PageSize;

            this.BindGrid();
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

            int total = DataGridPaging.GetMerchantCardNumberBlocksCount(m_Prms, 0, 0, this.ID);

            if (this.IsWhiteList)
                lblMyMess.Text = "Total Credit Cards that are allowed: " + total;
            else
                lblMyMess.Text = "Total Credit Cards that are currently being blocked: " + total;
            
            grd.DataBind();

            lblMyMess.Visible = (grd.Rows.Count > 0) ? true : false;
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            int cbnum = CommonUtility.Util.if_i(b.CommandArgument, 0);

            if (cbnum > 0 && b.CommandName == "delete_card")
            {
                DataRisk data = DataAccess.DataRiskDao;
                CreditCardTransaction block = new CreditCardTransaction();

                block.TransID = Convert.ToInt64(cbnum);
                block.MerchantID = UserSessions.CurrentMerchant.ID;
                int rows = DataAccess.DataRiskDao.DeleteCardNumberBlock(block);
            }


            FormShow("");
        }

        protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.CurrentPage = 1;
            this.PageSize = int.Parse(this.ddlPageSize.SelectedValue);

            grd.PageIndex = 0;
            grd.PageSize = this.PageSize;

            this.BindGrid();
        }

        protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Button btnDelete = (Button)e.Row.FindControl("btnDelete");

                if (btnDelete != null)
                {
                    if (this.IsWhiteList)
                        btnDelete.OnClientClick = "return confirm('Are you sure you want to delete this Credit Card from the white list?')";
                    else
                        btnDelete.OnClientClick = "return confirm('Are you sure you want to delete this Credit Card from the blocked list?')";

                    btnDelete.Enabled = this.EditMode;
                    btnDelete.CssClass = this.EditMode ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
                }
            }
        }
    }
}
