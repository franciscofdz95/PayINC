using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Microsoft.Reporting.WebForms;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using PaymentXP.Facade;

public partial class frmPaysafeStatement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {            
            if (!string.IsNullOrEmpty(this.Request["RunID"]))
            {
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();

                try
                {
                    this.RunID = crypto.Decrypt(this.Request["RunID"]);
                    this.ShowReport(this.RunID);
                }
                catch
                {
                    // error
                    this.lblMessage.Text = "There was an error in processing your request.";
                    this.rptViewer.Visible = false;
                }
            }            
        }
    }

    private void ShowReport(string runID)
    {
        DataMerchantApp data = DataAccess.DataMerchantAppDao;

        SqlCommand cmd = new SqlCommand();
        DataSet ds = null;


        //if (AgentUID.SelectedIndex > 0)
        //    prms.Add("@AgentUID", AgentUID.SelectedItem.Value);


        //if (MerchantAppTypeUID.SelectedIndex > 0)
        //    prms.Add("@MerchantAppTypeUID", MerchantAppTypeUID.SelectedItem.Value);


        Hashtable prms = new Hashtable();

        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);
        prms.Add("@BillDate", runID);

        cmd.CommandText = "sp_SelectMerchantMonthlyInvoice";
        cmd.CommandType = CommandType.StoredProcedure;
        DataLayer.AppendParamters(cmd, prms);

        ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        DataView dv = ds.Tables[0].DefaultView;

        if (dv.Table.Rows.Count > 0)
            rptViewer.Visible = true;
        else
            rptViewer.Visible = false;

        rptViewer.Width = new Unit("100%");

        rptViewer.Height = new Unit("1056px");

        string reportPath = "web/SecureReportForms/Reports/PaysafeStatement.rdlc";

        rptViewer.LocalReport.DataSources.Clear();
        rptViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables[0]));
        rptViewer.LocalReport.ReportPath = reportPath;
        //rptViewer.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(SubreportProcessingEventHandler);
        rptViewer.LocalReport.Refresh();
    }

    void SubreportProcessingEventHandler(object sender, SubreportProcessingEventArgs e)
    {
        string reportPath = string.Empty;
        SqlCommand cmd = new SqlCommand();
        DataSet ds = null;

        switch (e.ReportPath)
        {
            case "rptMeritusStatement_Sub":
                Hashtable prms = new Hashtable();

                prms.Add("@ZID", UserSessions.CurrentMerchant.ID);
                //prms.Add("@RunID", Request["RunID"]);
                prms.Add("@RunID", this.RunID);

                cmd.CommandText = "sp_SelectInvoiceDetail";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
                e.DataSources.Clear();
                e.DataSources.Add(new ReportDataSource("DataSet1_sp_SelectInvoiceDetail", ds.Tables[0]));
                break;


        }

    }
    private string RunID
    {
        get 
        {
            return (string)ViewState["CurrentRunID"];
        }
        set
        {
            ViewState["CurrentRunID"] = value;
        }
    }

}
