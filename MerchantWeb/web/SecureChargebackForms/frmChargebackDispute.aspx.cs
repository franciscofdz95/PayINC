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
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;

using System.Xml;
using CommonUtility;


public partial class web_SecureChargebackForms_frmChargebackDispute : frmBaseDataEntry
{



    public CBResponse NewObjResponse
    {
        get
        {
            if (Session["NewObjResponse"] != null)
            {
                return (CBResponse)Session["NewObjResponse"];
            }
            else
            {
                return null;
            }
        }
        set
        {
            Session["NewObjResponse"] = value;
        }
    }

    public CBResponse MyCBResponse
    {
        get
        {
            if (Session["MyCBResponse"] != null)
            {
                return (CBResponse)Session["MyCBResponse"];
            }
            else
            {
                return null;
            }
        }
        set
        {
            Session["MyCBResponse"] = value;
        }
    }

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

    public List<string> liValidMimeType
    {
        get
        {
            if (Session["liValidMimeType"] != null)
            {
                return (List<string>)Session["liValidMimeType"];
            }
            else
            {
                return null;
            }
        }
        set
        {
            Session["liValidMimeType"] = value;
        }

    }

    public bool IsRetrievalRequest
    {
        get
        {
            if (ViewState["IsRetrievalRequest"] != null)
            {
                return (bool)ViewState["IsRetrievalRequest"];
            }
            else
            {
                return false;
            }
        }
        set
        {
            ViewState["IsRetrievalRequest"] = value;
        }
    }
    public bool IsEResponseEnabled
    {
        get
        {
            if (ViewState["IsEResponseEnabled"] != null)
            {
                return (bool)ViewState["IsEResponseEnabled"];
            }
            else
            {
                return false;
            }
        }
        set
        {
            ViewState["IsEResponseEnabled"] = value;
        }
    }

    public string SupportingDocumentFileCount
    {
        get
        {
            if (Session["SupportingDocumentFileCount"] != null)
            {
                return (string)Session["SupportingDocumentFileCount"];
            }
            else
            {
                return "0";
            }
        }
        set
        {
            Session["SupportingDocumentFileCount"] = value;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        this.always_init();

        if (!Page.IsPostBack)
        {
            this.HandleActions();

            this.FormShow(CommonUtility.Util.if_s(Request.QueryString["CBCaseUID"]));
        }
    }

    private void HandleActions()
    {
        string opencase = CommonUtility.Util.if_s(Request.QueryString["OpenCase"]);
        string cbcaseuid = CommonUtility.Util.if_s(Request.QueryString["CBCaseUID"]);

        if ((opencase == "RR" || opencase == "CB") && !string.IsNullOrEmpty(this.PostBackURL) && !string.IsNullOrEmpty(cbcaseuid) && CommonUtility.Util.IsValidGuid(cbcaseuid))
        {

            CBCase objCB = DataCBCase.GetCBCase(new Guid(cbcaseuid), UserSessions.CurrentMerchant.SettlePlatformMid);

            if (objCB != null && !string.IsNullOrEmpty(objCB.CBCaseUID) && objCB.CBCaseStatusID == CBCase.eCBCaseStatus.NEW)
            {
                objCB.CBCaseStatusID = CBCase.eCBCaseStatus.PENDING;
                DataCBCase.UpdateCBCase(objCB);

                DataCBCase.InsertCBCaseStatusLog(objCB.CBCaseID, CBCase.eCBCaseStatus.PENDING, UserSessions.CurrentUser.UID, "Case Opened and Set to Pending");

                Response.Redirect(string.Format("{0}web/SecureChargebackForms/frmChargebackDispute.aspx?CBCaseUID={1}", WebUtil.GetBaseUrl(), objCB.CBCaseUID));
            }
            else
            {
                WucMessage1.AddMessageError("That case has already been created!");
                Response.Redirect(this.PostBackURL);
            }
        }

        Session["IsSupportingDocDeleted"] = false;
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

            HiddenField hfFC = (HiddenField)WucCBDocumentGrid1.FindControl("hidFileCount");

            if (hfFC != null)
            {
                SupportingDocumentFileCount = hfFC.Value;
            }
        }
        else
        {
            fsDocGrid.Visible = false;
        }
    }

    protected void fill_valid_mimetypes()
    {
        this.liValidMimeType = new List<string>();

        //pdf
        this.liValidMimeType.Add("application/pdf");
        this.liValidMimeType.Add("application/x-pdf");
        this.liValidMimeType.Add("application/x-bzpdf");
        this.liValidMimeType.Add("application/x-gzpdf");
        this.liValidMimeType.Add("application/force-download");
        this.liValidMimeType.Add("application/x-download");


        //gif
        this.liValidMimeType.Add("image/gif");

        //tiff
        this.liValidMimeType.Add("image/tiff");
        this.liValidMimeType.Add("image/x-tiff");
        this.liValidMimeType.Add("image/tiff");
        this.liValidMimeType.Add("image/x-tiff");


        //jpg
        this.liValidMimeType.Add("image/jpeg");
        this.liValidMimeType.Add("image/jpeg");
        this.liValidMimeType.Add("image/pjpeg");
        this.liValidMimeType.Add("image/jpeg");
        this.liValidMimeType.Add("image/pjpeg");
        this.liValidMimeType.Add("image/jpeg");
        this.liValidMimeType.Add("image/pjpeg");

        //png
        if (!IsEResponseEnabled)
        {
            this.liValidMimeType.Add("image/png");
            this.liValidMimeType.Add("image/x-png");
        }
        else
        {
            //bmp
            this.liValidMimeType.Add("image/bmp");
        }
    }

    protected void HandleCBorRR(bool is_rr)
    {
        if (is_rr)
        {
            lblTitle.Text = "Retrieval Response";
            DivResponse.Visible = false;
            litResponseIntro.Text = "Please add any additional comments you would like appended to this response:";
            btnSubmit.Text = "Submit Response";
        }
        else
        {
            lblTitle.Text = "Chargeback Response";
            DivResponse.Visible = true;
            litResponseIntro.Text = "I am requesting that you reverse the case referenced above because:";
            btnSubmit.Text = "Submit Dispute";
        }
    }

    protected void always_init()
    {
        if (CommonUtility.Util.if_s(Request.QueryString["PostBackUrl"]) != "")
        {
            btnBack.Visible = true;
            this.PostBackURL = Request.QueryString["PostBackUrl"];
        }
        else
        {
            btnBack.Visible = false;
        }

        if (UserSessions.CurrentMerchant == null)
        {
            Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
        }

        if (UserSessions.CurrentMerchant.UseCBMS == false)
        {
            Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
        }

        this.fill_valid_mimetypes();

        this.MyCBCase = DataCBCase.GetCBCase(new Guid(Request.QueryString["CBCaseUID"].ToString()), UserSessions.CurrentMerchant.SettlePlatformMid);

        Aspose.Pdf.License licPdf = new Aspose.Pdf.License();
        licPdf.SetLicense(@"Aspose.Total.lic");

    }

    //PXP-10496 - by Chandra
    private List<MDoc> GetSupportingDocuments()
    {
        Hashtable prms2 = new Hashtable();
        int MDocSourceID = (int)MDoc.eMDocSourceID.Chargebacks;
        if (IsEResponseEnabled)
            MDocSourceID = (int)MDoc.eMDocSourceID.CBeResponse;

        prms2.Add("@PrimaryKeyID", this.MyCBCase.CBCaseID);
        prms2.Add("@PageSize", 100);
        prms2.Add("@SortOrder", "CBCaseID");
        prms2.Add("@SortDirection", SqlUtil.ConvertSortDirectionToSql(SortDirection.Ascending));
        prms2.Add("@CurrentPage", 1);
        prms2.Add("@MDocSourceID", MDocSourceID);

        List<MDoc> liDD = DataGridPaging.GetDocumentPaging(prms2, 100, 1);

        return liDD;
    }

    private void FillFinalVersion(CBResponse objResp)
    {
        ChargebackFacade cbf = new ChargebackFacade(UserSessions.CurrentMerchant.SettlePlatformMid);

        cbf.GetMatchAndResponse(this.MyCBCase, objResp, UserSessions.DiRuleset);

        if (objResp != null)
        {

            List<MDoc> liDD = GetSupportingDocuments();

            //string stitched_pdf_location = "";
            //List<int> ListPageCount = null;

            //if (liDD != null && liDD.Count > 0)
            //{
            //    CBDocGenerator.GetStitchedPDF(ref stitched_pdf_location, ref ListPageCount, liDD, this.MyCBCase.CBSequenceNumber);
            //}

            ChargebackFacade.FillFinalVersionTemplate(this.MyCBCase, objResp, UserSessions.CurrentMerchant, liDD);
        }
        else
        {
            // match not found.
        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            Label lbB = (Label)e.Row.FindControl("ContentSize");

            // convert from bytes to kilobytes.
            long lbytes = Convert.ToInt64(lbB.Text);
            lbytes = lbytes >> 10;
            lbB.Text = string.Format("{0:f1} KB", lbytes);

            MDoc objM = (MDoc)e.Row.DataItem;
            HyperLink hyp = (HyperLink)e.Row.FindControl("lnkOrigName");
            hyp.NavigateUrl = string.Format("~/web/SecureChargebackForms/frmChargebackDocView.aspx?DocID={0}&CBCaseID={1}", objM.DocID.ToString(), this.MyCBCase.CBCaseID.ToString());

        }

    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "Delete":
                string doc_id = Convert.ToString(e.CommandArgument);
                MDoc m = DataDocuments.GetInstance().GetMDocument(Convert.ToInt32(doc_id));
                if (m != null)
                {
                    m.IsDeleted = true;
                    DataDocuments.GetInstance().UpdateMDocument(m);
                    WucMessage1.AddMessageStatus("Document Removed");

                    //this.WucCBDocumentGrid1.SetDataSource(new Hashtable(), 999);

                    this.RefreshDocuments();
                }
                break;
        }
    }

    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }

    protected void btnUploadFile_Click(object sender, EventArgs e)
    {
        //PXP-13908 by Satyajit : append data in email, from free text field when 'Compelling Evidence Documents - Other ' is selected
        if (CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Value, "") == "18065" || CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Value, "") == "18094")
        {
            ViewState["strtxtCompellingOther"] = txtCompellingOther.Text.Trim();
        }
        else
        {
            ViewState["strtxtCompellingOther"] = null;
        }
        //PXP-13908 by Satyajit : Add value of 'Document Type' depending on what is selected in the drop down
        if (CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Text, "") != "--Select--")
        {
            ViewState["strCBDocumentTypeName"] = CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Text, "");
        }

        string validateFileUploadMsg = ValidateFileSize(); 
        
        if (CBDocumentTypeID.SelectedValue == "-1")
        {
            WucMessage1.AddMessageError("Please Select a Document Type");

            if (!string.IsNullOrEmpty(validateFileUploadMsg))
                WucMessage1.AddMessageError(validateFileUploadMsg);

            return;
        }

        if (FileUpload1.PostedFile.ContentType == "application/pdf")
        {
            PdfReader p = new PdfReader(FileUpload1.FileBytes);
            if (!p.IsOpenedWithFullPermissions)
            {
                WucMessage1.AddMessageError("Error, you cannot upload encrypted or password protected PDF documents");
                p.Close();
                return;
            }

        }

        if (FileUpload1.HasFile && FileUpload1.FileName.Trim() != "")
        {
            if (!this.liValidMimeType.Contains(FileUpload1.PostedFile.ContentType.ToLower()))
            {
                string errorMessage = string.Empty;
                if (IsEResponseEnabled)
                    errorMessage = "Invalid File Type. Acceptable file types: BMP, PDF, GIF, JPEG and TIFF.";
                else
                    errorMessage = "Invalid File Type. Acceptable file types: PDF, GIF, JPEG, PNG, and TIFF.";


                WucMessage1.AddMessageError(errorMessage);

                string mybody = string.Format(@"
MID: {0}
CBCaseUID: {1}
CBCaseID: {2}
MimeType: {3}
Filename: {4}
                    ", UserSessions.CurrentMerchant.SettlePlatformMid
                     , this.MyCBCase.CBCaseUID
                     , this.MyCBCase.CBCaseID.ToString()
                     , FileUpload1.PostedFile.ContentType
                     , FileUpload1.FileName
                     );

                MerchantFacade.SendEmail("CBMS Invalid File Type", mybody, mybody, PaymentXP.BusinessObjects.Constants.IRVINE_NO_REPLY, ConfigurationManager.AppSettings["EFAX_Disposition_Email"], "", "", new Hashtable(), UserSessions.CurrentMerchant.MerchantAppUID, FileUpload1.FileName);

                return;
            }
            else if (!string.IsNullOrEmpty(validateFileUploadMsg))
            {
                WucMessage1.AddMessageError(validateFileUploadMsg);
                return;
            }
            int MDocSourceID = (int)MDoc.eMDocSourceID.Chargebacks;
            if (IsEResponseEnabled)
                MDocSourceID = (int)MDoc.eMDocSourceID.CBeResponse;

            MerchantWeb.MDocWS.FileUpload objFU = new MerchantWeb.MDocWS.FileUpload();

            objFU.Url = ConfigurationManager.AppSettings["MDocWS.fileupload"];

            //PXP-16266: Updated by Chandra to upload the Documents using merchants associated with the case and we are downloading it so.
            MerchantWeb.MDocWS.UploadResponse objResp = objFU.UploadFileWithSourceAndUser(FileUpload1.FileBytes
                                , Convert.ToInt32(this.MyCBCase.objMA.ID)
                                , this.MyCBCase.objMA.MerchantAppUID
                                , 0
                                , ""
                                , Convert.ToInt32(CBDocumentTypeID.SelectedValue)
                                , FileUpload1.FileName
                                , "Merchant Portal"
                                , 0
                                , DocumentNotes.Text.Trim()
                                , this.MyCBCase.CBCaseUID
                                , this.MyCBCase.CBCaseID
                                , MDocSourceID
                                , UserSessions.CurrentUser.UserName
                                );

            if (objResp != null && objResp.DocID > 0)
            {
                WucMessage1.AddMessageStatus("Document Uploaded");
                CBDocumentTypeID.SelectedValue = "-1";
                lblDocTypeDesc.Text = "";
                DocumentNotes.Text = "";
                txtCompellingOther.Text = "";
                trDocTypPlsDescLabel.Visible = false;
                trDocTypDescLabel.Visible = false;
            }
            else
            {
                WucMessage1.AddMessageError("Could Not upload file");
            }

        }
        else
        {
            WucMessage1.AddMessageError("Could Not upload file");
        }

        if (sender != null)
        {
            // if sender is present, then that means it was called as a delegate.
            // but if nothing, then it was called manually.
            //this.RefreshGrid();

            this.RefreshDocuments();

        }
    }


    // button submit dispute
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        string redir = "";
        string FileSizeErrorMsg = ValidateTotalUploadedFileContentSize(FileUpload1.HasFile);

        if (string.IsNullOrEmpty(DisputeBody.Text.Trim()) && !this.MyCBCase.IsRetrievalRequest())
        {
            // for chargebacks, force them to supply a reason.
            WucMessage1.AddMessageError("Please provide a reason for your chargeback reversal request");
            SetMaxFileSizeErrorMessage(FileSizeErrorMsg);
            return;
        }
        //PXP-13908 by Satyajit on 6/29/2020
        if (string.IsNullOrEmpty(txtCompellingOther.Text.Trim()) 
            && (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == PaymentXP.BusinessObjects.Constants.BANK_BBVACOMPASS)
            && (CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Value, "") == "18065" || CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Value, "") == "18094"))
        {
            //require at least one character to be inputted into this field IF the user selects 'Compelling Evidence Documents - Other'
            WucMessage1.AddMessageError("Please enter minimum 1 character long text input against 'Please Describe'.");
            SetMaxFileSizeErrorMessage(FileSizeErrorMsg);

            return;
        }

        string strtxtCompellingOther = string.Empty;
        string strCBDocumentTypeName = string.Empty;
        
        // trigger the upload button if submitting dispute.
        if (FileUpload1.HasFile)
        {
            this.btnUploadFile_Click(null, null);
            if (WucMessage1.ErrorCount() > 0)
            {
               return;
            }
        }
        if (SetMaxFileSizeErrorMessage(FileSizeErrorMsg))
        {
            return;
        }

        //PXP-13908 by Satyajit : append data in email, from free text field when 'Compelling Evidence Documents - Other ' is selected
        if (CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Value, "") == "18065" || CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Value, "") == "18094")
        {
            strtxtCompellingOther = txtCompellingOther.Text.Trim();
        }
        if (string.IsNullOrEmpty(strtxtCompellingOther) && ViewState["strtxtCompellingOther"] != null)
            strtxtCompellingOther = ViewState["strtxtCompellingOther"].ToString();

        //PXP-13908 by Satyajit : Add value of 'Document Type' depending on what is selected in the drop down
        if (CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Text, "") != "--Select--")
        {
            strCBDocumentTypeName = CommonUtility.Util.if_s(CBDocumentTypeID.SelectedItem.Text, "");
        }
        if (string.IsNullOrEmpty(strCBDocumentTypeName) && ViewState["strCBDocumentTypeName"] != null)
            strCBDocumentTypeName = ViewState["strCBDocumentTypeName"].ToString();

        bool IsSuccess = true;

        CBResponse objCBResp = CBMSCommon.Core.GetResponseObject(UserSessions.CurrentMerchant.SettlePlatformMid, this.MyCBCase.CBCaseID);

        if (objCBResp != null)
        {
            FormBinding.BindControlsToObject(objCBResp, pnlDetails);

            // for now, we automatically set to true.
            objCBResp.IsFinal = true;

            // we're gonig to be faxing it eventually. we initialize it to no attempt.
            objCBResp.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.NoAttempt;

            //fill final version
            this.FillFinalVersion(objCBResp);

            // we override any auto generated text with what the merchant wrote.
            objCBResp.DisputeBody = DisputeBody.Text.Trim();

            this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.INPROCESS;


            if (objCBResp.ID > 0)
            {
                // it already exists from a previous save.
                IsSuccess = (DataCBResponse.UpdateCBResponse(objCBResp) > 0) ? true : false;
            }
            else
            {
                // does not exists yet. first time.
                IsSuccess = (DataCBResponse.InsertCBResponse(objCBResp) == 1) ? true : false;
            }

            if (IsSuccess)
            {

                try
                {
                    string disputeType = string.Empty;

                    // response saved, so we update our case.
                    DataCBCase.UpdateCBCase(this.MyCBCase);

                    // log our status history. 
                    if (this.MyCBCase.IsRetrievalRequest())
                    {
                        disputeType = "Retrieval";
                        DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, this.MyCBCase.CBCaseStatusID, UserSessions.CurrentUser.UID, "Retrieval Case Opened By Merchant");
                    }
                    else
                    {
                        disputeType = "Chargeback";
                        DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, this.MyCBCase.CBCaseStatusID, UserSessions.CurrentUser.UID, "Chargeback Dispute Opened By Merchant");
                    }


                    byte[] b_final_pdf = null;

                    if (!IsEResponseEnabled)
                        b_final_pdf = this.GetPDFFilename();
                    else
                        b_final_pdf = this.GetEResponsePDFFilename();

                    // this is for testing only!!!
                    if (this.MyCBCase.MerchantID == "888888888888888")
                    {
                        this.MyCBCase.DataSourceID = 99;
                    }

                    string myusername = (UserSessions.CurrentUser != null) ? UserSessions.CurrentUser.UserName : "";

                    if (IsEResponseEnabled)
                    {
                        // update case status
                        this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.PENDINGSENTTOBANK;
                        DataCBCase.UpdateCBCase(this.MyCBCase);

                        // insert into case status log.
                        string current_user_uid = (UserSessions.CurrentUser != null) ? UserSessions.CurrentUser.UID : null;
                        DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, this.MyCBCase.CBCaseStatusID, current_user_uid, "Pending Submision Sent to Bank");

                        // update response delivery status.
                        objCBResp.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.PendingAttempt;
                        DataCBResponse.UpdateCBResponse(objCBResp);


                        //Upload EResponse Document to MDoc
                        MerchantWeb.MDocWS.FileUpload objFUpload = new MerchantWeb.MDocWS.FileUpload();

                        objFUpload.Url = ConfigurationManager.AppSettings["MDocWS.fileupload"];

                        //Upload Final eResponse document
                        MerchantWeb.MDocWS.UploadResponse objResp = objFUpload.UploadFileWithSourceAndUser(b_final_pdf
                                            , Convert.ToInt32(this.MyCBCase.objMA.ID)
                                            , this.MyCBCase.objMA.MerchantAppUID
                                            , 0
                                            , ""
                                            , 18095
                                            , "Merchant_Response_" + Convert.ToInt32(this.MyCBCase.objMA.ID) + ".pdf"
                                            , "Merchant Portal"
                                            , 0
                                            , "Merchant EResponse"
                                            , this.MyCBCase.CBCaseUID
                                            , this.MyCBCase.CBCaseID
                                            , (int)MDoc.eMDocSourceID.CBeResponse
                                            , UserSessions.CurrentUser.UserName
                                            );

                        if (this.MyCBCase.IsRetrievalRequest())
                        {
                            WucMessage1.AddMessageStatus("Success. Retrieval response has been sent");
                        }
                        else
                        {
                            WucMessage1.AddMessageStatus("Success. Chargeback response has been sent");
                        }

                        redir = string.Format("{0}web/SecureChargebackForms/frmChargebackDispute.aspx?CBCaseUID={1}", WebUtil.GetBaseUrl(), this.MyCBCase.CBCaseUID);
                    }
                    else
                    {
                        //PXP-10496 (Send Email when BBVA merchant Disputes a Chargeback or Retrival in CBMS)
                        bool isSent = false;
                        bool isBBVA = (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == PaymentXP.BusinessObjects.Constants.BANK_BBVACOMPASS);

                        if (isBBVA)
                        {
                            isSent = SendDisputeEmail(b_final_pdf, disputeType, strCBDocumentTypeName, strtxtCompellingOther);
                        }
                        else
                        {
                            isSent = CBMSCommon.CBEFax.SendToEFax(objCBResp, b_final_pdf, this.MyCBCase.DataSourceID, this.MyCBCase.IsRetrievalRequest(), myusername);
                        }

                        if (isSent)
                        {
                            // update case status
                            this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.SENTTOBANK;
                            DataCBCase.UpdateCBCase(this.MyCBCase);

                            // insert into case status log.
                            string current_user_uid = (UserSessions.CurrentUser != null) ? UserSessions.CurrentUser.UID : null;
                            DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, this.MyCBCase.CBCaseStatusID, current_user_uid, isBBVA ? "Email Sent" : "Fax Sent");

                            // update response delivery status.
                            objCBResp.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.Success;

                            DataCBResponse.UpdateCBResponse(objCBResp);

                            if (this.MyCBCase.IsRetrievalRequest())
                            {
                                WucMessage1.AddMessageStatus("Success. Retrieval response has been sent");
                            }
                            else
                            {
                                WucMessage1.AddMessageStatus("Success. Chargeback response has been sent");
                            }

                            redir = string.Format("{0}web/SecureChargebackForms/frmChargebackDispute.aspx?CBCaseUID={1}", WebUtil.GetBaseUrl(), this.MyCBCase.CBCaseUID);
                        }
                        else
                        {
                            if (isBBVA)
                            {
                                WucMessage1.AddMessageStatus("Error, Email Has Not Been Sent");
                                throw new Exception("Error, Email Has Not Been Sent");
                            }
                            else
                            {
                                WucMessage1.AddMessageStatus("Error, Fax Has Not Been Sent");
                                throw new Exception("Error, Fax Has Not Been Sent");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {

                    // send an email that an error happened.
                    string strbody = String.Format(@"CBCaseID: {0}<br />CBCaseUID: {1}<br />MerchantID: {2}<br />Exception: {3}<br />StackTrace: {4}", this.MyCBCase.CBCaseID, this.MyCBCase.CBCaseUID, this.MyCBCase.MerchantID, ex.Message, ex.StackTrace);

                    MerchantFacade.SendEmail("CBMS Submit Error", strbody, strbody, PaymentXP.BusinessObjects.Constants.GLOBAL_EMAIL_FROM_ADDRESS, PaymentXP.BusinessObjects.Constants.CHARGE_BACKS_EMAIL, "", PaymentXP.BusinessObjects.Constants.DEVELOPERS_EMAIL, new Hashtable(), "", "");

                    PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.Error(strbody);

                    // ROLLBACK!!! an error happenend. set this case back to pending.
                    this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.PENDING;
                    DataCBCase.UpdateCBCase(this.MyCBCase);
                }

            }
            else
            {
                WucMessage1.AddMessageError("Could not save response object!");
                Response.Redirect(WebUtil.GetMyUrl());
            }

        }
        else
        {
            throw new Exception("No CBResponse object found");
        }

        if (!string.IsNullOrEmpty(redir))
        {
            Response.Redirect(redir);
        }

    }

    //By Chandra: PXP-10496 Send Email when BBVA merchant Dispute a Chargeback or Retrival in CBMS
    private bool SendDisputeEmail(byte[] final_pdf, string disputeType, string strCBDocumentTypeName, string strtxtCompellingOther)
    {
        List<KeyValuePair<string, byte[]>> attachments = new List<KeyValuePair<string, byte[]>>();

        /// Modified code for DM-102 by Jorge Perez
        string EmailCC = string.Empty;
        string EmailFrom = PaymentXP.BusinessObjects.Constants.GLOBAL_EMAIL_FROM_ADDRESS;
        string EmailTo = ConfigurationManager.AppSettings["iPaymentEmailTo"];

        if (UserSessions.CurrentPrivateLabel != null)
        {
            EmailFrom = UserSessions.CurrentPrivateLabel.PLEmail;
        }

        List<MDoc> listDocuments = GetSupportingDocuments();
        //PXP-13908 by Satyajit on 6/29/2020
        if (listDocuments != null && listDocuments.Count > 0)
        {
            foreach (MDoc doc in listDocuments)
            {
            
                MerchantWeb.MDocWS.FileUpload objFU = new MerchantWeb.MDocWS.FileUpload();

                objFU.Url = ConfigurationManager.AppSettings["MDocWS.fileupload"];

                MerchantWeb.MDocWS.MDoc objMD = objFU.GetFile(doc.DocID, CommonUtility.Util.if_i(this.MyCBCase.objMA.ID, 0), 0, this.MyCBCase.CBCaseID);

                var elementinLoop = new KeyValuePair<string, byte[]>(doc.OrigName, objMD.FileBinary);
                attachments.Add(elementinLoop);
            }
        }
        var element = new KeyValuePair<string, byte[]>(disputeType + " Response PDF.pdf", final_pdf);
        attachments.Add(element);

        MPSEmailTemplate emailTemplate = null;
        //PXP-14570 bug for PXP-13908
        if (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == PaymentXP.BusinessObjects.Constants.BANK_BBVACOMPASS)
        {
            emailTemplate = ChargebackFacade.NotifyDisputeResponseForBBVA(disputeType, UserSessions.PrivateLabelUID, UserSessions.CurrentMerchant, MyCBCase, strCBDocumentTypeName, strtxtCompellingOther);
        }
        else
        {
            ChargebackFacade.NotifyDisputeResponse(disputeType, UserSessions.PrivateLabelUID, UserSessions.CurrentMerchant, MyCBCase);
        }
        if (emailTemplate != null)
        {
            //PXP-16568: Code changes: Start
            bool isBBVA = (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == PaymentXP.BusinessObjects.Constants.BANK_BBVACOMPASS);
            if (isBBVA)
            {
                string strEmailSubject = string.Concat(emailTemplate.Subject, " - MID ", UserSessions.CurrentMerchant.SettlePlatformMid);
                return Email.SendEmailBBVA(strEmailSubject, emailTemplate.Content, emailTemplate.Content, EmailFrom, EmailTo, EmailCC, string.Empty, attachments);
            }  //PXP-16568: Code changes: End
            else
                return Email.SendEmailBBVA(emailTemplate.Subject, emailTemplate.Content, emailTemplate.Content, EmailFrom, EmailTo, EmailCC, string.Empty, attachments);
            
        }

        return false;
    }

    public override void FormShow(string ID)
    {

        IsEResponseEnabled = UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.DisputeViaEResponse;
        this.IsRetrievalRequest = this.MyCBCase.IsRetrievalRequest();

        this.HandleCBorRR(this.IsRetrievalRequest);

        if (this.IsRetrievalRequest)
        {
            if (this.MyCBCase.CanFight == false && this.MyCBCase.CBCaseStatusID == CBCase.eCBCaseStatus.PENDING)
            {
                this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.CHARGEBACKISSUED;
                if (DataCBCase.UpdateCBCase(this.MyCBCase) > 0)
                {
                    WucMessage1.AddMessageError("A Chargeback has already been detected for this Retrieval Request. This Retrieval Request case is closed.");

                    Response.Redirect(string.Format("{0}web/SecureChargebackForms/frmChargebackDetails.aspx?RRUID={1}",
                        WebUtil.GetBaseUrl(),
                        this.MyCBCase.RetrievalUID));
                }
            }
        }


        // can't find case? get out!
        if (this.MyCBCase == null)
        {
            WucMessage1.AddMessageError("Could not find Chargeback Case");
            Response.Redirect("~/web/SecureHomeForms/frmHome.aspx");
        }


        if (this.MyCBCase.CBCaseStatusID == CBCase.eCBCaseStatus.PENDING)
        {
            // only display dispute if its a pending case, other wise send to details page.

            // setup our info block
            WucCBInfoBlock1.initialize(this.MyCBCase);


            // pull response if present.
            CBResponse objCBResp = CBMSCommon.Core.GetResponseObject(UserSessions.CurrentMerchant.SettlePlatformMid, this.MyCBCase.CBCaseID);

            // bind objcbresp object to form. but since its only 1 field right now, just set it manually.
            DisputeBody.Text = objCBResp.DisputeBody ?? "";


            if (!IsEResponseEnabled)
            {
                LookupTableHandler.LoadCBDocumentTypes(CBDocumentTypeID, false);
                lblValidMIME.Text = "Acceptable file types: PDF, GIF, JPEG, PNG, and TIFF. (20 MB File Size Limit)";
            }
            else
            {
                Hashtable param = new Hashtable();
                param.Add("@DocTypeGroupID", MDoc.eMDocTypeGroup.CBeResponse);
                if (!this.IsRetrievalRequest)
                {
                    param.Add("@ReasonCode", this.MyCBCase.CBReasonCode);
                    param.Add("@CardTypeID", this.MyCBCase.CardTypeID);
                }
                LookupTableHandler.LoadCBDocumentTypesForEResponse(CBDocumentTypeID, false, param);
                lblValidMIME.Text = "Acceptable file types: BMP, PDF, GIF, JPEG and TIFF. (5 MB File Size Limit)";
                trCompallingCodeMessage.Visible = true;
            }
            this.RefreshDocuments();
        }
        else
        {
            string details_url = string.Format("~/web/SecureChargebackForms/frmChargebackDetails.aspx?CBCaseUID={0}", this.MyCBCase.CBCaseUID);
            Response.Redirect(details_url);
        }
    }
    //PXP-13908 by Satyajit on 6/29/2020
    protected void CBDocumentTypeID_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<MDocType> li = new List<MDocType>();
        List<MDocType> results = new List<MDocType>();
        //PXP-14585 by Satyajit
        lblDocTypeDesc.Text = "";
        DocumentNotes.Text = "";
        txtCompellingOther.Text = "";

        if (IsEResponseEnabled)
        {
            Hashtable param = new Hashtable();
            param.Add("@DocTypeGroupID", MDoc.eMDocTypeGroup.CBeResponse);
            if (!this.IsRetrievalRequest)
            {
                param.Add("@ReasonCode", this.MyCBCase.CBReasonCode);
                param.Add("@CardTypeID", this.MyCBCase.CardTypeID);
            }
            results = DataDocuments.GetInstance().GetMDocTypeForEResponse(param);
            for (var iter = 0; iter < results.Count; iter++)
            {
                var listItem = results[iter];
                li.Add(listItem);
            }

            setDocTypeDescriptionSettings(li, 18094);

        }
        else
        {
            if (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == PaymentXP.BusinessObjects.Constants.BANK_BBVACOMPASS)
            {
                results = DataDocuments.GetInstance().GetMDocType(MDoc.eMDocTypeGroup.Chargeback);

                for (var iter = 0; iter < results.Count; iter++)
                {
                    var listItem = results[iter];
                    if (listItem.DocTypeID != null && (listItem.DocTypeID == 18063 || listItem.DocTypeID == 18064 || listItem.DocTypeID == 18065))
                    {
                        li.Add(listItem);
                    }
                }

                setDocTypeDescriptionSettings(li, 18065);

            }
        }
        if (CBDocumentTypeID.SelectedIndex == 0)
        {
            trDocTypDescLabel.Visible = false;
            trDocTypPlsDescLabel.Visible = false;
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

    protected void btnAppendAutoResponse_Click(object sender, EventArgs e)
    {
        ChargebackFacade objCF = new ChargebackFacade(UserSessions.CurrentMerchant.SettlePlatformMid);

        CBResponse objResp = new CBResponse();

        objCF.GetMatchAndResponse(this.MyCBCase, objResp, UserSessions.DiRuleset);

        string automated_response = string.Format("{0}{1}{2}"
            , (string.IsNullOrEmpty(objResp.DisputeBody)) ? "" : objResp.DisputeBody + "\n\n"
            , (string.IsNullOrEmpty(objResp.AVSMessage)) ? "" : objResp.AVSMessage + "\n\n"
            , (string.IsNullOrEmpty(objResp.PricePointMessage)) ? "" : objResp.PricePointMessage + "\n\n"
            );

        DisputeBody.Text = DisputeBody.Text + automated_response;
    }

    // button save. this just saves the text as a draft. does not change statuses.
    protected void btnSave_Click(object sender, EventArgs e)
    {
        // trigger the upload button if submitting dispute.
        if (FileUpload1.HasFile)
        {
            this.btnUploadFile_Click(null, null);
            if (WucMessage1.ErrorCount() > 0)
            {
                return;
            }
        }

        CBResponse objCBResp = CBMSCommon.Core.GetResponseObject(UserSessions.CurrentMerchant.SettlePlatformMid, this.MyCBCase.CBCaseID);
        objCBResp.DisputeBody = DisputeBody.Text;
        bool IsSuccess = false;

        if (objCBResp.ID > 0)
        {
            // it already exists from a previous save.
            IsSuccess = (DataCBResponse.UpdateCBResponse(objCBResp) > 0) ? true : false;
        }
        else
        {
            // does not exists yet. first time.
            objCBResp.CBCaseID = this.MyCBCase.CBCaseID;
            IsSuccess = (DataCBResponse.InsertCBResponse(objCBResp) == 1) ? true : false;
        }

        if (IsSuccess)
        {
            WucMessage1.AddMessageStatus("Response Draft Saved");
            Response.Redirect(WebUtil.GetMyUrl());
        }

    }

    private byte[] GetPDFFilename()
    {
        byte[] b = null;

        CBResponse objCBR = new CBResponse();

        objCBR.DisputeBody = DisputeBody.Text;

        b = CBMSCommon.CBDocGenerator.ViewFinalChargebackDocument(this.MyCBCase, objCBR);

        return b;
    }

    protected void btnReview_Click(object sender, EventArgs e)
    {

        byte[] b_final_pdf = this.GetPDFFilename();

        string fname_prefix = (this.MyCBCase.IsRetrievalRequest()) ? "Retrieval_Review" : "Chargeback_Review";

        string filenamepre = string.Format("{0}_{1}.pdf", fname_prefix, CommonUtility.Util.GetDateTimeStamp());

        if (b_final_pdf != null && b_final_pdf.Length > 0)
        {

            // Add the file name and attachment, which will force the open/cance/save dialog to show, to the header
            Response.Clear();
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}", filenamepre));
            Response.AddHeader("Content-Length", b_final_pdf.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(b_final_pdf);
            Response.End();

        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(this.PostBackURL))
        {
            Response.Redirect(this.PostBackURL);
        }
    }
    protected string ValidateFileSize()
    {
        string errorMessage = string.Empty;
        if (FileUpload1.HasFile && FileUpload1.FileName.Trim() != "")
        {
            string msg = string.Empty;
            int FileLength = 0;
            if (IsEResponseEnabled)
            {
                FileLength = 5242880;
                msg = "File size should not be greater than 5 MB.";
            }
            else
            {
                FileLength = 20971520;
                msg = "File size should not be greater than 20 MB.";
            }
            if (FileUpload1.FileBytes.Length > FileLength)
            {
                errorMessage = msg;
            }
            else
            {
                msg = ValidateTotalUploadedFileContentSize(FileUpload1.HasFile);
                if (!string.IsNullOrEmpty(msg))
                {
                    errorMessage = msg;
                }
            }
        }
        return errorMessage;
    }
    private byte[] GetEResponsePDFFilename()
    {
        byte[] b = null;
        try
        {
            CBResponse objCBR = new CBResponse();

            objCBR.DisputeBody = DisputeBody.Text;

            b = CBMSCommon.CBDocGenerator.GetFinalEResponseCBDocument(this.MyCBCase, objCBR);
        }
        catch (Exception ex)
        { 
            
        }
        return b;
    }
    private void setDocTypeDescriptionSettings(List<MDocType> li,int DocTypeID)
    {
        if (li != null)
        {
            Dictionary<int, MDocType> di = new Dictionary<int, MDocType>();

            foreach (MDocType obj in li)
            {
                if (obj.DocTypeID.Equals(CommonUtility.Util.if_i(CBDocumentTypeID.SelectedItem.Value, 0)))
                {
                    lblDocTypeDesc.Text = CommonUtility.Util.if_s(obj.Description);
                    if (obj.DocTypeID == DocTypeID)
                    {
                        trDocTypDescLabel.Visible = true;
                        trDocTypPlsDescLabel.Visible = true;
                    }
                    else
                    {
                        trDocTypDescLabel.Visible = true;
                        trDocTypPlsDescLabel.Visible = false;
                    }
                }
            }
        }
    
    }
    private string ValidateTotalUploadedFileContentSize(bool FileUploadHasFile)
    {
        int EResponseMaxLimitSize = 41943040; //40 MB in bytes
        int totalUploadedFileContentSize = 0;
        bool IsDocumentSizeExceeds = false;
        string errorMsg = string.Empty;
        try
        {
            if (IsEResponseEnabled)
            {
                GridView grdDocumentGrid = WucCBDocumentGrid1.FindControl("GridView1") as GridView;
                if (grdDocumentGrid != null)
                {
                    for (int i = 0; i < grdDocumentGrid.Rows.Count; i++)
                    {
                        HiddenField hFieldContentSize = (HiddenField)grdDocumentGrid.Rows[i].FindControl("hFieldContentSize");
                        if (hFieldContentSize != null)
                        {
                            totalUploadedFileContentSize += Convert.ToInt32(hFieldContentSize.Value);
                        }
                    }
                }
                if (FileUploadHasFile)
                {
                    if ((totalUploadedFileContentSize + FileUpload1.FileBytes.Length) > EResponseMaxLimitSize)
                    {
                        IsDocumentSizeExceeds = true;
                    }
                }
                else
                {
                    if (totalUploadedFileContentSize > EResponseMaxLimitSize)
                        IsDocumentSizeExceeds = true;
                }
                if (IsDocumentSizeExceeds)
                {
                    errorMsg = "Total attachment size cannot exceed 40mb. Please reduce the number of documents or size of the file(s).";
                }
            }
        }
        catch (Exception ex)
        { 
            
        }
        return errorMsg;
    }
    private bool SetMaxFileSizeErrorMessage(string FileSizeErrorMsg)
    {
        bool isSetMsg = false;

        if (!string.IsNullOrEmpty(FileSizeErrorMsg))
        {
            WucMessage1.AddMessageError(FileSizeErrorMsg);
            isSetMsg = true;
        }
        return isSetMsg;
    }
}
