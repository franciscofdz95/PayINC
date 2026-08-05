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
using System.Collections.Generic;
using System.IO;
using System.Drawing.Imaging;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using CommonUtility;

public partial class web_SecureChargebackForms_frmChargebackDetails : frmBaseDataEntry
{

	// NOTE: this displays the individual details for a specific chargeback.
	// this is not to be confused with another similarly named file in the SecureReportForms directory.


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

	private enum eActions : int
	{
		NoActions = 0,
		//ActionsForPending = 1,
		ActionsForNewCase = 2,
		ActionsForAccepted = 3

	}

	private bool HasCase = false;

	public string CBCaseUID
	{
		get
		{
			if (ViewState["CBCaseUID"] != null)
			{
				return (string)ViewState["CBCaseUID"];
			}
			else
			{
				return null;
			}
		}
		set
		{
			ViewState["CBCaseUID"] = value;
		}
	}

	public string CBUID
	{
		get
		{
			if (ViewState["CBUID"] != null)
			{
				return (string)ViewState["CBUID"];
			}
			else
			{
				return null;
			}
		}
		set
		{
			ViewState["CBUID"] = value;
		}
	}

	public string RRUID
	{
		get
		{
			if (ViewState["RRUID"] != null)
			{
				return (string)ViewState["RRUID"];
			}
			else
			{
				return null;
			}
		}
		set
		{
			ViewState["RRUID"] = value;
		}
	}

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
	protected void Page_Load(object sender, EventArgs e)
	{

		// this page is visable to all users. however:

		// 1) if you're using CMBS and a case is not open, then it will present options
		// for you at the bottom.

		// 2) if you're using CBMS and a case IS OPEN and pending, then it will redirect you to the
		// dispute page

		// 3) if you're using CBMS and a case IS OPEN and status is "Merchant Represent" then it will
		// display normal for you with the response shown at the bottom.

		// 4) IF you're not using CBMS, then this page will appear as normal, but there will be no
		// options at the bottom.


		/*
         * CBUID -> check if case exists. if so, then redirect to it.
         * RRUID -> check if case exists. if so, then redirect to it.
         * CBCaseUID -> case can either be RR or CB case.
         * */

		IsEResponseEnabled = UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.DisputeViaEResponse;

		Aspose.Pdf.License licPdf = new Aspose.Pdf.License();
		licPdf.SetLicense(@"Aspose.Total.lic");


		// the whole goal of this is to fill this.MyCBCase. so we don't perform this on postback. we do this every single time.


		this.MyCBCase = null;

		// only 1 of these 3 can be displayed
		this.CBCaseUID = CommonUtility.Util.if_s(Request.QueryString["CBCaseUID"]);
		this.RRUID = CommonUtility.Util.if_s(Request.QueryString["RRUID"]);
		this.CBUID = CommonUtility.Util.if_s(Request.QueryString["CBUID"]);


		// handle postback paramter
		if (HttpContext.Current.IsSameDomain(Request.QueryString["PostBackUrl"]))
		{
			btnBack.Visible = true;
			this.PostBackURL = Request.QueryString["PostBackUrl"];
		}
		else
		{
			btnBack.Visible = false;
		}


		if (!string.IsNullOrEmpty(this.CBCaseUID) && string.IsNullOrEmpty(this.RRUID) && string.IsNullOrEmpty(this.CBUID))
		{
			// HAS CASE!!!

			// case specific
			this.HasCase = true;

			this.MyCBCase = DataCBCase.GetCBCase(new Guid(this.CBCaseUID), UserSessions.CurrentMerchant.SettlePlatformMid);

			if (this.MyCBCase != null)
			{
				this.IsRetrievalRequest = this.MyCBCase.IsRetrievalRequest();
				this.FormShow(this.CBCaseUID);
			}
		}
		else if (string.IsNullOrEmpty(this.CBCaseUID) && !string.IsNullOrEmpty(this.RRUID) && string.IsNullOrEmpty(this.CBUID))
		{
			// retrieval record specific (implies that no case has been created for it).
			pnlReview.Visible = false;
			this.HasCase = false;
			this.MyCBCase = DataCBCase.GetRetrieval(new Guid(this.RRUID), UserSessions.CurrentMerchant.SettlePlatformMid);

			// the reason we must redirect is because this.MyCBCase needs to work off the proper URL. if we don't redirect then the case won't be found in the Items dictionary.
			// yes, i suppose we could manipulate the dictionary manually but that just seemed really messy. i'm opting for just doing a direct so that everything
			// fits nicer together.

			//Ani-DM-763
			if (this.MyCBCase != null)
				Response.Redirect(WebUtil.GetMyUrl(string.Format("CBCaseUID={0}", this.MyCBCase.CBCaseUID)));
			//this.IsRetrievalRequest = true;
			//this.FormShow(this.RRUID);
		}
		else if (string.IsNullOrEmpty(this.CBCaseUID) && string.IsNullOrEmpty(this.RRUID) && !string.IsNullOrEmpty(this.CBUID))
		{
			// chargeback specific (implies that no case has been created for it).
			pnlReview.Visible = false;
			this.HasCase = false;
			this.MyCBCase = DataCBCase.GetChargeback(new Guid(this.CBUID), UserSessions.CurrentMerchant.SettlePlatformMid);
			Response.Redirect(WebUtil.GetMyUrl(string.Format("CBCaseUID={0}", this.MyCBCase.CBCaseUID)));
			//this.IsRetrievalRequest = false;
			//this.FormShow(this.CBUID);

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

	private void ShowActionPanel(eActions eA)
	{
		// set to defaults first.
		pnlActionsForPending.Visible = false;
		pnlActionsForAccepted.Visible = false;

		// show/hide our panel 
		switch (eA)
		{
			case eActions.ActionsForNewCase:
				pnlActionsForPending.Visible = true;
				break;

			case eActions.ActionsForAccepted:
				pnlActionsForAccepted.Visible = true;
				break;

			default:
				pnlActionsForPending.Visible = false;
				break;
		}

		// if we're showing our panel, run thru our rules to make sure
		// we can even fight it.
		if (pnlActionsForPending.Visible)
		{

			CBReasonCodes objCBR = null;
			if (this.IsRetrievalRequest)
			{

				// TODO: use additional rules from ref_Retrievals to detect if this RR is even fightable.

				//objCBR = LookupTableHandler.GetRRReasonCode(this.MyCBCase.CBReasonCode);

				//if (objCBR != null)
				//{
				//    if (objCBR.IsWinnable == true && this.MyCBCase.CanFight && ChargebackFacade.IsRetrievalFightable(this.MyCBCase))
				//    {
				//        // so far so good.
				//    }
				//    else
				//    {
				//        pnlActionsForPending.Visible = false;
				//    }
				//}

				pnlActionsForPending.Visible = this.MyCBCase.CanFight;
			}
			else
			{
				objCBR = LookupTableHandler.GetCBReasonCode(this.MyCBCase.CBReasonCode);

				if (objCBR != null)
				{
					if (objCBR.IsWinnable == true && this.MyCBCase.CanFight && ChargebackFacade.IsChargebackFightable(this.MyCBCase))
					{
						// so far so good.
					}
					else
					{
						pnlActionsForPending.Visible = false;
					}
				}
			}


		}

	}

	// merchant wants to open a case and dispute.
	protected void btnDispute_Click(object sender, EventArgs e)
	{
		// marked as pending. the merchant is currently composing his dispute response.
		if (this.MyCBCase != null)
		{
			this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.PENDING;
			DataCBCase.UpdateCBCase(this.MyCBCase);

			if (this.IsRetrievalRequest)
			{
				WucMessage1.AddMessageStatus("Retrieval case opened.");
				DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, CBCase.eCBCaseStatus.PENDING, UserSessions.CurrentUser.UID, "Retrieval Case Opened by Merchant");

			}
			else
			{
				WucMessage1.AddMessageStatus("Chargeback case opened. Merchant Dispute.");
				DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, CBCase.eCBCaseStatus.PENDING, UserSessions.CurrentUser.UID, "Chargeback Case Opened by Merchant");
			}

			// redirect to dispute.
			Response.Redirect(String.Format("~/web/SecureChargebackForms/frmChargebackDispute.aspx?CBCaseUID={0}", this.MyCBCase.CBCaseUID));
		}
	}

	// merchant assumes responsbility of chargeback.
	protected void btnValid_Click(object sender, EventArgs e)
	{
		if (this.MyCBCase != null)
		{
			if (!IsEResponseEnabled)
			{

				this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.ACCEPTED;
				DataCBCase.UpdateCBCase(this.MyCBCase);


				if (this.IsRetrievalRequest)
				{
					// mark it as merchant assumed.
					DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, CBCase.eCBCaseStatus.ACCEPTED, UserSessions.CurrentUser.UID, "Merchant assumes responsibility for Retrieval Request");
					WucMessage1.AddMessageStatus("Retrieval Request marked as Accepted");
				}
				else
				{
					// mark it as merchant assumed.
					DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, CBCase.eCBCaseStatus.ACCEPTED, UserSessions.CurrentUser.UID, "Merchant assumes responsibility for Chargeback Case");
					WucMessage1.AddMessageStatus("Chargeback Marked as Accepted");
				}
			}
			else
			{
				this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.PENDINGACCEPTED;
				DataCBCase.UpdateCBCase(this.MyCBCase);

				if (this.IsRetrievalRequest)
				{
					// mark it as merchant assumed.
					DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, CBCase.eCBCaseStatus.PENDINGACCEPTED, UserSessions.CurrentUser.UID, "Merchant assumes responsibility for Retrieval Request");
					WucMessage1.AddMessageStatus("Your case has been set to Merchant Accepts Liability.");
				}
				else
				{
					// mark it as merchant assumed.
					DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, CBCase.eCBCaseStatus.PENDINGACCEPTED, UserSessions.CurrentUser.UID, "Merchant assumes responsibility for Chargeback Case");
					WucMessage1.AddMessageStatus("Your case has been set to Merchant Accepts Liability.");
				}
			}

			Response.Redirect("~/web/SecureChargebackForms/frmChargebackDetails.aspx?CBCaseUID=" + this.MyCBCase.CBCaseUID);
		}
	}

	public override void FormShow(string ID)
	{

		if (this.IsRetrievalRequest)
		{
			lblTitle.Text = "Retrieval Request Case Details";
			btnDispute.Text = "Respond to Retrieval Request";
			btnValid.Text = "Accept Request (Dismiss)";
			btnValid.OnClientClick = "return confirm('Are you sure you want to assume responsibility for this Retrieval Request?')";
			btnReview.Text = "View Retrieval Response Document";
		}
		else
		{
			lblTitle.Text = "Chargeback Case Details";
			btnDispute.Text = "Dispute Case"; //  
			btnValid.Text = "Accept Liability";
			btnValid.OnClientClick = "return confirm('Are you sure you want to assume responsibility for this chargeback?')";
			btnReview.Text = "View Chargeback Document";
		}

		// performs the form binding.
		WucCBInfoBlock1.initialize(this.MyCBCase, this.IsRetrievalRequest);

		if (UserSessions.CurrentMerchant.UseCBMS)
		{
			switch (this.MyCBCase.CBCaseStatusID)
			{
				case CBCase.eCBCaseStatus.PENDING:
					// redirect. to dispute page. this means that a case was
					// opened and the merchant is still composing the dispute.

					Response.Redirect("~/web/SecureChargebackForms/frmChargebackDispute.aspx?CBCaseUID=" + this.MyCBCase.CBCaseUID);
					break;

				case CBCase.eCBCaseStatus.NEW:
					// case not created yet
					this.ShowActionPanel(eActions.ActionsForNewCase);
					this.FillCaseDetails();

					break;

				case CBCase.eCBCaseStatus.ACCEPTED:

					this.ShowActionPanel(eActions.ActionsForAccepted);

					this.FillCaseDetails();

					// only display the button if report date is within 60 days. otherwise, it gets hidden from the new queue.
					if (this.MyCBCase.ReportDate.AddDays(Math.Abs(CBCase.MINIMUM_DAYS_AGO_FOR_NEW)) >= DateTime.Now)
					{
						btnReOpen.Visible = true;
					}
					else
					{
						btnReOpen.Visible = false;
					}

					break;

				default:
					// display case details
					this.ShowActionPanel(eActions.NoActions);
					this.FillCaseDetails();
					break;
			}
		}
		else
		{
			// just display normal chargeback info
			this.ShowActionPanel(eActions.NoActions);
		}

		//if (this.HasCase)
		//{
		//    Hashtable prms = new Hashtable();
		//    WucCBDocumentGrid1.CBCaseID = this.MyCBCase.CBCaseID;
		//    WucCBDocumentGrid1.SetDataSource(prms, 999);
		//    fsDocuments.Visible = true;
		//}
		//else
		//{
		//    fsDocuments.Visible = false;
		//}


		this.RefreshDocuments();
	}

	//protected void web_SecureChargebackForms_frmChargebackDetails_PreRender(object sender, EventArgs e)
	//{

	//    fsDocuments.Visible = WucCBDocumentGrid1.HasDocuments;

	//}

	private void FillCaseDetails()
	{
		// fill all details assocatied with a cbms case. (ie, response, etc.

		Hashtable prms = new Hashtable();
		prms.Add("@MerchantID", UserSessions.CurrentMerchant.SettlePlatformMid);
		prms.Add("@CBCaseID", this.MyCBCase.CBCaseID);
		List<CBResponse> liCBR = DataCBResponse.SelectCBResponse(prms);

		if (liCBR != null && liCBR.Count == 1)
		{
			litDispute.Text = liCBR[0].DisputeBody.Replace(Environment.NewLine, "<br />");
			fsDisputeText.Visible = true;
			pnlReview.Visible = true;
		}
		else
		{
			fsDisputeText.Visible = false;
			pnlReview.Visible = false;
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

	protected void btnReview_Click(object sender, EventArgs e)
	{


		CBResponse objCBR = new CBResponse();

		objCBR = ChargebackFacade.FillCBResponse(this.MyCBCase);

		byte[] b_final_pdf = CBMSCommon.CBDocGenerator.ViewFinalChargebackDocument(this.MyCBCase, objCBR);


		if (b_final_pdf.Length == 0)
		{
			// error, something happened.
		}
		else
		{
			string filenamepre = "";
			if (this.MyCBCase.IsRetrievalRequest())
			{
				filenamepre = "Retrieval_Preview_" + Guid.NewGuid().ToString() + ".pdf";
			}
			else
			{
				filenamepre = "Chargeback_Preview_" + Guid.NewGuid().ToString() + ".pdf";
			}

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

	protected void btnReOpen_Click(object sender, EventArgs e)
	{
		if (this.MyCBCase != null)
		{
			this.MyCBCase.CBCaseStatusID = CBCase.eCBCaseStatus.NEW;
			DataCBCase.UpdateCBCase(this.MyCBCase);

			if (this.IsRetrievalRequest)
			{
				// mark it as merchant assumed.
				DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, CBCase.eCBCaseStatus.NEW, UserSessions.CurrentUser.UID, "Mercant Re-Opens Retrieval Request");
				WucMessage1.AddMessageStatus("Retrieval Request Has Been Re-Opened");
				Response.Redirect(WebUtil.GetMyUrl());
			}
			else
			{
				// mark it as merchant assumed.
				DataCBCase.InsertCBCaseStatusLog(this.MyCBCase.CBCaseID, CBCase.eCBCaseStatus.NEW, UserSessions.CurrentUser.UID, "Merchant Re-Opens Chargeback Case");
				WucMessage1.AddMessageStatus("Chargeback Case Has Been Re-Opened");
				Response.Redirect(WebUtil.GetMyUrl());
			}
		}
	}
}
