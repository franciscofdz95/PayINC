
using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Reflection;
using System.Text;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

using Infragistics.WebUI.WebSchedule;
using Infragistics.WebUI.WebDataInput;
using Infragistics.Web.UI.EditorControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.pdf;
using System.Drawing;


/// <summary>
/// Summary description for FormHandler
/// </summary>

public static class FormHandler
{
    public static bool CheckUserAccess(string hostIP)
    {
        bool allow = false;

        if (UserSessions.CurrentUser != null && UserSessions.CurrentUser.IsInternal)
        {
            UserFacade facade = new UserFacade();

            if (facade.IPAddressHasAccess(hostIP))
                allow = true;
            else
                CommonUtility.Email.SendEmail("Merchant Portal IP Access Denied", hostIP, PaymentXP.BusinessObjects.Constants.GLOBAL_EMAIL_FROM_ADDRESS, PaymentXP.BusinessObjects.Constants.DEVELOPERS_EMAIL);
        }

        if (UserSessions.CurrentUser != null && (UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount))
            allow = true;

        return allow;
    }

    public static void DisplayMessage(ClientScriptManager client, string message)
    {
        string script;
        script = "<script type='text/javascript'>";
        script += "alert('" + message + "');";
        script += "</script>";

        client.RegisterStartupScript(client.GetType(), "DisplayMessage", script);
    }

    private static void PrepareGridViewForExport(Control gv)
    {
        LinkButton lb = new LinkButton();
        Literal l = new Literal();
        string name = String.Empty;
        for (int i = 0; i < gv.Controls.Count; i++)
        {
            if (gv.Controls[i].GetType() == typeof(LinkButton))
            {
                l.Text = (gv.Controls[i] as LinkButton).Text;
                gv.Controls.Remove(gv.Controls[i]);
                gv.Controls.AddAt(i, l);
            }
            else if (gv.Controls[i].GetType() == typeof(DropDownList))
            {
                l.Text = (gv.Controls[i] as DropDownList).SelectedItem.Text;
                gv.Controls.Remove(gv.Controls[i]);
                gv.Controls.AddAt(i, l);
            }
            else if (gv.Controls[i].GetType() == typeof(CheckBox))
            {
                l.Text = (gv.Controls[i] as CheckBox).Checked ? "True" : "False";
                gv.Controls.Remove(gv.Controls[i]);
                gv.Controls.AddAt(i, l);
            }
            if (gv.Controls[i].HasControls())
            {
                PrepareGridViewForExport(gv.Controls[i]);
            }
        }
    }

    public static void ClearAllControls(Control container)
    {
        foreach (Control control in container.Controls)
        {
            if (control != null)
            {
                if (control is BulletedList)
                {
                    // skip!
                    // this gets it's own if clause because a bulleted list is also a listcontrol object.
                    // if the bulleted list is empty then the selectedindex=1 command will throw exception.
                }
                else if (control is ListControl)
                {
                    ListControl listControl = (ListControl)control;
                    listControl.SelectedIndex = -1;
                }
                else if (control is TextBox)
                {
                    TextBox txt = (TextBox)control;
                    txt.Text = string.Empty;
                }
                else if (control is CheckBox)
                {
                    CheckBox chk = (CheckBox)control;
                    chk.Checked = false;
                }
                else if (control is WebDateTimeEditor)
                {
                    WebDateTimeEditor txt = (WebDateTimeEditor)control;
                    txt.Value = null;
                }
                else if (control is WebDateChooser)
                {
                    WebDateChooser txt = (WebDateChooser)control;
                    txt.Value = null;
                }
                else if (control is WebNumericEditor)
                {
                    WebNumericEditor txt = (WebNumericEditor)control;
                    txt.Value = null;
                }
                else if (control is WebCurrencyEditor)
                {
                    WebCurrencyEditor txt = (WebCurrencyEditor)control;
                    txt.Value = null;
                }
                else if (control is WebPercentEditor)
                {
                    WebPercentEditor txt = (WebPercentEditor)control;
                    txt.Value = null;
                }


                if (control.HasControls())
                {
                    ClearAllControls(control);
                }
            }
        }
    }

    public static Control FindFormControl(Control Ctrls, string ControlName)
    {
        foreach (Control Ctrl in Ctrls.Controls)
        {
            if (Ctrl.ID == ControlName)
                return Ctrl;

            if (Ctrl.HasControls())
            {
                Control Ctrl2 = FindFormControl(Ctrl, ControlName);
                if (Ctrl2 != null)
                    return Ctrl2;
            }
        }

        return null;
    }

    public static void SetControlEditMode(Control container, bool EditMode)
    {
        foreach (Control control in container.Controls)
        {
            if (control != null)
            {
                if (control is ListControl)
                {
                    ListControl listControl = (ListControl)control;
                    listControl.Enabled = EditMode;
                }
                else if (control is TextBox)
                {
                    TextBox txt = (TextBox)control;
                    txt.ReadOnly = !EditMode;
                }
                else if (control is CheckBox)
                {
                    CheckBox chk = (CheckBox)control;
                    chk.Enabled = EditMode;
                }
                else if (control is Button)
                {
                    Button btn = (Button)control;
                    btn.Enabled = EditMode;
                }
                else if (control is WebMaskEditor)
                {
                    WebMaskEditor txt = (WebMaskEditor)control;
                    txt.ReadOnly = !EditMode;
                }
                else if (control is WebDateTimeEditor)
                {
                    WebDateTimeEditor txt = (WebDateTimeEditor)control;
                    txt.ReadOnly = !EditMode;
                }
                else if (control is WebDateChooser)
                {
                    WebDateChooser txt = (WebDateChooser)control;
                    txt.ReadOnly = !EditMode;
                }
                else if (control is WebNumericEditor)
                {
                    WebNumericEditor txt = (WebNumericEditor)control;
                    txt.ReadOnly = !EditMode;
                }
                else if (control is WebCurrencyEditor)
                {
                    WebCurrencyEditor txt = (WebCurrencyEditor)control;
                    txt.ReadOnly = !EditMode;
                }
                else if (control is WebPercentEditor)
                {
                    WebPercentEditor txt = (WebPercentEditor)control;
                    txt.ReadOnly = !EditMode;
                }
                else if (control is FileUpload)
                {
                    FileUpload txt = (FileUpload)control;
                    txt.Enabled = EditMode;
                }
                if (control.HasControls())
                {
                    SetControlEditMode(control, EditMode);
                }
            }
        }
    }

    public static void OpenItem(string item)
    {
        string url = string.Empty;

        switch (item)
        {
            case "Merchant Profile":
                UserSessions.CurrentModule = "Merchant Management";
                UserSessions.CurrentModuleKey = "ModMerchantManagement";
                UserSessions.SelectedNode = "Merchant Profile";
                url = "~/SecureMerchantManagementForms/frmMerchantSearch.aspx";
                break;

            case "Agent Profile":
                UserSessions.CurrentModule = "Agent Management";
                UserSessions.CurrentModuleKey = "ModAgentManagement";
                UserSessions.SelectedNode = "Agent Profile";
                url = "~/SecureAgentManagementForms/frmAgent.aspx";
                break;

            case "Leads":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Leads";
                url = "~/SecureLeadForms/frmLeads.aspx";
                break;

            case "Assign Leads":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Assign Leads";
                url = "~/SecureLeadForms/frmAssignLeads.aspx";
                break;

            case "Notes":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModule = "ModSales";
                UserSessions.SelectedNode = "Notes";
                url = "~/SecureLeadForms/frmNotes.aspx";
                break;

            case "Appointments":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Appointments";
                url = "~/SecureLeadForms/frmAppointments.aspx";
                break;

            case "Communications":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Communications";
                url = "~/SecureLeadForms/frmCommunications.aspx";
                break;

            case "All Status Summary":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "Sales";
                UserSessions.SelectedNode = "All Status Summary";
                url = "~/SecureLeadForms/frmReports.aspx?Report=All Status Summary";
                break;

            case "Leads List":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Leads List";
                url = "~/SecureLeadForms/frmReports.aspx?Report=Leads List";
                break;

            case "Leads By Agent":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Leads By Agent";
                url = "~/SecureLeadForms/frmReports.aspx?Report=Leads List By Agent";
                break;

            case "Main Status Summary":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Main Status Summary";
                url = "~/SecureLeadForms/frmReports.aspx?Report=Main Status Summary";
                break;

            case "Unreach Status Summary":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Unreach Status Summary";
                url = "~/SecureLeadForms/frmReports.aspx?Report=Unreachables Status Summary";
                break;

            case "Breakdown By Source":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Breakdown By Source";
                url = "~/SecureLeadForms/frmReports.aspx?Report=Breakdown By Source";
                break;

            case "AR Home":
                UserSessions.CurrentModule = "Agent Relations";
                UserSessions.CurrentModuleKey = "ModAgentRelations";
                UserSessions.SelectedNode = "AR Home";
                url = "~/SecureAgentRelationsForms/frmAgentRelations.aspx";
                break;

            case "New Application":
                UserSessions.CurrentModule = "Agent Relations";
                UserSessions.CurrentModuleKey = "ModAgentRelations";
                UserSessions.SelectedNode = "New Application";
                url = "~/SecureLeadForms/frmCreateMerchantApp2.aspx?Adding=True&PostBackURL=~/SecureAgentRelationsForms/frmAgentRelations.aspx";
                break;

            case "Verifications":
                UserSessions.CurrentModule = "Underwriting";
                UserSessions.CurrentModuleKey = "ModUnderwriting";
                UserSessions.SelectedNode = "Verifications";
                url = "~/Underwriting/Underwriting.aspx";
                break;

            case "DE Home":
                UserSessions.CurrentModule = "Data Entry";
                UserSessions.CurrentModuleKey = "ModDataEntry";
                UserSessions.SelectedNode = "DE Home";
                url = "~/SecureDataEntryForms/frmDataEntry.aspx";
                break;

            case "Home":
                UserSessions.CurrentModule = "Deployment";
                UserSessions.CurrentModuleKey = "ModDeployment";
                UserSessions.SelectedNode = "Home";
                url = "~/SecureDeploymentForms/Deployment.aspx";
                break;

            case "Chargeback":
                UserSessions.CurrentModule = "Risk";
                UserSessions.CurrentModuleKey = "ModRisk";
                UserSessions.SelectedNode = "Chargeback";
                url = "~/SecureRiskForms/frmReports.aspx?Report=Chargeback";
                break;

            case "Detailed Transactions":
                UserSessions.CurrentModule = "Risk";
                UserSessions.CurrentModuleKey = "Risk";
                UserSessions.SelectedNode = "Detailed Transactions";
                url = "~/SecureRiskForms/frmReports.aspx?Report=Detailed Transactions";
                break;

            case "Batch Summary":
                UserSessions.CurrentModule = "Risk";
                UserSessions.CurrentModuleKey = "ModRisk";
                UserSessions.SelectedNode = "Batch Summary";
                url = "~/SecureRiskForms/frmReports.aspx?Report=Batch Summary";
                break;

            case "Exceptions":
                UserSessions.CurrentModule = "Risk";
                UserSessions.CurrentModuleKey = "ModRisk";
                UserSessions.SelectedNode = "Exceptions";
                url = "~/SecureRiskForms/frmReports.aspx?Report=Exceptions";
                break;

            case "Management Home":
                UserSessions.CurrentModule = "Control Panel";
                UserSessions.CurrentModuleKey = "ModControlPanel";
                UserSessions.SelectedNode = "Management Home";
                url = "~/SecureAdminForms/AdminManagement.aspx";
                break;

            case "Merchant Management":
                UserSessions.CurrentModule = "Control Panel";
                UserSessions.CurrentModuleKey = "ModControlPanel";
                UserSessions.SelectedNode = "Merchant Management";
                url = "~/SecureAdminForms/AdminMerchantManagement.aspx";
                break;

            case "Underwriting":
                UserSessions.CurrentModule = "Control Panel";
                UserSessions.CurrentModuleKey = "ModControlPanel";
                UserSessions.SelectedNode = "Underwriting";
                url = "~/SecureAdminForms/AdminUnderwriting.aspx";
                break;

            case "Deployment":
                UserSessions.CurrentModule = "Control Panel";
                UserSessions.CurrentModuleKey = "ModControlPanel";
                UserSessions.SelectedNode = "Deployment";
                url = "~/SecureAdminForms/AdminDeployment.aspx";
                break;

            case "Users":
                UserSessions.CurrentModule = "Control Panel";
                UserSessions.CurrentModuleKey = "ModControlPanel";
                UserSessions.SelectedNode = "Users";
                url = "~/SecureAdminForms/frmAddUser.aspx";
                break;

            case "Manage Roles":
                UserSessions.CurrentModule = "Control Panel";
                UserSessions.CurrentModuleKey = "ModControlPanel";
                UserSessions.SelectedNode = "Manage Roles";
                url = "~/SecureAdminForms/frmRoles.aspx";
                break;

            case "HD Home":
                UserSessions.CurrentModule = "Help Desk";
                UserSessions.CurrentModuleKey = "ModHelpDesk";
                UserSessions.SelectedNode = "HD Home";
                url = "~/SecureHelpDeskForms/frmSearchTickets.aspx";
                break;

        }

        HttpContext.Current.Response.Redirect(url);
    }

    public static void OpenModule(string module)
    {
        string url = string.Empty;

        switch (module)
        {
            case "Merchant Management":
                UserSessions.CurrentModule = "Merchant Management";
                UserSessions.CurrentModuleKey = "ModMerchantManagement";
                UserSessions.SelectedNode = "Merchant Profile";
                url = "~/SecureMerchantManagementForms/frmMerchantSearch.aspx?CurrentModule=Merchant Management&amp;SelectedNode=Merchant Profile";
                break;

            case "Agent Management":
                UserSessions.CurrentModule = "Agent Management";
                UserSessions.CurrentModuleKey = "ModAgentManagement";
                UserSessions.SelectedNode = "Agent Profile";
                url = "~/SecureAgentManagementForms/frmAgent.aspx?CurrentModule=Agent Management&amp;SelectedNode=Agent Profile";
                break;

            case "Sales":
                UserSessions.CurrentModule = "Sales";
                UserSessions.CurrentModuleKey = "ModSales";
                UserSessions.SelectedNode = "Leads";
                url = "~/SecureLeadForms/frmLeads.aspx?CurrentModule=Sales&amp;SelectedNode=Leads";
                break;

            case "Underwriting":
                UserSessions.CurrentModule = "Underwriting";
                UserSessions.CurrentModuleKey = "ModUnderwriting";
                UserSessions.SelectedNode = "Verifications";
                url = "~/Underwriting/Underwriting.aspx?CurrentModule=Underwriting&amp;SelectedNode=Verifications";
                break;

            case "Risk":
                UserSessions.CurrentModule = "Risk";
                UserSessions.CurrentModuleKey = "ModRisk";
                UserSessions.SelectedNode = "Chargeback";
                url = "~/SecureRiskForms/frmReports.aspx?CurrentModule=Risk&amp;SelectedNode=Chargeback&Report=Chargeback";
                break;

            case "Data Entry":
                UserSessions.CurrentModule = "Data Entry";
                UserSessions.CurrentModuleKey = "ModDataEntry";
                UserSessions.SelectedNode = "DE Home";
                url = "~/SecureDataEntryForms/frmDataEntry.aspx?CurrentModule=Data Entry&amp;SelectedNode=DE Home";
                break;

            case "Deployment":
                UserSessions.CurrentModule = "Deployment";
                UserSessions.CurrentModuleKey = "ModDeployment";
                UserSessions.SelectedNode = "Deployment";
                url = "~/SecureDeploymentForms/Deployment.aspx?CurrentModule=Deployment&amp;SelectedNode=Deployment";
                break;

            case "Control Panel":
                UserSessions.CurrentModule = "Control Panel";
                UserSessions.CurrentModuleKey = "ModControlPanel";
                UserSessions.SelectedNode = "Management Home";
                url = "~/SecureAdminForms/AdminManagement.aspx?CurrentModule=Control Panel&amp;SelectedNode=Management Home";
                break;

            case "Agent Relations":
                UserSessions.CurrentModule = "Agent Relations";
                UserSessions.CurrentModuleKey = "ModAgentRelations";
                UserSessions.SelectedNode = "AR Home";
                url = "~/SecureAgentRelationsForms/frmAgentRelations.aspx?CurrentModule=Agent Relations&amp;SelectedNode=AR Home";
                break;

            case "Help Desk":
                UserSessions.CurrentModule = "Help Desk";
                UserSessions.CurrentModuleKey = "ModHelpDesk";
                UserSessions.SelectedNode = "HD Home";
                url = "~/SecureHelpDeskForms/frmSearchTickets.aspx";
                break;
        }

        HttpContext.Current.Response.Redirect(url);
    }

    public static void SetSecurity(System.Web.UI.MasterPage page)
    {
        string strPage = page.ToString();

        while (strPage.IndexOf("_") > 0)
            strPage = strPage.Substring(strPage.IndexOf("_") + 1).Replace("_aspx", "").ToUpper();

        User user = UserSessions.CurrentUser;

        if (user == null)
            return;

        if (user.UserForms.ContainsKey(strPage))
        {
            UserForm frm = (UserForm)user.UserForms[strPage];

            if (frm.ControlObjects == null)
                DataAccess.DataUserDao.GetUserObjectPermissions(frm, user, UserSessions.PortalUID);

            foreach (ControlObject obj in frm.ControlObjects)
            {
                LoopingControls(page, obj);
            }

        }
    }

    public static void SetSecurity(Page page)
    {
        string strPage = page.ToString();

        while (strPage.IndexOf("_") > 0)
            strPage = strPage.Substring(strPage.IndexOf("_") + 1).Replace("_aspx", "").ToUpper();

        User user = UserSessions.CurrentUser;

        if (user == null)
            return;

        if (user.UserForms.ContainsKey(strPage))
        {
            UserForm frm = (UserForm)user.UserForms[strPage];

            if (frm.HasAccess)
            {
                if (frm.ControlObjects == null)
                    DataAccess.DataUserDao.GetUserObjectPermissions(frm, user, UserSessions.PortalUID);

                foreach (ControlObject obj in frm.ControlObjects)
                {
                    LoopingControls(page, obj);
                }
            }
            else
            {
                HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
            }
        }
    }

    public static void LoopingControls(Control Ctrls, ControlObject obj)
    {
        foreach (Control Ctrl in Ctrls.Controls)
        {
            if (Ctrl.ID == obj.ID)
            {
                if (Ctrl.GetType().Equals(typeof(TextBox)) && obj.Type == "TextBox")
                {

                }
                else if (Ctrl.GetType().Equals(typeof(Label)) && obj.Type == "Label")
                {
                    Label lbl = (Label)Ctrl;
                    lbl.Enabled = obj.IsEnabled;
                    lbl.Visible = obj.IsVisible;
                }
                else if (Ctrl.GetType().Equals(typeof(Panel)) && obj.Type == "Panel")
                {
                    Panel pnl = (Panel)Ctrl;
                    pnl.Enabled = obj.IsEnabled;
                    pnl.Visible = obj.IsVisible;
                }
                else if (Ctrl.GetType().Equals(typeof(HyperLink)) && obj.Type == "HyperLink")
                {
                    HyperLink lnk = (HyperLink)Ctrl;
                    lnk.Enabled = obj.IsEnabled;
                    lnk.Visible = obj.IsVisible;
                }
                else if (Ctrl.GetType().Equals(typeof(WebImageButton)) && obj.Type == "WebImageButton")
                {
                    WebImageButton btn = (WebImageButton)Ctrl;
                    btn.Enabled = obj.IsEnabled;
                    btn.Visible = obj.IsVisible;
                }
                else if (Ctrl.GetType().Equals(typeof(DropDownList)) && obj.Type == "DropDownList")
                {
                    DropDownList cbo = (DropDownList)Ctrl;
                    cbo.Enabled = obj.IsEnabled;
                    cbo.Visible = obj.IsVisible;

                }
                //else if (Ctrl.GetType().Equals(typeof(UltraWebTree)) && obj.Type == "UltraWebTree")
                //{
                //    UltraWebTree uwt = (UltraWebTree)Ctrl;

                //    if (obj.ControlObjectDetails != null)
                //    {
                //        foreach (ControlObject o in obj.ControlObjectDetails)
                //        {
                //            try
                //            {
                //                Node n = uwt.Find(o.ID);
                //                n.Enabled = false;
                //            }
                //            catch { }
                //        }
                //    }
                //}
                else if (Ctrl.GetType().Equals(typeof(WebImageButton)))
                {
                    WebImageButton imgbtn = (WebImageButton)Ctrl;
                    imgbtn.Enabled = false;
                }
            }

            if (Ctrl.HasControls())
                LoopingControls(Ctrl, obj);
        }
    }

    public static string OpenPopUpWindow(string url, WindowProperties properties)
    {
        string xTop = "(screen.width-" + properties.Width + ") / 2;";
        string yTop = "(screen.height-" + properties.Height + ") / 2;";

        properties.WindowLeft = xTop;
        properties.WindowTop = yTop;

        string pathURL =
            "window.open(\"" + url + "\", \"" + properties.WindowName + "\", \"" + properties.ToString() + "\");x.moveTo(" + properties.WindowLeft.Substring(0, properties.WindowLeft.Length - 1) + "," + properties.WindowTop.Substring(0, properties.WindowTop.Length - 1) + ");x.focus();";

        return pathURL;
    }

    public static void OpenNewWindowMaximize(Page page, string url)
    {
        System.Text.StringBuilder strScript = new System.Text.StringBuilder();
        strScript.Append(" <script language='javascript' >");
        strScript.Append("var x = window.open('" + url + "'); x.resizeTo(screen.availWidth, screen.availHeight);x.moveTo(0,0);");
        strScript.Append(" </script>");
        page.ClientScript.RegisterClientScriptBlock(page.GetType(), "myScript", strScript.ToString());

    }

    public static void OpenNewWindow2(Page page, string script)
    {
        System.Text.StringBuilder strScript = new System.Text.StringBuilder();
        strScript.Append(" <script language='javascript' >");
        strScript.Append(script);
        strScript.Append(" </script>");
        page.ClientScript.RegisterClientScriptBlock(page.GetType(), "myScript", strScript.ToString());
    }

    public static void LogFormChanges(string DBA, string uid, int id, object original, object current)
    {
        if (original == null || current == null)
            return;

        Type type = original.GetType();
        PropertyInfo[] props = type.GetProperties();


        Type type2 = current.GetType();
        PropertyInfo[] props2 = type2.GetProperties();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < props.Length; i++)
        {

            if (props[i].GetCustomAttributes(typeof(DonotLogParameter), true).Length == 0)
            {
                object propValue1 = props[i].GetValue(original, null);
                object propValue2 = props2[i].GetValue(current, null);
                string s1 = string.Empty;
                string s2 = string.Empty;


                if (props[i].PropertyType == typeof(string))
                {
                    s1 = propValue1 == null ? string.Empty : propValue1.ToString().Trim();
                    s2 = propValue2 == null ? string.Empty : propValue2.ToString().Trim();

                    if (props[i].Name.ToUpper().IndexOf("UID") != -1 && s2 == "-1")
                        s2 = string.Empty;
                }

                if (props[i].PropertyType == typeof(decimal))
                {
                    s1 = propValue1 == null ? string.Empty : Convert.ToDecimal(propValue1).ToString("###,##0.00");
                    s2 = propValue2 == null ? string.Empty : Convert.ToDecimal(propValue2).ToString("###,##0.00");
                }

                if (props[i].PropertyType == typeof(int))
                {
                    s1 = propValue1 == null ? string.Empty : Convert.ToInt32(propValue1).ToString();
                    s2 = propValue2 == null ? string.Empty : Convert.ToInt32(propValue2).ToString();
                }

                if (props[i].PropertyType == typeof(bool))
                {
                    s1 = propValue1 == null ? string.Empty : Convert.ToBoolean(propValue1).ToString();
                    s2 = propValue2 == null ? string.Empty : Convert.ToBoolean(propValue2).ToString();
                }

                if (s1 != s2)
                {
                    sb.Append(props[i].Name + ": " + s1 + ", " + s2 + " | ");
                }
            }
        }

        if (sb.ToString() != string.Empty)
        {
            DataUser data = DataAccess.DataUserDao;
            data.InsertChangeLog(DBA, UserSessions.CurrentUser.UserName, uid, id, type.Name, sb.ToString(), PaymentXP.BusinessObjects.Constants.PORTAL_MERCHANT);
        }
    }

    public static void LogTicketFormChanges(string DBA, string uid, string id, object original, object current, string notes)
    {
        if (original == null || current == null)
            return;

        Type type = original.GetType();

        if (string.IsNullOrWhiteSpace(notes))
        {
            LogFormChanges(DBA, uid, CommonUtility.Util.if_i(id, 0), original, current);
        }
        else
        {
            DataUser data = DataAccess.DataUserDao;
            data.InsertChangeLog(DBA, UserSessions.CurrentUser.UserName, uid, CommonUtility.Util.if_i(id, 0).ToString(), type.Name, notes, PaymentXP.BusinessObjects.Constants.PORTAL_MERCHANT);
        }
    }

    #region " export functions "

    public static void Export2Excel(string filename, GridView grd)
    {
        GridViewExportUtil.Export(filename, grd);
    }
    public static void Export2Xlsx(string filename, GridView grd, int numCols = -1)
    {
        //GridViewExportUtil.Export(filename, grd);
        GridViewExportUtil.ExportToExcel(filename, grd, numCols);
    }

    public static void Export2CSV(string filename, GridView grd, int numCols = -1)
    {
        Export2CSV(filename, grd, 0, numCols);
    }

    public static void Export2CSV(string filename, GridView grd, int start_ind, int end_ind)
    {
        GridViewExportUtil.ExportText(filename, grd, ',', '"', start_ind, end_ind);
    }

    public static void Export2CSV(string fileName, DataTable dt, int start_ind, int end_ind)
    {
        string output = GridViewExportUtil.ExportText(dt, ',', '"', start_ind, end_ind);

        if (output != "")
        {
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.Default;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}", fileName));
            HttpContext.Current.Response.AddHeader("Content-Length", output.Length.ToString());
            HttpContext.Current.Response.ContentType = "text/plain";
            HttpContext.Current.Response.Write(output);
            HttpContext.Current.Response.End();
        }
    }

    public static void Export2CSV(string fileName, DataTable[] dts)
    {
        string output = string.Empty;
        foreach (var dt in dts)
        {
            output += GridViewExportUtil.ExportText(dt, ',', '"', 0, dt.Columns.Count);
            output += "\n";
        }

        if (output != "")
        {
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.Default;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}", fileName));
            HttpContext.Current.Response.AddHeader("Content-Length", output.Length.ToString());
            HttpContext.Current.Response.ContentType = "text/plain";
            HttpContext.Current.Response.Write(output);
            HttpContext.Current.Response.End();
        }
    }
    public static void Export2Tab(string filename, GridView grd, int numCols = -1)
    {
        Export2Tab(filename, grd, 0, numCols);
    }

    public static void Export2Tab(string filename, GridView grd, int start_ind, int end_ind)
    {
        GridViewExportUtil.ExportText(filename, grd, '\t', '\0', start_ind, end_ind);
    }
    public static void Export2Tab(string fileName, DataTable dt, int start_ind, int end_ind)
    {
        string output = GridViewExportUtil.ExportText(dt, '\t', '\0', start_ind, end_ind);

        if (output != "")
        {
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.Default;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}", fileName));
            HttpContext.Current.Response.AddHeader("Content-Length", output.Length.ToString());
            HttpContext.Current.Response.ContentType = "text/plain";
            HttpContext.Current.Response.Write(output);
            HttpContext.Current.Response.End();
        }
    }
    public static void Export2Tab(string fileName, DataTable[] dts)
    {
        string output = string.Empty;
        foreach (var dt in dts)
        {
            output += GridViewExportUtil.ExportText(dt, '\t', '\0', 0, dt.Columns.Count);
            output += "\n";
        }

        if (output != "")
        {
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.Default;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}", fileName));
            HttpContext.Current.Response.AddHeader("Content-Length", output.Length.ToString());
            HttpContext.Current.Response.ContentType = "text/plain";
            HttpContext.Current.Response.Write(output);
            HttpContext.Current.Response.End();
        }
    }
    public static void ExportToPDF(GridView gvReport, bool LandScape, string ReportName)
    {
        ExportToPDF(gvReport, LandScape, ReportName, -1);
    }

    public static void ExportToPDF(GridView gvReport, bool LandScape, string ReportName, int OnlyReadFirstXColumns)
    {
        int noOfColumns = 0;
        int noOfRows = 0;

        DataTable tbl = null;

        if (gvReport.AutoGenerateColumns)
        {
            tbl = gvReport.DataSource as DataTable; // Gets the DataSource of the GridView Control.
            noOfColumns = (OnlyReadFirstXColumns == -1) ? tbl.Columns.Count : OnlyReadFirstXColumns;
            noOfRows = tbl.Rows.Count;
        }
        else
        {
            noOfColumns = (OnlyReadFirstXColumns == -1) ? gvReport.Columns.Count : OnlyReadFirstXColumns;
            noOfRows = gvReport.Rows.Count;
        }

        float HeaderTextSize = 8;
        float ReportNameSize = 10;
        float ReportTextSize = 8;
        float ApplicationNameSize = 7;

        // Creates a PDF document
        Document document = null;
        if (LandScape == true)
        {
            // Sets the document to A4 size and rotates it so that the orientation of the page is Landscape.
            document = new Document(PageSize.A4.Rotate(), 0, 0, 15, 5);
        }
        else
        {
            document = new Document(PageSize.A4, 0, 0, 15, 5);
        }

        int noOfColumnsVisibles = 0;
        foreach (TableCell headerRow in gvReport.HeaderRow.Cells)
        {
            if (headerRow.Text != "&nbsp;")
            {
                noOfColumnsVisibles++;
            }
        }

        noOfColumnsVisibles = noOfColumnsVisibles >= noOfColumns ? noOfColumns: noOfColumnsVisibles;

        // Creates a PdfPTable with column count of the table equal to no of columns of the gridview or gridview datasource.
        iTextSharp.text.pdf.PdfPTable mainTable = new iTextSharp.text.pdf.PdfPTable(noOfColumnsVisibles);

        // Sets the first 4 rows of the table as the header rows which will be repeated in all the pages.
        mainTable.HeaderRows = 4;

        // Creates a PdfPTable with 2 columns to hold the header in the exported PDF.
        iTextSharp.text.pdf.PdfPTable headerTable = new iTextSharp.text.pdf.PdfPTable(2);

        // Creates a phrase to hold the application name at the left hand side of the header.
        //Updated by Amit for PXP-4644
        Phrase phApplicationName = new Phrase(ReportName, FontFactory.GetFont("Arial", ApplicationNameSize, iTextSharp.text.Font.NORMAL));
        //iTextSharp.text.Image phApplicationName = iTextSharp.text.Image.GetInstance(new Uri("http://localhost:65061/images/logo.jpg"));

        // Creates a PdfPCell which accepts a phrase as a parameter.
        PdfPCell clApplicationName = new PdfPCell(phApplicationName);
        // Sets the border of the cell to zero.
        clApplicationName.Border = PdfPCell.NO_BORDER;
        // Sets the Horizontal Alignment of the PdfPCell to left.
        clApplicationName.HorizontalAlignment = Element.ALIGN_LEFT;

        // Creates a phrase to show the current date at the right hand side of the header.
        Phrase phDate = new Phrase(DateTime.Now.Date.ToString("MM/dd/yyyy"), FontFactory.GetFont("Arial", ApplicationNameSize, iTextSharp.text.Font.NORMAL));

        // Creates a PdfPCell which accepts the date phrase as a parameter.
        PdfPCell clDate = new PdfPCell(phDate);
        // Sets the Horizontal Alignment of the PdfPCell to right.
        clDate.HorizontalAlignment = Element.ALIGN_RIGHT;
        // Sets the border of the cell to zero.
        clDate.Border = PdfPCell.NO_BORDER;

        // Adds the cell which holds the application name to the headerTable.
        headerTable.AddCell(clApplicationName);
        // Adds the cell which holds the date to the headerTable.
        headerTable.AddCell(clDate);
        // Sets the border of the headerTable to zero.
        headerTable.DefaultCell.Border = PdfPCell.NO_BORDER;

        // Creates a PdfPCell that accepts the headerTable as a parameter and then adds that cell to the main PdfPTable.
        PdfPCell cellHeader = new PdfPCell(headerTable);
        cellHeader.Border = PdfPCell.NO_BORDER;
        // Sets the column span of the header cell to noOfColumns.
        cellHeader.Colspan = noOfColumns;
        // Adds the above header cell to the table.
        mainTable.AddCell(cellHeader);


        // Creates a phrase which holds the file name.
        Phrase phHeader = new Phrase(ReportName, FontFactory.GetFont("Arial", ReportNameSize, iTextSharp.text.Font.BOLD));
        PdfPCell clHeader = new PdfPCell(phHeader);
        clHeader.Colspan = noOfColumns;
        clHeader.Border = PdfPCell.NO_BORDER;
        clHeader.HorizontalAlignment = Element.ALIGN_CENTER;
        mainTable.AddCell(clHeader);

        // Creates a phrase for a new line.
        Phrase phSpace = new Phrase("\n");
        PdfPCell clSpace = new PdfPCell(phSpace);
        clSpace.Border = PdfPCell.NO_BORDER;
        clSpace.Colspan = noOfColumns;
        mainTable.AddCell(clSpace);

        // Sets the gridview column names as table headers.
        //for (int i = 0; i < noOfColumns; i++)
        //{
        //    Phrase ph = null;

        //    if (gvReport.AutoGenerateColumns)
        //    {
        //        ph = new Phrase(tbl.Columns[i].ColumnName, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
        //    }
        //    else
        //    {
        //        if (gvReport.HeaderRow.Cells[i].Visible)
        //        {
        //            ph = new Phrase(gvReport.Columns[i].HeaderText, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
        //        }
        //    }

        //    if (ph != null)
        //        mainTable.AddCell(ph);
        //}


        foreach (Control control in gvReport.Controls[0].Controls)
        {
            GridViewRow gvRow = (GridViewRow)control;
            if (gvRow.RowType == DataControlRowType.Header)
            {
                int countCells = 0;
                foreach (TableCell headerRow in gvRow.Cells)
                {
                    var text = headerRow.Text;                    
                    if (text != "&nbsp;" && countCells < noOfColumns)
                    {
                        headerRow.Wrap = false;
                        if (headerRow.HasControls())
                        {
                            text = ControlsGetText(headerRow.Controls);
                        }
                        if (text == "&nbsp;")
                        {
                            text = string.Empty;
                        }
                        Phrase ph = new Phrase(text, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
                        if (ph != null)
                        {
                            PdfPCell rowHeader = new PdfPCell(ph);
                            rowHeader.Colspan = headerRow.ColumnSpan;
                            rowHeader.HorizontalAlignment = Element.ALIGN_CENTER;
                            mainTable.AddCell(rowHeader);
                            countCells++;
                        }
                    }
                }
                mainTable.CompleteRow();
            }
        }
        mainTable.CompleteRow();

        // Reads the gridview rows and adds them to the mainTable
        for (int rowNo = 0; rowNo < noOfRows; rowNo++)
        {
            int countCells = 0;
            int currentCell = 0;
            foreach (TableCell bodyRow in gvReport.Rows[rowNo].Cells)
            {
                var s = bodyRow.Text.Trim();
                if (gvReport.HeaderRow.Cells[currentCell++].Text != "&nbsp;" && countCells < noOfColumns)
                {
                    bodyRow.Wrap = false;
                    if (gvReport.AutoGenerateColumns)
                    {
                        Phrase ph = new Phrase(s, FontFactory.GetFont("Arial", ReportTextSize, iTextSharp.text.Font.NORMAL));
                        mainTable.AddCell(ph);
                    }
                    else
                    {
                        if (bodyRow.HasControls())
                        {
                            s = FormHandler.ControlsGetText(bodyRow.Controls).Trim();
                        }
                        else
                        {
                            s = bodyRow.Text.Trim();
                        }
                        if (s == "&nbsp;")
                        {
                            s = string.Empty;
                        }
                        Phrase ph = new Phrase(HttpUtility.HtmlDecode(s), FontFactory.GetFont("Arial", ReportTextSize, iTextSharp.text.Font.NORMAL));
                        mainTable.AddCell(ph);
                    }
                    countCells++;
                }
            }

            // Tells the mainTable to complete the row even if any cell is left incomplete.
            mainTable.CompleteRow();
        }

        // Sets the gridview column names as table footers.
        foreach(TableCell footerCell in gvReport.FooterRow.Cells)
        {
            var text = footerCell.Text;            
            int countCells = 0;
            if (countCells < noOfColumns)
            {
                footerCell.Wrap = false;
                if (footerCell.HasControls() && string.IsNullOrWhiteSpace(text))
                {
                    text = ControlsGetText(footerCell.Controls);
                }
                if (text == "&nbsp;")
                {
                    text = string.Empty;
                }
                Phrase ph = new Phrase(HttpUtility.HtmlDecode(text), FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
                if (ph != null)
                {
                    PdfPCell rowFooter = new PdfPCell(ph);
                    rowFooter.Colspan = footerCell.ColumnSpan;
                    rowFooter.HorizontalAlignment = Element.ALIGN_CENTER;
                    mainTable.AddCell(rowFooter);
                    countCells++;
                }
            }
        }
        mainTable.CompleteRow();

        // Gets the instance of the document created and writes it to the output stream of the Response object.
        PdfWriter.GetInstance(document, HttpContext.Current.Response.OutputStream);


        //iTextSharp.text.Header



        //// Creates a footer for the PDF document.
        //HeaderFooter pdfFooter = new HeaderFooter(new Phrase(), true);
        //pdfFooter.Alignment = Element.ALIGN_CENTER;
        //pdfFooter.Border = iTextSharp.text.Rectangle.NO_BORDER;

        //// Sets the document footer to pdfFooter.
        //document.Footer = pdfFooter;


        // Opens the document.
        document.Open();
        // Adds the mainTable to the document.
        document.Add(mainTable);
        // Closes the document.
        document.Close();



        HttpContext.Current.Response.ContentType = "application/pdf";
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename= " + ReportName + ".pdf");
        HttpContext.Current.Response.End();
    }


    public static void ExportToPDFWithLogo(GridView gvReport, bool LandScape, string ReportName, int OnlyReadFirstXColumns, MerchantApp app)
    {
        int noOfColumns = 0;
        int noOfRows = 0;

        DataTable tbl = null;

        if (gvReport.AutoGenerateColumns)
        {
            tbl = gvReport.DataSource as DataTable; // Gets the DataSource of the GridView Control.
            noOfColumns = (OnlyReadFirstXColumns == -1) ? tbl.Columns.Count : OnlyReadFirstXColumns;
            noOfRows = tbl.Rows.Count;
        }
        else
        {
            noOfColumns = (OnlyReadFirstXColumns == -1) ? gvReport.Columns.Count : OnlyReadFirstXColumns;
            noOfRows = gvReport.Rows.Count;
        }

        float HeaderTextSize = 6;
        float ReportNameSize = 10;
        float ReportTextSize = 4;
        float ApplicationNameSize = 7;

        // Creates a PDF document
        Document document = null;
        if (LandScape == true)
        {
            // Sets the document to A4 size and rotates it so that the orientation of the page is Landscape.
            document = new Document(PageSize.A4.Rotate(), 0, 0, 15, 5);
        }
        else
        {
            document = new Document(PageSize.A4, 0, 0, 15, 5);
        }

        // Creates a PdfPTable with column count of the table equal to no of columns of the gridview or gridview datasource.
        iTextSharp.text.pdf.PdfPTable mainTable = new iTextSharp.text.pdf.PdfPTable(noOfColumns);

        // Sets the first 4 rows of the table as the header rows which will be repeated in all the pages.
        mainTable.HeaderRows = 4;

        // Creates a PdfPTable with 2 columns to hold the header in the exported PDF.
        iTextSharp.text.pdf.PdfPTable headerTable = new iTextSharp.text.pdf.PdfPTable(2);

        // Creates a phrase to hold the application name at the left hand side of the header.
        iTextSharp.text.Image phApplicationName = iTextSharp.text.Image.GetInstance(new Uri(System.Web.HttpContext.Current.Server.MapPath("~/images/PaysafeLogo.PNG")));
        phApplicationName.ScaleToFit(120, 40);

        // Creates a PdfPCell which accepts a phrase as a parameter.
        PdfPCell clApplicationName = new PdfPCell(phApplicationName);
        // Sets the border of the cell to zero.
        clApplicationName.Border = PdfPCell.NO_BORDER;
        // Sets the Horizontal Alignment of the PdfPCell to left.
        clApplicationName.HorizontalAlignment = Element.ALIGN_LEFT;

        // Creates a phrase to show the current date at the right hand side of the header.
        Phrase phDate = new Phrase("DATE: " + DateTime.Now.Date.ToString("MM/dd/yyyy"), FontFactory.GetFont("Arial", ApplicationNameSize, iTextSharp.text.Font.BOLD));

        // Creates a PdfPCell which accepts the date phrase as a parameter.
        PdfPCell clDate = new PdfPCell(phDate);
        // Sets the Horizontal Alignment of the PdfPCell to right.
        clDate.HorizontalAlignment = Element.ALIGN_RIGHT;
        // Sets the border of the cell to zero.
        clDate.Border = PdfPCell.NO_BORDER;

        // Adds the cell which holds the application name to the headerTable.
        headerTable.AddCell(clApplicationName);
        // Adds the cell which holds the date to the headerTable.
        headerTable.AddCell(clDate);
        // Sets the border of the headerTable to zero.
        headerTable.DefaultCell.Border = PdfPCell.NO_BORDER;

        // Creates a PdfPCell that accepts the headerTable as a parameter and then adds that cell to the main PdfPTable.
        PdfPCell cellHeader = new PdfPCell(headerTable);
        cellHeader.Border = PdfPCell.NO_BORDER;
        // Sets the column span of the header cell to noOfColumns.
        cellHeader.Colspan = noOfColumns;
        // Adds the above header cell to the table.
        mainTable.AddCell(cellHeader);


        // Creates a phrase which holds the file name.
        Phrase phHeader = new Phrase(ReportName, FontFactory.GetFont("Arial", ReportNameSize, iTextSharp.text.Font.BOLD));
        PdfPCell clHeader = new PdfPCell(phHeader);
        clHeader.Colspan = noOfColumns;
        clHeader.Border = PdfPCell.NO_BORDER;
        clHeader.HorizontalAlignment = Element.ALIGN_CENTER;
        mainTable.AddCell(clHeader);

        // Creates a phrase for a new line.
        Phrase phSpace = new Phrase("\n");
        PdfPCell clSpace = new PdfPCell(phSpace);
        clSpace.Border = PdfPCell.NO_BORDER;
        clSpace.Colspan = noOfColumns;
        mainTable.AddCell(clSpace);
        mainTable.AddCell(clSpace);

        if (app != null)
        {
            // Creates a phrase which holds the file name.
            Phrase phHeader1 = new Phrase();
            PdfPCell clHeader1 = new PdfPCell(phHeader1);

            Chunk chk = new Chunk("Merchant DBA: ", FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
            phHeader1.Add(chk);
            chk = new Chunk(app.BusinessDBAName, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.NORMAL));
            phHeader1.Add(chk);
            clHeader1 = new PdfPCell(phHeader1);
            clHeader1.Colspan = noOfColumns;
            clHeader1.Border = PdfPCell.NO_BORDER;
            clHeader1.HorizontalAlignment = Element.ALIGN_LEFT;
            mainTable.AddCell(clHeader1);

            // Creates a phrase which holds the file name.
            phHeader1 = new Phrase();
            clHeader1 = new PdfPCell(phHeader1);

            chk = new Chunk("MID: ", FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
            phHeader1.Add(chk);
            chk = new Chunk(app.SettlePlatformMid, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.NORMAL));
            phHeader1.Add(chk);
            clHeader1 = new PdfPCell(phHeader1);
            clHeader1.Colspan = noOfColumns;
            clHeader1.Border = PdfPCell.NO_BORDER;
            clHeader1.HorizontalAlignment = Element.ALIGN_LEFT;
            mainTable.AddCell(clHeader1);

            // Creates a phrase which holds the file name.
            phHeader1 = new Phrase();
            clHeader1 = new PdfPCell(phHeader1);
            string address = app.BusinessAddress + ", " + app.BusinessCity + ", " + app.BusinessState + ", " + app.BusinessZip;

            chk = new Chunk("Contact Address: ", FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
            phHeader1.Add(chk);
            chk = new Chunk(address.Trim(), FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.NORMAL));
            phHeader1.Add(chk);
            clHeader1 = new PdfPCell(phHeader1);
            clHeader1.Colspan = noOfColumns;
            clHeader1.Border = PdfPCell.NO_BORDER;
            clHeader1.HorizontalAlignment = Element.ALIGN_LEFT;
            mainTable.AddCell(clHeader1);


            if (app.ContactList != null && app.ContactList.Count > 0)
            {
                for (int i = 0; i < app.ContactList.Count; i++)
                {
                    if (app.ContactList[i].IsPrimary && app.ContactList[i].IsActive)
                    {

                        // Creates a phrase which holds the file name.
                        phHeader1 = new Phrase();
                        clHeader1 = new PdfPCell(phHeader1);
                        string phone = app.ContactList[i].GetFirstPhone() != null ? app.ContactList[i].GetFirstPhone().PhoneNumberFormatted : "";

                        chk = new Chunk("Contact Phone: ", FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
                        phHeader1.Add(chk);
                        chk = new Chunk(phone, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.NORMAL));
                        phHeader1.Add(chk);
                        clHeader1 = new PdfPCell(phHeader1);
                        clHeader1.Colspan = 6;
                        clHeader1.Border = PdfPCell.NO_BORDER;
                        clHeader1.HorizontalAlignment = Element.ALIGN_LEFT;
                        mainTable.AddCell(clHeader1);

                        mainTable.AddCell(clSpace);

                        break;
                    }
                }
            }

        }

        mainTable.AddCell(clSpace);

        //check if there is a double header for the gridview

        GridViewRow headerrow = ((GridViewRow)(gvReport.Controls[0].Controls[0]));

        if (headerrow.RowState == DataControlRowState.Insert && headerrow.RowType == DataControlRowType.Header)
        {
            for (int j = 0; j < headerrow.Cells.Count; j++)
            {
                Phrase ph1 = null; PdfPCell ppc = null;

                if (headerrow.Cells[j].Visible)
                {
                    ph1 = new Phrase(headerrow.Cells[j].Text, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));

                    ppc = new PdfPCell(ph1);
                    ppc.Colspan = headerrow.Cells[j].ColumnSpan;
                    ppc.HorizontalAlignment = Element.ALIGN_CENTER;

                }

                if (ph1 != null && ppc != null)
                    mainTable.AddCell(ppc);
            }

        }

        // Sets the gridview column names as table headers.
        for (int i = 0; i < noOfColumns; i++)
        {
            Phrase ph = null;

            if (gvReport.AutoGenerateColumns)
            {
                ph = new Phrase(tbl.Columns[i].ColumnName, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
            }
            else
            {
                if (gvReport.HeaderRow.Cells[i].Visible)
                {
                    ph = new Phrase(gvReport.Columns[i].HeaderText, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
                }
            }

            if (ph != null)
                mainTable.AddCell(ph);
        }

        // Reads the gridview rows and adds them to the mainTable
        for (int rowNo = 0; rowNo < noOfRows; rowNo++)
        {
            for (int columnNo = 0; columnNo < noOfColumns; columnNo++)
            {
                if (gvReport.HeaderRow.Cells[columnNo].Visible)
                {
                    if (gvReport.AutoGenerateColumns)
                    {
                        string s = gvReport.Rows[rowNo].Cells[columnNo].Text.Trim();
                        Phrase ph = new Phrase(s, FontFactory.GetFont("Arial", ReportTextSize, iTextSharp.text.Font.NORMAL));
                        mainTable.AddCell(ph);
                    }
                    else
                    {

                        if (gvReport.Columns[columnNo] is TemplateField)
                        {
                            string s = string.Empty;
                            foreach (Control ctrl in gvReport.Rows[rowNo].Cells[columnNo].Controls)
                            {
                                if (ctrl is LinkButton)
                                {
                                    LinkButton lc = (LinkButton)ctrl;
                                    s += lc.Text.Trim() + " ";
                                }
                                else if (ctrl is HyperLink)
                                {
                                    HyperLink hy = (HyperLink)ctrl;
                                    s += hy.Text.Trim() + " ";
                                }
                                else if (ctrl is Label)
                                {
                                    Label lb = (Label)ctrl;
                                    s += lb.Text.Trim() + " ";
                                }
                            }

                            Phrase ph = new Phrase(s, FontFactory.GetFont("Arial", ReportTextSize, iTextSharp.text.Font.NORMAL));
                            mainTable.AddCell(ph);
                        }
                        else if (gvReport.Columns[columnNo] is HyperLinkField)
                        {
                            string s = string.Empty;
                            foreach (Control ctrl in gvReport.Rows[rowNo].Cells[columnNo].Controls)
                            {
                                if (ctrl is HyperLink)
                                {
                                    HyperLink hy = (HyperLink)ctrl;
                                    s += hy.Text.Trim() + " ";
                                }
                            }

                            Phrase ph = new Phrase(s, FontFactory.GetFont("Arial", ReportTextSize, iTextSharp.text.Font.NORMAL));
                            mainTable.AddCell(ph);
                        }
                        else
                        {
                            string s = gvReport.Rows[rowNo].Cells[columnNo].Text.Trim();

                            if (s.ToLower() == "&nbsp;")
                                s = string.Empty;

                            Phrase ph = new Phrase(s, FontFactory.GetFont("Arial", ReportTextSize, iTextSharp.text.Font.NORMAL));
                            mainTable.AddCell(ph);
                        }
                    }
                }
            }

            // Tells the mainTable to complete the row even if any cell is left incomplete.
            mainTable.CompleteRow();
        }

        // Sets the gridview column names as table footers.
        for (int i = 0; i < noOfColumns; i++)
        {
            Phrase ph = null;

            if (gvReport.AutoGenerateColumns)
            {
                ph = new Phrase(tbl.Columns[i].ColumnName, FontFactory.GetFont("Arial", ReportTextSize, iTextSharp.text.Font.BOLD));
            }
            else
            {
                if (gvReport.HeaderRow.Cells[i].Visible)
                {
                    string s = gvReport.FooterRow.Cells[i].Text;

                    if (s.ToLower() == "&nbsp;")
                        s = string.Empty;

                    ph = new Phrase(s, FontFactory.GetFont("Arial", ReportTextSize, iTextSharp.text.Font.NORMAL));
                }
            }

            if (ph != null)
                mainTable.AddCell(ph);
        }

        // Gets the instance of the document created and writes it to the output stream of the Response object.
        PdfWriter.GetInstance(document, HttpContext.Current.Response.OutputStream);

        // Opens the document.
        document.Open();
        // Adds the mainTable to the document.
        document.Add(mainTable);

        // Closes the document.
        document.Close();

        HttpContext.Current.Response.ContentType = "application/pdf";
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename= " + ReportName + ".pdf");
        HttpContext.Current.Response.End();
    }

    public static void ExportToPDF(DataTable dataTable, bool LandScape, string ReportName, int OnlyReadFirstXColumns, string[] extraLines = null)
    {
        // Creates a PDF document
        Document document = null;
        if (LandScape == true)
        {
            // Sets the document to A4 size and rotates it so that the orientation of the page is Landscape.
            document = new Document(PageSize.A4.Rotate(), 0, 0, 15, 5);
        }
        else
        {
            document = new Document(PageSize.A4, 0, 0, 15, 5);
        }

        var mainTable = ExportDataTableToPDF(dataTable, LandScape, ReportName, OnlyReadFirstXColumns, extraLines);

        // Gets the instance of the document created and writes it to the output stream of the Response object.
        PdfWriter.GetInstance(document, HttpContext.Current.Response.OutputStream);

        // Opens the document.
        document.Open();
        // Adds the mainTable to the document.
        document.Add(mainTable);
        // Closes the document.
        document.Close();

        HttpContext.Current.Response.ContentType = "application/pdf";
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename= " + ReportName + ".pdf");
        HttpContext.Current.Response.End();
    }

    public static void ExportToPDF(DataTable[] dataTables, bool LandScape, string ReportName, string[] extraLines = null)
    {
        // Creates a PDF document
        Document document = null;
        if (LandScape == true)
        {
            // Sets the document to A4 size and rotates it so that the orientation of the page is Landscape.
            document = new Document(PageSize.A4.Rotate(), 0, 0, 15, 5);
        }
        else
        {
            document = new Document(PageSize.A4, 0, 0, 15, 5);
        }

        // Gets the instance of the document created and writes it to the output stream of the Response object.
        PdfWriter.GetInstance(document, HttpContext.Current.Response.OutputStream);

        // Opens the document.
        document.Open();
        // Adds the mainTable to the document.
        foreach (var dt in dataTables)
        {
            PdfPTable table = ExportDataTableToPDF(dt, LandScape, ReportName, -1, extraLines);
            document.Add(table);
            document.NewPage();
        }
        // Closes the document.
        document.Close();

        HttpContext.Current.Response.ContentType = "application/pdf";
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename= " + ReportName + ".pdf");
        HttpContext.Current.Response.End();
    }

    public static PdfPTable ExportDataTableToPDF(DataTable dataTable, bool LandScape, string ReportName, int OnlyReadFirstXColumns, string[] extraLines = null)
    {
        int noOfColumns = 0;
        int noOfRows = 0;

        noOfColumns = (OnlyReadFirstXColumns == -1) ? dataTable.Columns.Count : OnlyReadFirstXColumns;
        noOfRows = dataTable.Rows.Count;

        float HeaderTextSize = 8;
        float ReportNameSize = 10;
        float ReportTextSize = 8;
        float ApplicationNameSize = 7;

        // Creates a PdfPTable with column count of the table equal to no of columns of the gridview or gridview datasource.
        iTextSharp.text.pdf.PdfPTable mainTable = new iTextSharp.text.pdf.PdfPTable(noOfColumns);

        // Sets the first 4 rows of the table as the header rows which will be repeated in all the pages.
        mainTable.HeaderRows = 4;

        // Creates a PdfPTable with 2 columns to hold the header in the exported PDF.
        iTextSharp.text.pdf.PdfPTable headerTable = new iTextSharp.text.pdf.PdfPTable(2);

        // Creates a phrase to hold the application name at the left hand side of the header.
        //Updated by Amit for PXP-4644
        Phrase phApplicationName = new Phrase(ReportName, FontFactory.GetFont("Arial", ApplicationNameSize, iTextSharp.text.Font.NORMAL));
        //iTextSharp.text.Image phApplicationName = iTextSharp.text.Image.GetInstance(new Uri("http://localhost:65061/images/logo.jpg"));

        // Creates a PdfPCell which accepts a phrase as a parameter.
        PdfPCell clApplicationName = new PdfPCell(phApplicationName);
        // Sets the border of the cell to zero.
        clApplicationName.Border = PdfPCell.NO_BORDER;
        // Sets the Horizontal Alignment of the PdfPCell to left.
        clApplicationName.HorizontalAlignment = Element.ALIGN_LEFT;

        // Creates a phrase to show the current date at the right hand side of the header.
        Phrase phDate = new Phrase(DateTime.Now.Date.ToString("MM/dd/yyyy"), FontFactory.GetFont("Arial", ApplicationNameSize, iTextSharp.text.Font.NORMAL));

        // Creates a PdfPCell which accepts the date phrase as a parameter.
        PdfPCell clDate = new PdfPCell(phDate);
        // Sets the Horizontal Alignment of the PdfPCell to right.
        clDate.HorizontalAlignment = Element.ALIGN_RIGHT;
        // Sets the border of the cell to zero.
        clDate.Border = PdfPCell.NO_BORDER;

        // Adds the cell which holds the application name to the headerTable.
        headerTable.AddCell(clApplicationName);
        // Adds the cell which holds the date to the headerTable.
        headerTable.AddCell(clDate);
        // Sets the border of the headerTable to zero.
        headerTable.DefaultCell.Border = PdfPCell.NO_BORDER;

        // Creates a PdfPCell that accepts the headerTable as a parameter and then adds that cell to the main PdfPTable.
        PdfPCell cellHeader = new PdfPCell(headerTable);
        cellHeader.Border = PdfPCell.NO_BORDER;
        // Sets the column span of the header cell to noOfColumns.
        cellHeader.Colspan = noOfColumns;
        // Adds the above header cell to the table.
        mainTable.AddCell(cellHeader);


        // Creates a phrase which holds the file name.
        Phrase phHeader = new Phrase(ReportName, FontFactory.GetFont("Arial", ReportNameSize, iTextSharp.text.Font.BOLD));
        PdfPCell clHeader = new PdfPCell(phHeader);
        clHeader.Colspan = noOfColumns;
        clHeader.Border = PdfPCell.NO_BORDER;
        clHeader.HorizontalAlignment = Element.ALIGN_CENTER;
        mainTable.AddCell(clHeader);

        // Creates a phrase for a new line.
        Phrase phSpace = new Phrase("\n");
        PdfPCell clSpace = new PdfPCell(phSpace);
        clSpace.Border = PdfPCell.NO_BORDER;
        clSpace.Colspan = noOfColumns;
        mainTable.AddCell(clSpace);

        // Sets the gridview column names as table headers.
        for (int i = 0; i < noOfColumns; i++)
        {
            Phrase ph = null;

            ph = new Phrase(dataTable.Columns[i].ColumnName, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));

            if (ph != null)
                mainTable.AddCell(ph);
        }

        // Reads the gridview rows and adds them to the mainTable
        for (int rowNo = 0; rowNo < noOfRows; rowNo++)
        {
            for (int columnNo = 0; columnNo < noOfColumns; columnNo++)
            {
                string s = dataTable.Rows[rowNo][columnNo].ToString().Trim();
                Phrase ph = new Phrase(s, FontFactory.GetFont("Arial", ReportTextSize, iTextSharp.text.Font.NORMAL));
                mainTable.AddCell(ph);
            }

            // Tells the mainTable to complete the row even if any cell is left incomplete.
            mainTable.CompleteRow();
        }

        // Sets the gridview column names as table footers.
        //for (int i = 0; i < noOfColumns; i++)
        //{
        //    Phrase ph = null;
        //    string s = dataTable.Rows[][i].ToString().Trim();
        //    ph = new Phrase(s, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.NORMAL));

        //    if (ph != null)
        //        mainTable.AddCell(ph);
        //}

        if (extraLines != null && extraLines.Length > 0)
        {
            phSpace = new Phrase("\n");
            clSpace = new PdfPCell(phSpace);
            clSpace.Border = PdfPCell.NO_BORDER;
            clSpace.Colspan = noOfColumns;
            mainTable.AddCell(clSpace);
            mainTable.CompleteRow();

            foreach (var line in extraLines)
            {
                Phrase phExtra = new Phrase(line, FontFactory.GetFont("Arial", ReportNameSize, iTextSharp.text.Font.NORMAL));
                PdfPCell clExtra = new PdfPCell(phExtra);
                clExtra.Colspan = noOfColumns;
                clExtra.Border = PdfPCell.NO_BORDER;
                clExtra.HorizontalAlignment = Element.ALIGN_LEFT;
                mainTable.AddCell(clExtra);
                mainTable.CompleteRow();
            }
        }

        return mainTable;
    }

    public static void HideOrDisablePrivateLabelControlInsight(Page page)
    {
        ContentPlaceHolder myPlaceHolder = (ContentPlaceHolder)page.Master.FindControl("ContentPlaceHolder1");
        UserControl uch = (UserControl)page.Master.FindControl("TopMenu1");
        UserControl uchside = (UserControl)page.Master.FindControl("SideMenu1");
        UserControl uchside2 = (UserControl)page.Master.FindControl("SideMenu2");
        UserControl uchMasterheader = (UserControl)page.Master.FindControl("Masterheader1");

        var list = UserSessions.CurrentPrivateLabel.PL_LinkControl.FindAll(p => p.PLPortalUID == UserSessions.PortalUID.Trim());

        foreach (var c in list)
        {
            if (UserSessions.PortalUID.Trim().ToUpper() == c.PLPortalUID.Trim().ToUpper() && c.PLStatus.Trim() == "H")
            {
                if (page.Master != null)
                {
                    var ctrl = page.Master.FindControl(c.PLLinkName.ToString());
                    if (ctrl != null)
                        ctrl.Visible = false;
                }

                if (myPlaceHolder != null)
                {
                    var pageCtrl = myPlaceHolder.FindControl(c.PLLinkName.ToString());

                    if (pageCtrl != null)
                        pageCtrl.Visible = false;
                }

                if (uch != null)
                {
                    HyperLink userCtrl = (HyperLink)uch.FindControl(c.PLLinkName.ToString());
                    if (userCtrl != null)
                        userCtrl.Visible = false;
                }

                if (uchside != null)
                {
                    var uchsideCtrl = uchside.FindControl(c.PLLinkName.ToString());
                    if (uchsideCtrl != null)
                        uchsideCtrl.Visible = false;
                }
                if (uchMasterheader != null)
                {
                    var uchuchMasterCtrl = uchMasterheader.FindControl(c.PLLinkName.ToString());
                    if (uchuchMasterCtrl != null)
                        uchuchMasterCtrl.Visible = false;
                }

                if (uchside2 != null)
                {
                    var uchsideCtrl21 = uchside2.FindControl(c.PLLinkName.ToString());
                    if (uchsideCtrl21 != null)
                        uchsideCtrl21.Visible = false;
                }

            }

            if (UserSessions.PortalUID.Trim().ToUpper() == c.PLPortalUID.Trim().ToUpper() && c.PLStatus.Trim() == "D")
            {
                if (page.Master != null)
                {
                    var ctrl = page.Master.FindControl(c.PLLinkName.ToString());
                    if (ctrl != null)
                    {
                        if (ctrl is HtmlControl)
                            ((HtmlControl)ctrl).Disabled = true;
                        else
                            ((WebControl)ctrl).Enabled = false;
                    }
                }

                if (myPlaceHolder != null)
                {
                    var pagectrl = myPlaceHolder.FindControl(c.PLLinkName.ToString());
                    if (pagectrl != null)
                    {
                        if (pagectrl is HtmlControl)
                            ((HtmlControl)pagectrl).Disabled = true;
                        else
                            ((WebControl)pagectrl).Enabled = false;
                    }
                }

                System.Web.UI.WebControls.ListItem ctrlach=null;
                System.Web.UI.WebControls.ListItem ctrlMerchant = null;
                if (uchside != null)
                {
                    BulletedList uchsideCtrlACH = (BulletedList)uchside.FindControl("blReports");
                    if (uchsideCtrlACH != null)
                        ctrlach = uchsideCtrlACH.Items.FindByText(c.PLLinkName.ToString().Trim());
                    if (ctrlach != null)
                        ctrlach.Enabled = false;

                    BulletedList uchsideCtrlMerchant = (BulletedList)uchside.FindControl("blServices");
                    if (uchsideCtrlMerchant != null)
                        ctrlMerchant = uchsideCtrlMerchant.Items.FindByText(c.PLLinkName.ToString().Trim());
                    if (ctrlMerchant != null)
                        ctrlMerchant.Enabled = false;
                }

            }
        }
    }

    public static string ControlsGetText(ControlCollection controls)
    {
        string s = string.Empty;
        foreach (Control current in controls)
        {
            if (current is LinkButton)
            {
                s = (current as LinkButton).Text;
                break;
            }
            else if (current is ImageButton)
            {
                s = (current as ImageButton).AlternateText;
                break;
            }
            else if (current is HyperLink)
            {
                s = (current as HyperLink).Text;
                break;
            }
            else if (current is Label)
            {
                s = (current as Label).Text;
                break;
            }
            else if (current is DropDownList)
            {
                s = (current as DropDownList).SelectedItem.Text;
                break;
            }
            else if (current is CheckBox)
            {
                s = ((current as CheckBox).Checked ? "True" : "False");
                break;
            }
            else if (current is DataControlFieldHeaderCell)
            {
                s = (current as DataControlFieldHeaderCell).Text;
                break;
            }
            else if (current is DataControlFieldCell)
            {
                s = (current as DataControlFieldCell).Text.Replace("&nbsp;", "");
                break;
            }
        }
        return s;
    }

    public static Color ControlsGetForeColor(ControlCollection controls)
    {
        Color s = Color.Empty;
        foreach (Control current in controls)
        {
            if (current is LinkButton)
            {
                s = (current as LinkButton).ForeColor;
                break;
            }
            else if (current is ImageButton)
            {
                s = (current as ImageButton).ForeColor;
                break;
            }
            else if (current is HyperLink)
            {
                s = (current as HyperLink).ForeColor;
                break;
            }
            else if (current is Label)
            {
                s = (current as Label).ForeColor;
                break;
            }
            else if (current is DropDownList)
            {
                s = (current as DropDownList).ForeColor;
                break;
            }
            else if (current is CheckBox)
            {
                s = (current as CheckBox).ForeColor;
                break;
            }
            else if (current is DataControlFieldHeaderCell)
            {
                s = (current as DataControlFieldHeaderCell).ForeColor;
                break;
            }
            else if (current is DataControlFieldCell)
            {
                s = (current as DataControlFieldCell).ForeColor;
                break;
            }
        }
        return s;
    }
    #endregion

}
