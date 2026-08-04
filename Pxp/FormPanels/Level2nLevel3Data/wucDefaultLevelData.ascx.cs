using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using CommonUtility;
using System.Configuration;

namespace pxp.FormPanels.Level2nLevel3Data
{
    public partial class wucDefaultLevelData : wucBaseDataEntry
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        public override void FormShow(string ID)
        {
            int merchant_id = CommonUtility.Util.if_i(UserSessions.CurrentMerchant.ID, 0);

            gvLevel2.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.L2L3Page, eGatewayPageFieldCategory.L2Data);
            gvLevel2.DataBind();

            gvLevel3.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.L2L3Page, eGatewayPageFieldCategory.L3Data);
            gvLevel3.DataBind();

            gvLineItem.DataSource = DataGatewayPage.GetGatewayPageItem(merchant_id, eGatewayPage.L2L3Page, eGatewayPageFieldCategory.LineItemInformation);
            gvLineItem.DataBind();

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
            List<string> errorlist = new List<string>();

            foreach (GridViewRow gvr in gvLevel2.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");
                TextBox defValue = (TextBox)gvr.FindControl("DefaultValue");
                Label DataTypeID = (Label)gvr.FindControl("DataTypeID");

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");                 

                switch(CommonUtility.Util.if_i(DataTypeID.Text,0))
                {
                    case (int)DataType.Number:
                        
                        if (!Validation.IsNumeric(defValue.Text.Trim()) || CommonUtility.Util.if_i(defValue.Text.Trim(),0) < 0)
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text +".");
                        
                            break;

                    case (int)DataType.Boolean:

                            if (!Validation.IsValidBoolean(defValue.Text.Trim()))
                                errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");
                        
                        break;

                    case (int)DataType.Decimal:

                        if ((!Validation.IsNumeric(defValue.Text.Trim(), null) && !Validation.IsCurrency(defValue.Text.Trim(), null)) || CommonUtility.Util.if_dec(defValue.Text.Trim(), 0.0M) < 0.0M)
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");
                        else
                            defValue.Text = CommonUtility.Util.if_dec(defValue.Text.Trim(), 0.0M).ToString("0.00");

                        break;

                    case (int)DataType.String:

                        if (defValue.Text.Trim() == string.Empty || !Validation.IsAlphaNumericSpace(defValue.Text.Trim(),defValue.MaxLength))
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");
                        
                        break;

                }

                li.Add(string.Format("{0}^{1}^{2}^{3}^{4}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0", "",CommonUtility.Util.if_s(defValue.Text)));                

            }

            foreach (GridViewRow gvr in gvLevel3.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");

                DropDownList ShipToCountryCode = (DropDownList)gvr.FindControl("ShipToCountryCode");                
                TextBox DefaultValue = (TextBox)gvr.FindControl("DefaultValue");
                Label DataTypeID = (Label)gvr.FindControl("DataTypeID");

                string defValue = string.Empty;

                if (DefaultValue != null && DefaultValue.Visible)
                    defValue = DefaultValue.Text;
                else if (ShipToCountryCode != null && ShipToCountryCode.Visible)
                    defValue = ShipToCountryCode.SelectedValue;

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");
                HiddenField hifield = (HiddenField)gvr.FindControl("hidGatewayPageFieldID");

                
                switch (CommonUtility.Util.if_i(DataTypeID.Text, 0))
                {
                    case (int)DataType.Number:

                        if (!Validation.IsNumeric(defValue) || CommonUtility.Util.if_i(defValue.Trim(), 0) < 0)
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");

                        break;

                    case (int)DataType.Boolean:

                        if (!Validation.IsValidBoolean(defValue))
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");

                        break;

                    case (int)DataType.Decimal:

                        if ((!Validation.IsNumeric(defValue, null) && !Validation.IsCurrency(defValue.Trim(), null)) || CommonUtility.Util.if_dec(defValue.Trim(), 0.0M) < 0.0M)
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");
                        else
                            defValue = CommonUtility.Util.if_dec(defValue.Trim(), 0.0M).ToString("0.00");

                        break;

                    case (int)DataType.String:

                        if (CommonUtility.Util.if_i(hifield.Value, 0) == (int)eGatewayPageField.ShipFromZip_L3Data || CommonUtility.Util.if_i(hifield.Value, 0) == (int)eGatewayPageField.DestinationZipCode_L3Data)
                        {
                            if (defValue.Trim() == string.Empty || !Validation.InternationalZip(defValue.Trim(), 10))
                                errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");
                        }
                        else
                        {
                            if (defValue.Trim() == string.Empty || !Validation.IsAlphaNumericSpace(defValue.Trim(), null))
                                errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");
                        }

                        break;

                }

                li.Add(string.Format("{0}^{1}^{2}^{3}^{4}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0", "",CommonUtility.Util.if_s(defValue)));
                
            }


            foreach (GridViewRow gvr in gvLineItem.Rows)
            {
                CheckBox cbV = (CheckBox)gvr.FindControl("isVisible");
                CheckBox cbR = (CheckBox)gvr.FindControl("isRequire");
                TextBox defValue = (TextBox)gvr.FindControl("DefaultValue");
                Label DataTypeID = (Label)gvr.FindControl("DataTypeID");

                HiddenField hif = (HiddenField)gvr.FindControl("hidGatewayPageFieldMappingID");
                int fieldId = CommonUtility.Util.if_i(hif.Value,0);
                
                    if(defValue.Text.Trim() == string.Empty)
                        errorlist.Add("Enter a value for " + gvr.Cells[0].Text + ".");
                
                switch (CommonUtility.Util.if_i(DataTypeID.Text, 0))
                {
                    case (int)DataType.Number:

                        if (!Validation.IsNumeric(defValue.Text.Trim()) || CommonUtility.Util.if_i(defValue.Text.Trim(), 0) < 0)
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");
                        
                        if (defValue.Text.Trim() == "0")
                            errorlist.Add(gvr.Cells[0].Text + " cannot be 0.");

                        break;

                    case (int)DataType.Boolean:

                        if (!Validation.IsValidBoolean(defValue.Text.Trim()))
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");


                        if (defValue.Text.Trim() == "0")
                            errorlist.Add(gvr.Cells[0].Text + " cannot be 0.");

                        break;

                    case (int)DataType.Decimal:

                        if ((!Validation.IsNumeric(defValue.Text.Trim(), null) && !Validation.IsCurrency(defValue.Text.Trim(), null)) || CommonUtility.Util.if_dec(defValue.Text.Trim(), 0.0M) < 0.0M)
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");
                        else
                            defValue.Text = CommonUtility.Util.if_dec(defValue.Text.Trim(), 0.0M).ToString("0.00");
                        
                        break;

                    case (int)DataType.String:

                        if (defValue.Text.Trim() == string.Empty || !Validation.IsAlphaNumericSpace(defValue.Text.Trim(), defValue.MaxLength))
                            errorlist.Add("Enter a valid " + gvr.Cells[0].Text + ".");


                        if (defValue.Text.Trim() == "0")
                            errorlist.Add(gvr.Cells[0].Text + " cannot be 0.");

                        break;

                }

                //if (cbV.Checked)
                //{
                li.Add(string.Format("{0}^{1}^{2}^{3}^{4}", CommonUtility.Util.if_i(hif.Value, 0), (cbR.Checked) ? "1" : "0", (cbV.Checked) ? "1" : "0", "",CommonUtility.Util.if_s(defValue.Text)));
                //}
            }

            if(errorlist.Count > 0)
            {
                foreach(string str in errorlist)
                    wucMessage7.AddMessageError(str);
                                
                return false;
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
                UserSessions.CurrentMerchant.LevelDataSettings = DataAccess.DataMerchantAppDao.GetMerchantLevelSettings(UserSessions.CurrentMerchant.ID);

                wucMessage7.AddMessageSuccess("L2/L3 default settings are saved");
                Response.Redirect(WebUtil.GetMyUrl());
            }           
           
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            this.EditMode = true;
            this.ToggleButtons();
                        
            this.FormShow("");
        }

        protected void gvCommon_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                GatewayPageItem gpi = (GatewayPageItem)e.Row.DataItem;

                CheckBox cbR = (CheckBox)e.Row.FindControl("IsRequire");
                CheckBox cbV = (CheckBox)e.Row.FindControl("IsVisible");
                TextBox DefaultValue = (TextBox)e.Row.FindControl("DefaultValue");
                Label DataTypeID = (Label)e.Row.FindControl("DataTypeID");

                // first we init both pairs.
                cbR.Visible = true;
                cbR.Enabled = true;
                cbR.Checked = false;

                cbV.Visible = true;
                cbV.Enabled = true;
                cbV.Checked = false;

                DataTypeID.Style["display"] = "none";

                // set values from object
                cbV.Checked = gpi.IsVisible;
                cbR.Checked = gpi.IsRequire;

                // if its required, its got to be visible
                if (cbR.Checked)
                {
                    cbV.Enabled = false;
                    cbV.Checked = true;
                }

                
                if(gpi.MaxAllowedLength > 0)
                    DefaultValue.MaxLength = gpi.MaxAllowedLength;

                //Destination Country code field should have a dropdown control instead of the default Textbox control.
                if (gpi.GatewayPageFieldID == (int)eGatewayPageField.DestinationCountryCode_L3Data)
                {
                    DropDownList ShipToCountryCode = (DropDownList)e.Row.FindControl("ShipToCountryCode");
                    LookupHandler.LoadAvailableCountries(ShipToCountryCode, false);

                    ShipToCountryCode.Visible = true;
                    DefaultValue.Visible = false;

                    ListHandler.ListFindItem(ShipToCountryCode, gpi.DefaultValue);
                }
            }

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
                    FormHandler.DisableRequiredControlsDemo(this.Panel1, false);

                }
            }
        }

    }
}