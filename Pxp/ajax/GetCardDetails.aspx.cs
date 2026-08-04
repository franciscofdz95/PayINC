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

using PaymentXP.DataObjects;
using System.Collections.Generic;
using PaymentXP.BusinessObjects;
public partial class ajax_GetCardDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string ret = "";

        string CardNumber = CommonUtility.Util.if_s(Request.Params["CardNumber"]);

        if (CardNumber != "")
        {

            Hashtable prms = new Hashtable();

            prms.Add("@CardNumber", CardNumber);
           
            if(UserSessions.CurrentMerchant != null)
                prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            bool ispurchasecard = DataAccess.DataCreditCardTransactionDao.IsValidPurchaseCard(prms);

            if(ispurchasecard)
                ret = "true";
            else
                ret = "false";

        }

        Response.ContentType = "text/html";
        Response.Write(ret);
        Response.End();

    }
}
