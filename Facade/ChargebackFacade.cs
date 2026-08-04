using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data;
using System.Web;
using System.Collections;

namespace PaymentXP.Facade
{
    public class ChargebackFacade
    {

        private bool _IsRetrievalRequest = false;

        public bool IsRetrievalRequest
        {
            get { return _IsRetrievalRequest; }
            set { _IsRetrievalRequest = value; }
        }

        private string _MerchantID;

        public string MerchantID
        {
            get { return this._MerchantID; }
        }

        public ChargebackFacade(string MerchantID)
        {
            this._MerchantID = MerchantID;
            //this.RefreshRulesets();
        }

        /// <summary>
        /// is this chargeback record even applicable to be fought? examines datasourceid, and cbtype
        /// </summary>
        /// <returns></returns>
        public static bool IsChargebackFightable(CBCase objC)
        {

            bool perform = false;

            switch (objC.DataSourceID)
            {
                case 4: // omaha wells
                case 7: // omaha ncal
                case 10: // wood forest
                    perform = true;
                    break;
            }


            if (perform && objC.CBType == CBCase.eCBTypes.FIRST_CB)
            {
                perform = true;
            }
            else
            {
                perform = false;
            }

            if (perform && objC.CBAmount > 0) //do not allow user to fight credits
            {
                perform = true;
            }
            else
            {
                perform = false;
            }

            return perform;
        }

        public void GetMatchAndResponse(CBCase objCase, CBResponse objResp, Dictionary<Guid, CBRulesetBase> DiRuleset)
        {
            // purpose of this function: given a chargeback case, run it through each ruleset to see if it matches or not.

            // once we hit the first match, we exit.


            if (objCase != null)
            {

                if (objResp == null)
                {
                    objResp = new CBResponse();
                    objResp.CBCaseID = objCase.CBCaseID;
                    objResp.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.NoAttempt;
                    objResp.CreateDate = DateTime.Now;
                    objResp.DateResponseSent = DateTime.MinValue;
                    //objResp.FinalVersion
                    // fill the rest as neccesary
                }

                // keep original values
                string orig_AVSMessage = objResp.AVSMessage;
                string orig_CVVMessage = objResp.CVVMessage;
                string orig_PricePointMessage = objResp.PricePointMessage;
                string orig_StandardMessage = objResp.DisputeBody;

                if (DiRuleset != null)
                {

                    // first we set defaults, and then we overwrite if match found.
                    foreach (KeyValuePair<Guid, CBRulesetBase> kvp in DiRuleset)
                    {

                        Type t = kvp.Value.GetType();

                        if (t == typeof(CBRulesetStandard) && string.IsNullOrEmpty(objResp.DisputeBody))
                        {
                            CBRulesetStandard objStandard = (CBRulesetStandard)kvp.Value;

                            if (objStandard.CardTypeID == (int)objCase.CardTypeID && objStandard.CBReasonCodeID == objCase.CBReasonCode)
                            {
                                objResp.DisputeBody = objStandard.StandardMessage;
                            }
                        }
                        else if (t == typeof(CBRulesetAVS) && string.IsNullOrEmpty(objResp.AVSMessage))
                        {
                            CBRulesetAVS objAVS = (CBRulesetAVS)kvp.Value;

                            if (objAVS.AVSResponseCode == objCase.AVSResult)
                            {
                                objResp.AVSMessage = objAVS.AVSMessage;
                            }
                        }
                        else if (t == typeof(CBRulesetCVV) && string.IsNullOrEmpty(objResp.CVVMessage))
                        {
                            CBRulesetCVV objCVV = (CBRulesetCVV)kvp.Value;

                            if (objCVV.CVV2Code == objCase.CVVResult)
                            {
                                objResp.CVVMessage = objCVV.CVV2Message;
                            }
                        }
                        else if (t == typeof(CBRulesetPricePoint) && string.IsNullOrEmpty(objResp.PricePointMessage))
                        {
                            CBRulesetPricePoint objPP = (CBRulesetPricePoint)kvp.Value;

                            switch (objPP.PriceOperator)
                            {
                                case CBRulesetPricePoint.ePriceOperator.LessThan:
                                    if (objCase.CBAmount < objPP.PricePoint)
                                    {
                                        objResp.PricePointMessage = objPP.PricePointMessage;
                                    }
                                    break;

                                case CBRulesetPricePoint.ePriceOperator.LessThanOrEqualTo:
                                    if (objCase.CBAmount <= objPP.PricePoint)
                                    {
                                        objResp.PricePointMessage = objPP.PricePointMessage;
                                    }
                                    break;

                                case CBRulesetPricePoint.ePriceOperator.EqualTo:
                                    if (objCase.CBAmount == objPP.PricePoint)
                                    {
                                        objResp.PricePointMessage = objPP.PricePointMessage;
                                    }
                                    break;

                                case CBRulesetPricePoint.ePriceOperator.GreaterThanOrEqualTo:
                                    if (objCase.CBAmount >= objPP.PricePoint)
                                    {
                                        objResp.PricePointMessage = objPP.PricePointMessage;
                                    }
                                    break;

                                case CBRulesetPricePoint.ePriceOperator.GreaterThan:
                                    if (objCase.CBAmount > objPP.PricePoint)
                                    {
                                        objResp.PricePointMessage = objPP.PricePointMessage;
                                    }
                                    break;
                            }
                        }
                    }
                }

            }
        }

        public static bool FillFinalVersionTemplate(CBCase objCase, CBResponse objResponse, MerchantApp objMA, List<MDoc> liDD)
        {
            bool ret = false;
            string my_template_cover = "";
            string my_template_dispute = "";
            string my_output = "";

            // for now, we just pullout all templates.
            List<CBDisputeTemplate> li = DataCBDisputeTemplate.GetCBDisputeTemplate();

            CBDisputeTemplate objDT = null;

            if (li != null && li.Count >= 2)
            {

                if (objCase.IsRetrievalRequest())
                {
                    objDT = li.Find(delegate(CBDisputeTemplate p)
                    {
                        return p.ID == (int)CBCase.eCBDisputeTemplate.RetrievalTemplateCover;
                    });

                    if (objDT != null)
                    {
                        my_template_cover = objDT.DisputeTemplate;
                    }

                    objDT = li.Find(delegate(CBDisputeTemplate p)
                    {
                        return p.ID == (int)CBCase.eCBDisputeTemplate.RetrievalTemplateDispute;
                    });

                    if (objDT != null)
                    {
                        my_template_dispute = objDT.DisputeTemplate;
                    }
                }
                else
                {
                    objDT = li.Find(delegate(CBDisputeTemplate p)
                    {
                        return p.ID == (int)CBCase.eCBDisputeTemplate.StandardFDRTemplateCover;
                    });

                    if (objDT != null)
                    {
                        my_template_cover = objDT.DisputeTemplate;
                    }

                    objDT = li.Find(delegate(CBDisputeTemplate p)
                    {
                        return p.ID == (int)CBCase.eCBDisputeTemplate.StandardFDRTemplateDispute;
                    });

                    if (objDT != null)
                    {
                        my_template_dispute = objDT.DisputeTemplate;
                    }
                }

            }

            // pull PXP transaction if it exists.
            CreditCardTransaction objCC = new CreditCardTransaction();
            if (objCase.TransID > 0)
            {
                objCC = DataCreditCardTransaction.GetInstance().GetCCTransaction(objCase.objMA.ID, objCase.TransID);
                if(objCC == null)
                {
                    objCC = new CreditCardTransaction();
                }
            }




            Dictionary<string, string> diTemplate = new Dictionary<string, string>();

            //Dictionary<string, string> di = GetChargebackInfo(objMA.SettlePlatformMid, objCase.ChargebackUID);

            diTemplate.Add("pagetitle", "");
            diTemplate.Add("cbreasoncodeid", objCase.CBReasonCode);
            diTemplate.Add("cbamount", string.Format("{0:F2}", objCase.CBAmount));
            diTemplate.Add("cbpostingdate", objCase.ReportDate.ToString("M/d/yyyy"));
            diTemplate.Add("cbreferencenumber", objCase.CBReferenceNumber);
            diTemplate.Add("sequencenumber", objCase.CaseNumber);
            diTemplate.Add("disputebody", "<br />" + objResponse.DisputeBody.Replace("\r\n", "<br />").Replace("\n", "<br />"));
            diTemplate.Add("merchantname", objMA.BusinessDBAName);
            diTemplate.Add("merchantlocation", CommonUtility.Formatting.FormatAddress("", objMA.BusinessMailingAddress, "", objMA.BusinessMailingCity, objMA.BusinessMailingState, objMA.BusinessMailingZip, CommonUtility.Formatting.eAddressFormatBreaks.htmlbr));
            diTemplate.Add("businessphone", objMA.BusinessPhone);
            diTemplate.Add("mid", objCase.CaseMerchantID);
            //diTemplate.Add("billingdescriptor", objMA.Descriptor);
            diTemplate.Add("cardholdername", string.Format("{0} {1}", objCC.BillingFirstName ?? "", objCC.BillingLastName ?? ""));
            diTemplate.Add("cardnumber", objCase.CardNumber);
            diTemplate.Add("expirationdate", objCC.CardExpDateMMYY ?? "");
            diTemplate.Add("transactionamount", string.Format("{0:F2}", objCase.CBAmount));
            diTemplate.Add("transactiondate", objCase.TransDate.ToString("M/d/yyyy"));

            if (objCase.BatchReportDate == DateTime.MinValue)
            {
                diTemplate.Add("settlementdate", "");
            }
            else
            {
                diTemplate.Add("settlementdate", objCase.BatchReportDate.ToString("M/d/yyyy"));
            }


            diTemplate.Add("authorizationcode", objCase.BatchAuthCode);

            if (!string.IsNullOrEmpty(objCase.AVSResult))
            {
                // we favor the avs results from pxp than batchdata
                diTemplate.Add("avs", objCase.AVSResult);
            }
            else
            {
                diTemplate.Add("avs", objCase.BatchAvs);
            }

            diTemplate.Add("cvv", objCase.CVVResult);          // TODO: find this somewhere

            diTemplate.Add("orderid", "N/A");
            diTemplate.Add("shippingcarrier", "N/A");   // TODO: this is all aux information related to the case. get this from the user somehow?
            diTemplate.Add("shippingdate", "N/A");      // TODO: maybe just use a simple form? or a webservice?
            diTemplate.Add("shippingstatus", "N/A");
            diTemplate.Add("trackingnumber", "N/A");

            diTemplate.Add("orderdescription", CommonUtility.Util.if_s(objCC.Description ?? ""));

            string billing_name = String.Format("{0} {1}", CommonUtility.Util.if_s(objCC.BillingFirstName ?? ""), CommonUtility.Util.if_s(objCC.BillingLastName ?? ""));
            diTemplate.Add("billingname", billing_name);
            diTemplate.Add("billingcompany", "N/A");
            diTemplate.Add("billingemail", objCC.Email ?? "");
            diTemplate.Add("billingaddress", CommonUtility.Formatting.FormatAddress(billing_name, objCC.BillingAddress ?? "", "", objCC.BillingCity ?? "", objCC.BillingState ?? "", objCC.BillingZip ?? "", CommonUtility.Formatting.eAddressFormatBreaks.htmlbr));
            diTemplate.Add("billingcountry", objCC.BillingCountry ?? "");
            diTemplate.Add("billingphone", objCC.BillingPhone ?? "");
            diTemplate.Add("billingwebsite", "N/A");
            diTemplate.Add("shippingname", string.Format("{0} {1}", objCC.ShippingFirstName ?? "", objCC.ShippingLastName ?? ""));
            diTemplate.Add("shippingcompany", "N/A");
            diTemplate.Add("shippingemail", "N/A");
            diTemplate.Add("shippingaddress", CommonUtility.Formatting.FormatAddress(objCC.ShippingFirstName ?? "" + " " + objCC.ShippingLastName ?? "", objCC.ShippingAddress ?? "", objCC.ShippingAddress2 ?? "", objCC.ShippingCity ?? "", objCC.ShippingState ?? "", objCC.ShippingZip ?? "", CommonUtility.Formatting.eAddressFormatBreaks.htmlbr));
            diTemplate.Add("shippingcountry", objCC.ShippingCountry ?? "");

            diTemplate.Add("mcc", objCase.MerchantCategoryCode);
            diTemplate.Add("cardtype", objCase.CardType);


            // the reference number
            string myrefnum = objCase.ReferenceNumber.Trim();
            if (myrefnum.Length >= 23)
            {
                myrefnum = myrefnum.Substring(0, 23);
            }

            diTemplate.Add("ARN", myrefnum);


            List<string> liContents = new List<string>();

            if (objCase.IsRetrievalRequest())
            {

                liContents.Add("Retrieval Request (This Page) - Page 1");
                liContents.Add("Additional Message - Page 2");
            }
            else
            {

                liContents.Add("Chargeback Reversal Request (This Page) - Page 1");
                liContents.Add("Chargeback Rebuttal - Page 2");
            }


            if (liDD != null && liDD.Count > 0)
            {

                int i = 3;
                int page_index = 0;

                foreach (MDoc objDoc in liDD)
                {
                    string doc_notes = "";
                    if (!string.IsNullOrEmpty(objDoc.Description))
                    {
                        doc_notes = " - " + objDoc.Description;
                    }

                    liContents.Add(string.Format("Document - {0} {1}", objDoc.DocTypeDescription, doc_notes));

                }
            }

            StringBuilder sbcon = new StringBuilder();
            sbcon.Append("<ol>");
            //int count = 1;
            foreach (string str in liContents)
            {
                //sbcon.Append(string.Format("<li>{0}. {1}</li>", count.ToString(), str));
                sbcon.Append(string.Format("<li>{0}</li>", str));
                //++count;
            }
            sbcon.Append("</ol>");

            diTemplate.Add("contentslist", sbcon.ToString());

            CommonUtility.Template t = new CommonUtility.Template();

            ret = t.getTemplateAndFill_FromString(my_template_cover, diTemplate, ref my_output);
            if (ret == true)
            {
                objResponse.FinalVersionCover = my_output;
            }

            ret = t.getTemplateAndFill_FromString(my_template_dispute, diTemplate, ref my_output);
            if (ret == true)
            {
                objResponse.FinalVersionDispute = my_output;
            }



            return ret;

        }

        //public CBCase InsertNewCase(string OriginalCBUID)
        //{
        //    CBCase objC = null;

        //    if (this.MerchantID != "" && OriginalCBUID != "")
        //    {
        //        objC = DataCBCase.InsertCBCase(this.MerchantID, OriginalCBUID, null);

        //        if (objC != null)
        //        {
        //            DataCBCase.InsertCBCaseStatusLog(objC.CBCaseID, CBCase.eCBCaseStatus.PENDING, "", "Chargeback case opened");
        //            this.IsRetrievalRequest = false;
        //        }
        //    }

        //    return objC;
        //}

        //public CBCase InsertNewCaseRR(string RRUID)
        //{
        //    CBCase objC = null;

        //    if (this.MerchantID != "" && RRUID != "")
        //    {
        //        objC = DataCBCase.InsertCBCase(this.MerchantID, null, RRUID);

        //        if (objC != null)
        //        {
        //            DataCBCase.InsertCBCaseStatusLog(objC.CBCaseID, CBCase.eCBCaseStatus.PENDING, "", "Retrieval Request case opened");
        //            this.IsRetrievalRequest = true;
        //        }
        //    }

        //    return objC;
        //}

        /// <summary>
        /// fill the cbresponse object from the chargeback data
        /// </summary>
        /// <param name="MerchantID"></param>
        /// <param name="CBCaseID"></param>
        /// <returns></returns>
        public static CBResponse FillCBResponse(CBCase myCBCase)
        {
            CBResponse objRet = null;

            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", myCBCase.MerchantID);
            prms.Add("@CBCaseID", myCBCase.CBCaseID);

            List<CBResponse> liCBR = DataCBResponse.SelectCBResponse(prms);

            if (liCBR != null && liCBR.Count == 1)
            {
                objRet = liCBR[0];
            }

            return objRet;
        }

        /// <summary>
        /// defaults override to false.
        /// </summary>
        /// <param name="myCBCase"></param>
        /// <returns></returns>
        public static MerchantApp GetMerchant(CBCase myCBCase)
        {
            return GetMerchant(myCBCase, false);
        }

        public static MerchantApp GetMerchant(CBCase myCBCase, bool ForceOverride)
        {
            if (myCBCase != null)
            {
                if (ForceOverride || String.IsNullOrEmpty(myCBCase.MerchantID))
                {
                    DataCBCase.FillWithMerchant(myCBCase);
                }

                return myCBCase.objMA;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// always returns the upper case
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public static string GetCaseIdentifier(HttpRequest req)
        {
            if (!string.IsNullOrEmpty(req.QueryString["CBCaseUID"]))
            {
                return req.QueryString["CBCaseUID"].ToUpper().Trim();
            }
            else if (!string.IsNullOrEmpty(req.QueryString["CBUID"]))
            {
                return req.QueryString["CBUID"].ToUpper().Trim();
            }
            else if (!string.IsNullOrEmpty(req.QueryString["RRUID"]))
            {
                return req.QueryString["RRUID"].ToUpper().Trim();
            }
            else
            {
                return "";
            }
        }
        
        ///function return the reasoncode is Allocation type or not for Visa cards by koshlendra for PXP-4448 on 26/03/2018 start
        /// <summary>
        /// function return the reasoncode is Allocation type or not for Visa cards by koshlendra for PXP-4448 on 26/03/2018
        /// </summary>
        /// <param name="cbReasonCode"></param>
        /// <param name="cardType"></param>
        /// <returns></returns>
        public static bool IsVisaAllocationReasoncode(string cbReasonCode, int cardTypeId)
        {
            bool isAllocationtype=false;

            Hashtable prms = new Hashtable();
            switch (cardTypeId)
            {
                case 1:
                    prms.Add("@BankType", "VISA");
                    break;

                case 2:
                    prms.Add("@BankType", "MC");
                    break;

                case 4:
                    prms.Add("@BankType", "DIS");
                    break;
            }

            prms.Add("@id", cbReasonCode);
            CBReasonCodes objCBReasonCode = DataCBReasonCodes.GetVisaCBReasonCode(prms);
            if (objCBReasonCode != null )
            {
                if (objCBReasonCode.DaysToRespond != null && objCBReasonCode.DaysToRespond == Constants.VISA_ALLOCATION_CB_REASONCODES_DAYSTORESPOND)
                 isAllocationtype= true;
                else
                 isAllocationtype= false;
            

            }
                return isAllocationtype;

        }

        //code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-04-2018 start      
        /// <summary>
        /// GetDaTaSourceIDByMerchantID use for Getting datasourecid for MID
        /// </summary>
        /// <param name="prms">merchantID</param>
        /// <returns>DatasourceID</returns>
        public static int GetDataSourceIDByMerchantID(string merchantID)
        {
            int datasourceId = 0;
            Hashtable prms = new Hashtable();

            prms.Add("@MerchantId", merchantID);
            datasourceId = DataCBCase.GetDataSourceIDByMerchantID(prms);
            return datasourceId;

        }
        //code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-04-2018 end
        #region CBDocumentGenerator


        #endregion

        public static MPSEmailTemplate NotifyDisputeResponse(string disputeType, string privateLabelUID, MerchantApp app, CBCase cbCase)
        {
            DataCompliance dataComliance = new DataCompliance();
            Hashtable prms = new Hashtable();

            MPSEmailTemplate emailTemplate = null;

            //Create Email Template
            DataMPSEmailTemplate dataMPSEmailTemplate = new DataMPSEmailTemplate();
            emailTemplate = dataMPSEmailTemplate.GetTemplate("DisputeResponseTemplateEN");

            if (emailTemplate != null)
            {
                MPSEmailTemplate email = new MPSEmailTemplate();

                StringBuilder sb = new StringBuilder();
                string MerUrl = Constants.INSIGHT_URL;

                string phone = "888.869.0469";
                string CompanyName = ResourceService.AppResources["MeritusCompanyName"];
                string companyHeader = ResourceService.AppResources["MeritusLogoUrl"];
                string websiteURL = ResourceService.AppResources["MeritusWebsite"];
                string facebookurl = ResourceService.AppResources["MeritusFacebookUrl"];
                string linkedinurl = ResourceService.AppResources["MeritusLinkedInUrl"];
                string twitterurl = ResourceService.AppResources["MeritusTwitterUrl"];

                if (!string.IsNullOrEmpty(privateLabelUID))
                {
                    PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(privateLabelUID);
                    CompanyName = objPrivateLabel.PLCompanyName;
                    MerUrl = objPrivateLabel.MerchantPortalUrl;
                    phone = objPrivateLabel.PLPhone;
                    websiteURL = objPrivateLabel.PLWebsite;
                    companyHeader = "https://www.paymentxp.com/applicationxp/images/" + objPrivateLabel.PLHeaderLogo;
                    facebookurl = "";
                    linkedinurl = "";
                    twitterurl = "";
                }

                string cbcaseType = string.Empty;

                if (disputeType.Equals("Chargeback"))
                    cbcaseType = "Dispute";
                else
                    cbcaseType = "Retrieval";

                Dictionary<string, string> diSubject = new Dictionary<string, string>()
                     {
                         {"PLCompanyName", CompanyName},
                         {"DisputeType", cbcaseType}
                     };
                Dictionary<string, string> diContent = new Dictionary<string, string>()
                     {
                          {"PLCompanyName", CompanyName},
                          {"CompanyHeader", companyHeader},
                          {"MerchantID", app.SettlePlatformMid},
                          {"ReferenceNumber", cbCase.ReferenceNumber},
                          {"DisputeType", disputeType},
                          {"Posted",cbCase.ReportDate.ToString("MM/dd/yyyy")},
                          {"CaseType", cbCase.CBType.ToString()},
                          {"CardNumber", cbCase.CardNumber},
                          {"SaleDate", cbCase.TransDate.ToString("MM/dd/yyyy")},
                          {"Amount", cbCase.CBAmount.ToString("c")},
                          {"Website", string.Format("<b>{0}</b>", websiteURL)},
                          {"FacebookLink", facebookurl},
                          {"LinkedinLink", linkedinurl},
                          {"TwitterLink", twitterurl},
                          {"PLPhone",phone},
                          {"MerchantPortalUrl",MerUrl},
                          {"ImagePath",Constants.APPXP_IMAGES}
                     };

                string content = string.Empty;
                CommonUtility.Template objT = new CommonUtility.Template();
                objT.getTemplateAndFill_FromString(emailTemplate.Subject, diSubject, ref content);
                email.Subject = content;
                content = string.Empty;
                objT.getTemplateAndFill_FromString(emailTemplate.Content, diContent, ref content);
                email.Content = content;
                emailTemplate = email;
            }

            return emailTemplate;
        }
        //PXP-13908 by Satyajit on 6/29/2020
        public static MPSEmailTemplate NotifyDisputeResponseForBBVA(string disputeType, string privateLabelUID, MerchantApp app, CBCase cbCase, string strCBDocumentTypeName, string strtxtCompellingOther)
        {
            DataCompliance dataComliance = new DataCompliance();
            Hashtable prms = new Hashtable();

            MPSEmailTemplate emailTemplate = null;
            
            if (!string.IsNullOrEmpty(strCBDocumentTypeName) && !string.IsNullOrEmpty(strtxtCompellingOther))
            {
                strCBDocumentTypeName = strCBDocumentTypeName + " ( Additional document description : " + strtxtCompellingOther.Trim() + " )";
            }
            else if (!string.IsNullOrEmpty(strCBDocumentTypeName) && string.IsNullOrEmpty(strtxtCompellingOther))
            {
                strCBDocumentTypeName = strCBDocumentTypeName;
            }
            
                //Create Email Template
                DataMPSEmailTemplate dataMPSEmailTemplate = new DataMPSEmailTemplate();
                emailTemplate = dataMPSEmailTemplate.GetTemplate("DisputeResponseTemplateEN");

                if (emailTemplate != null)
                {
                    MPSEmailTemplate email = new MPSEmailTemplate();

                    StringBuilder sb = new StringBuilder();
                    string MerUrl = Constants.INSIGHT_URL;

                    string phone = "888.869.0469";
                    string CompanyName = ResourceService.AppResources["MeritusCompanyName"];                    
                    string companyHeader = ResourceService.AppResources["MeritusLogoUrl"];
                    string websiteURL = ResourceService.AppResources["MeritusWebsite"];
                    string facebookurl = ResourceService.AppResources["MeritusFacebookUrl"];
                    string linkedinurl = ResourceService.AppResources["MeritusLinkedInUrl"];
                    string twitterurl = ResourceService.AppResources["MeritusTwitterUrl"];

                    if (!string.IsNullOrEmpty(privateLabelUID))
                    {
                        PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(privateLabelUID);
                        CompanyName = objPrivateLabel.PLCompanyName;
                        MerUrl = objPrivateLabel.MerchantPortalUrl;
                        phone = objPrivateLabel.PLPhone;
                        websiteURL = objPrivateLabel.PLWebsite;
                        companyHeader = "https://www.paymentxp.com/applicationxp/images/" + objPrivateLabel.PLHeaderLogo;
                        facebookurl = "";
                        linkedinurl = "";
                        twitterurl = "";
                    }

                    string cbcaseType = string.Empty;

                    if (disputeType.Equals("Chargeback"))
                        cbcaseType = "Dispute";
                    else
                        cbcaseType = "Retrieval";

                    Dictionary<string, string> diSubject = new Dictionary<string, string>()
                     {
                         {"PLCompanyName", CompanyName},
                         {"DisputeType", cbcaseType}
                     };
                    Dictionary<string, string> diContent = new Dictionary<string, string>()
                     {
                          {"PLCompanyName", CompanyName},
                          {"CompanyHeader", companyHeader},
                          {"MerchantID", app.SettlePlatformMid},
                          {"ReferenceNumber", cbCase.ReferenceNumber},
                          {"DisputeType", disputeType},
                          {"Posted",cbCase.ReportDate.ToString("MM/dd/yyyy")},
                          {"CaseType", cbCase.CBType.ToString()},
                          {"CardNumber", cbCase.CardNumber},
                          {"SaleDate", cbCase.TransDate.ToString("MM/dd/yyyy")},
                          {"Amount", cbCase.CBAmount.ToString("c")},
                          {"Website", string.Format("<b>{0}</b>", websiteURL)},
                          {"FacebookLink", facebookurl},
                          {"LinkedinLink", linkedinurl},
                          {"TwitterLink", twitterurl},
                          {"PLPhone",phone},
                          {"MerchantPortalUrl",MerUrl},
                          {"ImagePath",Constants.APPXP_IMAGES},                        
                          {"DocumentType", strCBDocumentTypeName}
                     };
                    
                    string content = string.Empty;
                    CommonUtility.Template objT = new CommonUtility.Template();
                    objT.getTemplateAndFill_FromString(emailTemplate.Subject, diSubject, ref content);
                    email.Subject = content;
                    content = string.Empty;
                    objT.getTemplateAndFill_FromString(emailTemplate.Content, diContent, ref content);
                    email.Content = content;
                    emailTemplate = email;
                }

            return emailTemplate;
        }

    }
}
