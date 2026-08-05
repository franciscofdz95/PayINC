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
using Infragistics.Documents.Excel;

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
    public static void Export(string fileName, GridView gv)
    {
        string style = @"<style> .text { mso-number-format:\@; } </style> ";

        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.AddHeader(
            "content-disposition", string.Format("attachment; filename={0}", fileName));
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(style);
        //PXP-12200 : by Satyajit on 01/08/2020
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.Default;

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

                    //Start code added for PXP-16086
                    for (int col = 0; col < row.Cells.Count; col++)
                    {
                        if (row.Cells[col].Controls.Count == 0)
                            row.Cells[col].Attributes.Add("class", "text");
                    }
                    //End code added for PXP-16086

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

                HttpContext.Current.Response.Write(style);

                //  render the htmlwriter into the response
                HttpContext.Current.Response.Write(sw.ToString());
                HttpContext.Current.Response.End();
            }
        }
    }
    public static void ExportToExcel(string fileName, GridView gv, int numCols = -1)
    {
        if (Path.GetExtension(fileName) == ".xls")
            fileName = fileName.Replace(".xls", ".xlsx");

        int noOfColumns = (numCols < 0) ? gv.Columns.Count : numCols;

        //  Create a table to contain the grid
        var _rowHeader = 0;
        Workbook workbook = new Workbook(WorkbookFormat.Excel2007);

        // Crear una nueva hoja de trabajo
        Worksheet worksheet = workbook.Worksheets.Add("Sheet1");

        foreach (Control control in gv.Controls[0].Controls)
        {
            GridViewRow gvRow = (GridViewRow)control;
            if (gvRow.RowType == DataControlRowType.Header)
            {
                int _cellHeader = 0;
                int countCells = 0;
                worksheet.Rows[_rowHeader].CellFormat.Font.Bold = ExcelDefaultableBoolean.True;
                foreach (TableCell headerRow in gvRow.Cells)
                {
                    var text = headerRow.Text;
                    if (countCells < noOfColumns)
                    {
                        if (headerRow.HasControls())
                        {
                            text = FormHandler.ControlsGetText(headerRow.Controls);
                        }
                        if (text == "&nbsp;")
                        {
                            text = string.Empty;
                        }
                        worksheet.Rows[_rowHeader].Cells[_cellHeader].Value = text;                       
                        if (headerRow.ColumnSpan > 0)
                        {
                            var region = worksheet.MergedCellsRegions.Add(_rowHeader, _cellHeader, _rowHeader, _cellHeader + headerRow.ColumnSpan - 1);
                            SetBorderStyle(region.CellFormat, CellBorderLineStyle.Thin);
                            _cellHeader += headerRow.ColumnSpan;
                        }
                        else
                        {
                            SetBorderStyle(worksheet.Rows[_rowHeader].Cells[_cellHeader].CellFormat, CellBorderLineStyle.Thin);
                            _cellHeader++;
                        }
                        countCells++;
                    }
                }
                _rowHeader++;
            }
            else
            {
                break;
            }
        }

        foreach (GridViewRow row in gv.Rows)
        {
            int numCells = 0;
            foreach (TableCell cell in row.Cells)
            {
                if (cell.Visible && numCells < noOfColumns)
                {
                    var _ForeColor = cell.ForeColor;
                    string text = HttpUtility.HtmlDecode(cell.Text);
                    StringBuilder sb = new StringBuilder();
                    if (cell.HasControls())
                    {
                        text = FormHandler.ControlsGetText(cell.Controls);
                        if (_ForeColor.IsEmpty)
                        {
                            _ForeColor = FormHandler.ControlsGetForeColor(cell.Controls);
                        }
                    }
                    text = HttpUtility.HtmlDecode(text.Replace("\n", string.Empty).Replace("\r", string.Empty).Trim());
                    if (text == "&nbsp;")
                    {
                        text = string.Empty;
                    }
                    worksheet.Rows[_rowHeader].Cells[numCells].Value = text;
                    if (!_ForeColor.IsEmpty)
                    {
                        worksheet.Rows[_rowHeader].Cells[numCells].CellFormat.Font.ColorInfo = new WorkbookColorInfo(_ForeColor);
                    }
                    SetBorderStyle(worksheet.Rows[_rowHeader].Cells[numCells].CellFormat, CellBorderLineStyle.Thin);
                    numCells++;
                }
            }
            _rowHeader++;
        }

        //suppress hidden columns
        for (int i = gv.Columns.Count - 1; i >= 0; i--)
        {
            if (!gv.Columns[i].Visible)
            {
                worksheet.Columns.Remove(i);
            }
        }

        // Ajustar el ancho de las columnas
        for (int i = 0; i < gv.HeaderRow.Cells.Count; i++)
        {
            worksheet.Columns[i].AutoFitWidth();
        }

        // Guardar el archivo en la respuesta HTTP
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        HttpContext.Current.Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
        //string style = @"<style> .text { mso-number-format:\@; } </style> ";
        //HttpContext.Current.Response.Write(style);

        // Usar un stream para escribir el archivo
        using (MemoryStream stream = new MemoryStream())
        {
            workbook.Save(stream);
            stream.WriteTo(HttpContext.Current.Response.OutputStream);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }
    }
    private static void SetBorderStyle(IWorksheetCellFormat cellFormat, CellBorderLineStyle style)
    {
        cellFormat.TopBorderStyle = style;
        cellFormat.BottomBorderStyle = style;
        cellFormat.LeftBorderStyle = style;
        cellFormat.RightBorderStyle = style;
    }
    //private static void WorkSheetAddRow(WorksheetRow sheetRow, GridViewRow viewRow, int startIndex = 0, int numCols = -1)
    //{
    //    int noOfColumns = (numCols < 0) ? viewRow.Cells.Count : numCols;
    //    int numCells = 0;
    //    for (int i = startIndex; i < viewRow.Cells.Count; i++)
    //    {
    //        if (viewRow.Cells[i].Visible && numCells < noOfColumns)
    //        {
    //            string text = HttpUtility.HtmlDecode(viewRow.Cells[i].Text);
    //            StringBuilder sb = new StringBuilder();
    //            if (viewRow.Cells[i].HasControls())
    //            {
    //                string s = string.Empty;
    //                foreach (Control current in viewRow.Cells[i].Controls)
    //                {
    //                    s = String.Empty;
    //                    if (current is LinkButton)
    //                    {
    //                        s = (current as LinkButton).Text;
    //                    }
    //                    else if (current is ImageButton)
    //                    {
    //                        s = (current as ImageButton).AlternateText;
    //                    }
    //                    else if (current is HyperLink)
    //                    {
    //                        s = (current as HyperLink).Text;
    //                    }
    //                    else if (current is Label)
    //                    {
    //                        s = (current as Label).Text;
    //                    }
    //                    else if (current is DropDownList)
    //                    {
    //                        s = (current as DropDownList).SelectedItem.Text;
    //                    }
    //                    else if (current is CheckBox)
    //                    {
    //                        s = ((current as CheckBox).Checked ? "True" : "False");
    //                    }
    //                    else if (current is DataControlFieldHeaderCell)
    //                    {
    //                        s = (current as DataControlFieldHeaderCell).Text;
    //                    }
    //                    else if (current is DataControlFieldCell)
    //                    {
    //                        s = (current as DataControlFieldCell).Text.Replace("&nbsp;", "");
    //                    }
    //                    else if (current is LiteralControl)
    //                    {
    //                        s = (current as LiteralControl).Text;
    //                    }
    //                    else if (current is Literal)
    //                    {
    //                        //s = (current as Literal).Text;
    //                    }

    //                    sb.Append(s);
    //                }
    //            }
    //            else
    //            {
    //                sb.Append(viewRow.Cells[i].Text);
    //            }
    //            text = HttpUtility.HtmlDecode(sb.ToString().Replace("\n", string.Empty).Replace("\r", string.Empty).Trim());
    //            if (text == "&nbsp;")
    //            {

    //            }
    //            sheetRow.Cells[i].Value = text; 
    //            //if (text.Length > 16)
    //            //{
    //            //    sheetRow.Cells[numCells].CellFormat.FormatString = "@";
    //            //}
    //            SetBorderStyle(sheetRow.Cells[i].CellFormat, CellBorderLineStyle.Thin);
    //            numCells++;
    //        }
    //    }
    //}
    //private static void WorkSheetAddRows(Worksheet worksheet, GridViewRowCollection gvRows, int rowHeader, int startIndex = 0, int? endIndex = null, int numCols = -1)
    //{
    //    if (endIndex == null) endIndex = gvRows.Count;
    //    else if (endIndex < 0) endIndex = gvRows.Count + endIndex;
    //    for (int i = startIndex; i < endIndex; i++)
    //    {
    //        GridViewRow gridViewRow = gvRows[i];
    //        WorkSheetAddRow(worksheet.Rows[i + rowHeader], gridViewRow, 0, numCols);
    //    }
    //}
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

    public static void ExportText(string fileName, GridView gv, char delimiter, char textqualifier, int start_ind, int end_ind)
    {
        //string style = @"<style> .text { mso-number-format:\@; } </script> ";
        //PXP-12805 : by Satyajit on 01/17/2020
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.Default;
        StringBuilder sb = new StringBuilder();
        string output = "";
        int noOfColumns = (end_ind < 0) ? gv.Columns.Count : end_ind;
        using (StringWriter sw = new StringWriter())
        {
            using (HtmlTextWriter htw = new HtmlTextWriter(sw))
            {

                //  add the header row to the table
                //if (gv.HeaderRow != null)
                //{
                //    sb.Append(GridViewExportUtil.PrepareControlForExportText(gv.HeaderRow, delimiter, textqualifier, 0, start_ind, end_ind));
                //    sb.Append(Environment.NewLine);
                //}
                foreach (Control control in gv.Controls[0].Controls)
                {
                    GridViewRow gvRow = (GridViewRow)control;
                    if (gvRow.RowType == DataControlRowType.Header)
                    {
                        StringBuilder sb1 = new StringBuilder();
                        int countCells = 0;
                        foreach (TableCell headerRow in gvRow.Controls)
                        {
                            var text = headerRow.Text;
                            if (text != "&nbsp;" && countCells < noOfColumns)
                            {
                                if (headerRow.HasControls())
                                {
                                    text = FormHandler.ControlsGetText(headerRow.Controls);
                                }
                                if (text == "&nbsp;")
                                {
                                    text = string.Empty;
                                }
                                if (headerRow.ColumnSpan > 0)
                                {
                                    for (int i = 0; i < headerRow.ColumnSpan; i++)
                                    {
                                        if (textqualifier != '\0')
                                        {
                                            sb1.Append(textqualifier + text + textqualifier);
                                        }
                                        else
                                        {
                                            sb1.Append(text);
                                        }
                                        sb1.Append(delimiter);
                                    }
                                }
                                else
                                {
                                    if (textqualifier != '\0')
                                    {
                                        sb1.Append(textqualifier + text + textqualifier);
                                    }
                                    else
                                    {
                                        sb1.Append(text);
                                    }
                                    sb1.Append(delimiter);
                                }
                                countCells++;
                            }
                        }
                        sb1.Length -= 1;
                        sb.Append(sb1);
                        sb.Append(Environment.NewLine);
                    }
                    else
                    {
                        break;
                    }
                }

                //  add each of the data rows to the table
                foreach (GridViewRow row in gv.Rows)
                {
                    int countCells = 0;
                    int currentCell = 0;
                    foreach (TableCell bodyRow in row.Controls)
                    {
                        if (gv.HeaderRow.Cells[currentCell++].Text != "&nbsp;" && countCells < noOfColumns)
                        {
                            var text = HttpUtility.HtmlDecode(bodyRow.Text);
                            if (bodyRow.HasControls())
                            {
                                text = FormHandler.ControlsGetText(bodyRow.Controls);
                            }
                            if (text == "&nbsp;")
                            {
                                text = string.Empty;
                            }
                            if (textqualifier != '\0')
                            {
                                sb.Append(textqualifier + text + textqualifier);
                            }
                            else
                            {
                                sb.Append(text);
                            }
                            sb.Append(delimiter);
                            countCells++;
                        }
                    }
                    sb.Length -= 1;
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
    public static string ExportText(DataTable dataTable, char delimiter, char quotationMark, int start_ind, int end_ind)
    {
        //string style = @"<style> .text { mso-number-format:\@; } </script> ";
        //PXP-12805 : by Satyajit on 01/17/2020
        StringBuilder sb = new StringBuilder();
        string output = "";
        string temp = string.Empty;

        foreach (DataColumn col in dataTable.Columns)
        {
            temp = (quotationMark == 0) ? col.ColumnName : quotationMark + col.ColumnName + quotationMark;
            sb.Append(temp + delimiter);
        }
        sb.Remove(sb.Length - 1, 1);
        sb.AppendLine();

        foreach (DataRow row in dataTable.Rows)
        {
            for (int i = 0; i < dataTable.Columns.Count; i++)
            {
                temp = (quotationMark == 0) ? row[i].ToString().Trim() : quotationMark + row[i].ToString().Trim() + quotationMark;
                sb.Append(temp + delimiter);
            }
            sb.Remove(sb.Length - 1, 1);
            sb.AppendLine();
        }

        return sb.ToString();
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

    /// <summary>
    /// given a raw datatable, keep only the columns listed in index0, rename that column to index1, and convert that type to index2
    /// </summary>
    /// <param name="dataTable"></param>
    /// <param name="liHeaders"></param>
    /// <returns></returns>
    public static DataTable GetExportableDataTable(DataTable dataTable, string[,] liHeader)
    {
        DataTable dt = new DataTable("DataTable");



        DataColumn[] arrSortedDC = new DataColumn[liHeader.GetLength(0)];



        int index = 0;



        // loop through each item in our custom header. the order of the dictionary sets the order of the columns.



        for (int i = 0; i < liHeader.GetLength(0); i++)
        //foreach (KeyValuePair<string, string> kvp in diHeader)
        {
            string property_name = liHeader[i, 0];
            string header_name = liHeader[i, 1];
            string header_type = liHeader[i, 2];
            // loop through each property in the item (the class)
            foreach (DataColumn origdc in dataTable.Columns)
            {



                if (property_name == origdc.ColumnName)
                {
                    string column_name = header_name;



                    DataColumn dc = new DataColumn(column_name);



                    switch (header_type)
                    {
                        case "currency":
                            dc.DataType = typeof(Decimal);
                            break;



                        case "integer":
                            dc.DataType = typeof(Int32);
                            break;



                        case "percent":
                            dc.DataType = typeof(Decimal);
                            break;



                        case "datetime":
                            dc.DataType = typeof(DateTime);
                            break;



                        default: // string
                            dc.DataType = typeof(String);
                            break;
                    }



                    arrSortedDC[index] = dc;
                    break;
                }
            }
            index++;
        }



        // add our sorted columns to the datatable.
        for (int i = 0; i < arrSortedDC.Length; i++)
        {
            if (arrSortedDC[i] == null)
            {
                // this should never be!
                dt.Columns.Add(new DataColumn("Empty Column " + i.ToString()));
            }
            else
            {
                dt.Columns.Add(arrSortedDC[i]);
            }



        }




        //Populate the data table
        if (dataTable != null)
        {
            foreach (DataRow origdr in dataTable.Rows)
            {
                DataRow dr = dt.NewRow();
                dr.BeginEdit();
                // loop through each property in the item
                //foreach (PropertyInfo pi in myType.GetProperties())



                // find the value from the orig table.





                // add it to the new one.



                for (int i = 0; i < liHeader.GetLength(0); i++)
                {
                    string property_name = liHeader[i, 0];
                    string header_name = liHeader[i, 1];
                    string header_type = liHeader[i, 2];



                    if (dataTable.Columns.Contains(property_name))
                    {
                        dr[header_name] = origdr[property_name];
                    }



                }
                dr.EndEdit();
                dt.Rows.Add(dr);
            }
        }
        return dt;
    }

    public static void PrepareWorksheetFromDataTable(ExcelWorksheet ws, DataTable dt, string[,] liHeader)
    {
        // formatting the excel columns based on the type in the datatable.
        for (int i = 0; i < dt.Columns.Count; i++)
        {



            if (liHeader != null)
            {
                string[] arr = GetRowByIndex(liHeader, 1, dt.Columns[i].ColumnName);



                if (arr != null)
                {
                    string header_type = arr[2];



                    switch (header_type)
                    {
                        case "currency":
                            ws.Column(i + 1).Style.Numberformat.Format = "$#,##0.00 ; ($#,##0.00)";
                            break;



                        case "percent":
                        case "percentage":
                            ws.Column(i + 1).Style.Numberformat.Format = "0.00%";
                            break;
                    }
                }
            }

        }



        // freeze the top row
        ws.View.FreezePanes(2, 1);



    }

    private static string[] GetRowByIndex(string[,] arr, int index, string value)
    {
        string[] ret = null;



        for (int i = 0; i < arr.GetLength(0); i++)
        {
            if (arr[i, index] == value)
            {
                ret = new string[3] { arr[i, 0], arr[i, 1], arr[i, 2] };
                break;
            }
        }



        return ret;
    }
}
