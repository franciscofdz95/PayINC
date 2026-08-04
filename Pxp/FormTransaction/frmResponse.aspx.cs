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

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class frmResponse : frmBaseDataEntry
{

    public int MerchantID
    {
        get { return (UserSessions.CurrentMerchant != null) ? Convert.ToInt32(UserSessions.CurrentMerchant.ID) : 0; }

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            
            switch (Request.QueryString["Type"].ToString())
            { 
                case "ACH":
                    MultiView1.SetActiveView(vwACH);
                    this.LoadACHResponse();
                    break;
                case "CC":
                case "PayPal":
                    MultiView1.SetActiveView(vwCC);
                    LoadCCResponse();
                    break;
                case "ACHRecurring":
                    MultiView1.SetActiveView(vwACHRecurring );
                    this.LoadACHRecurringResponse();
                    break;
                case "CCRecurring":
                    MultiView1.SetActiveView(vwCCRecurring);
                    this.LoadCCRecurringResponse();
                    break;
            }
        }
    }

    private void LoadACHResponse()
    {
        AchTransactionFacade facade = new AchTransactionFacade();
        AchTransaction trans = facade.GetAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request.QueryString["TransID"]));

        pnlACH.FormShow(trans);     

    }

    private void LoadACHRecurringResponse()
    {
        AchTransactionFacade facade = new AchTransactionFacade();
        AchTransaction trans = facade.GetRecurringAchTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request["RecurID"]));

        FormBinding.BindObjectToControls(trans, pnlACHRecurring);
        FormBinding.BindObjectToControls(trans.Schedule, pnlACHRecurring);

        TextBox Amount = (TextBox)FormBinding.FindFormControl(pnlACHRecurring, "Amount");
        Amount.Text = Math.Round(trans.Amount, 2).ToString();

        HyperLink lnkReceipt = (HyperLink)FormBinding.FindFormControl(pnlACHRecurring, "lnkReceipt");
        lnkReceipt.NavigateUrl = "~/FormTransaction/frmRecurringAchReceipt.aspx?RecurID=" + trans.TransID.ToString();

        string TransTypeID = Convert.ToInt32(trans.TransTypeID).ToString();
        TextBox TransType = (TextBox)FormBinding.FindFormControl(pnlACHRecurring, "TransType");
        TransType.Text = TransTypeID;

        TextBox lblPaymentType = (TextBox)FormBinding.FindFormControl(pnlACHRecurring, "PaymentType");
        TextBox lblBankAccountType = (TextBox)FormBinding.FindFormControl(pnlACHRecurring, "BankAccountType");

        if (TransTypeID.Substring(0, 1) == "2")
            lblBankAccountType.Text = "Checking";
        else
            lblBankAccountType.Text = "Savings";

        if (TransTypeID.Substring(1, 1) == "2")
            lblPaymentType.Text = "Credit";
        else
            lblPaymentType.Text = "Sale";
    }

    private void LoadCCResponse()
    {
        CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
        CreditCardTransaction trans = facade.GetCCTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request["TransID"]));

        if (trans == null)
        {
            return;
        }

        pnlCC.FormShow(trans);

    }

    private void LoadCCRecurringResponse()
    { 
            CreditCardTransactionFacade facade = new CreditCardTransactionFacade();
            CreditCardTransaction trans = facade.GetCCRecurringTransaction(UserSessions.CurrentMerchant.ID, Convert.ToInt64(Request["RecurID"]));

            FormBinding.BindObjectToControls(trans, pnlCCRecurring);

            pnlCCRecurring.SetScheduleObj(trans.Schedule);
            

            TextBox Amount = (TextBox)FormBinding.FindFormControl(pnlCCRecurring, "Amount");
            Amount.Text = Math.Round(trans.Amount, 2).ToString();

            HyperLink lnkReceipt = (HyperLink)FormBinding.FindFormControl(pnlCCRecurring, "lnkReceipt");
            lnkReceipt.NavigateUrl = "~/FormTransaction/frmRecurringCCReceipt.aspx?RecurID=" + trans.TransID.ToString();
        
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

    public override void FormClear()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override bool FormSave()
    {
        throw new Exception("The method or operation is not implemented.");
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
        throw new Exception("The method or operation is not implemented.");
    }

    public override void FormCancel()
    {
        throw new Exception("The method or operation is not implemented.");
    }

    public override void ToggleButtons()
    {
        throw new Exception("The method or operation is not implemented.");
    }
}
