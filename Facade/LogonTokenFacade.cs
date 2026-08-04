using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace PaymentXP.Facade
{
    /// <summary>
    /// Facade wraps LogonToken and provides simple interface to presentation layer
    /// </summary>
    public class LogonTokenFacade
    {
        public static string BuildTransferUrl(string url, User user, System.Web.HttpRequest request)
        {
            return BuildTransferUrl(url, user, request, null);
        }

        public static string BuildTransferUrl(string url, User user, System.Web.HttpRequest request, MerchantApp merchantApp)
        {
            LogonToken logonToken = DataUser.GetInstance().InsertLogonToken(new Guid(user.UID), request.UserAgent.ToString(), (merchantApp != null) ? new Guid(merchantApp.MerchantAppUID) : Guid.Empty);

            string transferToken = LogonToken.BuildTransferToken(logonToken);
            string encryptedTransferToken = LogonToken.EncryptTransferToken(transferToken);

            string urlEncodedQueryString = CommonUtility.Cryptography.EncodeTo64(encryptedTransferToken);
            url += LogonToken.BuildTransferQuerystring(urlEncodedQueryString);

            return url;
        }

        public static User GetAuthenticatedUserFromQuerystring(string querystring, System.Web.HttpRequest request, string portalUID)
        {
            querystring = CommonUtility.Cryptography.DecodeFrom64(querystring);
            string qs = CommonUtility.Cryptography.Decrypt(querystring);

            //check if this is single sign-on request
            if (!LogonToken.IsValidToken(qs)) { return null; }

            Dictionary<string, string> dataset = LogonToken.GetLogonTokenDictionaryFromQueryString(qs);

            long tokenID = long.Parse(dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_TOKENID].ToString());
            Guid token = new Guid(dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_TOKEN].ToString());
            Guid userUID = new Guid(dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_USERUID].ToString());

            string userAgent = request.UserAgent;

            Guid merchantAppUID = Guid.Empty;

            if (dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_MERCHANTAPPUID] != null)
            {
                merchantAppUID = new Guid(dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_MERCHANTAPPUID].ToString());
            }

            UserFacade userFacade = new UserFacade();
            User user = null;

            string clientIp = CommonUtility.WebUtil.GetTrueClientIP(request);

            switch (portalUID.Trim())
            {
                case PaymentXP.BusinessObjects.Constants.PORTAL_PAYMENTXP:
                case PaymentXP.BusinessObjects.Constants.PORTAL_AGENT:
                    user = userFacade.GetUserLoginSingleSignOn(tokenID, token, userUID, userAgent, merchantAppUID, portalUID, clientIp);
                    break;
                case PaymentXP.BusinessObjects.Constants.PORTAL_MERCHANT:
                    user = userFacade.GetUserPortalLoginSingleSignOn(tokenID, token, userUID, request.UserAgent, merchantAppUID, portalUID, clientIp);
                    break;
                default:
                    return null;
            }

            if (user != null)
            {
                user.LogonToken = new LogonToken()
                {
                    DateTimeIssued = DateTime.Now,
                    MerchantAppUID = merchantAppUID
                };
            }

            return user;
        }

        public static User GetAuthenticatedUserFromQuerystring(string querystring, System.Web.HttpRequest request, string portalUID, string ClientIP)
        {
            querystring = CommonUtility.Cryptography.DecodeFrom64(querystring);
            string qs = CommonUtility.Cryptography.Decrypt(querystring);

            //check if this is single sign-on request
            if (!LogonToken.IsValidToken(qs)) { return null; }

            Dictionary<string, string> dataset = LogonToken.GetLogonTokenDictionaryFromQueryString(qs);

            long tokenID = long.Parse(dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_TOKENID].ToString());
            Guid token = new Guid(dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_TOKEN].ToString());
            Guid userUID = new Guid(dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_USERUID].ToString());

            string userAgent = request.UserAgent;

            Guid merchantAppUID = Guid.Empty;

            if (dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_MERCHANTAPPUID] != null)
            {
                merchantAppUID = new Guid(dataset[PaymentXP.BusinessObjects.Constants.QUERYSTRING_MERCHANTAPPUID].ToString());
            }

            UserFacade userFacade = new UserFacade();
            User user = null;


            switch (portalUID.Trim())
            {
                case PaymentXP.BusinessObjects.Constants.PORTAL_PAYMENTXP:
                case PaymentXP.BusinessObjects.Constants.PORTAL_AGENT:
                    user = userFacade.GetUserLoginSingleSignOn(tokenID, token, userUID, userAgent, merchantAppUID, portalUID, ClientIP);
                    break;
                case PaymentXP.BusinessObjects.Constants.PORTAL_MERCHANT:
                    user = userFacade.GetUserPortalLoginSingleSignOn(tokenID, token, userUID, request.UserAgent, merchantAppUID, portalUID, ClientIP);
                    break;
                default:
                    return null;
            }

            if (user != null)
            {
                user.LogonToken = new LogonToken()
                {
                    DateTimeIssued = DateTime.Now,
                    MerchantAppUID = merchantAppUID
                };
            }

            return user;
        }

        public static int InsertUserDeviceSession(int portalId, string portalUid, string userId, string userUid, string deviceUid, string sessionUid, string userAgent, DateTime sessionExpireDate)
        {
            UserFacade userFacade = new UserFacade();
            return userFacade.InsertUserDeviceSession(portalId, portalUid, userId, userUid, deviceUid, sessionUid, userAgent, sessionExpireDate);
        }

        public static bool IsValidUserDeviceSession(string sessionUid, int portalId, string portalUid, string userId, string userUid, bool isLogin)
        {
            UserFacade userFacade = new UserFacade();
            return userFacade.IsValidUserDeviceSession(sessionUid, portalId, portalUid, userId, userUid, isLogin);
        }

        public static void UpdateCloseUserDeviceSession(string userId, string userUid)
        {
            UserFacade userFacade = new UserFacade();
            userFacade.UpdateCloseUserDeviceSession(userId, userUid);
        }
    }
}
