using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace pxp.FormPanels.GatewayPage
{
    public partial class wucGatewayPageCHP : wucBaseDataEntry
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!Page.IsPostBack)
            //{
            //    this.FormShow("");
            //}
        }

        public override void FormShow(string ID)
        {
            int merchant_id = CommonUtility.Util.if_i(UserSessions.CurrentMerchant.ID, 0);

            gvCustomer.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.CustomerHostedPage, eGatewayPageFieldCategory.CustomerInformation);
            gvCustomer.DataBind();

            gvBilling.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.CustomerHostedPage, eGatewayPageFieldCategory.BillingAddress);
            gvBilling.DataBind();

            gvShipping.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.CustomerHostedPage, eGatewayPageFieldCategory.ShippingAddress);
            gvShipping.DataBind();

            gvBank.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.CustomerHostedPage, eGatewayPageFieldCategory.BankInformation);
            gvBank.DataBind();

            gvCard.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.CustomerHostedPage, eGatewayPageFieldCategory.CreditCardInformation);
            gvCard.DataBind();

            if (!this.EditMode)
            {
                FormHandler.SetControlEditMode(pnlSettings, this.EditMode);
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

                //if (cbV.Checked)
                //{
                    li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0"));
               // }
            }

            foreach (GridViewRow gvr in gvBilling.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");

                //if (cbV.Checked)
                //{
                    li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0"));
                //}
            }

            foreach (GridViewRow gvr in gvShipping.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");

                //if (cbV.Checked)
                //{
                    li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0"));
                //}
            }


            foreach (GridViewRow gvr in gvBank.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");

                //if (cbV.Checked)
                //{
                    li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0"));
                //}
            }

            foreach (GridViewRow gvr in gvCard.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");

                //if (cbV.Checked)
                //{
                    li.Add(string.Format("{0}^{1}^{2}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0"));
                //}
            }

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

        protected void btnReset_Click(object sender, EventArgs e)
        {
            this.FormClear();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            this.FormCancel();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (this.FormSave())
            {
                wucMessage1.AddMessageStatus("Customer Hosted Information Saved");
            }
            else
            {
                wucMessage1.AddMessageError("Error, could not save Customer Hosted Information");
            }

            Response.Redirect(WebUtil.GetMyUrl());
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            this.EditMode = true;
            this.ToggleButtons();



            this.FormShow("");
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {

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
            }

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
                    FormHandler.DisableRequiredControlsDemo(Panel1, false);

                }
            }

        }

    }
}