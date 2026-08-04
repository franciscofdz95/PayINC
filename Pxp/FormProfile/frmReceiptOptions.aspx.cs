using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

public partial class frmReceiptOptions : frmBaseDataEntry
{

    private List<GatewayPageItem> _liGatewayMDF = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        if (UserSessions.CurrentMerchant == null) { throw new System.Exception("Merchant Not Defined"); }

        //set which menu is active
        this.Master.SetActiveMenu(WebEnums.eMenu.P_ReceiptOptions);

        if (!this.IsPostBack) //first time
        {
            bool perform = false;

            perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;

            if (perform == false)
                Response.Redirect("~/frmNoAccess.aspx");

            FormShow(UserSessions.CurrentMerchant.ID);
            this.EditMode = false;

            FormHandler.SetControlEditMode(pnlSettings, this.EditMode);
        }
    }

    #region Implementing frmBaseDataEntry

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

    public override void FormShow(string ID)
    {
        ReceiptConfiguration receiptConfiguration = PaymentXP.DataObjects.DataReceiptConfiguration.GetActiveReceiptConfiguration(int.Parse(ID));

        if (receiptConfiguration == null)
        {
            //save new ReceiptConfiguration
            ReceiptConfiguration form_receiptConfiguration = new ReceiptConfiguration();
            FormBinding.BindControlsToObject(form_receiptConfiguration, pnlSettings);
            int zid = int.Parse(UserSessions.CurrentMerchant.ID);

            DataReceiptConfiguration.InsertReceiptConfiguration
                                                            (
                                                                zid,
                                                                form_receiptConfiguration.EnableCopyToCustomer,
                                                                form_receiptConfiguration.EnableCopyToMerchant,
                                                                form_receiptConfiguration.EnableVoidToCustomer,
                                                                form_receiptConfiguration.EnableVoidToMerchant,
                                                                form_receiptConfiguration.EnableCreditToCustomer,
                                                                form_receiptConfiguration.EnableCreditToMerchant,
                                                                form_receiptConfiguration.EnableDeclinedToCustomer,
                                                                form_receiptConfiguration.EnableDeclinedToMerchant,
                                                                true, //form_receiptConfiguration.IncludeSignatureLine,
                                                                int.Parse(UserSessions.CurrentUser.UserID),
                                                                form_receiptConfiguration.EmailHeader,
                                                                form_receiptConfiguration.EmailFooter,
                                                                form_receiptConfiguration.MerchantEmailCsvTo,
                                                                form_receiptConfiguration.MerchantEmailCsvCc,
                                                                form_receiptConfiguration.MerchantEmailCsvBcc,
                                                                false
                                                            );

            // read again.
            receiptConfiguration = PaymentXP.DataObjects.DataReceiptConfiguration.GetActiveReceiptConfiguration(zid);
        }


        this._liGatewayMDF = DataGatewayPage.GetGatewayPageItem(Convert.ToInt32(UserSessions.CurrentMerchant.ID), eGatewayPage.PXPPostSalePage);

        if (receiptConfiguration != null)
        {
            FormBinding.BindObjectToControls(receiptConfiguration, pnlSettings);
            pnlEmail.Visible = receiptConfiguration.EnableCopyToMerchant || receiptConfiguration.EnableVoidToMerchant || receiptConfiguration.EnableCreditToMerchant || receiptConfiguration.EnableDeclinedToMerchant;

            int merchant_id = CommonUtility.Util.if_i(UserSessions.CurrentMerchant.ID, 0);

            gvTransaction.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.TransactionInformation);
            gvTransaction.DataBind();

            gvCustomer.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.CustomerInformation);
            gvCustomer.DataBind();

            gvOrder.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.OrderInformation);
            gvOrder.DataBind();

            gvMerchant.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.CustomFieldInformation);
            gvMerchant.DataBind();

            //for the new configuration - Mask credit card first 6 digits
            MaskCardNumber.Checked = false;
            
            List<GatewayPageItem> item = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.ReceiptOptionsPage, eGatewayPageFieldCategory.CreditCardInformation);
            if (item != null && item.Count > 0)
            {
                MaskCardNumber.Checked = item[0].IsVisible;
            }

        }
        else
        {
            pnlEmail.Visible = false;
        }

        FormHandler.SetControlEditMode(pnlSettings, this.EditMode);
    }

    protected void gvCommon_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            GatewayPageItem gpi = (GatewayPageItem)e.Row.DataItem;

            //CheckBox cbR = (CheckBox)e.Row.FindControl("IsRequire");
            CheckBox cbV = (CheckBox)e.Row.FindControl("IsVisible");

            //// first we init both pairs.
            //cbR.Visible = true;
            //cbR.Enabled = true;
            //cbR.Checked = false;

            //cbV.Visible = true;
            //cbV.Enabled = true;
            //cbV.Checked = false;

            //// set values from object
            //cbV.Checked = gpi.IsVisible;
            //cbR.Checked = gpi.IsRequire;

            //// if its required, its got to be visible right??
            //if (cbR.Checked)
            //{
            //    cbV.Enabled = false;
            //    cbV.Checked = true;
            //}

            GridView gv = (GridView)sender;

            switch (gv.ID)
            {
                //    case "gvCustomer":

                //        switch (gpi.GatewayPageFieldID)
                //        {
                //            // tol 9/26/2013, we will now allow customers to require/notrequire fields. (except for CVV)
                //            //case (int)eGatewayPageField.CustomerName_CustomerInformation:
                //            //case (int)eGatewayPageField.BillingAddress_CustomerInformation:
                //            //case (int)eGatewayPageField.BillingCity_CustomerInformation:
                //            //case (int)eGatewayPageField.BillingState_CustomerInformation:
                //            //case (int)eGatewayPageField.BillingZip_CustomerInformation:
                //            //case (int)eGatewayPageField.BillingCountry_CustomerInformation:
                //            //case (int)eGatewayPageField.Phone_CustomerInformation:
                //            //case (int)eGatewayPageField.Email_CustomerInformation:
                //            //case (int)eGatewayPageField.CVV_CustomerInformation:

                //            //    cbR.Enabled = this.HasAccess();
                //            //    break;

                //            case (int)eGatewayPageField.IPAddress_CustomerInformation:

                //                // hide visibility because its not a form field. (used more for webhost)
                //                cbV.Visible = false;
                //                break;
                //        }

                //        break;

                //    case "gvOrder":
                //        switch (gpi.GatewayPageFieldID)
                //        {
                //            case (int)eGatewayPageField.ReferenceNumber_OrderInformation:
                //                cbR.Enabled = this.HasAccess();
                //                break;

                //            case (int)eGatewayPageField.ShippingInfo_OrderInformation:
                //                cbR.Checked = false;
                //                cbR.Visible = false;
                //                break;
                //        }

                //        break;

                case "gvMerchant":

                    switch (gpi.GatewayPageFieldID)
                    {
                        case 17: // Custom Field 1
                        case 18: // Custom Field 2
                        case 19: // Custom Field 3
                        case 20: // Custom Field 4
                        case 21: // Custom Field 5
                        case 22: // Custom Field 6
                        case 23: // Custom Field 7
                        case 24: // Custom Field 8
                        case 25: // Custom Field 9
                        case 26: // Custom Field 10
                        case 27: // Custom Field 11
                        case 28: // Custom Field 12
                        case 29: // Custom Field 13
                        case 30: // Custom Field 14
                        case 31: // Custom Field 15
                        case 32: // Custom Field 16
                        case 33: // Custom Field 17
                        case 34: // Custom Field 18
                        case 35: // Custom Field 19
                        case 36: // Custom Field 20
                            cbV.Text = this.GetMDFDisplayName(gpi.GatewayPageFieldID);
                            break;
                    }

                    break;
            }

        }
    }

    private string GetMDFDisplayName(int gatewaypage_field_id)
    {
        GatewayPageItem item = this._liGatewayMDF.Find(x => x.GatewayPageFieldID == gatewaypage_field_id);

        if (item != null)
        {
            return CommonUtility.Util.if_s((item.OverrideFieldName == "" ? null : item.OverrideFieldName), item.FieldName);
        }
        else
        {
            return "";
        }
        
    }


    public override void FormClear()
    {
        this.EnableCopyToCustomer.Checked = false;
        this.EnableCopyToMerchant.Checked = false;
        this.EnableVoidToCustomer.Checked = false;
        this.EnableVoidToMerchant.Checked = false;
        this.EnableCreditToCustomer.Checked = false;
        this.EnableCreditToMerchant.Checked = false;
        this.EnableDeclinedToCustomer.Checked = false;
        this.EnableDeclinedToMerchant.Checked = false;
        this.IncludeSignatureLine.Checked = false;
        this.MerchantEmailCsvTo.Text = "";
        this.MerchantEmailCsvCc.Text = "";
        this.MerchantEmailCsvBcc.Text = "";
        this.EmailHeader.Text = "";
        this.EmailFooter.Text = "";
    }

    public override bool FormSave()
    {
        if (!FormDataCheck()) { return false; }


        try
        {

            if (UserSessions.CurrentReceiptConfiguration != null)
            {
                //edit ReceiptConfiguration
                ReceiptConfiguration form_receiptConfiguration = new ReceiptConfiguration();
                FormBinding.BindControlsToObject(form_receiptConfiguration, pnlSettings);

                DataReceiptConfiguration.UpdateReceiptConfiguration
                                                                (
                                                                    UserSessions.CurrentReceiptConfiguration.ReceiptConfigurationID,
                                                                    int.Parse(UserSessions.CurrentMerchant.ID),
                                                                    form_receiptConfiguration.EnableCopyToCustomer,
                                                                    form_receiptConfiguration.EnableCopyToMerchant,
                                                                    form_receiptConfiguration.EnableVoidToCustomer,
                                                                    form_receiptConfiguration.EnableVoidToMerchant,
                                                                    form_receiptConfiguration.EnableCreditToCustomer,
                                                                    form_receiptConfiguration.EnableCreditToMerchant,
                                                                    form_receiptConfiguration.EnableDeclinedToCustomer,
                                                                    form_receiptConfiguration.EnableDeclinedToMerchant,
                                                                    form_receiptConfiguration.IncludeSignatureLine,
                                                                    true,
                                                                    int.Parse(UserSessions.CurrentUser.UserID),
                                                                    form_receiptConfiguration.EmailHeader,
                                                                    form_receiptConfiguration.EmailFooter,
                                                                    form_receiptConfiguration.MerchantEmailCsvTo,
                                                                    form_receiptConfiguration.MerchantEmailCsvCc,
                                                                    form_receiptConfiguration.MerchantEmailCsvBcc,
                                                                    form_receiptConfiguration.EnableThermalPrinting
                                                                );

            }
            else
            {
                //save new ReceiptConfiguration
                ReceiptConfiguration form_receiptConfiguration = new ReceiptConfiguration();
                FormBinding.BindControlsToObject(form_receiptConfiguration, pnlSettings);

                DataReceiptConfiguration.InsertReceiptConfiguration
                                                                (
                                                                    int.Parse(UserSessions.CurrentMerchant.ID),
                                                                    form_receiptConfiguration.EnableCopyToCustomer,
                                                                    form_receiptConfiguration.EnableCopyToMerchant,
                                                                    form_receiptConfiguration.EnableVoidToCustomer,
                                                                    form_receiptConfiguration.EnableVoidToMerchant,
                                                                    form_receiptConfiguration.EnableCreditToCustomer,
                                                                    form_receiptConfiguration.EnableCreditToMerchant,
                                                                    form_receiptConfiguration.EnableDeclinedToCustomer,
                                                                    form_receiptConfiguration.EnableDeclinedToMerchant,
                                                                    form_receiptConfiguration.IncludeSignatureLine,
                                                                    int.Parse(UserSessions.CurrentUser.UserID),
                                                                    form_receiptConfiguration.EmailHeader,
                                                                    form_receiptConfiguration.EmailFooter,
                                                                    form_receiptConfiguration.MerchantEmailCsvTo,
                                                                    form_receiptConfiguration.MerchantEmailCsvCc,
                                                                    form_receiptConfiguration.MerchantEmailCsvBcc,
                                                                    form_receiptConfiguration.EnableThermalPrinting
                                                                );

            }

            ReceiptConfiguration updated_receiptConfiguration = DataReceiptConfiguration.GetActiveReceiptConfiguration(int.Parse(UserSessions.CurrentMerchant.ID));

            UserSessions.CurrentReceiptConfiguration = updated_receiptConfiguration;

            this.SaveReceiptSettings();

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
        if (this.EnableCopyToMerchant.Checked
            || this.EnableVoidToMerchant.Checked
            || this.EnableCreditToMerchant.Checked
            || this.EnableDeclinedToMerchant.Checked)
        {
            if (this.MerchantEmailCsvTo.Text.Trim().Length == 0)
            {
                WucMessage1.AddMessageError("You chose to enable 'Send Receipt Copy to Merchant'. Please specify the email address to send the Receipt Copy.");
                return false;
            }
        }
        else
        {
            if (this.MerchantEmailCsvTo.Text.Trim().Length > 0)
            {
                WucMessage1.AddMessageError("You chose to disable 'Send Receipt Copy to Merchant'. If you meant to do this, please keep the list of email addresses empty. Otherwise, please check 'Send Receipt Copy to Merchant' and re-insert the email address or list of addresses.");
                return false;
            }
        }

        if (this.MerchantEmailCsvTo.Text.Length > 0)
        {
            string[] emlArray = this.MerchantEmailCsvTo.Text.Split(new char[] { ';' });
            foreach (string e in emlArray)
            {
                if (!CommonUtility.Util.IsValidEmail(e))
                {
                    WucMessage1.AddMessageError("One of the (To) email addresses is in an incorrect format.");
                    return false;
                }
            }
        }

        if (this.MerchantEmailCsvCc.Text.Length > 0)
        {
            string[] emlArray = this.MerchantEmailCsvCc.Text.Split(new char[] { ';' });
            foreach (string e in emlArray)
            {
                if (!CommonUtility.Util.IsValidEmail(e))
                {
                    WucMessage1.AddMessageError("One of the (CC) email addresses is in an incorrect format.");
                    return false;
                }
            }
        }

        if (this.MerchantEmailCsvBcc.Text.Length > 0)
        {
            string[] emlArray = this.MerchantEmailCsvBcc.Text.Split(new char[] { ';' });
            foreach (string e in emlArray)
            {
                if (!CommonUtility.Util.IsValidEmail(e))
                {
                    WucMessage1.AddMessageError("One of the (BCC) email addresses is in an incorrect format.");
                    return false;
                }
            }
        }

        if (this.EmailHeader.Text.Length > this.EmailHeader.MaxLength)
        {
            WucMessage1.AddMessageError("The Email Header is too long. (Max " + this.EmailHeader.MaxLength.ToString() + " characters)");
        }

        if (this.EmailFooter.Text.Length > this.EmailFooter.MaxLength)
        {
            WucMessage1.AddMessageError("The Email Footer is too long. (Max " + this.EmailFooter.MaxLength.ToString() + " characters)");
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

    #endregion

    #region Event Handlers

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        this.EditMode = true;

        this.ToggleButtons();

        this.FormShow(UserSessions.CurrentMerchant.ID);
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        this.FormSave();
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

    #endregion

    #region Ajax Event Handler

    protected void HandleCheckedChanged(object sender, EventArgs e)
    {
        pnlEmail.Visible = EnableCopyToMerchant.Checked || EnableVoidToMerchant.Checked || EnableCreditToMerchant.Checked || EnableDeclinedToMerchant.Checked;

        if (!pnlEmail.Visible)
        {
            this.MerchantEmailCsvTo.Text = string.Empty;
            this.MerchantEmailCsvCc.Text = string.Empty;
            this.MerchantEmailCsvBcc.Text = string.Empty;
        }
    }

    #endregion


    private void SaveReceiptSettings()
    {
        List<string> li = new List<string>();


        foreach (GridViewRow gvr in gvTransaction.Rows)
        {
            CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
            HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");
            li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), "0", (cbV.Checked) ? "1" : "0"));
        }

        foreach (GridViewRow gvr in gvCustomer.Rows)
        {
            CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
            HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");
            li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), "0", (cbV.Checked) ? "1" : "0"));
        }

        foreach (GridViewRow gvr in gvOrder.Rows)
        {
            CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
            HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");
            li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), "0", (cbV.Checked) ? "1" : "0"));
        }

        foreach (GridViewRow gvr in gvMerchant.Rows)
        {
            CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
            HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");

            // strip out carot and pipe so it doesn't mess us up.
            li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), "0", (cbV.Checked) ? "1" : "0"));
        }

        //for the new configuration - Mask credit card first 6 digits
        li.Add(string.Format("{0}^{1}^{2}", (int)eGatewayPageFieldMapping.R_MaskCardNumber, "0", (MaskCardNumber.Checked) ? "1" : "0"));

        string mystr = CommonUtility.Util.implode(li, "|");

        DataGatewayPage.ManageGatewayPageSetting(Convert.ToInt32(UserSessions.CurrentMerchant.ID), mystr);

        // once we save, replace with the old merchantapp with the new one.
        MerchantFacade mf = new MerchantFacade();
        UserSessions.CurrentMerchant = mf.GetMerchantApp(UserSessions.CurrentMerchant.MerchantAppUID);


    }
}
