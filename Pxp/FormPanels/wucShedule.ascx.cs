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

public partial class wucShedule : System.Web.UI.UserControl
{
    public bool IsNew
    {
        get
        {
            if (ViewState["IsNew"] == null)
                return false;
            else
                return (bool)ViewState["IsNew"];
        }
        set { ViewState["IsNew"] = value; }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.IsPostBack)
        {
            if (txtStart.Text.Trim() == string.Empty)
                txtStart.Text = DateTime.Today.ToString("MM/dd/yyyy");

            if (txtEnd.Text.Trim() == string.Empty)
                txtEnd.Text = DateTime.Today.ToString("MM/dd/yyyy");
        }
    }

    public string ValidateData()
    {
        string error = string.Empty;

        if (cboOccurenceOption.SelectedIndex == 0)
        {
            if (DateTime.Now >= Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy 08:00:00")) && Convert.ToDateTime(txtStart.Text).ToString("MM/dd/yyyy") == DateTime.Today.ToString("MM/dd/yyyy"))
                error += "Recurring process has already ran for today.  Please select future date. <br>";

            if (Convert.ToDateTime(txtStart.Text) < DateTime.Today)
                error += "Start date must be a present date. <br>";

            if (optdDurationEnd.Checked && Convert.ToDateTime(txtEnd.Text) < DateTime.Today)
                error += "End date must be a present date. <br>";

            if (Convert.ToDateTime(cboMonthlyDurMonth.SelectedValue + DateTime.Today.ToString("/dd/") + cboMonthlyDurYear.SelectedValue) < DateTime.Today)
                error += "Start date must be a present date. <br>";
        }

        if (cboOccurenceOption.SelectedIndex == 1)
        {

            if (rdOptMonthDay.Checked && Convert.ToDateTime(cboMonthlyDurMonth.SelectedValue + "/" + cboMontylyDay.SelectedItem.Value + "/" + cboMonthlyDurYear.SelectedValue) < DateTime.Today)
                error += "Start date must be a present date. <br>";

            if (rdMonthlyDurEnd.Checked && Convert.ToDateTime(cboMonthlyDurMonthEnd.SelectedValue + DateTime.Today.ToString("/dd/") + cboMonthlyDurYearEnd.SelectedValue) < DateTime.Today)
                error += "End date must be a present date. <br>";

        }

        if (this.IsNew == true)
        {
            // if we're a new recurring rule, then start and end dates cannot be in the past.
            if (Convert.ToDateTime(txtStart.Text) < DateTime.Today)
            {
                if (!error.Contains("Start date must be a present date. <br>"))
                {
                    error += "Start date must be a present date. <br>";
                }
                
            }

            if (optdDurationEnd.Checked && Convert.ToDateTime(txtEnd.Text) < DateTime.Today)
            {
                if (!error.Contains("End date must be a present date. <br>"))
                {
                    error += "End date must be a present date. <br>";
                }
                
            }
        }

        return error;
    }

    public void FormNew()
    {
        ListHandler.ListFindItem(cboMonthlyDurYear, DateTime.Today.Year.ToString());
        ListHandler.ListFindItem(cboMonthlyDurYearEnd, DateTime.Today.Year.ToString());
        ListHandler.ListFindItem(cboMonthlyDurMonth, DateTime.Today.Month.ToString());
        ListHandler.ListFindItem(cboMonthlyDurMonthEnd, DateTime.Today.Month.ToString());
    }

    protected void Occurrence_Selected(object sender, EventArgs e)
    {
        SetOccurrencePanels();
    }

    public void SetEndDatePanel()
    {
        rdDurationNoEnd.Checked = optdDurationEnd.Checked != true;
        optdDurationEnd.Checked = optdDurationEnd.Checked == true;
        pnlEndDate.Visible = optdDurationEnd.Checked == true;
    }

    public void SetOccurrencePanels()
    {
        switch (cboOccurenceOption.SelectedValue)
        {
            case "1":
                pnOptDayly.Visible = true;
                pnDurationDayly.Visible = true;
                pnOptMonthly.Visible = false;
                pnDurationMonthly.Visible = false;
                break;
            case "2":
                pnOptMonthly.Visible = true;
                pnDurationMonthly.Visible = true;
                pnOptDayly.Visible = false;
                pnDurationDayly.Visible = false;
                break;
            default:
                pnOptMonthly.Visible = false;
                pnDurationMonthly.Visible = false;
                pnOptDayly.Visible = false;
                pnDurationDayly.Visible = false;
                break;
        }
    }

    protected void cboMonthlyDurMonthEnd_SelectedIndexChanged(object sender, EventArgs e)
    {
        rdMonthlyDurEnd.Checked = true;
        rdMonthlyDurNoEnd.Checked = false;
    }

    protected void EndDate_CheckedChanged(object sender, EventArgs e)
    {
        pnlEndDate.Visible = optdDurationEnd.Checked == true;
    }

    public void SetEnableColor()
    {
        if (IsEnabled.Checked)
            lblEnableSchedule.ForeColor = System.Drawing.Color.Green;
        else
            lblEnableSchedule.ForeColor = System.Drawing.Color.Red;
    }

    protected void IsEnabled_CheckedChanged(object sender, EventArgs e)
    {
        SetEnableColor();
    }
}
