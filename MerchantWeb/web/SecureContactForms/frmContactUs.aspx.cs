using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Zeus;
using PaymentXP.DataObjects;
using PaymentXP.DataObjects.Zeus;

public partial class web_SecureContactForms_frmContactUs : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.Contact;
        this.Master.SetSideMenu = "Contact Us";

        if (UserSessions.CurrentPrivateLabel != null)
        { 
            Phone.Text = UserSessions.CurrentPrivateLabel.PLPhone;
            Email.Text = UserSessions.CurrentPrivateLabel.PLEmail;
            Company.Text = string.Format("<b>{0}</b></br>{1}", UserSessions.CurrentPrivateLabel.PLCompanyName, UserSessions.CurrentPrivateLabel.PLCompanyAddress);               
            companyName.Text = UserSessions.CurrentPrivateLabel.PLCompanyName;                   
        }
        else if (UserSessions.CurrentMerchant != null
                    && UserSessions.CurrentMerchant.FirstTeam
                    && !string.IsNullOrWhiteSpace(UserSessions.CurrentMerchant.FirstTeamRepUID))
        {
            try
            {
                IEmployee emp = DataEmployee.EmployeeDirectory.Values.FirstOrDefault(p => p.UserUID == UserSessions.CurrentMerchant.FirstTeamRepUID);

                if (emp != null)
                {
                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine(@"<p>");
                    sb.AppendLine(@"<strong>Primary Contact:</strong>");

                    sb.AppendLine(@"<br/>");
                    sb.AppendFormat(@"Name: {0}", emp.Name).AppendLine();
                    //sb.AppendLine(@"<br/>");

                    sb.AppendLine(@"<br/>");
                    sb.AppendFormat(@"Email: <a href=""mailto:{0}"">{0}</a>", emp.Email).AppendLine();
                    //sb.AppendLine(@"<br/>");

                    sb.AppendLine(@"<br/>");
                    sb.AppendFormat(@"Office: {0} x{1}", emp.OfficePhone, emp.Extension).AppendLine();
                    //sb.AppendLine(@"<br/>");

                    if (!string.IsNullOrWhiteSpace(emp.CellPhone))
                    {
                        sb.AppendLine(@"<br/>");
                        sb.AppendFormat(@"Cell: {0}", emp.CellPhone).AppendLine();
                        //sb.AppendLine(@"<br/>");
                    }

                    sb.AppendLine(@"</p>");

                    this.ltrlPrimaryContact.Text = sb.ToString();
                }
            }
            catch 
            {
                //suppress and just display default contact info
            }
        }
    }
}