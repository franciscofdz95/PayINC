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
using PaymentXP.BusinessObjects;
using System.IO;

public partial class frmApplications : frmBaseSearch
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PaymentXP.BusinessObjects.Logging.XPLogger.InsightBalancingLog.InfoFormat("Last accessed in {0} on {1} in {2} by {3}. BIGip cookie name: {4} : value: {5}",
            this.GetType().Name, DateTime.Now.ToString(), HttpContext.Current.Server.MachineName, UserSessions.CurrentUser == null ? string.Empty : UserSessions.CurrentUser.UserName, CommonUtility.WebUtil.BIGipName, CommonUtility.WebUtil.GetFromCookie(CommonUtility.WebUtil.BIGipName, string.Empty));

        this.Master.SetTopMenu = Enums.eTopMenu.Services;
        this.Master.SetSideMenu = "Merchant Forms";

        if (!this.IsPostBack)
        {

        }

        // depending on the private label, we pull the forms from that directory
        this.handleFormSource();

    }

    //Ali Khan PXP-6638 21/09/2018
    private void handleFormSource()
    {
        string forms_general = "~/forms/Meritus/Account Maintenance and Requests";
        string forms_equipment = "~/forms/Meritus/Equipment";
        string forms_information = "~/forms/Meritus/Informational";

        if (UserSessions.CurrentPrivateLabel != null)
        {
            switch (UserSessions.CurrentPrivateLabel.UID.ToUpper())
            {
                case PrivateLabel.PRIVATELABEL_AVANTUSMERCHANTSOLUTIONS:
                    forms_general = "~/forms/Avantus/Account Maintenance and Requests";
                    forms_equipment = "~/forms/Avantus/Equipment";
                    forms_information = "~/forms/Avantus/Informational";
                    break;

                case PrivateLabel.PRIVATELABEL_SECUREDACH:
                    forms_general = "~/forms/Bcc/Account Maintenance and Requests";
                    forms_equipment = "~/forms/Bcc/Equipment";
                    forms_information = "~/forms/Bcc/Informational";
                    break;

                case PrivateLabel.PRIVATELABEL_GUARDIAN:
                    forms_general = "~/forms/Guardian/Account Maintenance and Requests";
                    forms_equipment = "~/forms/Guardian/Equipment";
                    forms_information = "~/forms/Guardian/Informational";
                    break;

                case PrivateLabel.PRIVATELABEL_BLUEDOG:
                    forms_general = "~/forms/BlueDog/Account Maintenance and Requests";
                    forms_equipment = "~/forms/BlueDog/Equipment";
                    forms_information = "~/forms/BlueDog/Informational";
                    break;

                case PrivateLabel.PRIVATELABEL_MCALLISTER:
                    forms_general = "~/forms/McAllister/Account Maintenance and Requests";
                    forms_equipment = "~/forms/McAllister/Equipment";
                    forms_information = "~/forms/McAllister/Informational";
                    break;

                case PrivateLabel.PRIVATELABEL_CAPO:
                    forms_general = "~/forms/Capo/Account Maintenance and Requests";
                    forms_equipment = "~/forms/Capo/Equipment";
                    forms_information = "~/forms/Capo/Informational";
                    break;

                case PrivateLabel.PRIVATELABEL_OPTIMALPAYMENTS:
                    forms_general = "~/forms/Optimal/Account Maintenance and Requests";
                    forms_equipment = "~/forms/Optimal/Equipment";
                    forms_information = "~/forms/Optimal/Informational";
                    break;

                case PrivateLabel.PRIVATELABEL_GMA:
                    forms_general = "~/forms/GMA/Account Maintenance and Requests";
                    forms_equipment = "~/forms/GMA/Equipment";
                    forms_information = "~/forms/GMA/Informational";
                    break;

                default:
                    throw new Exception("Unhandled Private Label");
            }
        }

        if (Directory.Exists(Request.PhysicalApplicationPath + forms_general.Remove(0, 2)))
        {
            grdForms.Visible = true;
            odsFormsSource.SelectParameters.Clear();
            odsFormsSource.SelectParameters.Add(new Parameter("Path", TypeCode.String, forms_general));
            
        }
        else
        {
            grdForms.Visible = false;
        }

        if (Directory.Exists(Request.PhysicalApplicationPath + forms_equipment.Remove(0, 2)))
        {
            grdEquipment.Visible = true;
            odsEquipment.SelectParameters.Clear();
            odsEquipment.SelectParameters.Add(new Parameter("Path", TypeCode.String, forms_equipment));
            
        }
        else
        {
            grdEquipment.Visible = false;
        }
      
        if (Directory.Exists(Request.PhysicalApplicationPath + forms_information.Remove(0, 2)))
        {
            grdInformational.Visible = true;
            odsInformational.SelectParameters.Clear();
            odsInformational.SelectParameters.Add(new Parameter("Path", TypeCode.String, forms_information));

        }
        else
        {
            grdInformational.Visible = false;
        }
    }

    protected void grdForms_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[0].Text.ToUpper() == "SCC")
                e.Row.Visible = false;


        }
    }
}
