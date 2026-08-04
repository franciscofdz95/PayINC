using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;

namespace pxp.ajax
{
    public partial class GetBinBlockInfo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string ret = "{}";
            string sBinNumber = CommonUtility.Util.if_s(Request.Params["BinNumber"]);

            if (sBinNumber != "" && UserSessions.CurrentMerchant != null)
            {
                int binNumber;

                List<string> li = new List<string>();

                if (sBinNumber.Trim().Length == 6
                    && int.TryParse(sBinNumber, out binNumber)
                    && binNumber > 99999)
                {
                    using (SqlDataReader rdr = DataAccess.DataRiskDao.GetBinListByBinNumber(binNumber))
                    {
                        if (rdr.Read())
                        {
                            li.Add(string.Format("\"{0}\":\"{1}\"", "Country", rdr["CountryDesc"].ToString()));
                            li.Add(string.Format("\"{0}\":\"{1}\"", "Bank", rdr["Issuer"].ToString()));
                        }
                        else
                        {
                            li.Add(string.Format("\"{0}\":\"{1}\"", "Country", ""));
                            li.Add(string.Format("\"{0}\":\"{1}\"", "Bank", ""));
                        }

                        rdr.Close();
                    }
                }
                else
                {
                    li.Add(string.Format("\"{0}\":\"{1}\"", "Error", "Please enter a 6 digit Bin number."));
                }

                ret = string.Format("{{ {0} }}", CommonUtility.Util.implode(li, ","));
            }

            Response.ContentType = "text/html";
            Response.Write(ret);
            Response.End();
        }

        
    }
}