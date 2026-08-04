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
using System.Security.Cryptography;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.PayPal;

public partial class NotLoggedIn_frmPayPalPermissionsReturn : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //string strResponse = "";

        //string merchantappuid = CommonUtility.Util.if_s(Request.QueryString["MerchantAppUID"]);

        //string api_userid = ConfigurationManager.AppSettings["PayPal_APIUsername"];
        //string api_password = ConfigurationManager.AppSettings["PayPal_APIPassword"];
        //string api_signature = ConfigurationManager.AppSettings["PayPal_APISignature"];

        //string post_url = "";

        //if (ConfigurationManager.AppSettings["PayPal_Environment"] == "sandbox")
        //{
        //    post_url = "https://svcs.sandbox.paypal.com/Permissions/GetAccessToken";
        //}
        //else
        //{
        //    post_url = "https://svcs.paypal.com/Permissions/GetAccessToken";
        //}

        //Dictionary<string, string> diHeaders = new Dictionary<string, string>();

        //diHeaders.Add("X-PAYPAL-SECURITY-USERID", api_userid);
        //diHeaders.Add("X-PAYPAL-SECURITY-PASSWORD", api_password);
        //diHeaders.Add("X-PAYPAL-SECURITY-SIGNATURE", api_signature);
        //diHeaders.Add("X-PAYPAL-APPLICATION-ID", "APP-80W284485P519543T");  // from the document
        ////webRequest.Headers.Add("X-PAYPAL-DEVICE-IPADDRESS", "");
        //diHeaders.Add("X-PAYPAL-REQUEST-DATA-FORMAT", "NV");
        //diHeaders.Add("X-PAYPAL-RESPONSE-DATA-FORMAT", "NV");
        //diHeaders.Add("X-PAYPAL-SANDBOX-EMAIL-ADDRESS", "wnguy_1332281119_biz_api1.merituspayment.com");  // use this only when doint testing.


        //Dictionary<string, string> di = CommonUtility.Util.UrlToDict(Request.QueryString.ToString());

        //if (di.ContainsKey("request_token") && di.ContainsKey("verification_code"))
        //{
        //    string myparams = string.Format("token={0}&verifier={1}", di["request_token"], di["verification_code"]);

        //    PayPalLogger.LogNVP(myparams);
        //    strResponse = CommonUtility.HttpHandler.HttpPost(post_url, myparams, diHeaders);
        //    PayPalLogger.LogNVP(strResponse);
        //}

        //bl.Items.Clear();

        //Dictionary<string, string> diResp = CommonUtility.Util.UrlToDict(strResponse);

        //if (diResp != null && diResp.ContainsKey("token") && diResp.ContainsKey("tokenSecret"))
        //{

        //    string mytoken = diResp["token"];
        //    string mytokensecret = diResp["tokenSecret"];

        //    foreach (KeyValuePair<string, string> kvp in diResp)
        //    {
        //        bl.Items.Add(new ListItem(string.Format("{0}=[{1}]", kvp.Key, kvp.Value)));
        //    }

        //    ////////////////////////////////////



        //    // our endpoint
        //    string url_personal = "";

        //    if (ConfigurationManager.AppSettings["PayPal_Environment"] == "sandbox")
        //    {
        //        url_personal = "https://svcs.sandbox.paypal.com/Permissions/GetBasicPersonalData";
        //    }
        //    else
        //    {
        //        url_personal = "https://svcs.paypal.com/Permissions/GetBasicPersonalData";
        //    }


        //    // geting the unix timestamp
        //    string timestamp = CommonUtility.Util.GetUTCSeconds();

        //    // build our oauth_parms
        //    string oauth_params = string.Format("oauth_consumer_key={0}&oauth_signature_method=HMAC-SHA1&oauth_timestamp={1}&oauth_token={2}&oauth_version=1.0"
        //        , api_userid
        //        , timestamp
        //        , mytoken
        //        );

        //    // build our base_string
        //    string base_string = string.Format("POST&{0}&{1}", SuperUrlEncode(url_personal), SuperUrlEncode(oauth_params));

        //    // set our key
        //    string key = SuperUrlEncode(api_password) + "&" + SuperUrlEncode(mytokensecret);

        //    // build our signature using hmacsha1.
        //    System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
        //    HMACSHA1 hm = new HMACSHA1(encoding.GetBytes(key));
        //    string signature = System.Convert.ToBase64String(hm.ComputeHash(encoding.GetBytes(base_string)));

        //    // build our http headers
        //    diHeaders = new Dictionary<string, string>();
        //    diHeaders.Add("X-PAYPAL-AUTHORIZATION", string.Format("signature={0},token={1},timestamp={2}", signature, mytoken, timestamp));
        //    diHeaders.Add("X-PAYPAL-APPLICATION-ID", "APP-80W284485P519543T");  // from the document
        //    diHeaders.Add("X-PAYPAL-REQUEST-DATA-FORMAT", "NV");
        //    diHeaders.Add("X-PAYPAL-RESPONSE-DATA-FORMAT", "NV");
        //    diHeaders.Add("X-PAYPAL-SANDBOX-EMAIL-ADDRESS", "wnguy_1332281119_biz@merituspayment.com");  // use this only when doint testing.

        //    // set our request paramters
        //    di = new Dictionary<string, string>();
        //    di.Add("attributeList.attribute(0)", "http://axschema.org/contact/email");
        //    di.Add("attributeList.attribute(1)", "http://axschema.org/namePerson/first");
        //    di.Add("attributeList.attribute(2)", "http://axschema.org/namePerson/last");
        //    di.Add("attributeList.attribute(3)", "https://www.paypal.com/webapps/auth/schema/payerID");

        //    // submit http post, and read reasponse.
        //    string myparams = CommonUtility.Util.DictToUrl(di);
        //    PayPalLogger.LogNVP(myparams);
        //    strResponse = CommonUtility.HttpHandler.HttpPost(url_personal, myparams, diHeaders);
        //    PayPalLogger.LogNVP(strResponse);

        //    // convert response string to dictionary object
        //    Dictionary<string, string> diInfo = CommonUtility.Util.UrlToDict(strResponse);

        //    // echo out the key value pairs from the response string onto screen.
        //    foreach (KeyValuePair<string, string> kvp in diInfo)
        //    {
        //        blInfo.Items.Add(new ListItem(string.Format("{0}=[{1}]", kvp.Key, kvp.Value)));
        //    }


        //    if (diInfo["responseEnvelope.ack"] == "Success")
        //    {
        //        string email = Server.UrlDecode(diInfo["response.personalData(0).personalDataValue"]);

        //        MerchantApp objMA = PaymentXP.DataObjects.DataMerchantApp.GetInstance().GetMerchantApp(merchantappuid);
        //        objMA.PayPalEmail = email;

        //        Hashtable prms = new Hashtable();

        //        prms.Add("@MerchantAppUID", merchantappuid);
        //        prms.Add("@PayPalEmail", email);
        //        prms.Add("@PayPalPermToken", mytoken);    // store the token for later cancels.

        //        if (PaymentXP.DataObjects.DataRisk.GetInstance().UpdateMerchantAppTransDB(prms) > 0)
        //        {
        //            if (UserSessions.CurrentMerchant != null)
        //            {
        //                UserSessions.CurrentMerchant.PayPalEmail = email;
        //                UserSessions.CurrentMerchant.PayPalPermToken = mytoken;
        //            }
        //        }
        //    }
        //    else
        //    {

        //    }
        //}

        //Response.Redirect(WebUtil.GetBaseUrl() + "FormProfile/frmGatewayOptions.aspx");
    }

    //public string SuperUrlEncode(string inString)
    //{
    //    return Server.UrlEncode(inString).Replace("%7e", "~").Replace(".", "%2e").Replace("*", "%2a").Replace("-", "%2d");
    //}

    /*
     * sample return output:
responseEnvelope.timestamp=[2012-04-26T05%3A33%3A29.301-07%3A00]
responseEnvelope.ack=[Success]
responseEnvelope.correlationId=[d6f9696c45a04]
responseEnvelope.build=[2210301]
response.personalData(0).personalDataKey=[http%3A%2F%2Faxschema.org%2Fcontact%2Femail]
response.personalData(0).personalDataValue=[sally_1334613484_biz%40merituspayment.com]
response.personalData(1).personalDataKey=[http%3A%2F%2Faxschema.org%2FnamePerson%2Ffirst]
response.personalData(1).personalDataValue=[sally]
response.personalData(2).personalDataKey=[http%3A%2F%2Faxschema.org%2FnamePerson%2Flast]
response.personalData(2).personalDataValue=[seller]
response.personalData(3).personalDataKey=[https%3A%2F%2Fwww.paypal.com%2Fwebapps%2Fauth%2Fschema%2FpayerID]
response.personalData(3).personalDataValue=[XE89DYZLEH3YA]
     * */

}
