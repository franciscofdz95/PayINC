using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using CommonUtility;
using Meritus.AccountUpdater;
using PaymentXP.DataObjects;

namespace pxp.ajax
{
    /// <summary>
    /// Summary description for GetCardHistory
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class GetCardHistory : System.Web.Services.WebService
    {

        [WebMethod]
        [ScriptMethod(UseHttpGet = false, ResponseFormat = ResponseFormat.Json)]
        public string GetHistory(long CardTokenID, int MerchantID)
        {
            string ret = "[]";

            Dictionary<string, string> requestData = Util.ConvertHTTPRequestToDictionary(Context.Request);
            DataUser dataUser = DataUser.GetInstance();
            DataUser.UserMerchant user = dataUser.GetMerchantID(requestData["AUTH_USER"]);
          
            //return because no user was found
            if (string.IsNullOrEmpty(user.UserName))
            {                
                return ret;
            }
            else if(!user.IsInternal && user.MerchantID != MerchantID)
            {
                return ret;
            }

            if (CardTokenID > 0 && MerchantID > 0)
            {
                Meritus.AccountUpdater.Services.CardAccountService cas = new Meritus.AccountUpdater.Services.CardAccountService(new CardAccountRepository());

                List<Meritus.AccountUpdater.CardAccount> li = cas.GetAccountUpdateHistory(MerchantID, CardTokenID);

                if (li == null)
                {
                    ret = "[]";
                }
                else
                {
                    ret = Newtonsoft.Json.JsonConvert.SerializeObject(li);
                }

                
            }

            return ret;
        }

        [WebMethod]
        public string HelloWorld()
        {
            return "whats up man";
        }


    }
}
