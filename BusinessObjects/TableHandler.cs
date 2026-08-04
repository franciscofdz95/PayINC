using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;

/// <summary>
/// Summary description for TableHandler
/// </summary>
namespace PaymentXP.BusinessObjects
{
    public class TableHandler
    {
        public TableHandler()
        {
            //
            // TODO: Add constructor logic here
            //
        }


        private System.Collections.Specialized.NameValueCollection Inputs = new System.Collections.Specialized.NameValueCollection();

        public void Add(string name, string value)
        {
            Inputs.Add(name, value);
        }

        public string GetTableHTML()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<table border='1' cellpadding='2' cellspacing='0' style='font-family:Arial;font-size:12px;'>");
            for (int i = 0; i < Inputs.Keys.Count; i++)
            {
                string field = string.Format("<tr><td align=\"left\"><b>{0}</b></td><td align=\"left\">{1}</td></tr>", Inputs.Keys[i], Inputs[Inputs.Keys[i]]);
                sb.Append(field);
            }
            sb.Append("</table>");

            return sb.ToString();
        }
    }
}