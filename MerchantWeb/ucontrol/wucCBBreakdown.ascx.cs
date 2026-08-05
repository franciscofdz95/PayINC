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
using PaymentXP.DataObjects;

public partial class ucontrol_wucCBBreakdown : wucBaseSearch
{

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

    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lb_1 = (Label)e.Row.FindControl("Label1");
            if (lb_1 != null && !String.IsNullOrEmpty( lb_1.Text))
            {

                lb_1.Text = string.Format("({0})", lb_1.Text);
                lb_1.Style.Add("color", "red");
            }

            Label lb_2 = (Label)e.Row.FindControl("Label2");
            if (lb_2 != null && !String.IsNullOrEmpty(lb_2.Text))
            {
                
                lb_2.Style.Add("color", "green");
            }

            Label lb_3 = (Label)e.Row.FindControl("Label3");
            if (lb_3 != null && !String.IsNullOrEmpty(lb_3.Text))
            {
                lb_3.Text = string.Format("({0})", lb_3.Text);
                lb_3.Style.Add("color", "red");
            }

        }
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        
    }

    public void SetDataSource(Hashtable prms)
    {
        GridView1.DataSourceID = "ods";
        GridView1.PageIndex = 0;
        GridView1.PageSize = 99999;
        this.m_Prms = prms;
        BindGrid();
    }

    private void BindGrid()
    {
       // ods.DataSource = DataCBCase.GetReportChargebackBreakdown(m_Prms);
        GridView1.DataBind();
    }

    protected void odsDocument_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters[0] = this.m_Prms;
    }
}
