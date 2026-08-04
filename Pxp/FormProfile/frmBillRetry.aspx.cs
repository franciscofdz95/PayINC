using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Text;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data;
using System.Configuration;
using System.Web;

//Facade class to allow User Interface to differentiate what user selected
public class MerchantDeclineCode : DeclineCode
{
    public bool IsSelected { get; set; }
}

public partial class frmBillRetry : frmBaseDataEntry
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        if (UserSessions.CurrentMerchant == null) { throw new System.Exception("Merchant Not Defined"); }
        if (!User.Identity.IsAuthenticated)
        {
            FormHandler.SetSecurity(this.Page);
        }
        //set which menu is active
        this.Master.SetActiveMenu(WebEnums.eMenu.P_BillRetry);

        if (!this.IsPostBack) //first time
        {
            FormShow(UserSessions.CurrentMerchant.ID);
            this.EditMode = false;

            FormHandler.SetControlEditMode(pnlSettings, this.EditMode);
        }
    }

    #region NotImplemented interface methods
    public override Label ErrorDisplay
    {
        get { throw new NotImplementedException(); }
    }

    public override Label RecordDisplay
    {
        get { throw new NotImplementedException(); }
    }

    public override Panel DetailPanel
    {
        get { throw new NotImplementedException(); }
    }

    public override Panel NavigationPanel
    {
        get { throw new NotImplementedException(); }
    }
    #endregion

    public override void FormShow(string ID)
    {
        this.LoadAvailableAndSelectedDeclineCodes(int.Parse(ID));

        BillRetryConfiguration config = PaymentXP.DataObjects.DataBillRetry.GetBillRetryConfigurationList(int.Parse(ID));

        FormBinding.BindObjectToControls(config, pnlSettings);

        FormHandler.SetControlEditMode(pnlSettings, this.EditMode);

        if (this.EditMode)
        {
            this.BillRetryActionID.Enabled = Attempt1DayInterval.SelectedIndex > 0;
            Attempt2DayInterval.Enabled = Attempt2DayInterval.SelectedIndex > 0 || Attempt1DayInterval.SelectedIndex > 0;
            Attempt3DayInterval.Enabled = Attempt3DayInterval.SelectedIndex > 0 || Attempt2DayInterval.SelectedIndex > 0;
        }
    }

    public override void FormClear()
    {
        this.EditMode = false;
        this.Attempt1DayInterval.SelectedIndex = -1;
        this.Attempt2DayInterval.SelectedIndex = -1;
        this.Attempt3DayInterval.SelectedIndex = -1;

        BillRetryActionID.SelectedIndex = 0;

        //Get all Available codes and put them into AvailableCodes control
        ////////////DataTable available_dt = PaymentXP.DataObjects.DataBillRetry.GetAvailableDeclineCodes();

        ////////////this.AvailableCodes.DataSource = available_dt;
        ////////////this.AvailableCodes.DataTextField = "DeclineDesc";
        ////////////this.AvailableCodes.DataValueField = "DeclineCode";
        ////////////this.AvailableCodes.DataBind();

        //////////////Clear Selected Codes
        ////////////this.SelectedCodes.Items.Clear();
    }

    public override bool FormSave()
    {
        if (!FormDataCheck()) { return false; }

        try
        {
            StringBuilder BillRetryList = new StringBuilder();

            if (Attempt1DayInterval.SelectedIndex > 0)
                BillRetryList.Append(Attempt1DayInterval.SelectedValue);

            if (Attempt2DayInterval.SelectedIndex > 0)
                BillRetryList.Append("," + Attempt2DayInterval.SelectedValue);

            if (Attempt3DayInterval.SelectedIndex > 0)
                BillRetryList.Append("," + Attempt3DayInterval.SelectedValue);

            string action = string.Empty;
            if (BillRetryActionID.SelectedIndex > 0)
                action = BillRetryActionID.SelectedValue;

            //get current BillRetry Configuration
            BillRetryConfiguration originalBillRetryConfiguration = PaymentXP.DataObjects.DataBillRetry.GetBillRetryConfigurationList(int.Parse(UserSessions.CurrentMerchant.ID));

            List<DeclineCode> oldDeclineCodes = PaymentXP.DataObjects.DataBillRetry.GetMerchantDeclineCodes(int.Parse(UserSessions.CurrentMerchant.ID));
            string ccDeclineCodes = BuildSelectedDeclineCodeString(PaymentTypes.CC);
            string achDeclineCodes = BuildSelectedDeclineCodeString(PaymentTypes.ACH);

            PaymentXP.DataObjects.DataBillRetry.UpdateBillRetryConfiguration(
                                                                int.Parse(UserSessions.CurrentMerchant.ID),
                                                                BillRetryList.ToString(),
                                                                action,
                                                                ccDeclineCodes,
                                                                achDeclineCodes);

            BillRetryConfiguration newBillRetryConfiguration = PaymentXP.DataObjects.DataBillRetry.GetBillRetryConfigurationList(int.Parse(UserSessions.CurrentMerchant.ID));
            


            //get string of what changed and add to log
            string differenceLog = BillRetryConfiguration.GetDifferences(originalBillRetryConfiguration, newBillRetryConfiguration, oldDeclineCodes, ccDeclineCodes, achDeclineCodes);

            if (!string.IsNullOrEmpty(differenceLog))
            {
                DataUser.GetInstance().InsertChangeLog(UserSessions.CurrentMerchant.BusinessDBAName
                       , UserSessions.CurrentUser.UserName
                       , UserSessions.CurrentMerchant.MerchantAppUID
                       , Convert.ToInt32(UserSessions.CurrentMerchant.ID)
                       , "BillRetryConfiguration"
                       , differenceLog
                       , UserSessions.PortalUID
                       );
            }

            this.EditMode = false;
            this.ToggleButtons();
            FormShow(UserSessions.CurrentMerchant.ID);

            return true;
        }
        catch (System.Exception)
        {
            return false;
        }
    }

    public override void FormNew()
    {
        this.FormClear();
        this.EditMode = true;
        this.ToggleButtons();
    }

    public override bool FormDelete()
    {
        throw new NotImplementedException();
    }

    public override bool FormDataCheck()
    {
        if (Attempt1DayInterval.SelectedIndex != 0)
        {
            if (this.BuildSelectedDeclineCodeString(PaymentTypes.CC) == string.Empty
                && this.BuildSelectedDeclineCodeString(PaymentTypes.ACH) == string.Empty)
            {
                WucMessage1.AddMessageError("This configuration is invalid. Please choose at least one Decline Code.");
                return false;
            }
        }

        return true;
    }

    public override void FormCancel()
    {
        this.EditMode = false;
        FormShow(UserSessions.CurrentMerchant.ID);
        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
        //toggle action buttons
        this.btnEdit.Enabled = !this.btnEdit.Enabled;
        this.btnSave.Enabled = !this.btnSave.Enabled;
        this.btnReset.Enabled = !this.btnReset.Enabled;
        this.btnCancel.Enabled = !this.btnCancel.Enabled;
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (this.btnEdit.Enabled == false || this.btnEdit.Enabled == null)
            this.EditMode = false;
        else
            this.EditMode = true;

        this.ToggleButtons();

        this.FormShow(UserSessions.CurrentMerchant.ID);
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (this.btnEdit.Enabled == false && this.EditMode == true)
        {
           this.FormSave();
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        this.FormCancel();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.FormClear();
    }
   
    protected void Page_PreRender(object sender, EventArgs e)
    {
        btnEdit.CssClass = btnEdit.Enabled ? "button" : "buttondisabled";
        btnSave.CssClass = btnSave.Enabled ? "button" : "buttondisabled";
        btnCancel.CssClass = btnSave.Enabled ? "button" : "buttondisabled";
        btnReset.CssClass = btnReset.Enabled ? "button" : "buttondisabled";

        if (UserSessions.CurrentMerchant != null)
        {

            if (Convert.ToInt32(UserSessions.CurrentMerchant.ID.Trim().ToString()) == Convert.ToInt32(ConfigurationManager.AppSettings["DemoAccount"].Trim().ToString()))
            {
                FormHandler.DisableRequiredControlsDemo(pnlTools, false);

            }
        }
    }
    /// <summary>
    ///PXP-16053 - Page Init Method implemented for Default Disabled buttons (btnSave,btnCancel & btnReset)
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void Page_Init(object sender,EventArgs e)
    {
        btnEdit.Enabled = true;
        btnSave.Enabled = false;
        btnCancel.Enabled = false;
        btnReset.Enabled = false;
    }

    protected void Attempt1DayInterval_SelectedIndexChanged(object sender, EventArgs e)
    {

        this.BillRetryActionID.Enabled = Attempt1DayInterval.SelectedIndex > 0;

        if (Attempt1DayInterval.SelectedIndex == 0)
        {
            Attempt2DayInterval.SelectedIndex = 0;
            Attempt3DayInterval.SelectedIndex = 0;

            this.BillRetryActionID.SelectedIndex = 0;
            //this.BillRetryActionID.SelectedIndex = -1; //per Wilson, we want to support that a customer configures NO RETRY RULE AT ALL but to Cancel the Recurring Rule.
            //this.btnRemoveAll_Click(null, null); //remove all codes b/c it doesn't make sense to have these in this configuration. sma

            Attempt2DayInterval.Enabled = false;
            Attempt3DayInterval.Enabled = false;
        }
        else
        {
            Attempt2DayInterval.Enabled = true;
        }
    }

    protected void Attempt2DayInterval_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Attempt2DayInterval.SelectedIndex == 0)
        {
            Attempt3DayInterval.SelectedIndex = 0;
            Attempt3DayInterval.Enabled = false;
        }
        else
        {
            Attempt3DayInterval.Enabled = true;
        }
    }

    private void LoadAvailableAndSelectedDeclineCodes(int merchantID)
    {
        List<DeclineCode> available_dt = PaymentXP.DataObjects.DataBillRetry.GetAvailableDeclineCodes();
        List<MerchantDeclineCode> list = null;

        if (available_dt != null)
        {
            list = new List<MerchantDeclineCode>();
            foreach (DeclineCode code in available_dt)
            {
                list.Add(new MerchantDeclineCode() { Code = code.Code, DeclineDescription = code.DeclineDescription, PaymentType = code.PaymentType });
            }
        }

        List<DeclineCode> selected_dt = PaymentXP.DataObjects.DataBillRetry.GetMerchantDeclineCodes(merchantID);
        if (selected_dt != null)
        {
            foreach (DeclineCode code in selected_dt)
            {
                foreach (MerchantDeclineCode cd in list)
                {
                    if ((code.PaymentType == cd.PaymentType) && (code.Code == cd.Code))
                    {
                        cd.IsSelected = true;
                        break;
                    }
                }
            }
        }

        this.DeclineCodes.DataSource = list;
        this.DeclineCodes.DataKeyNames = new string[] { "PaymentType", "Code", "DeclineDescription" };
        this.DeclineCodes.DataBind();
    }

    #region Helper Functions

    private string BuildSelectedDeclineCodeString(PaymentXP.BusinessObjects.PaymentTypes paymentType)
    {
        StringBuilder sb = new StringBuilder();
        foreach (GridViewRow row in this.DeclineCodes.Rows)
        {
            if (((CheckBox)row.FindControl("ChkDeclineCode")).Checked)
            {
                if ((PaymentTypes)Enum.Parse(typeof(PaymentTypes), this.DeclineCodes.DataKeys[row.RowIndex].Values["PaymentType"].ToString()) == paymentType)
                {
                    sb.Append(String.Format(",{0}", this.DeclineCodes.DataKeys[row.RowIndex].Values["Code"].ToString()));
                }
            }
        }

        return (sb.ToString().Length > 1) ? sb.ToString().Substring(1) : string.Empty;
    }

    #endregion

    protected void DeclineCodes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox ckx = e.Row.FindControl("ChkDeclineCode") as CheckBox;
            ckx.Checked = ((MerchantDeclineCode)e.Row.DataItem).IsSelected;
        }
    }
}


