using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using CommonUtility;
using System.Collections;
using System.Web;

namespace PaymentXP.Facade
{
    public class OTPService
    {
        /// <summary>
        /// This method generates a new secret key, converts it to byte array and then use that to generate a new OTP.
        /// Then we store the secret key and merchantID to the database with the validation information.
        /// </summary>
        /// <param name="objOTPKey"></param>
        /// <returns></returns>
        public string GenerateOTP(OTPKey objOTPKey)
        {
            string OTP = string.Empty;
            string secretKey = "";

            OTPObject objOTP = new OTPObject();
            byte[] secretKeybytes = objOTP.GenerateSecretKey();

            if (secretKeybytes != null)
            {
                secretKey = objOTP.ToString(secretKeybytes);
                OTP = objOTP.GenerateOTP(secretKeybytes);
            }

            if (!string.IsNullOrWhiteSpace(secretKey) && !string.IsNullOrWhiteSpace(OTP))
            {
                Crypto crypto = new Crypto();
                objOTPKey.SecretKey = crypto.Encrypt(secretKey);
               
                DataOTPGeneration.AddOTPKey(objOTPKey);
            }

            return OTP;
        }


        /// <summary>
        /// Gets the OTpKey object for the Encrypted Hosted merchant key
        /// </summary>
        /// <param name="EncryptKey"></param>
        /// <returns></returns>
        public OTPKey GetOTPKey(int OTPKeyID)
        {
            OTPKey objOTPKey = DataOTPGeneration.GetOTPKey(OTPKeyID);

            return objOTPKey;
        }
        
        /// <summary>
        /// Validates the OTP entered on UI with the secretkey sent
        /// </summary>
        /// <param name="secretkey"></param>
        /// <param name="OTP"></param>
        /// <returns></returns>
        public bool VerifyOTP(string secretkey, string OTP)
        {
            Crypto crypto = new Crypto();
            OTPObject objOTP = new OTPObject();
            bool isValid = false;

            string SecretKey = crypto.Decrypt(secretkey);

            if (!string.IsNullOrWhiteSpace(SecretKey))
            {
                byte[] secretkeyBytes = objOTP.ToBytes(SecretKey);

                isValid = objOTP.VerifyOTP(secretkeyBytes, OTP);
            }

            return isValid;
        }
        

        /// <summary>
        /// Updates the OTPKey information to database
        /// </summary>
        /// <param name="objOTPKey"></param>
        /// <returns></returns>
        public bool UpdateOTP(OTPKey objOTPKey)
        {
            return DataOTPGeneration.UpdateOTPKey(objOTPKey);
        }


        /// <summary>
        /// Add a new OTPKey to the database
        /// </summary>
        /// <param name="objLogs"></param>
        /// <returns></returns>
        public int AddOTPLog(OTPKeyLogs objLogs)
        {
            return DataOTPGeneration.AddOTPKeyLog(objLogs);
        }


        //Payment confirmation to Collections team for collections payment
        public static MPSEmailTemplate NotifyMerchantCollectionPayment(string privateLabelUID, MerchantApp app, decimal Amount)
        {
            DataCompliance dataComliance = new DataCompliance();
            Hashtable prms = new Hashtable();

            MPSEmailTemplate emailTemplate = null;

            //Create Email Template
            DataMPSEmailTemplate dataMPSEmailTemplate = new DataMPSEmailTemplate();
            emailTemplate = dataMPSEmailTemplate.GetTemplate("MerchantCollectionsPaymentEmail");

            if (emailTemplate != null)
            {
                MPSEmailTemplate email = new MPSEmailTemplate();

                StringBuilder sb = new StringBuilder();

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
                    websiteURL = objPrivateLabel.PLWebsite;
                    companyHeader = "https://www.paymentxp.com/applicationxp/images/" + objPrivateLabel.PLHeaderLogo;
                    facebookurl = "";
                    linkedinurl = "";
                    twitterurl = "";
                }

                Dictionary<string, string> diSubject = new Dictionary<string, string>()
                     {
                         {"PLCompanyName", CompanyName}                         
                     };
                Dictionary<string, string> diContent = new Dictionary<string, string>()
                     {
                          {"PLCompanyName", CompanyName},
                          {"CompanyHeader", companyHeader},
                          {"SettlePlatformMid", app.SettlePlatformMid},                          
                          {"ContactFullName", app.BusinessContact},
                          {"BusinessDBAName", app.BusinessDBAName}, 
                          {"Amount", Amount.ToString("c")},
                          {"Website", string.Format("<b>{0}</b>", websiteURL)},
                          {"FacebookLink", facebookurl},
                          {"LinkedinLink", linkedinurl},
                          {"TwitterLink", twitterurl},
                          {"CollectionEmail",Constants.COLLECTIONS_EMAIL},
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

        public static MPSEmailTemplate NotifyACHMerchantCollectionPayment(string privateLabelUID, MerchantApp app, decimal Amount, AchTransaction achTransaction)
        {
            DataCompliance dataComliance = new DataCompliance();
            Hashtable prms = new Hashtable();

            MPSEmailTemplate emailTemplate = null;

            //Create Email Template
            DataMPSEmailTemplate dataMPSEmailTemplate = new DataMPSEmailTemplate();
            emailTemplate = dataMPSEmailTemplate.GetTemplate("ACHMerchantCollectionsPaymentEmail");

            if (emailTemplate != null)
            {
                MPSEmailTemplate email = new MPSEmailTemplate();

                StringBuilder sb = new StringBuilder();

                string CompanyName = ResourceService.AppResources["MeritusCompanyName"];
                //string companyHeader = ResourceService.AppResources["MeritusLogoUrl"];
                //string websiteURL = ResourceService.AppResources["MeritusWebsite"];
                //string facebookurl = ResourceService.AppResources["MeritusFacebookUrl"];
                //string linkedinurl = ResourceService.AppResources["MeritusLinkedInUrl"];
                //string twitterurl = ResourceService.AppResources["MeritusTwitterUrl"];


                if (!string.IsNullOrEmpty(privateLabelUID))
                {
                    PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(privateLabelUID);
                    CompanyName = objPrivateLabel.PLCompanyName;
                    //websiteURL = objPrivateLabel.PLWebsite;
                    //companyHeader = "https://www.paymentxp.com/applicationxp/images/" + objPrivateLabel.PLHeaderLogo;
                    //facebookurl = "";
                    //linkedinurl = "";
                    //twitterurl = "";
                }

                Dictionary<string, string> diSubject = new Dictionary<string, string>()
                     {
                         {"PLCompanyName", CompanyName},
                         {"ACHTransactionID", achTransaction.TransID.ToString()},
                         {"ZID", app.ID}                         
                     };

                Dictionary<string, string> diContent = new Dictionary<string, string>()
                     {
                          {"MerchantLegalName", app.BusinessLegalName},
                          {"PostedDate", achTransaction.PostedDate.ToString("MM/dd/yyyy hh:mm:ss tt")},
                          {"DatetoProcess", achTransaction.NextProcessDate},
                          {"TransactionType", "SALE"},
                          {"TransactionID", achTransaction.TransID.ToString()},
                          {"AccountType", "Checking"},
                          {"AccountNumber", achTransaction.MaskedAccountNumber},
                          {"RoutingNumber", achTransaction.RoutingNumber},
                          {"AccountName", app.BusinessLegalName}, //BusinessLegalName
                          {"Amount", Amount.ToString("c")},
                          {"ReferenceNumber",$"{app.ID}, {app.BusinessDBAName}"  }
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

        //Email template to send a Collection Amount Due to the merchant.
        public static MPSEmailTemplate NotifyCollectionDue(string privateLabelUID, MerchantApp app, string OTP, decimal Amount, int OTPKeyID)
        {
            DataCompliance dataComliance = new DataCompliance();
            Hashtable prms = new Hashtable();

            MPSEmailTemplate emailTemplate = null;

            //Create Email Template
            DataMPSEmailTemplate dataMPSEmailTemplate = new DataMPSEmailTemplate();
            emailTemplate = dataMPSEmailTemplate.GetTemplate("CollectionsDueNotice");

            if (emailTemplate != null)
            {
                MPSEmailTemplate email = new MPSEmailTemplate();

                StringBuilder sb = new StringBuilder();
                               
                string CompanyName = ResourceService.AppResources["MeritusCompanyName"];
                string companyHeader = ResourceService.AppResources["MeritusLogoUrl"];
                string websiteURL = ResourceService.AppResources["MeritusWebsite"];
                string facebookurl = ResourceService.AppResources["MeritusFacebookUrl"];
                string linkedinurl = ResourceService.AppResources["MeritusLinkedInUrl"];
                string twitterurl = ResourceService.AppResources["MeritusTwitterUrl"];

                Crypto crypto = new Crypto();
                string HostedPaymentAPI = string.Format("{0}?OTPKeyID={1}&Amount={2}", ResourceService.AppResources["VerifyOTPAPI"], HttpUtility.UrlEncode(crypto.Encrypt(OTPKeyID.ToString())), HttpUtility.UrlEncode(crypto.Encrypt(Amount.ToString())));

                if (!string.IsNullOrEmpty(privateLabelUID))
                {
                    PrivateLabel objPrivateLabel = DataAccess.DataMerchantAppDao.GetPrivateLabel(privateLabelUID);
                    CompanyName = objPrivateLabel.PLCompanyName;                    
                    websiteURL = objPrivateLabel.PLWebsite;
                    companyHeader = "https://www.paymentxp.com/applicationxp/images/" + objPrivateLabel.PLHeaderLogo;
                    facebookurl = "";
                    linkedinurl = "";
                    twitterurl = "";
                }

                Dictionary<string, string> diSubject = new Dictionary<string, string>()
                     {
                         {"PLCompanyName", CompanyName},
                         {"ZID", app.ID}
                     };
                Dictionary<string, string> diContent = new Dictionary<string, string>()
                     {
                          {"PLCompanyName", CompanyName},
                          {"CompanyHeader", companyHeader},
                          {"SettlePlatformMid", app.SettlePlatformMid},                          
                          {"ContactFullName", app.BusinessContact},
                          {"BusinessDBAName", app.BusinessDBAName},
                          {"AmountDue",Amount.ToString("c")},
                          {"OTP", OTP},
                          {"HostedPaymentAPI", HostedPaymentAPI},
                          {"Website", string.Format("<b>{0}</b>", websiteURL)},
                          {"FacebookLink", facebookurl},
                          {"LinkedinLink", linkedinurl},
                          {"TwitterLink", twitterurl},
                          {"CollectionEmail",Constants.COLLECTIONS_EMAIL},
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


    }
}
