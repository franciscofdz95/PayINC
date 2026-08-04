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
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Text;

using Infragistics.WebUI.WebDataInput;

using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;


public partial class frmMerchantAlerts : frmBaseDataEntry
{
    public override Label ErrorDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Label RecordDisplay
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel DetailPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    public override Panel NavigationPanel
    {
        get { throw new Exception("The method or operation is not implemented."); }
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        btnCancel.CssClass = btnSave.Enabled ? "button" : "buttondisabled";
        btnEdit.CssClass = btnEdit.Enabled ? "button" : "buttondisabled";
        btnSave.CssClass = btnSave.Enabled ? "button" : "buttondisabled";

        if (UserSessions.CurrentMerchant != null)
        {
            if (Convert.ToInt32(UserSessions.CurrentMerchant.ID.Trim().ToString()) == Convert.ToInt32(ConfigurationManager.AppSettings["DemoAccount"].Trim().ToString()))
            {
                FormHandler.DisableRequiredControlsDemo(pnlTools, false);

            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        if (!this.IsPostBack)
        {
            this.EditMode = false;
            this.FormShow("");
        }
    }


    protected void ddlAgents_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
    }

    public override void FormShow(string ID)
    {
        wucAlertsnCategories1.MerchantAppUID = ID;
        wucAlertsnCategories1.LoadGrid(this.EditMode);


        FormHandler.SetControlEditMode(wucAlertsnCategories1, this.EditMode);
    }

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        if (!this.FormDataCheck())
            return false;

        wucAlertsnCategories1.FormSave();

        this.EditMode = false;
        this.ToggleButtons();

        return true;
    }

    public override void FormNew()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDelete()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormDataCheck()
    {
        return wucAlertsnCategories1.ValidateConfiguration();
    }

    public override void FormCancel()
    {
        this.EditMode = false;
        FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
        this.Adding = false;
        this.ToggleButtons();
    }

    public override void ToggleButtons()
    {
        btnEdit.Enabled = !btnEdit.Enabled;
        btnSave.Enabled = !btnSave.Enabled;
        btnCancel.Enabled = !btnCancel.Enabled;

    }

    protected void tbrTools_ButtonClicked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;

        string url = string.Empty;
        switch (btn.Text)
        {
            case "Add":
                this.FormNew();
                break;

            case "Save":
                if (this.FormSave())
                {
                    this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
                }
                break;

            case "Refresh":
                this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
                break;

            case "Cancel":
                this.FormCancel();
                break;

            case "Close":
                break;

            case "Delete":
                break;

            case "Edit":
                this.EditMode = true;
                this.FormShow(UserSessions.CurrentMerchant.MerchantAppUID);
                this.ToggleButtons();
                break;

            //case "Send":
            //    this.SendAlert();
            //    break;
        }
    }

    //private void TestSendMerchantAlerts()
    //{
    //    try
    //    {
    //        AlertNotification.SendAlertNotification(true
    //            , "DoNotReply@merituspayment.com"
    //            , UserSessions.CurrentMerchant.MerchantAppUID
    //            , UserSessions.CurrentMerchant.BusinessDBAName
    //            , UserSessions.CurrentMerchant.BusinessLegalName
    //            , "Credit Underwriting Notification"
    //            , "eluxa@merituspayment.com"
    //            , "wnguy@merituspayment.com"
    //            , "Testing"
    //            , " - Approval Request for High Volume Account"
    //            , UserSessions.CurrentMerchant.AgentUID
    //            , UserSessions.CurrentUser.UserName
    //            , string.Empty
    //            , UserSessions.CurrentMerchant.AgentDBA
    //            , UserSessions.CurrentMerchant.Bank);

    //        AlertNotification.SendMerchantAlertReminder("clientservices@merituspayment.com"
    //            , UserSessions.CurrentMerchant.BusinessDBAName
    //            , "Daily Batch Deposit"
    //            , "eluxa@merituspayment.com"
    //            , "ckumbaji@merituspayment.com"
    //            , "something"
    //            , ""
    //            , UserSessions.CurrentMerchant.AgentUID
    //            , ""
    //            , string.Empty);

    //        UserSessions.CurrentMerchant.StatusUID = Constants.QUEUESTATUS_AP_RECEIVED;
    //        AlertNotification.SendApplicationEmail(UserSessions.CurrentMerchant, Constants.QUEUESTATUS_AP_WITHDRAWN, "eluxa");

    //        UserSessions.CurrentMerchant.StatusUID = Constants.QUEUESTATUS_CU_APPROVED;
    //        AlertNotification.SendApplicationEmail(UserSessions.CurrentMerchant, Constants.QUEUESTATUS_AP_WITHDRAWN, "eluxa");

    //        UserSessions.CurrentMerchant.StatusUID = Constants.QUEUESTATUS_CU_DECLINED;
    //        AlertNotification.SendApplicationEmail(UserSessions.CurrentMerchant, Constants.QUEUESTATUS_AP_WITHDRAWN, "eluxa");

    //        UserSessions.CurrentMerchant.StatusUID = Constants.QUEUESTATUS_CS_CANCELLATION;
    //        AlertNotification.SendApplicationEmail(UserSessions.CurrentMerchant, Constants.QUEUESTATUS_AP_WITHDRAWN, "eluxa");

    //        UserSessions.CurrentMerchant.StatusUID = Constants.QUEUESTATUS_CU_IN_REVIEW;
    //        AlertNotification.SendApplicationEmail(UserSessions.CurrentMerchant, Constants.QUEUESTATUS_AP_WITHDRAWN, "eluxa");

    //        UserSessions.CurrentMerchant.StatusUID = Constants.QUEUESTATUS_DP_MERCHANT_ACTIVE;
    //        AlertNotification.SendApplicationEmail(UserSessions.CurrentMerchant, Constants.QUEUESTATUS_AP_WITHDRAWN, "eluxa");

    //        UserSessions.CurrentMerchant.StatusUID = Constants.QUEUESTATUS_CS_CONDUCTED_WELCOME_CALL;
    //        AlertNotification.SendApplicationEmail(UserSessions.CurrentMerchant, Constants.QUEUESTATUS_AP_WITHDRAWN, "eluxa");

    //        UserSessions.CurrentMerchant.StatusUID = Constants.QUEUESTATUS_CS_RECEIVED;
    //        AlertNotification.SendApplicationEmail(UserSessions.CurrentMerchant, Constants.QUEUESTATUS_AP_WITHDRAWN, "eluxa");


    //        //QUEUESTATUS_CU_APPROVED
            

    //    }
    //    catch(Exception ex)
    //    {

    //    }
    //}

    //private void SendAlert()
    //{
    //    DataMerchantApp data = DataAccess.DataMerchantAppDao;
    //    Hashtable prms = new Hashtable();
    //    DataRow dr = null; StringBuilder sb = null;

    //    decimal amount = 0.0M;
    //    string DBAName = string.Empty, MerEmail = string.Empty, AgentUID = string.Empty, PLUID = string.Empty;

    //    prms.Add("@FromDate", DateTime.Today.AddDays(-1));
    //    prms.Add("@ToDate", DateTime.Today.AddDays(-1));

    //    DataTable dt = data.GetBatchDepositMerchants(prms);

    //    for (int i = 0; i < dt.Rows.Count; i++)
    //    {
    //        sb = new StringBuilder();
    //        dr = dt.Rows[i];
    //        AgentUID = dr["AgentUID"].ToString();
    //        MerEmail = "";// dr["MerchantEmail"].ToString();
    //        PLUID = dr["PrivateLabelUID"].ToString();

    //        amount = DataLayer.Field2Dec(dr["DepAmt"]) + DataLayer.Field2Dec(dr["DisAmt"]) + DataLayer.Field2Dec(dr["AdjAmt"]);

    //        sb.Append("<span style='font-size:10.0pt;font-family:Verdana;'>Thank you for choosing %%CompanyName%%. This a report of your batch deposit activity. For greater details, please visit your web portal at %%MerUrl%%.</span><p>");
    //        sb.Append("<table border='1'><tr style='font:bold;'><td>Report Date</td><td>Deposit Amount</td><td>Discount Amount</td><td>Adjustment Amount</td></tr><tr><td>" + dr["ReportDate"].ToString() + "</td><td>" + dr["DepAmt"].ToString() + "</td><td>" + dr["DisAmt"].ToString() + "</td><td>" + dr["AdjAmt"].ToString() + "</td></tr></table></p>");


    //        if (sb.Length > 0 && amount > 0.0M)
    //            AlertNotification.SendMerchantAlertReminder("clientservices@merituspayment.com", DBAName, "Daily Batch Deposit", MerEmail, "ckumbaji@merituspayment.com"/* "rmst@merituspayment.com;underwriting@merituspayment.com"*/, sb.ToString(), "", AgentUID, PLUID, string.Empty);

    //    }

    //}
}
