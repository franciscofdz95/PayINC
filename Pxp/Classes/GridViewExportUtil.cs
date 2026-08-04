using System;
using System.Data;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using OfficeOpenXml;


/// <summary>
/// 
/// </summary>
public class GridViewExportUtil
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileName"></param>
    /// <param name="gv"></param>
    /// 
    public static void ExportText(string fileName, GridView gv, char delimiter, char textqualifier, int start_ind, int end_ind)
    {
        //string style = @"<style> .text { mso-number-format:\@; } </script> ";


        StringBuilder sb = new StringBuilder();
        string output = "";

        using (StringWriter sw = new StringWriter())
        {
            using (HtmlTextWriter htw = new HtmlTextWriter(sw))
            {

                //  add the header row to the table
                if (gv.HeaderRow != null)
                {
                    sb.Append(GridViewExportUtil.PrepareControlForExportText(gv.HeaderRow, delimiter, textqualifier, 0, start_ind, end_ind));
                    sb.Append(Environment.NewLine);
                }

                //  add each of the data rows to the table
                foreach (GridViewRow row in gv.Rows)
                {
                    sb.Append(GridViewExportUtil.PrepareControlForExportText(row, delimiter, textqualifier, 0, start_ind, end_ind));
                    sb.Append(Environment.NewLine);
                }

                //  add the footer row to the table
                //if (gv.FooterRow != null)
                //{
                //    sb.Append(GridViewExportUtil.PrepareControlForExportText(gv.FooterRow, delimiter, textqualifier) + "\n");
                //}



                output = sb.ToString();

            }
        }

        if (output != "")
        {

            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}", fileName));
            HttpContext.Current.Response.AddHeader("Content-Length", output.Length.ToString());
            HttpContext.Current.Response.ContentType = "text/plain";
            HttpContext.Current.Response.Write(output);
            HttpContext.Current.Response.End();
        }


    }

    private static string PrepareControlForExportText(Control control, char delimiter, char textqualifier, int level)
    {

        return PrepareControlForExportText(control, delimiter, textqualifier, level, 0, control.Controls.Count);
    }

    private static string PrepareControlForExportText(Control control, char delimiter, char textqualifier, int level, int start_ind, int end_ind)
    {
        ++level;

        int virt_start_ind = 0;
        int virt_end_ind = 0;

        if (level == 1)
        {
            virt_start_ind = start_ind;
            virt_end_ind = end_ind;
        }
        else
        {
            virt_start_ind = 0;
            virt_end_ind = control.Controls.Count;
        }



        StringBuilder sb = new StringBuilder();

        string s = string.Empty;

        for (int i = virt_start_ind; i < virt_end_ind; i++)
        {
            s = String.Empty;

            Control current = control.Controls[i];
            if (current is LinkButton)
            {
                s = (current as LinkButton).Text;
            }
            else if (current is ImageButton)
            {
                s = (current as ImageButton).AlternateText;
            }
            else if (current is HyperLink)
            {
                s = (current as HyperLink).Text;
            }
            else if (current is Label)
            {
                s = (current as Label).Text;
            }
            else if (current is DropDownList)
            {
                s = (current as DropDownList).SelectedItem.Text;
            }
            else if (current is CheckBox)
            {
                s = ((current as CheckBox).Checked ? "True" : "False");
            }
            else if (current is DataControlFieldHeaderCell)
            {
                s = (current as DataControlFieldHeaderCell).Text;
            }
            else if (current is DataControlFieldCell)
            {
                s = (current as DataControlFieldCell).Text.Replace("&nbsp;", "");
            }


            if (current.HasControls())
            {
                s = GridViewExportUtil.PrepareControlForExportText(current, delimiter, textqualifier, level) + " ";
            }

            if (textqualifier != '\0' && level != 2)
            {
                sb.Append(textqualifier);
            }

            //if (textqualifier != '\0' && s.Contains(textqualifier.ToString()))
            //{
            //    s = s.Replace(textqualifier.ToString(), @"\" + textqualifier.ToString());
            //}


            sb.Append(s);


            if (textqualifier != '\0' && level != 2)
            {
                sb.Append(textqualifier);
            }

            if (i != (virt_end_ind - 1) && level != 2)
            {
                sb.Append(delimiter);
            }

        }

        return sb.ToString();
    }

    public static void Export(string fileName, GridView gv)
    {
        string style = @"<style> .text { mso-number-format:\@; } </style> ";

        string output = "";

        using (StringWriter sw = new StringWriter())
        {
            using (HtmlTextWriter htw = new HtmlTextWriter(sw))
            {
                //  Create a table to contain the grid
                Table table = new Table();

                //  include the gridline settings
                table.GridLines = gv.GridLines;

                //  add the header row to the table
                if (gv.HeaderRow != null)
                {
                    if (gv.Controls[0].HasControls())
                    {
                        GridViewExportUtil.PrepareControlForExport(((GridViewRow)gv.Controls[0].Controls[0]));
                        ((GridViewRow)gv.Controls[0].Controls[0]).Attributes.Add("style", "border: none;");
                        table.Rows.Add(((GridViewRow)gv.Controls[0].Controls[0]));
                    }

                    GridViewExportUtil.PrepareControlForExport(gv.HeaderRow);
                    table.Rows.Add(gv.HeaderRow);
                }

                //  add each of the data rows to the table
                foreach (GridViewRow row in gv.Rows)
                {
                    GridViewExportUtil.PrepareControlForExport(row);
                    //Code changes done for PXP-16085 by koshlendra
                    for (int col = 0; col < row.Cells.Count; col++)
                    {                       
                        row.Cells[col].Attributes.Add("class", "text");                      
                    }
                    //Code changes done for PXP-16085 by koshlendra
                    table.Rows.Add(row);
                }

                //  add the footer row to the table
                if (gv.FooterRow != null)
                {
                    GridViewExportUtil.PrepareControlForExport(gv.FooterRow);
                    table.Rows.Add(gv.FooterRow);
                }

                //suppress hidden columns
                for (int i = 0; i < gv.Columns.Count; i++)
                {
                    if (!gv.Columns[i].Visible)
                    {
                        foreach (TableRow row in table.Rows)
                        {
                            row.Cells[i].Visible = false;
                        }
                    }
                }

                //  render the table into the htmlwriter

                table.RenderControl(htw);

                //  render the htmlwriter into the response

                output = sw.ToString();

            }
        }

        if (output != "")
        {

            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}", fileName));
            HttpContext.Current.Response.AddHeader("Content-Length", (output.Length + style.Length).ToString());
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            //HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            HttpContext.Current.Response.Write(style + output);
            HttpContext.Current.Response.End();
        }
    }


    public static void PrepareGridView(GridView gv)
    {

        //  add the header row to the table
        if (gv.HeaderRow != null)
        {
            if (gv.Controls[0].HasControls())
            {
                GridViewExportUtil.PrepareControlForExport(((GridViewRow)gv.Controls[0].Controls[0]));
            }

            GridViewExportUtil.PrepareControlForExport(gv.HeaderRow);

        }

        //  add each of the data rows to the table
        foreach (GridViewRow row in gv.Rows)
        {
            GridViewExportUtil.PrepareControlForExport(row);

        }

        //  add the footer row to the table
        if (gv.FooterRow != null)
        {
            GridViewExportUtil.PrepareControlForExport(gv.FooterRow);

        }

        //suppress hidden columns
        //for (int i = 0; i < gv.Columns.Count; i++)
        //{
        //    if (!gv.Columns[i].Visible)
        //    {
        //        foreach (TableRow row in table.Rows)
        //        {
        //            row.Cells[i].Visible = false;
        //        }
        //    }
        //}

        //  render the table into the htmlwriter


    }

    public static void ExportV2(string fileName, GridView gv)
    {
        DataTable dt = GridViewExportUtil.GetDataTable(gv);
        ExportV2(fileName, dt);
    }

    public static void ExportV2(string fileName, DataTable dt)
    {

        using (ExcelPackage pck = new ExcelPackage())
        {

            //Create the worksheet
            ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Sheet1");

            ws.Cells.LoadFromDataTable(dt, true);

            ws.Row(1).Style.Font.Bold = true;

            // epp force all columns to normal

            //Write it back to the client
            HttpContext.Current.Response.Clear();   // necessary!!!
            HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;  filename=" + fileName);
            HttpContext.Current.Response.BinaryWrite(pck.GetAsByteArray());
            HttpContext.Current.Response.End();     // necessary!!! without the clear/end pair, it will display it as corrupt!!
        }
    }




    /// <summary>
    /// Replace any of the contained controls with literals
    /// </summary>
    /// <param name="control"></param>
    private static void PrepareControlForExport(Control control)
    {
        for (int i = 0; i < control.Controls.Count; i++)
        {
            Control current = control.Controls[i];
            if (current is LinkButton)
            {
                control.Controls.Remove(current);
                control.Controls.AddAt(i, new LiteralControl((current as LinkButton).Text));
            }
            else if (current is ImageButton)
            {
                control.Controls.Remove(current);
                control.Controls.AddAt(i, new LiteralControl((current as ImageButton).AlternateText));
            }
            else if (current is HyperLink)
            {
                control.Controls.Remove(current);
                control.Controls.AddAt(i, new LiteralControl((current as HyperLink).Text));
            }
            else if (current is DropDownList)
            {
                control.Controls.Remove(current);
                control.Controls.AddAt(i, new LiteralControl((current as DropDownList).SelectedItem.Text));
            }
            else if (current is CheckBox)
            {
                control.Controls.Remove(current);
                control.Controls.AddAt(i, new LiteralControl((current as CheckBox).Checked ? "True" : "False"));
            }

            if (current.HasControls())
            {
                GridViewExportUtil.PrepareControlForExport(current);
            }
        }
    }



    public static void ToggleHiddenFields(GridView myGrd, bool display)
    {
        foreach (DataControlField col in myGrd.Columns)
        {

            if (display)
            {
                if (col.ItemStyle.CssClass == "togglefields")
                    col.Visible = !display;
                else
                    col.Visible = display;
            }
            else
            {
                if (col.ItemStyle.CssClass == "togglehiddenfields")
                {
                    col.Visible = false;
                }
                else
                {
                    col.Visible = true;
                }
            }

        }


    }

    public static void SetVisibleGridColumns(GridView gv, int start_column, bool visibility)
    {
        if (gv != null)
        {
            for (int i = start_column; i < gv.Columns.Count; i++)
            {
                gv.Columns[i].Visible = visibility;
            }
        }
    }


    public static void SetCustomHeaders(GridView gv)
    {
        if (UserSessions.CurrentMerchant == null)
        {
            return;
        }

        foreach (DataControlField col in gv.Columns)
        {
            if (col.HeaderText.StartsWith("Custom Info "))
            {
                string[] arr = col.HeaderText.Split(new char[] { ' ' });

                string cindex = arr[2];

                switch (cindex)
                {
                    case "1":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF1))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF1;
                        }
                        break;
                    case "2":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF2))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF2;
                        }
                        break;
                    case "3":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF3))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF3;
                        }
                        break;
                    case "4":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF4))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF4;
                        }
                        break;
                    case "5":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF5))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF5;
                        }
                        break;
                    case "6":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF6))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF6;
                        }
                        break;
                    case "7":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF7))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF7;
                        }
                        break;
                    case "8":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF8))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF8;
                        }
                        break;
                    case "9":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF9))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF9;
                        }
                        break;
                    case "10":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF10))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF10;
                        }
                        break;
                    case "11":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF11))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF11;
                        }
                        break;
                    case "12":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF12))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF12;
                        }
                        break;
                    case "13":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF13))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF13;
                        }
                        break;
                    case "14":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF14))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF14;
                        }
                        break;
                    case "15":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF15))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF15;
                        }
                        break;
                    case "16":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF16))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF16;
                        }
                        break;
                    case "17":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF17))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF17;
                        }
                        break;
                    case "18":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF18))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF18;
                        }
                        break;
                    case "19":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF19))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF19;
                        }
                        break;
                    case "20":
                        if (!string.IsNullOrEmpty(UserSessions.CurrentMerchant.NameMDF20))
                        {
                            col.HeaderText = UserSessions.CurrentMerchant.NameMDF20;
                        }
                        break;


                }


            }


        }
    }


    public static DataTable GetDataTable(GridView dtg)
    {
        DataTable dt = new DataTable();

        // add the columns to the datatable            
        if (dtg.HeaderRow != null)
        {
            for (int i = 0; i < dtg.HeaderRow.Cells.Count; i++)
            {
                DataColumn dc = null;
                dc = new DataColumn(dtg.HeaderRow.Cells[i].Text);
                dt.Columns.Add(dc);
            }
        }

        //  add each of the data rows to the table
        foreach (GridViewRow row in dtg.Rows)
        {

            DataRow dr = dt.NewRow();

            PrepareControlForExport(row);

            int index = 0;
            foreach (TableCell tc in row.Cells)
            {
                
                tc.Attributes.Add("class", "text");

                StringBuilder sb = new StringBuilder();

                foreach (Control c in tc.Controls)
                {
                    string mytext = "";
                    if (c is LiteralControl)
                    {
                        LiteralControl lc = (LiteralControl)c;
                        if (lc != null)
                        {
                            mytext = lc.Text;
                        }
                    }

                    if (c is Label)
                    {
                        Label lab = (Label)c;
                        if (lab != null)
                        {
                            mytext = lab.Text;
                        }
                    }

                    if (c is Literal)
                    {
                        Literal lit = (Literal)c;
                        if (lit != null)
                        {
                            mytext = lit.Text;
                        }
                    }

                    // pad value with surrounding spaces, and trim.
                    //sb.Append( string.Format(" {0} ", mytext.Trim()));

                    sb.Append(string.Format("{0}", mytext.Trim()));
                }

                string val = sb.ToString() + ((tc.Text == "&nbsp;") ? "" : tc.Text);

                dr[index] = val;
                index++;
            }

            dt.Rows.Add(dr);
        }

        if (dtg.FooterRow != null)
        {

            DataRow dr = dt.NewRow();

            int index = 0;
            for (int i = 0; i < dtg.FooterRow.Cells.Count; i++)
            {
                string val = dtg.FooterRow.Cells[i].Text;

                if (val == "&nbsp;")
                {
                    val = "";
                }

                dr[index] = val;

                index++;
            }
            dt.Rows.Add(dr);
        }

        return dt;
    }

    public static DataRow GridViewRowToDataRow(GridViewRow gvr)
    {
        object di = null;
        DataRowView drv = null;
        DataRow dr = null;



        if (gvr != null)
        {
            di = gvr.DataItem as System.Object;
            if (di != null)
            {
                drv = di as System.Data.DataRowView;
                if (drv != null)
                {
                    dr = drv.Row as System.Data.DataRow;
                }
            }
        }

        return dr;
    }

}

