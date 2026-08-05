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

using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.Facade;

public partial class ucontrol_wucCBInfoBlock : System.Web.UI.UserControl
{


    public CBCase MyCBCase
    {
        get
        {
            if (HttpContext.Current.Items[ChargebackFacade.GetCaseIdentifier(HttpContext.Current.Request) + "MyCBCase"] != null)
            {
                return (CBCase)HttpContext.Current.Items[ChargebackFacade.GetCaseIdentifier(HttpContext.Current.Request) + "MyCBCase"];
            }
            else
            {
                return null;
            }
        }
        set
        {
            HttpContext.Current.Items[ChargebackFacade.GetCaseIdentifier(HttpContext.Current.Request) + "MyCBCase"] = value;
        }
    }

    private enum eDisplayType : int
    {
        ShowChargebackCase = 1,
        ShowChargebackOnly = 2,
        ShowRetrievalOnly = 3
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        MerchantApp ma = ChargebackFacade.GetMerchant(this.MyCBCase);

        // on default, we assume it just chargeback only
        //   this.SetDisplay(eDisplayType.ShowChargebackOnly);
        if (!Page.IsPostBack)
        {
            this.initialize();
        }
        //show customw fields of a merchant if they have access to paymentxp.
        if (ma != null)
        {
            UserFacade facade = new UserFacade();
            Hashtable prms = new Hashtable();

            prms.Add("@HooktableKeyUID", ma.MerchantAppUID);
            prms.Add("@UserName", ma.ID);
            prms.Add("@PortalUID", PaymentXP.BusinessObjects.Constants.PORTAL_PAYMENTXP);

            User user = facade.GetUser(prms);
            pnlPaymentXP.Visible = (user != null);


            if (user != null)
            {
                pnlPaymentXP.Visible = false;

                if (CommonUtility.Util.if_i(this.MyCBCase.TransID, 0) > 0)
                {
                    DataCreditCardTransaction facade1 = new DataCreditCardTransaction();
                    CreditCardTransaction trans = facade1.GetCCTransaction(ma.ID, Convert.ToInt64(this.MyCBCase.TransID));

                    // note: there are strange times when the transid is not found in the transaction table.
                    // dont display pxp info if there's no transaction found.
                    if (trans != null)
                    {
                        CustomerID.Text = trans.CustomerID;
                        ReferenceNumber1.Text = trans.ReferenceNumber;
                        FormBinding.BindObjectToControls(trans, pnlPaymentXP);

                        SetRequiredFields();

                        pnlPaymentXP.Visible = true;
                    }
                }
            }
        }
    }

    public void SetRequiredFields()
    {
        if (UserSessions.CurrentMerchant == null)
            return;

        MerchantApp app = UserSessions.CurrentMerchant;
        Type objType = app.GetType();

        /* mdf */
        for (int i = 1; i < 21; i++)
        {
            System.Reflection.PropertyInfo dsp = objType.GetProperty("DisplayMDF" + i.ToString());
            bool bdsp = Convert.ToBoolean(dsp.GetValue(app, null));
            HtmlTableRow pnl = (HtmlTableRow)pnlDetails.FindControl("pnlCustomInfo" + i.ToString());
            pnl.Visible = bdsp;

            System.Reflection.PropertyInfo prop = objType.GetProperty("NameMDF" + i.ToString());
            string str = (prop.GetValue(app, null) == null) ? string.Empty : prop.GetValue(app, null).ToString();

            if (!string.IsNullOrEmpty(str))
            {
                Label lbl = (Label)pnlDetails.FindControl("lblCustomInfo" + i.ToString());
                lbl.Text = str + ":";
            }
        }
    }

    private void SetDisplay(eDisplayType eDT)
    {
        // init defaults

        fsActivity.Visible = false;

        if (this.MyCBCase != null && CommonUtility.Util.if_i(this.MyCBCase.TransID, 0) > 0)
        {
            pnlPaymentXP.Visible = true;
        }

        if (eDT == eDisplayType.ShowChargebackCase)
        {
            fsActivity.Visible = true;
        }

        if (eDT == eDisplayType.ShowChargebackOnly)
        {
            // add more as necessary
        }

    }

    protected void initialize()
    {
        if (this.MyCBCase != null)
        {
            CBReasonCodes objCBR = new CBReasonCodes();

            if (this.MyCBCase.IsRetrievalRequest())
            {
                // pull Retrieval reason codes.
                objCBR = LookupTableHandler.GetRRReasonCode(this.MyCBCase.CBReasonCode);
                lblCBCaseType.Text = "Retrieval Posted:";
            }
            else
            {
                // pull chargeback reason codes.
                objCBR = LookupTableHandler.GetCBReasonCode(this.MyCBCase.CBReasonCode);
                lblCBCaseType.Text = "Chargeback Posted:";
            }

            if (objCBR != null)
            {
                pnlDisputeDetails.Visible = true;
                litDetails.Text = objCBR.ChargebackDetails;
                lblCBR.Text = string.Format("Reason Code {0}: {1}", objCBR.id, objCBR.description);
            }
            else
            {
                lblCBR.Text = "Case Details";
                pnlDisputeDetails.Visible = false;
            }

        }
    }
        
    public void initialize(CBCase myCase)
    {
        this.initialize(myCase, false);
    }

    // we set as public so that others can force it to refresh.
    // the CBCase object 
    /// <summary>
    /// 
    /// </summary>
    /// <param name="myCase">initialize this control with this case.</param>
    /// <param name="IsRetrievalRequest">True if retrieval request, false if cb</param>
    public void initialize(CBCase myCase, bool IsRetrievalRequest)
    {
        if (myCase != null)
        {

            if (myCase.CBCaseID > 0)
            {
                this.SetDisplay(eDisplayType.ShowChargebackCase);

                GridView2.DataSource = DataCBCase.SelectCBCaseStatusLog(myCase.CBCaseID);
                GridView2.DataBind();
            }
            else
            {

                if (IsRetrievalRequest)
                {
                    this.SetDisplay(eDisplayType.ShowRetrievalOnly);
                }
                else
                {
                    this.SetDisplay(eDisplayType.ShowChargebackOnly);
                }


            }

            this.MyCBCase = myCase;
            FormBinding.BindObjectToControls(myCase, pnlDetails);
            this.AfterBinding();

            this.RefreshHistory();
        }
    }

    public void RefreshHistory()
    {
        WucCBHistoryGrid1.MyCBCase = this.MyCBCase;
        WucCBHistoryGrid1.SetDataSource();
    }

    protected void AfterBinding()
    {
        CBAmount.Text = string.Format("{0:C}", Convert.ToDouble(CBAmount.Text));

        TransDate.Text = DateTime.Parse(TransDate.Text).ToString("M/d/yyyy");
        ReportDate.Text = DateTime.Parse(ReportDate.Text).ToString("M/d/yyyy");
        RespondByDate.Text = DateTime.Parse(RespondByDate.Text).ToString("M/d/yyyy");
        CaseDate.Text = DateTime.Parse(CaseDate.Text).ToString("M/d/yyyy");
        RecommendedRespondByDate.Text = DateTime.Parse(CaseDate.Text).AddDays(10).ToString("M/d/yyyy");

        if (this.MyCBCase.CBCaseStatusID != CBCase.eCBCaseStatus.UNKNOWN)
        {
            if (this.MyCBCase.CBCaseStatusID == CBCase.eCBCaseStatus.HIDDEN)
            {
                // suppress the "Hidden" string.
                CBCaseStatusName.Text = "N/A";
            }
            else
            {
                CBCaseStatusName.Text = LookupTableHandler.GetCBCaseStatusAll()[(int)this.MyCBCase.CBCaseStatusID].CBCaseStatusNameNice;
            }
        }
        else
        {
            CBCaseStatusName.Text = "New";
        }


        switch (CBType.Text.ToUpper())
        {
            case "FIRST_CB":
                CBType.Text = "First Chargeback";
                break;

            case "SECOND_PRESENTMENT":
                CBType.Text = "Second Presentment";
                break;

            case "ARBITRATION_CB":
                CBType.Text = "Arbitration Chargeback";
                break;

            case "RETRIEVALS":
                CBType.Text = "Retrievals";
                break;
        }

        // the reference number
        if (ReferenceNumber.Text.Length >= 23)
        {
            ReferenceNumber.Text = ReferenceNumber.Text.Substring(0, 23);
        }
        else
        {
            ReferenceNumber.Text = ReferenceNumber.Text;
        }


        CBReasonCodes objCBR = new CBReasonCodes();//LookupTableHandler.GetCBReasonCode(this.MyCBCase.CBReasonCode);

        if (this.MyCBCase.ChargebackUID.Trim() == "")
        {
            objCBR = LookupTableHandler.GetRRReasonCode(this.MyCBCase.CBReasonCode);
        }
        else
        {
            objCBR = LookupTableHandler.GetCBReasonCode(this.MyCBCase.CBReasonCode);
        }

        if (objCBR != null)
        {
            if (CommonUtility.Util.if_s(objCBR.ChargebackInstructions) != "")
            {
                litInstructions.Text = objCBR.ChargebackInstructions.Trim();
                pnlDisputeInstructions.Visible = true;
            }
            else
            {
                CBReasonDesc.Text = objCBR.description;
                pnlDisputeInstructions.Visible = false;
            }
        }

        // disable dispute message on default. only show if pending.
        pnlDisputeInstructions.Visible = false;

        switch (this.MyCBCase.CBCaseStatusID)
        {

            case CBCase.eCBCaseStatus.INPROCESS:
                litInfo.Text = "Your case has been submitted to our Chargeback Analysts for review.";
                pnlInfo.CssClass = "cbmessagesoft";
                pnlInfo.Visible = true;
                break;

            case CBCase.eCBCaseStatus.SENTTOBANK:
                litInfo.Text = "Your case has been submitted to " + this.MyCBCase.CardType + " for Review.";
                pnlInfo.CssClass = "cbmessagesoft";
                pnlInfo.Visible = true;
                break;

            case CBCase.eCBCaseStatus.LOST:
                litInfo.Text = "Your chargeback representment case has been denied.";
                pnlInfo.CssClass = "cbmessagesoft";
                pnlInfo.Visible = true;
                break;

            case CBCase.eCBCaseStatus.WON:
                litInfo.Text = "Your chargeback representment has been approved.";
                pnlInfo.CssClass = "cbmessagesoft";
                pnlInfo.Visible = true;
                break;

            case CBCase.eCBCaseStatus.ACCEPTED:
                litInfo.Text = "You have indicated that you've accepted responsibility for this case.";
                pnlInfo.CssClass = "cbmessagesoft";
                pnlInfo.Visible = true;
                break;

            case CBCase.eCBCaseStatus.PENDING:
                litInfo.Text = "Case has been opened.";
                pnlInfo.CssClass = "cbmessagesoft";
                pnlInfo.Visible = true;

                pnlDisputeInstructions.Visible = true;
                break;


            case CBCase.eCBCaseStatus.PENDINGACCEPTED:
                litInfo.Text = "Your case has been set to Merchant Accepts Liability.";
                pnlInfo.CssClass = "cbmessagesoft";
                pnlInfo.Visible = true;
                break;


            case CBCase.eCBCaseStatus.PENDINGSENTTOBANK:
                litInfo.Text = "Your case has been set to pending submission sent to bank.";
                pnlInfo.CssClass = "cbmessagesoft";
                pnlInfo.Visible = true;
                break;

            case CBCase.eCBCaseStatus.ERROR:
                litInfo.Text = "There is an error occurred in this case. Please refer activity log for more details.";
                pnlInfo.CssClass = "cbmessagesoft";
                pnlInfo.Visible = true;
                break;
        }
    }

}
