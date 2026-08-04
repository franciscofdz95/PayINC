using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

namespace pxp.FormPanels.GatewayPage
{
    public partial class wucGatewayPagePXP : wucBaseDataEntry
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public override void FormShow(string ID)
        {

            int merchant_id = CommonUtility.Util.if_i(UserSessions.CurrentMerchant.ID, 0);

            gvCustomer.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.PXPPostSalePage, eGatewayPageFieldCategory.CustomerInformation);
            gvCustomer.DataBind();

            gvOrder.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.PXPPostSalePage, eGatewayPageFieldCategory.OrderInformation);
            gvOrder.DataBind();

            gvMerchant.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.PXPPostSalePage, eGatewayPageFieldCategory.CustomFieldInformation);
            gvMerchant.DataBind();


            if (!this.EditMode)
            {
                FormHandler.SetControlEditMode(pnlPXPPostSalePage, this.EditMode);
            }
        }

        public override void FormClear()
        {
            this.FormShow("");
        }

        public override bool FormSave()
        {
            List<string> li = new List<string>();


            foreach (GridViewRow gvr in gvCustomer.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");
                li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0"));

            }

            foreach (GridViewRow gvr in gvOrder.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");
                li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0"));

            }

            foreach (GridViewRow gvr in gvMerchant.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");
                TextBox tb = (TextBox)gvr.FindControl("tbCustomName");

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");

                // strip out carot and pipe so it doesn't mess us up.
                li.Add(string.Format("{0}^{1}^{2}^{3}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0", tb.Text.Trim().Replace("^", "").Replace("|", "")));

            }

            string mystr = CommonUtility.Util.implode(li, "|");


            DataGatewayPage.ManageGatewayPageSetting(Convert.ToInt32(UserSessions.CurrentMerchant.ID), mystr);

            // once we save, replace with the old merchantapp with the new one.
            MerchantFacade mf = new MerchantFacade();
            UserSessions.CurrentMerchant = mf.GetMerchantApp(UserSessions.CurrentMerchant.MerchantAppUID);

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
            throw new NotImplementedException();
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

            btnEdit2.Enabled = !btnEdit2.Enabled;
            btnCancel2.Enabled = !btnCancel2.Enabled;
            btnSave2.Enabled = !btnSave2.Enabled;
            btnReset2.Enabled = !btnReset2.Enabled;

        }

        protected void Required_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkReq = (CheckBox)sender;
            CheckBox chkDsp = (CheckBox)pnlPXPPostSalePage.FindControl("Display" + chkReq.ID.Replace("Required", ""));


            if (chkDsp != null)
                chkDsp.Enabled = !chkReq.Checked;

            if (chkReq.Checked && chkDsp != null)
                chkDsp.Checked = chkReq.Checked;

        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            this.EditMode = true;
            this.ToggleButtons();
            this.FormShow("");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (this.FormSave())
            {
                wucMessage1.AddMessageStatus("Virtual Terminal Options Saved");
            }
            else
            {
                wucMessage1.AddMessageError("Error, could not save Field Options");
            }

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



        void Page_PreRender(object sender, EventArgs e)
        {
            btnEdit2.CssClass = (btnEdit2.Enabled) ? "button" : "buttondisabled";
            btnCancel2.CssClass = (btnSave2.Enabled) ? "button" : "buttondisabled";
            btnSave2.CssClass = (btnSave2.Enabled) ? "button" : "buttondisabled";
            btnReset2.CssClass = (btnReset2.Enabled) ? "button" : "buttondisabled";

            if (UserSessions.CurrentMerchant != null)
            {
                if (Convert.ToInt32(UserSessions.CurrentMerchant.ID.Trim().ToString()) == Convert.ToInt32(ConfigurationManager.AppSettings["DemoAccount"].Trim().ToString()))
                {
                    FormHandler.DisableRequiredControlsDemo(this.Panel1, false);
                }
            }


        }

      
        protected void gvCommon_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                GatewayPageItem gpi = (GatewayPageItem)e.Row.DataItem;

                CheckBox cbR = (CheckBox)e.Row.FindControl("IsRequire");
                CheckBox cbV = (CheckBox)e.Row.FindControl("IsVisible");
                
                // first we init both pairs.
                cbR.Visible = true;
                cbR.Enabled = true;
                cbR.Checked = false;

                cbV.Visible = true;
                cbV.Enabled = true;
                cbV.Checked = false;

                // set values from object
                cbV.Checked = gpi.IsVisible;
                cbR.Checked = gpi.IsRequire;

                // if its required, its got to be visible right??
                if (cbR.Checked)
                {
                    cbV.Enabled = false;
                    cbV.Checked = true;
                }

                GridView gv = (GridView)sender;

                switch (gv.ID)
                {
                    case "gvCustomer":

                        switch (gpi.GatewayPageFieldID)
                        {
                            // tol 9/26/2013, we will now allow customers to require/notrequire fields. (except for CVV)
                            //case (int)eGatewayPageField.CustomerName_CustomerInformation:
                            //case (int)eGatewayPageField.BillingAddress_CustomerInformation:
                            //case (int)eGatewayPageField.BillingCity_CustomerInformation:
                            //case (int)eGatewayPageField.BillingState_CustomerInformation:
                            //case (int)eGatewayPageField.BillingZip_CustomerInformation:
                            //case (int)eGatewayPageField.BillingCountry_CustomerInformation:
                            //case (int)eGatewayPageField.Phone_CustomerInformation:
                            //case (int)eGatewayPageField.Email_CustomerInformation:
                            //case (int)eGatewayPageField.CVV_CustomerInformation:

                            //    cbR.Enabled = this.HasAccess();
                            //    break;

                            case (int)eGatewayPageField.IPAddress_CustomerInformation:

                                // hide visibility because its not a form field. (used more for webhost)
                                cbV.Visible = false;
                                break;
                        }

                        break;

                    case "gvOrder":
                        switch (gpi.GatewayPageFieldID)
                        {
                            case (int)eGatewayPageField.ReferenceNumber_OrderInformation:
                                cbR.Enabled = this.HasAccess();
                                break;

                            case (int)eGatewayPageField.ShippingInfo_OrderInformation:
                                cbR.Checked = false;
                                cbR.Visible = false;
                                break;
                        }

                        break;

                    case "gvMerchant":

                        break;
                }

            }
        }

        private bool HasAccess()
        {
            return (this.EditMode
                    && UserSessions.CurrentUser.IsInternal
                    && (UserSessions.CurrentUser.DefaultRoleUID.ToUpper() == Constants.ROLE_RISK
                        || UserSessions.CurrentUser.DefaultRoleUID.ToUpper() == Constants.ROLE_IT
                        || UserSessions.CurrentUser.DefaultRoleUID.ToUpper() == Constants.ROLE_DEPLOYMENT
                        || UserSessions.CurrentUser.DefaultRoleUID.ToUpper() == Constants.ROLE_ADMIN));
        }



        protected void IsVisible_CheckedChanged(object sender, EventArgs e)
        {
            //CheckBox cbV = (CheckBox)sender;
            //CheckBox cbR = (CheckBox)cbV.Parent.FindControl("IsRequire");
            //cbR.Enabled = cbV.Checked;

            //if (!cbR.Enabled)
            //{
            //    cbR.Checked = false;
            //}
        }

        protected void IsRequire_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox cbR = (CheckBox)sender;
            CheckBox cbV = (CheckBox)cbR.Parent.FindControl("IsVisible");

            cbV.Enabled = !cbR.Checked;

            if (cbR.Checked == true)
            {
                cbV.Checked = true;
            }
        }

    }
}