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
public partial class ajax_GetCustomer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string ret = "{}";

        string CustomerID = CommonUtility.Util.if_s(Request.Params["CustomerID"]);

        if (CustomerID != "")
        {

            Hashtable prms = new Hashtable();

            prms.Add("@CustomerID", CustomerID);
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            Customer objC = DataAccess.DataMerchantAppDao.GetCustomer(prms);

            if (objC != null)
            {
                List<string> li = new List<string>();

                // payment information :CC
                li.Add(string.Format("\"{0}\":\"{1}\"", "CardNumber", CommonUtility.Util.EscapeJSON(objC.CardNumberMask)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "CardNumberMask", CommonUtility.Util.EscapeJSON(objC.CardNumberMask)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "CardExpDate", CommonUtility.Util.EscapeJSON(objC.CardExpDate)));

                // payment information :ACH
                li.Add(string.Format("\"{0}\":\"{1}\"", "RoutingNumber", CommonUtility.Util.EscapeJSON(objC.RoutingNumber)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "AccountNumber", CommonUtility.Util.EscapeJSON(objC.AccountNumberMask)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "AccountNumberMask", CommonUtility.Util.EscapeJSON(objC.AccountNumberMask)));

                //order information
                li.Add(string.Format("\"{0}\":\"{1}\"", "Amount", CommonUtility.Util.EscapeJSON(string.Format("{0:F2}", objC.Amount))));
                li.Add(string.Format("\"{0}\":\"{1}\"", "ReferenceNumber", CommonUtility.Util.EscapeJSON(objC.ReferenceNumber)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "ProductDesc", CommonUtility.Util.EscapeJSON(objC.ProductDesc)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "PurchaseCode", CommonUtility.Util.EscapeJSON(objC.PurchaseCode)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "FreightAmount", CommonUtility.Util.EscapeJSON(objC.FreightAmount)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "TaxAmount", CommonUtility.Util.EscapeJSON(objC.TaxAmount)));

                // billing information
                li.Add(string.Format("\"{0}\":\"{1}\"", "CustomerID", CommonUtility.Util.EscapeJSON(objC.CustomerID)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "CustomerName", CommonUtility.Util.EscapeJSON(objC.CustomerName)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingFirstName", CommonUtility.Util.EscapeJSON(objC.BillingFirstName)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingLastName", CommonUtility.Util.EscapeJSON(objC.BillingLastName)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingAddress", CommonUtility.Util.EscapeJSON(objC.BillingAddress)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingCity", CommonUtility.Util.EscapeJSON(objC.BillingCity)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingState", CommonUtility.Util.EscapeJSON(objC.BillingState)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingZip", CommonUtility.Util.EscapeJSON(objC.BillingZip)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingCountry", CommonUtility.Util.EscapeJSON(objC.BillingCountry)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingPhone", CommonUtility.Util.EscapeJSON(objC.BillingPhone)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingFax", CommonUtility.Util.EscapeJSON(objC.BillingFax)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "BillingEmail", CommonUtility.Util.EscapeJSON(objC.BillingEmail)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "SendEmail", CommonUtility.Util.EscapeJSON(objC.SendEmail.ToString())));
                li.Add(string.Format("\"{0}\":\"{1}\"", "CustomInfo1", CommonUtility.Util.EscapeJSON(objC.CustomInfo1)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "CustomInfo2", CommonUtility.Util.EscapeJSON(objC.CustomInfo2)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "CustomInfo3", CommonUtility.Util.EscapeJSON(objC.CustomInfo3)));

                // shipping information
                li.Add(string.Format("\"{0}\":\"{1}\"", "ShippingFirstName", CommonUtility.Util.EscapeJSON(objC.ShippingFirstName)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "ShippingLastName", CommonUtility.Util.EscapeJSON(objC.ShippingLastName)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "ShippingAddress", CommonUtility.Util.EscapeJSON(objC.ShippingAddress)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "ShippingCity", CommonUtility.Util.EscapeJSON(objC.ShippingCity)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "ShippingState", CommonUtility.Util.EscapeJSON(objC.ShippingState)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "ShippingZip", CommonUtility.Util.EscapeJSON(objC.ShippingZip)));
                li.Add(string.Format("\"{0}\":\"{1}\"", "ShippingCountry", CommonUtility.Util.EscapeJSON(objC.ShippingCountry)));

                // column that identifies if the card is qualified for L2/L3
                li.Add(string.Format("\"{0}\":\"{1}\"", "L2L3Qualified", CommonUtility.Util.EscapeJSON(objC.L2L3Qualified.ToString())));

                ret = string.Format("{{ {0} }}", CommonUtility.Util.implode(li, ","));
            }

        }

        Response.ContentType = "text/html";
        Response.Write(ret);
        Response.End();

    }
}
