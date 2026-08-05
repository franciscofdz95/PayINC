using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using PaymentXP.DataObjects;
using System.Threading;

public partial class frmProcessingHistoryReport : frmBaseSearch
{
      
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            TabControl.InstantiateTemplates();
            EnsureChildControls();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        ((MasterPageReport)this.Master).SetTopMenu = Enums.eTopMenu.Reports;
            ((MasterPageReport)this.Master).SetSideMenu = "Processing History";

            if (!IsPostBack)
            {
                this.DisplayByDefault();

                ViewStateFromDate = wdcFromDate.Date.ToString("MM/yyyy");
                ViewStateToDate = wdcToDate.Date.ToString("MM/yyyy");

                 if (Request.QueryString["fd"] != null)
                     this.ViewStateFromDate = Request.QueryString["fd"];
                 else if (Request.QueryString["td"] != null)
                      this.ViewStateToDate = Request.QueryString["td"];
            }

        }

        private void LoadMerchantProcessDetail(string MID,string FromDate,string ToDate)
        {
            Hashtable prms = new Hashtable();
          
            prms.Add("@PageSize", 50);
            prms.Add("@CurrentPage", 1);
            prms.Add("@StartDate", FromDate);
            prms.Add("@EndDate", ToDate);
            prms.Add("@MerchantID", MID);

            this.btnSearch.Enabled = false;
            this.btnReset.Enabled = false;

            if (TabControl.SelectedIndex == 0)          //To show data in first tab - Processing by MID 
            {
                bool blnIsDataAvailable = true;
                DataTable dtRecords = null;
                try
                {
                    this.MIDFromDt.Text = wdcFromDate.Date.ToString("MM/yyyy");
                    this.MIDToDt.Text = wdcToDate.Date.ToString("MM/yyyy"); 

                    DataSet ds = null;
                    ds = DataCCBatchDeposits.GetProcessingHistoryByMID(prms);
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        dtRecords = ds.Tables[0];
                        FormatMID(dtRecords);
                        DataTable dtRecordTotal = ds.Tables[1];
                        if (dtRecordTotal != null && dtRecordTotal.Rows.Count >= 2)
                        {
                            FormatMIDRecordTotal(dtRecordTotal);
                            dtRecords.Merge(dtRecordTotal, true);
                        }
                        else
                        {
                            blnIsDataAvailable = false;
                        }
                    }
                    else
                    {
                        blnIsDataAvailable = false;
                    }

                    SetByMIDTabs(blnIsDataAvailable, dtRecords);
                }
                catch (Exception)
                {
                    pnlByMID.Visible = false;
                    pnlNoRecordsMID.Visible = false;
                    lblMIDMsg.Visible = true;
                }
            }
            else //To show data in second tab - Processing by Legal 
            {
                
                bool blnIsDataAvailable = true;
                try
                {
                    this.LegalFromDt.Text = wdcFromDate.Date.ToString("MM/yyyy");
                    this.LegalToDt.Text = wdcToDate.Date.ToString("MM/yyyy"); ;

                    DataSet ds2 = null;
                    ds2 = DataCCBatchDeposits.GetProcessingHistoryByLegal(prms);
                    if (ds2 != null)
                    {
                        DataTable dtByLegal = null;
                        if (ds2.Tables[0] != null && ds2.Tables[0].Rows.Count >= 3)
                        {
                            dtByLegal = ds2.Tables[0];
                            DataRow dr = dtByLegal.Rows[dtByLegal.Rows.Count - 1];
                            dr.BeginEdit();
                            dr["Month"] = "Grand Total";
                            dr.EndEdit();
                        }
                        else
                        {
                            blnIsDataAvailable = false;
                        }

                        SetByLegalTabs(blnIsDataAvailable, dtByLegal);
                    }
                  
                }
                catch (Exception)
                {
                    pnlByLegal.Visible = false;
                    pnlNoRecordsLegal.Visible = false;
                    lblLegalMsg.Visible = true;
                }
            }
           
                this.btnSearch.Enabled = true;
                this.btnReset.Enabled = true;
        }


        private void FormatMID(DataTable dtRecords)
        {
            if (dtRecords != null && dtRecords.Rows.Count > 0)
            {
                foreach (DataRow dr in dtRecords.Rows)
                {
                    dr.BeginEdit();
                    dr["Merchant ID"] = String.Concat(dr["Merchant ID"], '\'');
                    dr.EndEdit();
                }
            }
        }

        private void FormatMIDRecordTotal(DataTable dtRecordTotal)
        {
            foreach (DataRow dr in dtRecordTotal.Rows)
            {
                if (dr["Bank"].ToString() == "zz_GrandTotal")
                {
                    dr.BeginEdit();
                    dr["Bank"] = "GrandTotal";
                    dr["Cumulative CB Cnt Ratio"] = DBNull.Value;
                    dr.EndEdit();
                }
                else
                {
                    dr.BeginEdit();
                    dr["Bank"] = "Totals: " + dr["Bank"].ToString();
                    dr["Cumulative CB Cnt Ratio"] = DBNull.Value;
                    dr.EndEdit();
                }
            }
        }

        private void SetByMIDTabs(bool blnDataAvailable, DataTable dtByMID)
        {
            if (blnDataAvailable)
            {

                this.grvByMID.Visible = true;
                this.grvByMID.DataSource = dtByMID;
                this.grvByMID.DataBind();
                pnlByMID.Visible = true;
                lblMIDMsg.Visible = false;
                pnlNoRecordsMID.Visible = false;
            }
            else
            {
                pnlByMID.Visible = false;
                pnlNoRecordsMID.Visible = true;
                lblMIDMsg.Visible = false;
            }
        }

        private void SetByLegalTabs(bool blnDataAvailable, DataTable dtByLegal)
        {
            if (blnDataAvailable)
            {
                this.grvByLegal.Visible = true;
                this.grvByLegal.DataSource = dtByLegal;
                this.grvByLegal.DataBind();
                pnlByLegal.Visible = true;
                pnlNoRecordsLegal.Visible = false;
                lblLegalMsg.Visible = false;
            }
            else
            {
                pnlByLegal.Visible = false;
                pnlNoRecordsLegal.Visible = true;
                lblLegalMsg.Visible = false;
            }
           
        }
          
        private string ViewStateFromDate
        {
            get
            {
                if (ViewState["fd"] != null)
                    return ViewState["fd"].ToString();
                else return string.Empty;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    ViewState["fd"] = DateTime.Now.Date.ToString();  
                }
                else
                {
                    if (!DataLayer.IsDate(value))
                        ViewState["fd"] = DateTime.Now.Date.ToString();  
                    else
                        ViewState["fd"] = value;
                }
            }
        }

        private string ViewStateToDate
        {
            get
            {
                if (ViewState["td"] != null)
                    return ViewState["td"].ToString();
                else return string.Empty;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    ViewState["td"] = DateTime.Now.Date.ToString();      
                }
                else
                {
                    if (!DataLayer.IsDate(value))
                        ViewState["td"] = DateTime.Now.Date.ToString();  
                    else
                        ViewState["td"] = value;
                }
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
               server control at run time. */
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            ResetDataGrids();    
         
            ViewStateFromDate = FirstDayOfNextMonth(wdcFromDate.Date).ToString(); 
            DateTime dtEndOfMonth = FirstDayOfNextMonth(wdcToDate.Date);
            ViewStateToDate = dtEndOfMonth.AddMonths(1).AddSeconds(-1).ToString();

            LoadMerchantProcessDetail(UserSessions.CurrentMerchant.SettlePlatformMid, this.ViewStateFromDate,this.ViewStateToDate);
           
        }

        private static DateTime FirstDayOfNextMonth(DateTime dt)
        {
            DateTime ss = new DateTime(dt.Year, dt.Month, 1);
            return ss;
        }

        private void ResetDataGrids()
        {
            if (TabControl.SelectedIndex == 0)
            {
                if (this.grvByMID.DataSource != null || this.grvByMID.Rows.Count > 0)
                {
                    this.grvByMID.DataSource = null;
                    this.grvByMID.DataBind();
                    this.MIDFromDt.Text = "";
                    this.MIDToDt.Text = "";
                }
              
            }
            else
            {
                if (this.grvByLegal.Rows.Count > 0)
                {
                    this.grvByLegal.DataSource = null;
                    this.grvByLegal.DataBind();
                    this.LegalFromDt.Text = "";
                    this.LegalToDt.Text = "";
                }
                
            } 
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.DisplayByDefault();
        }

        private void DisplayByDefault()
        {
            ViewStateFromDate = wdcFromDate.Date.ToString("MM/yyyy");
            ViewStateToDate = wdcFromDate.Date.ToString("MM/yyyy");

            wdcFromDate.Date = DateTime.Now.AddMonths(-6);
            wdcToDate.Date = DateTime.Now;
            wdcFromDate.EditModeFormat = "MM/yyyy";
            wdcToDate.EditModeFormat = "MM/yyyy";
            pnlByMID.Visible = pnlByLegal.Visible = false;
            pnlNoRecordsMID.Visible = pnlNoRecordsLegal.Visible = true;
            lblLegalMsg.Visible = lblMIDMsg.Visible = false;
        }


        protected void TabControl_SelectedIndexChanged(object sender, Infragistics.Web.UI.LayoutControls.TabSelectedIndexChangedEventArgs e)
        {

            //SelectedTab = (DataTab)TabControl.SelectedIndex;
        }

        protected void btnExpExcelProcessbyMID_Click(object sender, EventArgs e)
        {
            string file = string.Empty;
            file = "Processing by MID  from " + this.MIDFromDt.Text.Replace("/", "-") + "To" + this.MIDToDt.Text.Replace("/", "-") + ".xls";
            //DataTable dt = (DataTable) grvByMID.DataSource;
            FormHandler.Export2Excel(file, grvByMID);
        }

        protected void btnExpExcelProcessbyLegal_Click(object sender, EventArgs e)
        {
            string file = string.Empty;
            file = "Processing by Legal  from " + this.LegalFromDt.Text.Replace("/", "-") + "To" + this.LegalToDt.Text.Replace("/", "-") + ".xls";
            FormHandler.Export2Excel(file, grvByLegal);
        }

    }
