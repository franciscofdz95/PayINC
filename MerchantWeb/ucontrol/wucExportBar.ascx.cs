

using CommonUtility;
using System;
using System.ComponentModel;
using System.ComponentModel.Composition.Primitives;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class wucExportBar : System.Web.UI.UserControl
{

    public delegate void OnExportClickEventHandler(object sender, EventArgs e);
    public event OnExportClickEventHandler OnExportClick;

    public delegate void OnExportRangeClickEventHandler(object sender, EventArgs e, int range);
    public event OnExportRangeClickEventHandler OnExportRangeClick;

    public delegate void OnExportFormatClickEventHandler(object sender, EventArgs e, string format);
    public event OnExportFormatClickEventHandler OnExportFormatClick;

    public delegate void OnExportRangeFormatClickEventHandler(object sender, EventArgs e, int range, string format);
    public event OnExportRangeFormatClickEventHandler OnExportRangeFormatClick;

    public delegate void OnPageSizeChangedEventHandler(object sender, EventArgs e, int pageSize);
    public event OnPageSizeChangedEventHandler OnPageSizeChanged;

    public virtual bool RangeVisible
    {
        get
        {
            return ddlRange.Visible;
        }
        set
        {
            ddlRange.Visible = value;
        }
    }

    public virtual bool PageSizeVisible
    {
        get
        {
            return tdPageZise.Visible;
        }
        set
        {
            tdPageZise.Visible = value;
        }
    }

    public virtual int PageSizeValue
    {
        get
        {
            return Convert.ToInt32(cboPageSize.SelectedValue);
        }
        private set { }
    }

    public virtual int PageSizeSelectedIndex
    {
        get
        {
            return cboPageSize.SelectedIndex;
        }
        set
        {
            cboPageSize.SelectedIndex = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnExport_Click(object sender, System.EventArgs e)
    {
        if (OnExportClick != null)
        {
            OnExportClick(this, e);
        }

        if (OnExportRangeClick != null)
        {
            OnExportRangeClick(this, e, ddlRange.SelectedIndex);
        }

        if (OnExportFormatClick!= null)
        {
            OnExportFormatClick(this, e, ddlSelectExportFormat.SelectedValue.Trim().ToLower());
        }

        if (OnExportRangeFormatClick != null)
        {
            OnExportRangeFormatClick(this, e, ddlRange.SelectedIndex, ddlSelectExportFormat.SelectedValue.Trim().ToLower());
        }
    }

    public void BasicExportData(string fileNameWithoutExt, GridView gvExport, bool landScape = false, int onlyReadFirstXColumns = 0)
    {
        fileNameWithoutExt = fileNameWithoutExt.MakeSafeFileName();
        int numCols = onlyReadFirstXColumns;
        if (onlyReadFirstXColumns == 0)
        {
            numCols = gvExport.Columns.Count;
        }

        switch (ddlSelectExportFormat.SelectedValue.Trim().ToLower())
        {
            case "excel":
                FormHandler.Export2Xlsx(fileNameWithoutExt + ".xlsx", gvExport, numCols);
                break;
            case "csv":
                FormHandler.Export2CSV(fileNameWithoutExt + ".csv", gvExport, numCols);
                break;
            case "tab":
                FormHandler.Export2Tab(fileNameWithoutExt + ".txt", gvExport, numCols);
                break;
            case "pdf":
                FormHandler.ExportToPDF(gvExport, landScape, fileNameWithoutExt, numCols);
                break;
        }
    }

    protected void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (OnPageSizeChanged != null)
        {
            OnPageSizeChanged(this, e, PageSizeValue);
        }
    }
}