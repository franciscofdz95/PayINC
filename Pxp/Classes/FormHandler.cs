using System;
using System.Data;
using System.Drawing;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Collections;
using System.IO;

using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.pdf;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;
using System.Reflection;


/// <summary>
/// Summary description for FormHandler
/// </summary>
/// 
public class FormHandler
{
    public static void RedirectNoAccess()
    {
        HttpContext.Current.Response.Redirect("~/frmErrorNoAccess.aspx");
    }

    public static void InvoiceSystemSubscriber()
    {
        if (!UserSessions.CurrentMerchant.InvoiceSystemOn)
            HttpContext.Current.Response.Redirect("~/frmErrorNoAccess.aspx");
    }

    public static void FraudXPSubscriber()
    {
        if (!UserSessions.CurrentMerchant.FraudXPOn)
            HttpContext.Current.Response.Redirect("~/FormProfile/frmFraudXPFees.aspx");
    }

    public static void SetCurrentMerchant(string merchantappuid)
    {
        MerchantFacade facade = new MerchantFacade();

        MerchantApp app = facade.GetMerchantApp(merchantappuid);
        UserSessions.CurrentMerchant = app;

        if (UserSessions.CurrentMerchant.AchID != 0)
            UserSessions.CurrentAchMerchant = DataAccess.DataAchMerchantDao.GetAchMerchant(Convert.ToInt32(UserSessions.CurrentMerchant.ID));


        //if (UserSessions.CurrentMerchant == null)
        //{
        //    MerchantApp app = facade.GetMerchantApp(merchantappuid);
        //    UserSessions.CurrentMerchant = app;

        //    if (UserSessions.CurrentMerchant.AchID != 0)
        //        UserSessions.CurrentAchMerchant = DataAccess.DataAchMerchantDao.GetAchMerchant(Convert.ToInt32(UserSessions.CurrentMerchant.ID));

        //}
        //else if (UserSessions.CurrentMerchant.MerchantAppUID.ToUpper() != merchantappuid.ToUpper())
        //{
        //    MerchantApp app = facade.GetMerchantApp(merchantappuid);
        //    UserSessions.CurrentMerchant = app;

        //    if (UserSessions.CurrentMerchant.AchID != 0)
        //        UserSessions.CurrentAchMerchant = DataAccess.DataAchMerchantDao.GetAchMerchant(Convert.ToInt32(UserSessions.CurrentMerchant.ID));

        //}
    }

    public static bool CheckUserAccess(string hostIP)
    {
        bool allow = false;

        if (UserSessions.CurrentUser.IsInternal)
        {
            UserFacade facade = new UserFacade();

            if (facade.IPAddressHasAccess(hostIP))
                allow = true;
            else
                CommonUtility.Email.SendEmail("PaymentXP IP Access Denied", hostIP, Constants.GLOBAL_EMAIL_FROM_ADDRESS, Constants.DEVELOPERS_EMAIL);
        }

        if (UserSessions.CurrentUser.IsAgent || UserSessions.CurrentUser.IsCorporateAccount)
            allow = true;

        return allow;
    }

    public static void Export2Excel(string filename, GridView grd)
    {
        GridViewExportUtil.Export(filename, grd);
    }

    public static void Export2ExcelV2(string filename, GridView grd)
    {
        GridViewExportUtil.ExportV2(filename, grd);
    }

    public static void Export2CSV(string filename, GridView grd)
    {
        Export2CSV(filename, grd, 0, grd.Columns.Count);
    }

    public static void Export2CSV(string filename, GridView grd, int start_ind, int end_ind)
    {
        GridViewExportUtil.ExportText(filename, grd, ',', '"', start_ind, end_ind);
    }

    public static void Export2Tab(string filename, GridView grd)
    {
        Export2Tab(filename, grd, 0, grd.Columns.Count);
    }

    public static void Export2Tab(string filename, GridView grd, int start_ind, int end_ind)
    {
        GridViewExportUtil.ExportText(filename, grd, '\t', '\0', start_ind, end_ind);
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
            noOfColumns = ( OnlyReadFirstXColumns == -1 ) ? tbl.Columns.Count : OnlyReadFirstXColumns;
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

        // Creates a PdfPTable with column count of the table equal to no of columns of the gridview or gridview datasource.
        iTextSharp.text.pdf.PdfPTable mainTable = new iTextSharp.text.pdf.PdfPTable(noOfColumns);

        // Sets the first 4 rows of the table as the header rows which will be repeated in all the pages.
        mainTable.HeaderRows = 4;

        // Creates a PdfPTable with 2 columns to hold the header in the exported PDF.
        iTextSharp.text.pdf.PdfPTable headerTable = new iTextSharp.text.pdf.PdfPTable(2);

        // Creates a phrase to hold the application name at the left hand side of the header.
        Phrase phApplicationName = new Phrase(ReportName, FontFactory.GetFont("Arial", ApplicationNameSize, iTextSharp.text.Font.NORMAL));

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
                ph = new Phrase(tbl.Columns[i].ColumnName, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.BOLD));
            }
            else
            {
                if (gvReport.HeaderRow.Cells[i].Visible)
                {
                    string s = gvReport.FooterRow.Cells[i].Text;

                    if (s.ToLower() == "&nbsp;")
                        s = string.Empty;

                    ph = new Phrase(s, FontFactory.GetFont("Arial", HeaderTextSize, iTextSharp.text.Font.NORMAL));
                }
            }

            if (ph != null)
                mainTable.AddCell(ph);
        }

        // Gets the instance of the document created and writes it to the output stream of the Response object.
        PdfWriter.GetInstance(document, HttpContext.Current.Response.OutputStream);

        // Creates a footer for the PDF document.
        HeaderFooter pdfFooter = new HeaderFooter(new Phrase(), true);
        pdfFooter.Alignment = Element.ALIGN_CENTER;
        pdfFooter.Border = iTextSharp.text.Rectangle.NO_BORDER;

        // Sets the document footer to pdfFooter.
        document.Footer = pdfFooter;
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

    public static string GetWelcomeEmailPassword(string Portal, string Password)
    {
        StringBuilder sb = new StringBuilder();
        //Remove meritus related email for PXP-7378 by Anuj kumar
        sb.Append("<span style='font-size:14.5pt;font-family:Verdana;color:gray;letter-spacing:-.75pt'>Paysafe Payment Solutions</span><br>");
        sb.Append("<p><span style='font-size:10.0pt;font-family:Verdana;'>Thank you for choosing Paysafe Payment Solutions.</span></p>");
        sb.Append("<p><span style='font-size:10.0pt;font-family:Verdana;'><b>Login Information:</b><br>You can access the " + Portal + " by using the following information..</span></p>");
        sb.Append("<p>");
        sb.Append("<span style='font-size:9.0pt;font-family:Verdana;color:#CE3201;font-weight:bold'>Password: </span>" + Password + "</p>");
        sb.Append("<p><span style='font-size:10.0pt;font-family:Verdana;'>As always, customer service is our number one priority. Please let us know if we can be of assistance. If you have any questions or comments, please contact us directly at <a href='Irvine.info@paysafe.com'>Irvine.info@paysafe.com</a>, or call us at 1-888-851-7558.</span></p>");
        sb.Append("<br>");
        sb.Append("<br>");

        return sb.ToString();
    }

    public static void DisplayError(Label lbl, Exception exc)
    {
        lbl.Text = "Error: " + exc.Message + "\n";
        lbl.Text += "StackTrace: " + exc.StackTrace;
    }

    public static void OpenPage2(string page)
    {
        string url = string.Empty;
        switch (page)
        {
            case "Desktop":
                url = "~/FormHome/frmDesktop.aspx";
                break;
        }
    }

    public static void OpenPage(string page)
    {
        switch (page)
        {
            //Post ACH
            case "Post ACH":
                HttpContext.Current.Response.Redirect("~/FormTransaction/frmAchPost.aspx");
                break;

            case "Post Recurring ACH":
                HttpContext.Current.Response.Redirect("~/FormTransaction/frmAchRecurringPost.aspx");
                break;

            case "Recurring Calender":
                HttpContext.Current.Response.Redirect("~/FormTransaction/frmRecurringCalendar.aspx");
                break;


            //Ach Presets
            case "Process Presets":
                HttpContext.Current.Response.Redirect("~/FormAchPresets/frmProcessPresets.aspx");
                break;

            case "Manage Presets":
                HttpContext.Current.Response.Redirect("~/FormAchPresets/frmManagePresets.aspx");
                break;

            case "Preset History":
                HttpContext.Current.Response.Redirect("~/FormAchPresets/frmPresetHistory.aspx");
                break;


            //Report
            case "Return List":
                HttpContext.Current.Response.Redirect("frmReturnList.aspx");
                break;

            case "Transaction Detail":
                HttpContext.Current.Response.Redirect("frmTransactionDetail.aspx");
                break;

            case "ACH Statement":
                HttpContext.Current.Response.Redirect("frmStatement.aspx");
                break;

            case "Batch Summary":
                HttpContext.Current.Response.Redirect("frmBatchSummary.aspx");
                break;

            case "Recurring Detail":
                HttpContext.Current.Response.Redirect("frmRecurringDetail.aspx");
                break;

            case "Decline Recycler Summary":
                HttpContext.Current.Response.Redirect("frmDeclineRecyclerSummary.aspx");
                break;


            //News
            case "News":
                HttpContext.Current.Response.Redirect("~/FormHome/frmNews.aspx");
                break;

            case "Media Relations":
                HttpContext.Current.Response.Redirect("~/FormNews/frmMediaRelations.aspx");
                break;

            case "Events":
                HttpContext.Current.Response.Redirect("~/FormNews/frmEvents.aspx");
                break;


            //About
            case "About":
                HttpContext.Current.Response.Redirect("~/FormAbout/frmAboutUs.aspx");
                break;

            case "Careers":
                HttpContext.Current.Response.Redirect("~/FormAbout/frmCareers.aspx");
                break;

            case "Contact Us":
                HttpContext.Current.Response.Redirect("~/FormAbout/frmContactUs.aspx");
                break;
        }
    }

    public static void ExecuteJavascript(ClientScriptManager client, string javascript)
    {
        string script;
        script = "<script type='text/javascript'>";
        script += javascript;
        script += "</script>";

        client.RegisterStartupScript(client.GetType(), "ExecuteJavascript", script);
    }

    public static void DisplayMessage(ClientScriptManager client, string message)
    {
        string script;
        script = "<script type='text/javascript'>";
        script += "alert('" + message + "');";
        script += "</script>";

        client.RegisterStartupScript(client.GetType(), "DisplayMessage", script);
    }

    public static void ClearAllControls(Control container)
    {
        foreach (Control control in container.Controls)
        {
            if (control != null)
            {
                if (control is BulletedList) //moved this to top b/c it inherits from ListControl //sabbushi
                {
                    BulletedList listControl = (BulletedList)control;
                    listControl.Items.Clear();
                }
                else if (control is BulletedList)
                {
                    BulletedList listControl = (BulletedList)control;
                    listControl.Items.Clear();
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
                if (control.HasControls())
                {
                    ClearAllControls(control);
                }
            }
        }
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

                    if (EditMode)
                    {
                        txt.BackColor = System.Drawing.Color.Transparent;
                    }
                    else
                    {
                        txt.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Control);
                    }

                }
                else if (control is CheckBox)
                {
                    CheckBox chk = (CheckBox)control;
                    chk.Enabled = EditMode;
                }

                if (control.HasControls())
                {
                    SetControlEditMode(control, EditMode);
                }
            }
        }
    }

    //This method is specefically to disable the Checkboxes on the Required Columns of all the three grid views.
    public static void DisableRequiredControlsDemo(Control container, bool EditMode)
    {
        foreach (Control control in container.Controls)
        {
            if (control != null)
            {

                if (control is Button)
                {
                        Button btn = (Button)control;
                        btn.Enabled = EditMode;
                        btn.CssClass = (btn.Enabled) ? "button" : "buttondisabled";
                }

                else if (control.HasControls())
                {
                    DisableRequiredControlsDemo(control, EditMode);
                }
            }
        }
    }
        

    public static void SetSecurity(Page page)
    {
        //string strPage = page.ToString();
        //while (strPage.IndexOf("_") > 0)
        //    strPage = strPage.Substring(strPage.IndexOf("_") + 1).Replace("_aspx", "").ToUpper();

        User user = UserSessions.CurrentUser;

        if (user == null)
            return;

        UserForm frm = null;

        string strPage = Path.GetFileName(HttpContext.Current.Request.Path).Replace(".aspx", "").ToUpper();

        if (user.UserForms.TryGetValue(strPage, out frm))
        {
            if (frm.HasAccess)
            {
                if (frm.ControlObjects == null)
                    DataAccess.DataUserDao.GetUserObjectPermissions(frm, user, UserSessions.PortalUID);

                foreach (ControlObject obj in frm.ControlObjects)
                {
                    try
                    {
                        LoopingControls(page, obj);
                    }
                    catch { }
                }
            }
            else
            {
                HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
            }
        }
        else
        {
            HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
        }

    }

    public static void SetSecurity(MasterPage page)
    {
        string strPage = "MASTER";//page.ToString();

        //while (strPage.IndexOf("_") > 0)
        //    strPage = strPage.Substring(strPage.IndexOf("_") + 1).Replace("_aspx", "").ToUpper();

        User user = UserSessions.CurrentUser;

        if (user == null)
            return;

        UserForm frm = null;

        if (user.UserForms.TryGetValue(strPage, out frm))
        {
            if (!frm.HasAccess)
                HttpContext.Current.Response.Redirect("~/frmErrorNoAccess.aspx");

            if (frm.ControlObjects == null)
                DataAccess.DataUserDao.GetUserObjectPermissions(frm, user, UserSessions.PortalUID);

            if (frm.HasAccess)
            {
                foreach (ControlObject obj in frm.ControlObjects)
                {
                    LoopingControls(page, obj);
                }
            }

        }
        else
        {
            HttpContext.Current.Response.Redirect("~/frmNoAccess.aspx");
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

    public static void LoopingControls2(Control Ctrls, UserForm frm)
    {
        foreach (ControlObject obj in frm.ControlObjects)
        {
            Control Ctrl = FormHandler.FindFormControl(Ctrls, obj.ID);

            if (Ctrl != null)
            {
                if (Ctrl.GetType().Equals(typeof(TextBox)))
                {

                }
                else if (Ctrl.GetType().Equals(typeof(Label)))
                {
                    Label lbl = (Label)Ctrl;
                    lbl.Enabled = obj.IsEnabled;
                    lbl.Visible = obj.IsVisible;

                }
                else if (Ctrl.GetType().Equals(typeof(DropDownList)))
                {
                    DropDownList cbo = (DropDownList)Ctrl;
                    cbo.Enabled = obj.IsEnabled;
                    cbo.Visible = obj.IsVisible;

                }
            }

            if (Ctrl.HasControls())
                LoopingControls(Ctrl, obj);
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
                else if (Ctrl.GetType().Equals(typeof(HyperLink)) && obj.Type == "HyperLink")
                {
                    HyperLink lnk = (HyperLink)Ctrl;
                    lnk.Enabled = obj.IsEnabled;
                    lnk.Visible = obj.IsVisible;

                    if (!obj.IsEnabled)
                        lnk.CssClass = "disabledText";
                }
                else if (Ctrl.GetType().Equals(typeof(DropDownList)) && obj.Type == "DropDownList")
                {
                    DropDownList cbo = (DropDownList)Ctrl;
                    cbo.Enabled = obj.IsEnabled;
                    cbo.Visible = obj.IsVisible;

                }
            }

            if (Ctrl.HasControls())
                LoopingControls(Ctrl, obj);
        }
    }

    public static bool SendEmail(string strSubject, string strBody, string strBodyHTML, string strFrom, string strTo, string strCC, string strBCC, Hashtable attachments, string MerchantAppUID)
    {
        return MerchantFacade.SendEmail(strSubject, strBody, strBodyHTML, strFrom, strTo, strCC, strBCC, attachments, MerchantAppUID, UserSessions.CurrentUser.UserName);
    }

    public static bool getPageAccess(string page)
    {
        User user = UserSessions.CurrentUser;

        if (user == null)
            return false;

        UserForm frm = null;

        string strPage = Path.GetFileName(page).Replace(".aspx", "").ToUpper();

        if (user.UserForms.TryGetValue(strPage, out frm))
            return frm.HasAccess;
        else
            return false;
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
            data.InsertChangeLog(DBA, UserSessions.CurrentUser.UserName, uid, id, type.Name, sb.ToString(), Constants.PORTAL_PAYMENTXP);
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
            data.InsertChangeLog(DBA, UserSessions.CurrentUser.UserName, uid, CommonUtility.Util.if_i(id, 0).ToString(), type.Name, notes, Constants.PORTAL_PAYMENTXP);
        }
    }

}
