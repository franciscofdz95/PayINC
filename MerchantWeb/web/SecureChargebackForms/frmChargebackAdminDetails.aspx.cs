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


using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;
using iTextSharp.text;
using System.IO;
using PaymentXP.Facade;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.Drawing.Imaging;



public partial class web_SecureChargebackForms_frmChargebackAdminDetails : frmBaseDataEntry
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

    protected void Page_Load(object sender, EventArgs e)
    {

        string merchant_id = Request.QueryString["MID"];

        this.MyCBCase = DataCBCase.GetCBCase(new Guid(Request.QueryString["CBCaseUID"].ToString()), merchant_id);

        Aspose.Pdf.License licPdf = new Aspose.Pdf.License();
        licPdf.SetLicense(@"Aspose.Total.lic");

        if (!Page.IsPostBack)
        {
            this.FormShow("");
        }
    }

    protected void btnPreview_Click(object sender, EventArgs e)
    {
        CBResponse objCBR = ChargebackFacade.FillCBResponse(this.MyCBCase);

        byte[] b_finalpdf = CBMSCommon.CBDocGenerator.ViewFinalChargebackDocument(this.MyCBCase, objCBR);

        if (b_finalpdf.Length == 0)
        {
            // error, something happened.
        }
        else
        {
            string filenamepre = "Chargeback_Preview_" + Guid.NewGuid().ToString() + ".pdf";

            // Add the file name and attachment, which will force the open/cance/save dialog to show, to the header
            Response.Clear();
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}", filenamepre));
            Response.AddHeader("Content-Length", b_finalpdf.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(b_finalpdf);
            Response.End();

        }
    }

    // todo, remove this, and put into facade or something,  fromChargebackdispute also calls a similar function.
    private CBResponse GetResponseObject(int cbcaseid, string MerchantID)
    {
        CBResponse objCBResp = null;

        Hashtable ht = new Hashtable();

        ht.Add("@MerchantID", MerchantID);
        ht.Add("@CBCaseID", cbcaseid);
        List<CBResponse> liCBResp = DataCBResponse.SelectCBResponse(ht);

        if (liCBResp != null)
        {
            if (liCBResp.Count == 1)
            {
                objCBResp = liCBResp[0];
            }
            else
            {
                throw new Exception("this chargeback case has more than 1 responses when it shouldn't.");
            }

        }
        else
        {
            objCBResp = new CBResponse();
            objCBResp.CBCaseID = this.MyCBCase.CBCaseID;
        }

        return objCBResp;
    }

    protected void btnFax_Click(object sender, EventArgs e)
    {

        if (UserSessions.CurrentUser == null)
        {
            WucMessage1.AddMessageError("You must be logged in to do that");
            return;
        }

        CBResponse NewObjResponse = GetResponseObject(this.MyCBCase.CBCaseID, this.MyCBCase.MerchantID);

        byte[] b_final_pdf = CBMSCommon.CBDocGenerator.ViewFinalChargebackDocument(this.MyCBCase, NewObjResponse);

        //new_pdf_file = CommonUtility.Util.if_s(Session[new_pdf_file]);

        if (this.MyCBCase.MerchantID == "888888888888888")
        {
            // JUST FOR TESTING!!!
            this.MyCBCase.DataSourceID = 99;
        }

        string myusername = (UserSessions.CurrentUser != null) ? UserSessions.CurrentUser.UserName : "";

        if (CBMSCommon.CBEFax.SendToEFax(NewObjResponse, b_final_pdf, this.MyCBCase.DataSourceID, this.MyCBCase.IsRetrievalRequest(), myusername) == true)
        {
            

            // update case status
            this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.SENTTOBANK;
            DataCBCase.UpdateCBCase(this.MyCBCase);

            // insert into case status log.
            DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, this.MyCBCase.CBCaseStatusID, UserSessions.CurrentUser.UID, "Fax Sent");

            // update response delivery status.
            NewObjResponse.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.Success;

            DataCBResponse.UpdateCBResponse(NewObjResponse);

            WucMessage1.AddMessageStatus("Fax Sent");

            Dictionary<string, string> diParams = new Dictionary<string, string>();
            diParams.Add("CBCaseUID", this.MyCBCase.CBCaseUID);
            diParams.Add("MID", this.MyCBCase.MerchantID);
            Response.Redirect(WebUtil.GetMyUrl(diParams, true));
        }
        else
        {
            NewObjResponse.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.AttemptedFailed;
            DataCBResponse.UpdateCBResponse(NewObjResponse);

            WucMessage1.AddMessageError("Fax Attempt Failed");
        }
    }

    public override void FormShow(string ID)
    {
        string cb_case_uid = CommonUtility.Util.if_s(Request.QueryString["CBCaseUID"]);
        string mid = CommonUtility.Util.if_s(Request.QueryString["MID"]);
        bool is_auto_fax = CommonUtility.Util.if_b(Request.QueryString["AutoFax"], false);

        if (cb_case_uid != "" && mid != "")
        {

            CBCase objC = new CBCase();

            objC = DataCBCase.GetCBCase(new Guid(cb_case_uid), mid);
            this.MyCBCase = objC;

            if (is_auto_fax && objC.CBCaseStatusID == CBCase.eCBCaseStatus.INPROCESS)
            {
                // on success, this will redirect automaticaly for us.
                this.btnFax_Click(null, null);
            }

            WucCBInfoBlock1.initialize(objC);

            this.RefreshDocuments();

            CBResponse MyCBResponse = ChargebackFacade.FillCBResponse(this.MyCBCase);

            if (MyCBResponse != null)
            {
                litDispute.Text = MyCBResponse.DisputeBody;

                if (this.MyCBCase.CBCaseStatusID == CBCase.eCBCaseStatus.INPROCESS)
                {
                    // merchant tries to represent the chargeback, so now we enable the button to view his request.
                    btnPreview.Visible = true;
                    btnFax.Visible = true;

                    if (MyCBResponse != null)
                    {
                        CBResponse objResp = new CBResponse();

                        ChargebackFacade cbf = new ChargebackFacade(this.MyCBCase.MerchantID);

                        Dictionary<Guid, CBRulesetBase> di_ruleset = DataCBRuleset.SelectCBRulesetEntire(mid);

                        cbf.GetMatchAndResponse(this.MyCBCase, objResp, di_ruleset);

                        FormBinding.BindObjectToControls(MyCBResponse, this.pnlResp);
                    }
                }
                else
                {
                    btnPreview.Visible = false;
                    btnFax.Visible = false;
                }
            }

            btnInProcess.Visible = false;

            // for admins, allow to manually force a status back to "In Process". this is useful sometimes when you manually have to
            // refax or somethign.
            switch (this.MyCBCase.CBCaseStatusID)
            {
                case CBCase.eCBCaseStatus.SENTTOBANK:
                case CBCase.eCBCaseStatus.WON:
                case CBCase.eCBCaseStatus.LOST:
                case CBCase.eCBCaseStatus.ACCEPTED:
                    pnlResp.Visible = false;
                    btnInProcess.Visible = true;
                    break;
                case CBCase.eCBCaseStatus.PENDINGACCEPTED:
                case CBCase.eCBCaseStatus.PENDINGSENTTOBANK:
                case CBCase.eCBCaseStatus.ERROR:
                    pnlResp.Visible = false;
                    btnInProcess.Visible = false;
                    break;
            }



        }
    }

    public void RefreshDocuments()
    {
        if (this.MyCBCase != null && this.MyCBCase.CBCaseID > 0)
        {
            fsDocGrid.Visible = true;
            WucCBDocumentGrid1.MyCBCase = this.MyCBCase;

            Hashtable prms = new Hashtable();
            //prms.Add("@IsDeleted", 0);
            //prms.Add("@PrimaryKeyID", this.MyCBCase.CBCaseID);
            WucCBDocumentGrid1.SetDataSource(prms, 999);
        }
        else
        {
            fsDocGrid.Visible = false;
        }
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

    protected void btnInProcess_Click(object sender, EventArgs e)
    {
        // update case status
        this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.INPROCESS;
        if (DataCBCase.UpdateCBCase(this.MyCBCase) > 0)
        {
            DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, this.MyCBCase.CBCaseStatusID, UserSessions.CurrentUser.UID, "Admin: manually changed to InProcess");
            WucMessage1.AddMessageStatus("Status Changed.");
        }
        else
        {
            WucMessage1.AddMessageError("Error: Status was not changed.");
        }

        Dictionary<string, string> di = new Dictionary<string, string>();
        di["CBCaseUID"] = this.MyCBCase.CBCaseUID;
        di["MID"] = this.MyCBCase.MerchantID;
        string url = WebUtil.GetMyUrl(di, true);
        Response.Redirect(url);
    }


}
