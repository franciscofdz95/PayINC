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

public partial class FormPanels_ConfirmPayment : System.Web.UI.UserControl
{
    public delegate void ButtonClickHandler(object sender, EventArgs e);
    public event ButtonClickHandler ButtonClick;

    public string transType
    {
        get
        {
            if (ViewState["transType"] == null)
                return "00";
            else
                return ViewState["transType"].ToString();
        }
        set { ViewState["transType"] = value; }
    }

    public Hashtable m_Prms
    {
        get
        {
            if (ViewState["m_Prms"] == null)
                return null;
            else
                return (Hashtable)ViewState["m_Prms"];
        }
        set { ViewState["m_Prms"] = value; }
    }

    public bool CheckDuplicatePayments
    {
        get
        {
            if (ViewState["CheckDuplicatePayments"] != null)
                return Convert.ToBoolean(ViewState["CheckDuplicatePayments"]);
            else
                return false;
        }
        set { ViewState["CheckDuplicatePayments"] = value; }
    }

    public int SetDataSource(string selectMethod)
    {
        odsTransactions.SelectMethod = selectMethod;
        grd.DataSourceID = "odsTransactions";
        grd.DataBind();
        return grd.Rows.Count;
    }

    public void Show()
    {
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
    }

    public void Hide()
    {
        WebDialogWindow1.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    protected void odsTransactions_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        if (m_Prms == null)
            m_Prms = new Hashtable();

        if (m_Prms.Count == 0)
        {
            if (!m_Prms.Contains("@PageSize"))
                m_Prms.Add("@PageSize", 0);
            else
                m_Prms["@PageSize"] = 0;

            if (!m_Prms.Contains("@CurrentPage"))
                m_Prms.Add("@CurrentPage", 1);
            if (!m_Prms.Contains("@SortDirection"))
                m_Prms.Add("@SortDirection", 1);
            if (!m_Prms.Contains("@SortOrder"))
                m_Prms.Add("@SortOrder", "TRANSID");
            if (!m_Prms.Contains("@TransID"))
                m_Prms.Add("@TransID", 0);
        }
        else
        {
            if (!m_Prms.Contains("@PageSize"))
                m_Prms.Add("@PageSize", 5000);
            else
                m_Prms["@PageSize"] = 5000;
            if (!m_Prms.Contains("@CurrentPage"))
                m_Prms.Add("@CurrentPage", 1);
            if (!m_Prms.Contains("@SortDirection"))
                m_Prms.Add("@SortDirection", 1);
            if (!m_Prms.Contains("@SortOrder"))
                m_Prms.Add("@SortOrder", "TRANSID");
            if (m_Prms.Contains("@TransID"))
                m_Prms.Remove("@TransID");
        }
        e.InputParameters[0] = m_Prms;

        e.InputParameters[3] = this.ID; //Control ID
    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Hide();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (this.ButtonClick != null)
            this.ButtonClick(sender, e);
    }

    protected void grd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                switch (transType)
                {
                    case "27":
                    case "37":
                        e.Row.Cells[1].Text = DataBinder.Eval(e.Row.DataItem, "Masked Account Number").ToString();
                        e.Row.Cells[2].Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount")).ToString();
                        e.Row.Cells[3].Text = DataBinder.Eval(e.Row.DataItem, "Status").ToString();
                        e.Row.Cells[4].Text = DataBinder.Eval(e.Row.DataItem, "Trans Date").ToString();
                        break;

                    case "310":
                    case "312":
                        e.Row.Cells[1].Text = DataBinder.Eval(e.Row.DataItem, "CardNumberMask").ToString();
                        e.Row.Cells[2].Text = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmount")).ToString("c");
                        e.Row.Cells[3].Text = DataBinder.Eval(e.Row.DataItem, "StatusName").ToString();
                        e.Row.Cells[4].Text = DataBinder.Eval(e.Row.DataItem, "TransDate").ToString();
                        break;
                }
                break;
        }
    }
}
