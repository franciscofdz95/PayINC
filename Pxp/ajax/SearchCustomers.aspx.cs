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
public partial class ajax_SearchCustomers : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string search_term = CommonUtility.Util.if_s(Request.QueryString["term"]);

        if (search_term != "")
        {
            Hashtable prms = new Hashtable();

            string my_sort_order = "";

            switch (UserSessions.CurrentMerchant.SearchField.ToLower())
            {
                case "customerid":
                    prms.Add("@CustomerID", search_term);
                    prms.Add("@CustomerIDOperator", "START");
                    my_sort_order = "CustomerID";
                    break;

                case "customername":
                    prms.Add("@CustomerName", search_term);
                    prms.Add("@CustomerIDOperator", "LIKE");
                    my_sort_order = "CustomerName";
                    break;

                default:
                    // if nothing is specified, then we just quit.
                    return;
            }

            prms.Add("@PageSize", 20);
            prms.Add("@CurrentPage", 1);
            prms.Add("@SortOrder", my_sort_order);
            prms.Add("@SortDirection", 1);
            
            prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

            DataView dv =  DataGridPaging.GetCustomersPaging(prms,10,1,"ajax");

            DataTable dt = dv.Table;

            if (dt != null)
            {
                // convert to json format.
                List<string> li = new List<string>();
                foreach (DataRow dr in dt.Rows)
                {
                 
                    string custid_clean = dr["CustomerID"].ToString();

                    //custid_clean = "that's what we \"call\" gravity".Replace("\"", "\\\"");

                    custid_clean = dr["CustomerID"].ToString().Replace("\"", "\\\"");
                    string return_result = "";

                    switch (UserSessions.CurrentMerchant.SearchField.ToLower())
                    {
                        case "customerid":
                            return_result = custid_clean;
                            break;

                        case "customername":
                            return_result = dr["CustomerName"].ToString().Replace("\"", "\\\"");
                            break;

                        default:
                            // if nothing is specified, then we just quit.
                            return;
                    }



                    li.Add(string.Format("{{\"id\": \"{0}\", \"value\": \"{1}\"}}", custid_clean, return_result));
                }

                string jsonstr = "[" + CommonUtility.Util.implode(li, ",") + "]";

                Response.ContentType = "text/html";
                Response.Write(jsonstr);
                Response.End();
            }

            // this is a good json string for testing.
            //string jsonstr = "[ { \"id\": \"Botaurus stellaris\", \"label\": \"Great Bittern\", \"value\": \"Great Bittern\" }, { \"id\": \"Tachybaptus ruficollis\", \"label\": \"Little Grebe\", \"value\": \"Little Grebe\" }, { \"id\": \"Podiceps nigricollis\", \"label\": \"Black-necked Grebe\", \"value\": \"Black-necked Grebe\" }, { \"id\": \"Nycticorax nycticorax\", \"label\": \"Black-crowned Night Heron\", \"value\": \"Black-crowned Night Heron\" }, { \"id\": \"Circus pygargus\", \"label\": \"Montagu`s Harrier\", \"value\": \"Montagu`s Harrier\" }, { \"id\": \"Tetrao tetrix\", \"label\": \"Black Grouse\", \"value\": \"Black Grouse\" }, { \"id\": \"Perdix perdix\", \"label\": \"Grey Partridge\", \"value\": \"Grey Partridge\" }, { \"id\": \"Charadrius hiaticula\", \"label\": \"Common Ringed Plover\", \"value\": \"Common Ringed Plover\" }, { \"id\": \"Limosa limosa\", \"label\": \"Black-tailed Godwit\", \"value\": \"Black-tailed Godwit\" }, { \"id\": \"Caprimulgus europaeus\", \"label\": \"European Nightjar\", \"value\": \"European Nightjar\" }, { \"id\": \"Alcedo atthis\", \"label\": \"Common Kingfisher\", \"value\": \"Common Kingfisher\" }, { \"id\": \"Picus viridis\", \"label\": \"European Green Woodpecker\", \"value\": \"European Green Woodpecker\" } ]";

        }


    }
}
