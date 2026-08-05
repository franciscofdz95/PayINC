using System;
using System.Data;
using System.Configuration;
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
using J2.eFaxDeveloper.Outbound;
using System.Collections;

/// <summary>
/// Summary description for CBEFax
/// </summary>
public class zCBEFax
{
    //public zCBEFax()
    //{
    //    //
    //    // TODO: Add constructor logic here
    //    //
    //}

    //public static bool SendToEFax(CBResponse objCBResp, string pdf_location, int datasource_id, bool isRR)
    //{
    //    // right now, we dont send the fax, just mimmic that we do.

    //    bool ret = false;

    //    bool enable_faxing = CommonUtility.Util.if_b(ConfigurationManager.AppSettings["EnableFaxing"], false);

    //    if (!string.IsNullOrEmpty(pdf_location) && File.Exists(pdf_location))
    //    {
    //        J2.eFaxDeveloper.Outbound.OutboundRequest objOut = new J2.eFaxDeveloper.Outbound.OutboundRequest();

    //        switch (datasource_id)
    //        {
    //            case 4:
    //                objOut.Recipient.RecipientFax = (isRR) ?
    //                        ConfigurationManager.AppSettings["CBMSRRFaxOmahaWells"] :
    //                        ConfigurationManager.AppSettings["CBMSFaxOmahaWells"];
    //                break;

    //            case 7:
    //                objOut.Recipient.RecipientFax = (isRR) ?
    //                        ConfigurationManager.AppSettings["CBMSRRFaxOmahaNcal"] :
    //                        ConfigurationManager.AppSettings["CBMSFaxOmahaNcal"];
    //                break;

    //            case 10:
    //                objOut.Recipient.RecipientFax = (isRR) ?
    //                        ConfigurationManager.AppSettings["CBMSRRFaxWoodforest"] :
    //                        ConfigurationManager.AppSettings["CBMSFaxWoodforest"];
    //                break;

    //            case 99:  // test only
    //                objOut.Recipient.RecipientFax = ConfigurationManager.AppSettings["CBMSFaxTest"];
    //                break;
    //            default:
    //                throw new Exception("Datasource is missing. Required when faxing chargeback letters");
    //        }

    //        //objOut.Recipient.RecipientFax = "8885675024"; // wilsons efax
    //        //objOut.Recipient.RecipientFax = ConfigurationManager.AppSettings["CBMSFaxTest"];

    //        J2.eFaxDeveloper.Outbound.FaxFile objFax = new J2.eFaxDeveloper.Outbound.FaxFile();

    //        objFax.FileContents = CBEFax.ReadFile(pdf_location);



    //        //objFax.FileType = J2.eFaxDeveloper.FaxFileType.txt;
    //        objFax.FileType = J2.eFaxDeveloper.FaxFileType.pdf;
    //        objOut.Files.Add(objFax);

    //        objOut.TransmissionControl.FaxHeader = "";




    //        objOut.TransmissionControl.TransmissionID = string.Format("{0}_{1}", objCBResp.CBCaseID.ToString(), CommonUtility.Util.GetDateTimeStamp()).Substring(0, 15);

    //        objOut.TransmissionControl.CustomerID = string.Format("CBCaseID={0}", objCBResp.CBCaseID);

    //        // only send an email on fail.
    //        objOut.DispositionControl.DispositionLevel = DispositionLevel.Error;

    //        objOut.DispositionControl.DispositionMethod = J2.eFaxDeveloper.Outbound.DispositionMethod.Email;


    //        // send out email on success/fail
    //        string email_list = CommonUtility.Util.if_s( ConfigurationManager.AppSettings["EFAX_Disposition_Email"], "stol@merituspayment.com");
    //        string[] arrEmail = email_list.Split(new char[] { ';', ',' });

    //        foreach (string myemail in arrEmail)
    //        {
    //            if (!string.IsNullOrEmpty(myemail) && CommonUtility.Util.IsValidEmail(myemail))
    //            {
    //                DispositionEmail objDispEmail = new DispositionEmail();
    //                objDispEmail.DispositionAddress = myemail;
    //                objOut.DispositionControl.DispositionEmails.Add(objDispEmail);
    //            }
    //        }

    //        OutboundClient outboundclient = new OutboundClient();

    //        outboundclient.AccountId = ConfigurationManager.AppSettings["EFAX_AccountID"];
    //        outboundclient.UserName = ConfigurationManager.AppSettings["EFAX_Username"];
    //        outboundclient.Password = ConfigurationManager.AppSettings["EFAX_Password"];
    //        outboundclient.ServiceUrl = J2.eFaxDeveloper.EfaxDeveloperConfig.DEFAULT_URL_SSL;

    //        //outboundclient.LoadWebConfiguration();

    //        if (enable_faxing)
    //        {
    //            OutboundResponse outboundresponse = outboundclient.SendOutboundRequest(objOut);

    //            if (outboundresponse.StatusCode == StatusCode.Success)
    //            {
    //                objCBResp.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.Success;
    //                objCBResp.DateResponseSent = DateTime.Now;
    //                ret = true;
    //            }
    //            else
    //            {
    //                objCBResp.CBDeliveryStatusID = CBCase.eCBDeliveryStatus.AttemptedFailed;
    //            }

    //            DataCBResponse.UpdateCBResponse(objCBResp);
    //        }
    //        else
    //        {
    //            // we fake it
    //            ret = true;
    //        }

    //        string strbody = String.Format(@"CBCaseID: {0}", objCBResp.CBCaseID.ToString());
    //        string fromEmail = "admin@merituspayment.com";
    //        //string toEmail = "developers@merituspayment.com";
    //        string toEmail = "stol@merituspayment.com";
    //        MerchantFacade.SendEmail("Chargeback Response Sent", strbody, strbody, fromEmail, toEmail, "", "", new Hashtable(), "", UserSessions.CurrentUser.UserName);

    //    }

    //    return ret;
    //}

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
