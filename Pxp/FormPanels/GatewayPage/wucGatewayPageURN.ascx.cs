using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

namespace pxp.FormPanels.GatewayPage
{
    public partial class wucGatewayPageURN : wucBaseDataEntry
    {
        public string MerchantEmails        
        {
            set { ViewState["MerchantEmails"] = value; }
            get { return ViewState["MerchantEmails"].ToString(); }
        }

        public bool NotificationSelected
        {
            set { ViewState["NotificationYesNo"] = value; }
            get { return (bool)ViewState["NotificationYesNo"]; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            //pnlAlertContacts.event_click_savesuccess += pnlAlertContacts_event_click_savesuccess;
        }

        protected void pnlAlertContacts_event_click_savesuccess(List<string> liContactID)
        {

            DataGatewayPage.ManageGatewayPageSetting(
                Convert.ToInt32(UserSessions.CurrentMerchant.ID), 
                string.Format("{0}^0^1^^{1}", hidContactEmailListGFMID.Value, CommonUtility.Util.implode(liContactID, ","))
            );
        }

        public override void FormShow(string ID)
        {

            int merchant_id = CommonUtility.Util.if_i(ID, 0);

            if (merchant_id > 0 && UserSessions.CurrentMerchant !=null && UserSessions.CurrentMerchant.ID == ID)
            {

                //lblMerchantEmail.Text = UserSessions.CurrentMerchant.BusinessEmailAddress;

                List<GatewayPageItem> liGPI = DataGatewayPage.GetGatewayPageItem(merchant_id, PaymentXP.BusinessObjects.eGatewayPage.UpcomingRecurringNotification, PaymentXP.BusinessObjects.eGatewayPageFieldCategory.UpcomingRecurringNotificationSettings);

                // bind setttings to page

                if (liGPI != null)
                {
                    foreach (GatewayPageItem item in liGPI)
                    {
                        switch (item.PropertyName.ToLower())
                        {
                            case "notificationid":

                                int notification_id = CommonUtility.Util.if_i(item.DefaultValue, 0);
                                NotificationYesNo.Checked = (notification_id > 0) ? true : false;

                                if (NotificationYesNo.Checked)
                                {
                                    NotificationID.SelectedValue = notification_id.ToString();
                                    //pnlNotifications.Visible = true;
                                }
                                else
                                {
                                    //pnlNotifications.Visible = false;
                                }

                                hidNotificationIDGFMID.Value = item.GatewayPageFieldMappingID.ToString();

                                break;

                            case "notificationdays":
                                NotificationDays.Text = CommonUtility.Util.if_i(item.DefaultValue, 0).ToString();
                                hidNotificationDaysGFMID.Value = item.GatewayPageFieldMappingID.ToString();
                                break;

                            case "enablesilentpost":
                                EnableSilentPost.Checked = CommonUtility.Util.if_b(item.DefaultValue, false);
                                hidEnableSilentPostGFMID.Value = item.GatewayPageFieldMappingID.ToString();
                                break;

                            case "contactemaillist":
                                //lblMerchantEmail.Text = item.DefaultValue;
                                //lblMerchantEmail.Text = UserSessions.CurrentMerchant.BusinessEmailAddress;
                                MerchantEmails = item.DefaultValue;
                                hidContactEmailListGFMID.Value = item.GatewayPageFieldMappingID.ToString();

                                break;
                        }
                    }
                }
                
                //if (!this.EditMode)
                //{
                //    FormHandler.SetControlEditMode(pnlNotify, this.EditMode);
                //}

            }

        }

        public override void FormClear()
        {
            this.FormShow("");
        }

        public override bool FormSave()
        {
            List<string> li = new List<string>();

            /*
             *     ,dbo.fn_ParseSubStringByDelimPos(StrValue, '^', 0) AS GatewayPageFieldMappingID
                   ,dbo.fn_ParseSubStringByDelimPos(StrValue, '^', 1) AS IsRequire
                   ,dbo.fn_ParseSubStringByDelimPos(StrValue, '^', 2) AS IsDisplay
                   ,dbo.fn_ParseSubStringByDelimPos(StrValue, '^', 3) AS OverrideFieldName
                   ,dbo.fn_ParseSubStringByDelimPos(StrValue, '^', 4) AS DefaultValue
             */
            NotificationYesNo.Checked = NotificationSelected;

            if (NotificationYesNo.Checked)
            {
                li.Add(string.Format("{0}^0^1^^{1}", hidNotificationIDGFMID.Value, NotificationID.SelectedValue));
            }
            else
            {
                li.Add(string.Format("{0}^0^1^^{1}", hidNotificationIDGFMID.Value, "0"));
            }

            li.Add(string.Format("{0}^0^1^^{1}", hidNotificationDaysGFMID.Value, NotificationDays.Text));
            li.Add(string.Format("{0}^0^1^^{1}", hidEnableSilentPostGFMID.Value, (EnableSilentPost.Checked) ? "1" : "0"));
            li.Add(string.Format("{0}^0^1^^{1}", hidContactEmailListGFMID.Value, MerchantEmails));

            string mystr = CommonUtility.Util.implode(li, "|");

            DataGatewayPage.ManageGatewayPageSetting(Convert.ToInt32(UserSessions.CurrentMerchant.ID), mystr);

            return true;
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
            return true;
        }

        public string CheckFormData()
        {
            if (NotificationYesNo.Checked && !CommonUtility.Util.IsValidInt32(NotificationDays.Text))
            {
                return "Notification Days must be a valid integer";
            }

            return string.Empty;
        }

        public override void FormCancel()
        {
            this.EditMode = false;
            FormShow("");
            this.Adding = false;
            this.ToggleButtons();
        }

        public override void ToggleButtons()
        {

            //btnEdit2.Enabled = !btnEdit2.Enabled;
            //btnCancel2.Enabled = !btnCancel2.Enabled;
            //btnSave2.Enabled = !btnSave2.Enabled;
            //btnReset2.Enabled = !btnReset2.Enabled;

        }


        protected void btnEdit_Click(object sender, EventArgs e)
        {
            //this.EditMode = true;
            //this.ToggleButtons();
            //this.FormShow("");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            this.FormSave();
            //{
            //    wucMessage1.AddMessageStatus("Virtual Terminal Options Saved");
            //}
            //else
            //{
            //    wucMessage1.AddMessageError("Error, could not save Field Options");
            //}

            Response.Redirect(WebUtil.GetMyUrl());

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            this.FormCancel();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.FormClear();
        }

        public void EnableNotification(bool isChecked)
        {
            NotificationYesNo.Checked = isChecked;
            pnlNotifications.Visible = isChecked;
        }

        //protected void NotificationYesNo_CheckedChanged(object sender, EventArgs e)
        //{

        //    pnlNotifications.Visible = NotificationYesNo.Checked;

        //}

        //protected void lnkEmailTo_Click(object sender, EventArgs e)
        //{


        //    // list of existing contacss: alertContacts
        //    string current_list = "";
        //    pnlAlertContacts.SetDataSource(Convert.ToInt32( UserSessions.CurrentMerchant.ID), 0, Constants.PAYMENTXP_PORTAL, current_list);

        //    dlgContacts.Header.CaptionText = "Upcoming Recurring Email Notifications";
        //    dlgContacts.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

            
        //}



    }
}