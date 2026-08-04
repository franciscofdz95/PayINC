using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections;
using PaymentXP.Facade;

namespace pxp.FormPanels.FraudXP
{
    public partial class wucIPNegativeList : wucBaseDataEntry
    {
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LookupHandler.FraudReasons(ReasonID);
                this.FormShow("");
            }

            this.handleGlobalEnable();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            this.btnIPAddress.CssClass = this.btnIPAddress.Enabled ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        }

        protected void handleGlobalEnable()
        {
            if (UserSessions.CurrentMerchant.FraudFilters != null && UserSessions.CurrentMerchant.FraudFilters.Count > 0)
            {
                if (UserSessions.CurrentMerchant.FraudFilters.ContainsKey("IsIPBlocked"))
                {
                    pnlIsIPBlocked.Visible = UserSessions.CurrentMerchant.FraudFilters["IsIPBlocked"].GlobalEnabled;
                }
            }
            

            this.Visible = pnlIsIPBlocked.Visible;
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

            grd.PageIndex = 0;
            grd.PageSize = this.PageSize;

            this.BindGrid();
        }

        public override void FormShow(string ID)
        {
            this.FormClear();

            //grd.DataBind();

            //lblMyMess.Visible = (grd.Rows.Count > 0) ? true : false;

            this.BindGrid();

            FXPConfiguration.ShowBasicFXPRule(UserSessions.CurrentMerchant, UserSessions.CurrentMerchant.FraudFilters["IsIPBlocked"], this.ddlIsIPBlocked, this.lbIsIPBlocked, null, this.EditMode);

        }

        public override void FormClear()
        {
            A1.Text = string.Empty;
            A2.Text = string.Empty;
            A3.Text = string.Empty;
            A4.Text = string.Empty;
            ReasonID.SelectedIndex = -1;
            ReasonDesc.Text = string.Empty;
            TransID.Text = string.Empty;
        }

        public override bool FormSave()
        {
            bool ret = false;

            ret &= FXPConfiguration.SaveBasicFXPRule(UserSessions.CurrentMerchant, FilterType.IsIPBlocked, Operator.Equal, "1", this.ddlIsIPBlocked, CommonUtility.Util.if_b(lbIsIPBlocked.CommandArgument, false), UserSessions.CurrentUser.UserName);

            return ret;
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
            lbIsIPBlocked.Enabled = this.EditMode;
            btnAddIP.Enabled = this.EditMode;
            btnIPAddress.Enabled = this.EditMode;
            btnIPAddress.CssClass = this.EditMode ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
        }

        //////////////////////////////////

        protected void btnAddIPAddress_Click(object sender, EventArgs e)
        {
            dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void lbIsIPBlocked_Click(object sender, EventArgs e)
        {
            lbIsIPBlocked.CommandArgument = (!CommonUtility.Util.if_b(lbIsIPBlocked.CommandArgument, false)).ToString();
            lbIsIPBlocked.CssClass = (CommonUtility.Util.if_b(lbIsIPBlocked.CommandArgument, false)) ? FXPConfiguration.CSS_SLIDER_ON : FXPConfiguration.CSS_SLIDER_OFF;
        }

        protected void odsIPBlocking_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            //Hashtable prms = new Hashtable();
            //prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            //e.InputParameters[0] = prms;

            e.InputParameters[0] = this.m_Prms;
            e.InputParameters[3] = this.ID;
        }

        protected void grd_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.CurrentPage = e.NewPageIndex + 1;
            this.BindGrid();
        }

        protected void btnAddIP_Click(object sender, EventArgs e)
        {
            byte ip;

            if (!(byte.TryParse(A1.Text, out ip) 
                && byte.TryParse(A2.Text, out ip) 
                && byte.TryParse(A3.Text, out ip) 
                && byte.TryParse(A4.Text, out ip)))
            {
                lblError.Text = "Please enter a valid IP Address.";
                return;
            }
            
            try
            {
                IPBlock block = new IPBlock();

                block.MerchantID = UserSessions.CurrentMerchant.ID;
                block.A1 = A1.Text;
                block.A2 = A2.Text;
                block.A3 = A3.Text;
                block.A4 = A4.Text;
                block.DateUpdated = DateTime.Now;
                block.UserUpdated = UserSessions.CurrentUser.UserName;
                block.ReasonID = ReasonID.SelectedValue;
                block.ReasonDesc = ReasonDesc.Text;

                int rows = DataAccess.DataRiskDao.InsertIPBlock(block);

                if (rows == -1)
                {
                    lblError.Text = "Could not add IP Address. Make sure it's not a duplicate.";
                }
                else
                {
                    dlgTransaction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                }
            }
            catch
            {

            }

            FormShow("");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            int ipblockid = CommonUtility.Util.if_i(b.CommandArgument, 0);

            if (ipblockid > 0 && b.CommandName == "delete_ipaddress")
            {
                DataRisk data = DataAccess.DataRiskDao;
                IPBlock block = new IPBlock();

                block.IPBlockID = ipblockid.ToString();
                block.MerchantID = UserSessions.CurrentMerchant.ID;
                int rows = DataAccess.DataRiskDao.DeleteIPBlock(block);
            }

            FormShow("");
        }

        protected void TransID_TextChanged(object sender, EventArgs e)
        {
            long transId;

            if (long.TryParse(TransID.Text, out transId))
            {
                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, transId);

                if (trans != null)
                {
                    string[] strIP = trans.CustomerIP.Replace('(', ' ').Replace(')', ' ').Trim().Split('.');

                    if (strIP.Length == 4)
                    {
                        A1.Text = strIP[0];
                        A2.Text = strIP[1];
                        A3.Text = strIP[2];
                        A4.Text = strIP[3];
                    }
                    else
                    {
                        lblError.Text = "No IP address is associated with this Transaction. Please enter an IP address or new transaction.";
                    }
                }
                else
                {
                    lblError.Text = "Transaction ID does not exist.";
                }
            }
            else
            {
                lblError.Text = "Please enter a valid Transaction ID.";
            }
        }

        protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.CurrentPage = 1;
            this.PageSize = int.Parse(this.ddlPageSize.SelectedValue);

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

            int total = DataGridPaging.GetMerchantIPBlockCount(m_Prms, 0, 0, this.ID);
            lblMyMess.Text = "Total IP Addresses that are currently being blocked: " + total;

            grd.DataBind();

            lblMyMess.Visible = (grd.Rows.Count > 0) ? true : false;
        }

        protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Button btnDelete = (Button)e.Row.FindControl("btnDelete");
                if (btnDelete != null)
                {
                    btnDelete.Enabled = this.EditMode;
                    btnDelete.CssClass = this.EditMode ? FXPConfiguration.BTN_ENABLE : FXPConfiguration.BTN_DISABLE;
                }
            }
        }
    }
}
