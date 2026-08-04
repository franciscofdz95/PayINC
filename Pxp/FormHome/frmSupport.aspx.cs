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

public partial class FormHome_frmSupport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName,
CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));
        //this.Master.SetActiveMenu(WebEnums.eMenu.S_ContactSupport );

        if (UserSessions.CurrentPrivateLabel != null)
        {
            lnkEmail.Text = UserSessions.CurrentPrivateLabel.PLEmail;
            lnkEmail.NavigateUrl = "mailto:" + UserSessions.CurrentPrivateLabel.PLEmail;
            lblCompanyName.Text = UserSessions.CurrentPrivateLabel.PLCompanyName;
            lblPhone.Text = UserSessions.CurrentPrivateLabel.PLPhone;
        }
        else
        {
            if (UserSessions.CurrentMerchant != null
                        && UserSessions.CurrentMerchant.FirstTeam
                        && !string.IsNullOrWhiteSpace(UserSessions.CurrentMerchant.FirstTeamRepUID))
            {
                try
                {
                    IEmployee emp = DataEmployee.EmployeeDirectory.Values.FirstOrDefault(p => p.UserUID == UserSessions.CurrentMerchant.FirstTeamRepUID);

                    if (emp != null)
                    {
                        StringBuilder sb = new StringBuilder();

                        sb.AppendLine(@"<tr>");
                        sb.AppendLine(@"<td><strong>Primary Contact</strong><br/></td>");
                        sb.AppendLine(@"</tr>");

                        sb.AppendLine(@"<tr>");
                        sb.AppendFormat(@"<td><strong>Name: </strong>{0}</td>", emp.Name).AppendLine();
                        sb.AppendLine(@"</tr>");

                        sb.AppendLine(@"<tr>");
                        sb.AppendFormat(@"<td><strong>Email: </strong><a href=""mailto:{0}"">{0}</a></td>", emp.Email).AppendLine();
                        sb.AppendLine(@"</tr>");

                        if (!string.IsNullOrWhiteSpace(emp.CellPhone))
                        {
                            sb.AppendLine(@"<tr>");
                            sb.AppendFormat(@"<td><strong>Cell: </strong>{0}</td>", emp.CellPhone).AppendLine();
                            sb.AppendLine(@"</tr>");
                        }

                        this.lblPhone.Text = string.Format("{0} x{1}", emp.OfficePhone, emp.Extension);
                        this.ltrlPrimaryContact.Text = sb.ToString();
                    }
                }
                catch
                {
                    //suppress and display default info
                }
            }

            lblAddress.Text = "2600 Michelson Dr. Suite 1600<br>Irvine, CA 92612";
        }
        


    }
}
