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
using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;
using System.Collections.Generic;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using Meritus.AccountUpdater;
using Meritus.AccountUpdater.Services;

public partial class frmAddLevelData : frmBaseDataEntry
{


    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        pnlCC.GridRowCommand1 += pnlLevelData_GridRowCommand;
    }

    void pnlLevelData_GridRowCommand(object sender, GridViewCommandEventArgs e, decimal total, GridViewRow grdRow)
    {
        btnAdd.Enabled = true;
        btnAdd.CssClass = "button";
    }

    public void ValdiateL3Amount(decimal total)
    {
        TextBox amount = (TextBox)pnlCC.FindControl("Amount");

        if (amount != null)
        {
            decimal amt = 0.0M;
            decimal.TryParse(amount.Text, out amt);

            if (total > amt)
            {
                wucMessage1.AddMessageError("L3 Total cannot exceed the transaction amount.");
                btnAdd.Enabled = true;
                btnAdd.CssClass = "button";
            }
            else if (total < 0)
            {
                wucMessage1.AddMessageError("L3 Total cannot be less than 0.");
                btnAdd.Enabled = true;
                btnAdd.CssClass = "button";
            }

        }
    }

    public long TransID
    {
        get
        {
            if (ViewState["TransID"] != null)
                return (long)ViewState["TransID"];
            else
                return 0;
        }
        set { ViewState["TransID"] = value; }
    }

    public string Transtypeid
    {
        get
        {
            if (ViewState["Transtypeid"] != null)
                return (string)ViewState["Transtypeid"];
            else
                return string.Empty;
        }
        set { ViewState["Transtypeid"] = value; }
    }

    protected void Page_LoadComplete(object sender, EventArgs e)
    {

        Panel pnlSwipeBtn = (Panel)pnlCC.FindControl("pnlSwipeBtn");

        if (pnlSwipeBtn != null)
            pnlSwipeBtn.Visible = false;


    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ((HyperLink)this.Master.FindControl("lnkHome")).CssClass = "active";

        if (Request["PostbackUrl"] != null)
        {
            btnSearch.PostBackUrl = "~/frmError.aspx";

            if (Session["frmAddLevelData_PostBackURL"] != null)
            {
                string SessionValue = Server.UrlDecode(Session["frmAddLevelData_PostBackURL"].ToString());
                string QSValue = Server.UrlDecode(Request.QueryString["PostBackURL"].ToString());

                if (SessionValue == QSValue)
                    btnSearch.PostBackUrl = Request.QueryString["PostBackURL"].ToString();
            }
        }

        MasterPageTransactions m = (MasterPageTransactions)Master;
        m.ReaderFlag = UserSessions.CurrentMerchant.VTCardSwiper;

        TransTypeID CurrentTTID = TransTypeID.None;
        
        if (!this.IsPostBack)
        {
            if (Request["TransTypeID"] != null)
            {
                CurrentTTID = (TransTypeID)Convert.ToInt32(Request["TransTypeID"]);
                Transtypeid = Request["TransTypeID"].ToString();

                ListHandler.ListFindItem(pnlCC.lstTransactionType, Convert.ToString((int)CurrentTTID));
                pnlCC.ShowPaymentFields();
            }

            if (Request["TransID"] != null && Request["EditMode"] != null)  // a charge again, passes exactly these 2 parameters
            {

                pnlCC.DisableAllValidations();
                pnlCC.DisableCustomerLookup();
                this.EditMode = false;
                Hashtable prms = new Hashtable();
                
                CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
                CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));

                if (trans != null)
                {
                    this.CurrentObject = trans;
                    TransID = trans.TransID;
                    FormBinding.BindObjectToControls(trans, pnlCC);
                    
                    Panel pnlDetails = (Panel)pnlCC.FindControl("pnlDetails");
                   
                    if(pnlDetails != null)
                        FormHandler.SetControlEditMode(pnlDetails, false);

                    FormShowData(trans);

                    //switch (CurrentTTID)
                    //{
                    //    case TransTypeID.CCCharge:
                    //    case TransTypeID.CCAuthorize:
                    //    case TransTypeID.CCCaptureOnly:

                    //        break;
                    //}


                    TextBox acct = (TextBox)pnlCC.FindControl("CardNumber");
                    if (acct != null)
                        acct.Text = trans.CardNumberMask;

                    TextBox expdate = (TextBox)pnlCC.FindControl("CardExpDate");
                    if (expdate != null)
                        expdate.Text = trans.CardExpDateMMYY;


                    // check for updated cardnumber and updated exp date
                    if (UserSessions.CurrentMerchant.AccountUpdaterOn)
                    {
                        CardAccountService cas = new CardAccountService(new CardAccountRepository());
                        CardAccount updatedAccount = cas.GetUpdateCardAccount(trans.CardNumber);

                        if (updatedAccount != null)
                        {
                            if (trans.CardNumber.Trim() != updatedAccount.UpdatedCardNumber
                                || trans.CardExpDateMMYY.Trim() != updatedAccount.UpdatedCardExp)
                            {
                                if (acct != null)
                                    acct.Text = updatedAccount.UpdatedCardNumberMask;

                                if (expdate != null)
                                    expdate.Text = updatedAccount.UpdatedCardExp;
                            }
                        }
                    }


                    TextBox amount = (TextBox)pnlCC.FindControl("Amount");
                    amount.Text = trans.Amount.ToString("#,##0.00");

                    HiddenField hfCI = (HiddenField)pnlCC.FindControl("hidCustomerID");
                    hfCI.Value = trans.CustomerID;

                    HiddenField hfCN = (HiddenField)pnlCC.FindControl("hidCustomerName");
                    hfCN.Value = trans.CompanyName;

                    if (!string.IsNullOrEmpty(trans.FreightAmount))
                    {
                        TextBox shippingamount = (TextBox)pnlCC.FindControl("FreightAmount");
                        shippingamount.Text = Convert.ToDecimal(trans.FreightAmount).ToString("#,##0.00");
                    }

                    if (!string.IsNullOrEmpty(trans.TaxAmount))
                    {
                        TextBox taxamount = (TextBox)pnlCC.FindControl("TaxAmount");
                        taxamount.Text = Convert.ToDecimal(trans.TaxAmount).ToString("#,##0.00");
                    }

                    CheckBox taxindicator = (CheckBox)pnlCC.FindControl("chkTaxIndicator");
                    if (trans.TaxIndicator == "2")
                        taxindicator.Checked = true;
                    else
                        taxindicator.Checked = false;

                    bool L2L3Qualified = trans.L2L3Qualified;

                    TextBox CardDesc = (TextBox)pnlCC.FindControl("CardDesc");
                    if (CardDesc != null)
                    {
                        CardDesc.Text = "";
                        if(L2L3Qualified)
                           CardDesc.Text = "Purchasing Card";
                    }

                    Label Desc = (Label)pnlCC.FindControl("Desc");
                    if (Desc != null)
                    {
                      Desc.Attributes.Add("style", "display:none;"); 
                        if (L2L3Qualified)
                           Desc.Attributes.Add("style", "display:inline;");
                    }

                    HtmlGenericControl dvLevelData = (HtmlGenericControl)pnlCC.FindControl("dvLevelData");
                    if (dvLevelData != null)
                    {
                        dvLevelData.Attributes.Add("style", "display:none;");
                        if (L2L3Qualified)
                        {
                            dvLevelData.Attributes.Add("style", "display:inline;");
                            
                            if (UserSessions.CurrentMerchant == null || UserSessions.CurrentMerchant.L2L3Data == false)
                                dvLevelData.Style.Add("display", "none");

                            pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));

                            if (pnlLevelData != null && dvLevelData.Style["display"] != "none")
                            {
                                pnlLevelData.SetRequiredFields();
                            }

                        }
                    }
                    
                    HiddenField hidPurchaseCard = (HiddenField)pnlCC.FindControl("hidIsPurchaseCard");
                    if(hidPurchaseCard != null)
                        hidPurchaseCard.Value = "true";

                }
               
            }
        
            if (UserSessions.CurrentMerchant.LevelDataSettings != null)
            {
                LevelDataFields objLevelDataFields = UserSessions.CurrentMerchant.LevelDataSettings;
                if (!objLevelDataFields.DisplayProductCode && !objLevelDataFields.DisplayTaxRate
                    && !objLevelDataFields.DisplayQuantity && !objLevelDataFields.DisplayDescription)
                    btnAdd.Visible = false;
            }

        }

    }

    private void FormShowData(CreditCardTransaction trans)
    {
        pxp.FormPanels.wucAddEditLevelData pnlLevelData =  ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));
        HtmlGenericControl cnt = ((HtmlGenericControl)pnlCC.FindControl("dvLevelData"));
        if(cnt != null)
            cnt.Attributes.Add("style", "display:inline;");

        if (pnlLevelData != null)
        {
            pnlLevelData.FormShow(trans); // LEVEL2/3 DATA    

        }

    }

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

    public override void FormShow(string ID)
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void ToggleButtons()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormClear()
    {
        pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));

        if (pnlLevelData != null)
            pnlLevelData.FormClear();
    }

    public override bool FormSave()
    {
          pxp.FormPanels.wucAddEditLevelData pnlLevelData =  ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));
          
          //save the level2/3 data and transaction item
          
          bool perform = false;

          if (pnlLevelData != null)
          {
              string error = pnlLevelData.FormDataCheck();

              if (error == string.Empty)
              {
                  error = pnlLevelData.FormSave(TransID);
                  if (error == string.Empty)
                  {
                      wucMessage1.AddMessageSuccess("Successfully saved.");
                      btnAdd.Enabled = true;
                      btnAdd.CssClass = "button";
                  }
                  else
                  {
                      string[] errorlist = error.Split('|');

                      foreach (string item in errorlist)
                          wucMessage1.AddMessageError(item);

                      btnAdd.Enabled = false;
                      btnAdd.CssClass = "buttondisabled";
                  }

                  perform = true;
              }
              else
              {
                  string[] errorlist = error.Split('|');

                  foreach (string item in errorlist)
                      wucMessage1.AddMessageError(item);

                  btnAdd.Enabled = false;
                  btnAdd.CssClass = "buttondisabled";
              }
          }

        return perform;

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
         pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));

         if (pnlLevelData != null)
         {
             string errors = pnlLevelData.FormDataCheck();

             if (errors.Trim() != string.Empty)
             {              
                string[] errorlist = errors.Split('|');

                foreach(string item in errorlist)
                    wucMessage1.AddMessageError(item);

                 return false;
             }
         }

         return true;
    }

    public override void FormCancel()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        btnAdd.Enabled = true;
        btnAdd.CssClass = "button";

        Response.Redirect("frmAddLevelData.aspx?TransID=" + TransID.ToString() + "&EditMode=false&TransTypeID=" + Transtypeid);
    }
    
    protected void btnCalculate_Click(object sender, EventArgs e)
    {
        decimal total = 0.0M;

        pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));

        if (pnlLevelData != null)
        {
            total = pnlLevelData.calculateTransTotal(TransID);

            ValdiateL3Amount(total);

            HtmlGenericControl pnlItems = (HtmlGenericControl)pnlLevelData.TransOrderPanel.FindControl("pnlItems");
            if (pnlItems != null && pnlItems.Style["display"] == "none")
            {
                btnAdd.CssClass = "button";
                btnAdd.Enabled = true;
            }
            else
            {
                 btnAdd.Enabled = false;
                btnAdd.CssClass = "buttondisabled";               
            }
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (this.FormDataCheck())
        {
            this.FormSave();
        }

    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        pxp.FormPanels.wucAddEditLevelData pnlLevelData = ((pxp.FormPanels.wucAddEditLevelData)pnlCC.FindControl("pnlLevelData"));

        if (pnlLevelData != null)
            pnlLevelData.FormNew();
        btnAdd.Enabled = false;
        btnAdd.CssClass = "buttondisabled";
    }

}