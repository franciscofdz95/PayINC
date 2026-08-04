using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Configuration;
using System.IO;
using J2.eFaxDeveloper.Outbound;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System.Collections;
using System.Net;

namespace CBMSCommon
{
    public class CBEFax
    {
        //public static bool SendToEFax(CBResponse objCBResp, string pdf_location, int datasource_id, bool isRR, string currentuser_username)
        public static bool SendToEFax(CBResponse objCBResp, byte[] b, int datasource_id, bool isRR, string currentuser_username)
        {
            // right now, we dont send the fax, just mimmic that we do.

            bool ret = false;

            bool enable_faxing = CommonUtility.Util.if_b(ConfigurationManager.AppSettings["EnableFaxing"], false);

            if (b.Length > 0)
            {
                J2.eFaxDeveloper.Outbound.OutboundRequest objOut = new J2.eFaxDeveloper.Outbound.OutboundRequest();

                switch (datasource_id)
                {
                    case 4:
                        objOut.Recipient.RecipientFax = (isRR) ?
                                ConfigurationManager.AppSettings["CBMSRRFaxOmahaWells"] :
                                ConfigurationManager.AppSettings["CBMSFaxOmahaWells"];
                        break;

                    case 7:
                        objOut.Recipient.RecipientFax = (isRR) ?
                                ConfigurationManager.AppSettings["CBMSRRFaxOmahaNcal"] :
                                ConfigurationManager.AppSettings["CBMSFaxOmahaNcal"];
                        break;

                    case 10:
                        objOut.Recipient.RecipientFax = (isRR) ?
                                ConfigurationManager.AppSettings["CBMSRRFaxWoodforest"] :
                                ConfigurationManager.AppSettings["CBMSFaxWoodforest"];
                        break;
                    case 15:
                        objOut.Recipient.RecipientFax = (isRR) ?
                                ConfigurationManager.AppSettings["CBMSRTsysBMOharris"] :
                                ConfigurationManager.AppSettings["CBMSTsysBMOharris"];
                        break;
                    case 99:  // test only
                        objOut.Recipient.RecipientFax = ConfigurationManager.AppSettings["CBMSFaxTest"];
                        break;
                    default:
                        throw new Exception("Datasource is missing. Required when faxing chargeback letters");
                }

                //objOut.Recipient.RecipientFax = "8885675024"; // wilsons efax
                //objOut.Recipient.RecipientFax = ConfigurationManager.AppSettings["CBMSFaxTest"];

                J2.eFaxDeveloper.Outbound.FaxFile objFax = new J2.eFaxDeveloper.Outbound.FaxFile();

                objFax.FileContents = b;



                //objFax.FileType = J2.eFaxDeveloper.FaxFileType.txt;
                objFax.FileType = J2.eFaxDeveloper.FaxFileType.pdf;
                objOut.Files.Add(objFax);

                objOut.TransmissionControl.FaxHeader = "";




                objOut.TransmissionControl.TransmissionID = string.Format("{0}_{1}", objCBResp.CBCaseID.ToString(), CommonUtility.Util.GetDateTimeStamp()).Substring(0, 15);

                objOut.TransmissionControl.CustomerID = string.Format("CBCaseID={0}", objCBResp.CBCaseID);

                // only send an email on fail.
                objOut.DispositionControl.DispositionLevel = DispositionLevel.Error;

                objOut.DispositionControl.DispositionMethod = J2.eFaxDeveloper.Outbound.DispositionMethod.Email;


                // send out email on success/fail
                string email_list = CommonUtility.Util.if_s(ConfigurationManager.AppSettings["EFAX_Disposition_Email"], PaymentXP.BusinessObjects.Constants.DEVELOPERS_EMAIL);
                string[] arrEmail = email_list.Split(new char[] { ';', ',' });

                foreach (string myemail in arrEmail)
                {
                    if (!string.IsNullOrEmpty(myemail) && CommonUtility.Util.IsValidEmail(myemail))
                    {
                        DispositionEmail objDispEmail = new DispositionEmail();
                        objDispEmail.DispositionAddress = myemail;
                        objOut.DispositionControl.DispositionEmails.Add(objDispEmail);
                    }
                }

                OutboundClient outboundclient = new OutboundClient();

                outboundclient.AccountId = ConfigurationManager.AppSettings["EFAX_AccountID"];
                outboundclient.UserName = ConfigurationManager.AppSettings["EFAX_Username"];
                outboundclient.Password = ConfigurationManager.AppSettings["EFAX_Password"];
                outboundclient.ServiceUrl = J2.eFaxDeveloper.EfaxDeveloperConfig.DEFAULT_URL_SSL;

                // FadyMassoud 11-01-2017 Solve TLS 1.2 issue with EFAX Vendor
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                //outboundclient.LoadWebConfiguration();

                if (enable_faxing)
                {
                    OutboundResponse outboundresponse = outboundclient.SendOutboundRequest(objOut);

                    if (outboundresponse.StatusCode == StatusCode.Success)
                    {
                        objCBResp.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.Success;
                        objCBResp.DateResponseSent = DateTime.Now;
                        ret = true;
                    }
                    else
                    {
                        objCBResp.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.AttemptedFailed;
                        ret = false;
                    }

                    DataCBResponse.UpdateCBResponse(objCBResp);
                }
                else
                {
                    // we fake it, that we sent the fax.
                    ret = true;
                }

                string strbody = String.Format(@"CBCaseID: {0}", objCBResp.CBCaseID.ToString());
                
                MerchantFacade.SendEmail("Chargeback Response Sent", strbody, strbody, PaymentXP.BusinessObjects.Constants.GLOBAL_EMAIL_FROM_ADDRESS, PaymentXP.BusinessObjects.Constants.DEVELOPERS_EMAIL, "", "", new Hashtable(), "", currentuser_username);

            }

            return ret;
        }

        //public static byte[] ReadFile(string filePath)
        //{
        //    byte[] buffer;
        //    FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        //    try
        //    {
        //        int length = (int)fileStream.Length;  // get file length
        //        buffer = new byte[length];            // create buffer
        //        int count;                            // actual number of bytes read
        //        int sum = 0;                          // total number of bytes read

        //        // read until Read method returns 0 (end of the stream has been reached)
        //        while ((count = fileStream.Read(buffer, sum, length - sum)) > 0)
        //        {
        //            sum += count;  // sum is a buffer offset for next reading
        //        }
        //    }
        //    finally
        //    {
        //        fileStream.Close();
        //    }
        //    return buffer;
        //}
    }

}
