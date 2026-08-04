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
using System.IO;
using System.Text;

public partial class FormProfile_frmQuickBooks : System.Web.UI.Page
{
    private int m_tot1 = 0;
    private decimal m_tot2 = 0.0M;
    private int m_tot3 = 0;
    private decimal m_tot4 = 0.0M;
    private int m_tot5 = 0;
    private decimal m_tot6 = 0.0M;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadBatch();
            SearchBeginDate.Text = DateTime.Today.ToString("MM/01/yyyy");
            SearchEndDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        LoadBatch();
    }

    private void LoadBatch()
    {
        Hashtable prms = new Hashtable();

        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@BeginPostedDate", SearchBeginDate.Text);
        prms.Add("@EndPostedDate", SearchEndDate.Text);

        grdBatch.DataSource = DataGridPaging.GetQuickBooksBatch(prms);
        grdBatch.DataBind();

        lblData.Visible = !(grdBatch.Rows.Count > 0);
        pnlDetail.Visible = (grdBatch.Rows.Count > 0);

    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        Hashtable prms = new Hashtable();

        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@BeginPostedDate", SearchBeginDate.Text);
        prms.Add("@EndPostedDate", SearchEndDate.Text);

        grd.DataSource = DataGridPaging.GetQuickBooksBatches(prms);

        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=QBT.iif");
        Response.ContentType = "application/text";

        grd.DataBind();

        StringBuilder sb = new StringBuilder();
        int k = 0;
        for (k = 0; k <= grd.Columns.Count - 3; k++)
        {
            sb.Append(grd.Columns[k].HeaderText.Replace("&nbsp;", "").Trim() + (char)9);
        }
        sb.Append(Environment.NewLine);
        for (k = 0; k <= grd.Columns.Count - 3; k++)
        {
            sb.Append(grd2.Columns[k].HeaderText.Trim() + (char)9);
        }
        sb.Append(Environment.NewLine);

        sb.Append("!ENDTRNS");

        sb.Append(Environment.NewLine);

        for (int i = 0; i <= grd.Rows.Count - 1; i++)
        {
            for (k = 0; k <= grd.Columns.Count - 3; k++)
            {
                //add separator 
                sb.Append(grd.Rows[i].Cells[k].Text.Replace("&nbsp;", "").Trim() + (char)9);
            }
            sb.Append(Environment.NewLine);

            Hashtable prms1 = new Hashtable();

            prms1.Add("@BatchID", grd.Rows[i].Cells[1].Text);
            prms1.Add("@TransTypeList", grd.Rows[i].Cells[12].Text);
            prms1.Add("@CardTypeList", grd.Rows[i].Cells[13].Text);

            grd2.DataSource = DataGridPaging.GetQuickBooksTrans(prms1);
            grd2.DataBind();

            for (int j = 0; j <= grd2.Rows.Count - 1; j++)
            {
                for (int m = 0; m <= grd2.Columns.Count - 1; m++)
                {
                    sb.Append(grd2.Rows[j].Cells[m].Text.Replace("&nbsp;", "").Trim() + (char)9);
                }
                sb.Append(Environment.NewLine);
            }
            sb.Append("ENDTRNS");
            sb.Append(Environment.NewLine);
        }

        Response.Output.Write(sb.ToString());
        Response.Flush();
        Response.End();
    }

    protected void grd_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add Today
            oTableCell.Text = "";
            oTableCell.ColumnSpan = 1;
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);

            //Add Today
            oTableCell = new TableCell();
            oTableCell.Text = "Charge";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add MTD
            oTableCell = new TableCell();
            oTableCell.Text = "Refund";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 2;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);

            //Add MTD
            oTableCell = new TableCell();
            oTableCell.Text = "Total";
            oTableCell.BorderColor = System.Drawing.Color.FromArgb(212, 208, 200);
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.ColumnSpan = 2;
            oTableCell.Font.Size = FontUnit.XSmall;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Bold = true;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
        }
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                e.Row.Cells[4].Text = txtDeposit.Text;
                break;
        }
    }


    protected void grdBatch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.Header:

                m_tot1 = 0;
                m_tot2 = 0.0M;
                m_tot3 = 0;
                m_tot4 = 0.0M;
                m_tot5 = 0;
                m_tot6 = 0.0M;
                break;

            case DataControlRowType.DataRow:

                m_tot1 += Convert.ToInt32(e.Row.Cells[1].Text.Trim());
                m_tot2 += Convert.ToDecimal(e.Row.Cells[2].Text.Replace('$', ' ').Trim());
                m_tot3 += Convert.ToInt32(e.Row.Cells[3].Text.Trim());
                m_tot4 += Convert.ToDecimal(e.Row.Cells[4].Text.Replace('$', ' ').Trim());
                m_tot5 += Convert.ToInt32(e.Row.Cells[5].Text.Trim());
                m_tot6 += Convert.ToDecimal(e.Row.Cells[6].Text.Replace('$', ' ').Trim());
                break;

            case DataControlRowType.Footer:

                e.Row.Cells[0].Text = "Total:";
                e.Row.Cells[1].Text = m_tot1.ToString();
                e.Row.Cells[2].Text = m_tot2.ToString("c");
                e.Row.Cells[3].Text = m_tot3.ToString();
                e.Row.Cells[4].Text = m_tot4.ToString("c");
                e.Row.Cells[5].Text = m_tot5.ToString();
                e.Row.Cells[6].Text = m_tot6.ToString("c");

                break;

        }
    }
}
