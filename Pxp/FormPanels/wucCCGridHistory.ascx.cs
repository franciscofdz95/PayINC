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

public partial class FormPanels_wucCCGridHistory : System.Web.UI.UserControl
{
    private int _RowCount = 0;

    public int RowCount
    {
        get { return _RowCount; }
        set { _RowCount = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void SetDataSource(Hashtable prms)
    {
        int PageSize = 10;
        int CurrentPage = 1;
        string SortOrder = "TRANSID";
        int SortDirection = 0;

        prms["@PageSize"] = PageSize;
        prms["@CurrentPage"] = CurrentPage;
        prms["@SortOrder"] = SortOrder;
        prms["@SortDirection"] = SortDirection;

        grd.DataSource = DataGridPaging.GetCCTransactionsPaging(prms, 10, 0, this.ID);
        grd.DataBind();

        this._RowCount = grd.Rows.Count;
    }

}
