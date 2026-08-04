using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucBinBlock : wucBaseDataEntry
    {
        #region Properties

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

        #endregion

        protected override void OnInit(EventArgs e)
        {
            this.wucBinBlockingAdd1.RefreshGridCommand += new wucBinBlockAdd.RefreshGridHandler(RefreshGrid);
            base.OnInit(e);
        }

        private void RefreshGrid()
        {
            this.dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            this.FormShow("");
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            this.btnAddBin.CssClass = this.btnAddBin.Enabled ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            this.lblError.Visible = false;

            if (!IsPostBack)
                this.FormShow("");

            this.handleGlobalEnable();
        }

        protected void lbIsBinBlocked_Click(object sender, EventArgs e)
        {
            this.lbIsBinBlocked.CommandArgument = (!CommonUtility.Util.if_b(this.lbIsBinBlocked.CommandArgument, false)).ToString();
            this.lbIsBinBlocked.CssClass = (CommonUtility.Util.if_b(this.lbIsBinBlocked.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }

        protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.CurrentPage = 1;
            this.PageSize = int.Parse(this.ddlPageSize.SelectedValue);

            this.grdBinList.PageIndex = 0;
            this.grdBinList.PageSize = this.PageSize;

            this.BindGrid();
        }

        protected void btnAddBin_Click(object sender, EventArgs e)
        {
            this.wucBinBlockingAdd1.FormClear();
            this.dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            int binListId;

            if (b != null && int.TryParse(b.CommandArgument, out binListId))
                DataAccess.DataRiskDao.DeleteMerchantBinBlock(int.Parse(UserSessions.CurrentMerchant.ID), binListId);
            
            FormShow("");
        }

        protected void odsBinBlocking_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters[0] = this.m_Prms;
            e.InputParameters[3] = this.ID;
        }

        protected void grdBinList_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.CurrentPage = e.NewPageIndex + 1;
            this.BindGrid();
        }

        protected void grdBinList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Button btnDelete = (Button)e.Row.FindControl("btnDelete");

                if (btnDelete != null)
                {
                    btnDelete.OnClientClick = "return confirm('Are you sure you want to delete this Bin from the block list?')";
                    btnDelete.Enabled = this.EditMode;
                    btnDelete.CssClass = this.EditMode ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
                }
            }
        }

        protected void handleGlobalEnable()
        {
            if (UserSessions.CurrentMerchant.FraudFilters != null && UserSessions.CurrentMerchant.FraudFilters.Count > 0)
            {
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("BinBlock"))
                {
                    this.pnlIsBinBlocked.Visible = UserSessions.CurrentMerchant.FraudFilters["BinBlock"].GlobalEnabled;
                }
            }

            this.Visible = this.pnlIsBinBlocked.Visible;
        }

        public void SetDataSource()
        {
            if (m_Prms == null)
                this.m_Prms = new Hashtable();

            if (!m_Prms.ContainsKey("@MerchantID"))
                m_Prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
            else
                m_Prms["@MerchantID"] = UserSessions.CurrentMerchant.ID;

            this.CurrentPage = 1;
            this.grdBinList.PageIndex = 0;
            this.grdBinList.PageSize = this.PageSize;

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

            int total = DataGridPaging.GetMerchantBinBlockCount(m_Prms, 0, 0, this.ID);

            this.grdBinList.DataBind();

            lblMyMess.Text = "Total Bins that are currently being blocked: " + total;
            lblMyMess.Visible = (this.grdBinList.Rows.Count > 0) ? true : false;
        }

        public override void FormClear()
        {
            throw new NotImplementedException();
        }

        public override void FormShow(string ID)
        {
            this.BindGrid();

            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["BinBlock"], this.ddlIsBinBlocked, this.lbIsBinBlocked, null, this.EditMode);
        }

        public override bool FormSave()
        {
            return FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.BinBlock, Operator.Equal, "1", this.ddlIsBinBlocked, CommonUtility.Util.if_b(this.lbIsBinBlocked.CommandArgument, false), UserSessions.CurrentUser.UserName);
        }

        public override void FormNew()
        {
            throw new NotImplementedException();
        }

        public override bool FormDelete()
        {
            throw new NotImplementedException();
        }

        public override bool FormDataCheck()
        {
            throw new NotImplementedException();
        }

        public override void FormCancel()
        {
            throw new NotImplementedException();
        }

        public override void ToggleButtons()
        {
            this.lbIsBinBlocked.Enabled = this.EditMode;
            this.btnAddBin.Enabled = this.EditMode;
            this.btnAddBin.CssClass = this.EditMode ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        }
    }
}