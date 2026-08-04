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

using PaymentXP.Facade;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public partial class frmRulesEngine : System.Web.UI.Page
{
    public int RuleID
    {
        get
        {
            if (RulesID.Value == string.Empty)
                return 0;
            else
                return Convert.ToInt32(RulesID.Value);
        }
        set { RulesID.Value = value.ToString(); }
    }
    public bool Adding = true;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LookupHandler.LoadActions(RuleAction);
            LookupHandler.LoadFieldNames(FieldName);
            LookupHandler.LoadRuleOperators(FieldComparison);
        }
        LoadRules();
    }

    protected void grdRuleConditions_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRuleConditions.PageIndex = e.NewPageIndex;
        LoadRuleconditions();
    }

    public void LoadRules()
    {
        DataRules data = DataAccess.DataRulesDao;
        DataSet dsRules = new DataSet();
        Hashtable prms = new Hashtable();

        prms.Add("@MerchantID", UserSessions.CurrentMerchant.ID);

        dsRules = data.GetMerchantRules(prms);
        grdRules.DataSource = dsRules;
        grdRules.DataBind();
        grdRules.SelectedIndex = 0;
        lblNoData.Visible = (grdRules.Rows.Count == 0);
        pnlExpand.Visible = !(grdRules.Rows.Count == 0);
    }

    public void LoadRuleconditions()
    {
        DataSet dsRuleConditions = new DataSet();
        DataRules data = DataAccess.DataRulesDao;
        Hashtable prms = new Hashtable();

        prms.Add("@RuleID", this.RuleID);
        dsRuleConditions = data.GetRuleConditions(prms);
        grdRuleConditions.DataSource = dsRuleConditions;
        grdRuleConditions.DataBind();
    }

    protected void grdRules_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow grdRow = null;
        DataRules data = DataAccess.DataRulesDao;
        Hashtable prms = new Hashtable();
        XPRule item = new XPRule();

        if (e.CommandSource is LinkButton)
        {
            grdRow = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            prms.Add("@RuleID", grdRow.Cells[2].Text);
            item = data.GetRule(prms);
            grdRules.SelectedIndex = grdRow.RowIndex;
        }
        else
            return;

        switch (e.CommandName)
        {
            case "EditRule":
                dlgConfiguration.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                btnAdd.Enabled = true;
                RuleName.Text = item.RuleName;
                RuleDescription.Text = item.RuleDescription;
                ResponseMessage.Text = item.ResponseMessage;
                grdRuleConditions.DataSource = item.RuleConditions;
                grdRuleConditions.DataBind();
                RulesID.Value = item.RuleID.ToString();
                lblMessage.Text = "";
                FieldValue.Text = "";
                ListHandler.ListFindItem(FieldName, "-1");
                ListHandler.ListFindItem(FieldComparison, "-1");

                if (grdRuleConditions.EditIndex >= 0)
                    grdRuleConditions.EditIndex = -1;
                LoadRuleconditions();
                ListHandler.ListFindItem(RuleAction, item.RuleAction.ToString());
                break;
            case "DeleteRule":
                item.Active = false;
                item.DateDeleted = DateTime.Today;
                item.UserDeleted = UserSessions.CurrentUser.UserName;
                UpdateRulePriority(item);
                UpdateRule(item);

                LoadRules();
                break;
            case "DisableRule":
                item.DateDisabled = DateTime.Today;
                item.UserDisabled = UserSessions.CurrentUser.UserName;
                UpdateRule(item);
                LoadRules();
                
                break;
            case "EnableRule":
                item.DateDisabled = DateTime.MinValue;
                item.UserDisabled = "";
                UpdateRule(item);
                LoadRules();
                break;
        }
    }

    protected void grdRules_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataSet dsRuleConditions = new DataSet();
        Hashtable prms = new Hashtable();
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:

                prms.Add("@RuleID", e.Row.Cells[2].Text);
                dsRuleConditions = DataAccess.DataRulesDao.GetRuleConditions(prms);
                if (dsRuleConditions.Tables.Count > 0)
                {
                    ((GridView)e.Row.FindControl("gvConditions")).DataSource = dsRuleConditions;
                    ((GridView)e.Row.FindControl("gvConditions")).DataBind();
                }
                ((HtmlImage)e.Row.FindControl("img3")).Attributes.Add("onclick", "CollapseExpand('" + e.Row.Cells[2].Text + "',null,'" + ((HtmlImage)e.Row.FindControl("img3")).ClientID + "')");
                ((HtmlImage)e.Row.FindControl("img1")).Attributes.Add("onclick", "PriorityDown('" + e.Row.Cells[2].Text + "','" + e.Row.RowIndex + "');");
                ((HtmlImage)e.Row.FindControl("img2")).Attributes.Add("onclick", "PriorityUp('" + e.Row.Cells[2].Text + "','" + e.Row.RowIndex + "');");

                if (string.IsNullOrEmpty(DataBinder.Eval(e.Row.DataItem, "DateDisabled").ToString()) || (DataBinder.Eval(e.Row.DataItem, "DateDisabled").ToString() == DateTime.MinValue.ToString()))
                {
                    ((LinkButton)e.Row.FindControl("lnkDisable")).CommandName = "DisableRule";
                    ((LinkButton)e.Row.FindControl("lnkEdit")).Enabled = true;
                    ((Image)e.Row.FindControl("Img5")).ImageUrl = "~/Images/Disable.JPG";
                    ((Image)e.Row.FindControl("Img5")).ToolTip = "Disable";
                }
                else
                {
                    ((LinkButton)e.Row.FindControl("lnkDisable")).CommandName = "EnableRule";
                    ((LinkButton)e.Row.FindControl("lnkEdit")).Enabled = false;
                    ((Image)e.Row.FindControl("Img5")).ImageUrl = "~/Images/check.png";
                    ((Image)e.Row.FindControl("Img5")).ToolTip = "Enable";
                }
                break;
        }
    }

    protected void grdRuleConditions_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            //Build custom header.
            GridView oGridView = (GridView)sender;
            GridViewRow oGridViewRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell oTableCell = new TableCell();

            //Add Today
            oTableCell.Text = "Rule Condition(s)";
            oTableCell.ColumnSpan = grdRuleConditions.Columns.Count;
            oTableCell.BackColor = System.Drawing.Color.FromName("#e5e5e5");
            oTableCell.BorderWidth = new Unit("1px");
            oTableCell.BorderStyle = BorderStyle.Solid;
            oTableCell.HorizontalAlign = HorizontalAlign.Center;
            oTableCell.Font.Bold = true;
            oTableCell.Font.Name = "Verdana";
            oTableCell.Font.Size = FontUnit.XSmall;
            oGridViewRow.Cells.Add(oTableCell);
            oGridView.Controls[0].Controls.AddAt(0, oGridViewRow);
        }
    }

    protected void btnCreate_Click(object sender, EventArgs e)
    {
        dlgConfiguration.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        btnAdd.Enabled = false;
        RuleName.Text = string.Empty;
        RuleDescription.Text = string.Empty;
        FieldValue.Text = string.Empty;
        FieldName.SelectedIndex = 0;
        RuleAction.SelectedIndex = 0;
        FieldComparison.SelectedIndex = 0;
        ResponseMessage.Text = "";
        grdRuleConditions.DataSource = null;
        grdRuleConditions.DataBind();
        lblMessage.Text = "";
    }

    protected void btnImg1_Click(object sender, EventArgs e)
    {
        //Decreasing Priority
        XPRule rule = new XPRule();
        DataRules data = DataAccess.DataRulesDao;
        Hashtable prms = new Hashtable();
        foreach (GridViewRow row in grdRules.Rows)
        {
            if (row.Cells[2].Text == this.RuleID.ToString())
            {
                if (row.RowIndex != grdRules.Rows.Count - 1)
                {
                    prms.Add("@RuleID", this.RuleID);
                    rule = data.GetRule(prms);
                    rule.Priority = Convert.ToInt32(grdRules.Rows[row.RowIndex + 1].Cells[1].Text);
                    UpdateRule(rule);
                    prms.Clear();
                    prms.Add("@RuleID", grdRules.Rows[row.RowIndex + 1].Cells[2].Text);
                    rule = data.GetRule(prms);
                    rule.Priority = Convert.ToInt32(grdRules.Rows[row.RowIndex].Cells[1].Text);
                    UpdateRule(rule);
                }
                break;
            }
        }
        LoadRules();
    }

    protected void btnImg2_Click(object sender, EventArgs e)
    {
        //Increasing Priority
        XPRule rule = new XPRule();
        DataRules data = DataAccess.DataRulesDao;
        Hashtable prms = new Hashtable();
        foreach (GridViewRow row in grdRules.Rows)
        {
            if (row.Cells[2].Text == this.RuleID.ToString())
            {
                if (row.RowIndex != 0)
                {
                    prms.Add("@RuleID", this.RuleID);
                    rule = data.GetRule(prms);
                    rule.Priority = Convert.ToInt32(grdRules.Rows[row.RowIndex - 1].Cells[1].Text);
                    UpdateRule(rule);
                    prms.Clear();
                    prms.Add("@RuleID", grdRules.Rows[row.RowIndex - 1].Cells[2].Text);
                    rule = data.GetRule(prms);
                    rule.Priority = Convert.ToInt32(grdRules.Rows[row.RowIndex].Cells[1].Text);
                    UpdateRule(rule);
                }
                break;
            }
        }
        LoadRules();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        DataRules data = DataAccess.DataRulesDao;
        XPRule rule = new XPRule();
        Hashtable prms = new Hashtable();
        int isTrue = -1;

        if (btnAdd.Enabled)
        {
            prms.Add("@RuleID", this.RuleID);
            rule = data.GetRule(prms);
            FormBinding.BindControlsToObject(rule, pnlDetail);
            isTrue = UpdateRule(rule);
            if (AddRuleconditions(rule.RuleID))
                lblMessage.Text = "  Rule Saved Successfully<br/>";
        }
        else
        {
            FormBinding.BindControlsToObject(rule, pnlDetail);
            isTrue = AddRule(rule);
            if (isTrue != -1)
            {
                if (AddRuleconditions(rule.RuleID))
                    lblMessage.Text = "  Rule Saved Successfully<br/>";
            }
        }

        LoadRules();
        if (grdRuleConditions.EditIndex >= 0)
            grdRuleConditions.EditIndex = -1;
        LoadRuleconditions();
        dlgConfiguration.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {
        dlgConfiguration.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        AddRuleconditions(Convert.ToInt32(RulesID.Value));
        if (grdRuleConditions.EditIndex >= 0)
            grdRuleConditions.EditIndex = -1;
        LoadRuleconditions();
        ListHandler.ListFindItem(FieldName, "-1");
        ListHandler.ListFindItem(FieldComparison, "0");
        FieldValue.Text = ""; 
    }

    public int AddRule(XPRule rule)
    {
        DataRules data = DataAccess.DataRulesDao;
        rule.MerchantID = Convert.ToInt32(UserSessions.CurrentMerchant.ID);
        rule.UserCreated = UserSessions.CurrentUser.UserName;
        rule.DateCreated = DateTime.Today;
        if (rule.RuleName != string.Empty)
        {
            data.InsertRule(rule);
            return rule.RuleID;
        }
        return -1;
    }

    public int UpdateRule(XPRule rule)
    {
        DataRules data = DataAccess.DataRulesDao;
        return data.UpdateRule(rule);
    }

    public void UpdateRulePriority(XPRule rule)
    {
        DataRules data = DataAccess.DataRulesDao;
        data.UpdateRulePriority(rule); 
    }

    public int UpdateRuleCondition(XPCondition ruleCon)
    {
        DataRules data = DataAccess.DataRulesDao;
        return data.UpdateRuleCondition(ruleCon);
    }

    public bool AddRuleconditions(int ruleID)
    {
        DataRules data = DataAccess.DataRulesDao;
        XPCondition ruleCond = new XPCondition();
        lblMessage.Text = "";
        FormBinding.BindControlsToObject(ruleCond, pnlDetail);
        ruleCond.FieldName = FieldName.SelectedItem.Text;
        ruleCond.RuleID = ruleID;

        if ((ruleCond.FieldName != string.Empty && ruleCond.FieldName != "-1") && ruleCond.FieldValue != string.Empty)
        {
            if (validateField(FieldName.SelectedValue, ruleCond.FieldValue))
            {
                data.InsertRuleCondition(ruleCond);
                return true;
            }
        }
        return false;
    }

    private bool validateField(string FieldID,string FieldValue)
    {
        Hashtable prms = new Hashtable();
        String ZipRegex = string.Empty;
        DataRules data = DataAccess.DataRulesDao;

        prms.Add("@FieldID", FieldID);
        DataTable dt = data.GetFieldName(prms);

        switch ((XPRuleDataTypes)Convert.ToInt32(dt.Rows[0].ItemArray[2].ToString()))
        {
            case XPRuleDataTypes.Decimal:
                ZipRegex = @"^\$?\d+(\.(\d{2}))?$";
                if (!Regex.IsMatch(FieldValue, ZipRegex))
                {
                    lblMessage.Text = "  Invalid Field Value";
                    return false;
                }
                break;
            case XPRuleDataTypes.IPAddress:
                ZipRegex = @"^([1-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5])(\.([0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5])){3}$";
                if (!Regex.IsMatch(FieldValue, ZipRegex))
                {
                    lblMessage.Text = "  Invalid Field Value";
                    return false;
                }
                break;
            case XPRuleDataTypes.String:
                break;
            default:
                break;
        }
        return true;
    }

    protected void grdRuleConditions_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        //Delete the Rulecondition
        DataRules data = DataAccess.DataRulesDao;
        IList<XPCondition> ruleCon;
        Hashtable prms = new Hashtable();
        prms.Add("@ConditionID", grdRuleConditions.DataKeys[e.RowIndex].Values[0].ToString());
        ruleCon = data.GetConditions(prms);
        ruleCon[0].Active = false;
        this.UpdateRuleCondition(ruleCon[0]);
        LoadRuleconditions();
    }

    protected void grdRuleConditions_RowEditing(object sender, GridViewEditEventArgs e)
    {
        string fieldname = ((Label)grdRuleConditions.Rows[e.NewEditIndex].Cells[0].FindControl("lblField")).Text;
        string lbloperator = ((Label)grdRuleConditions.Rows[e.NewEditIndex].Cells[0].FindControl("lblOperator")).Text;

        grdRuleConditions.EditIndex = e.NewEditIndex;
        LoadRuleconditions();
        DropDownList dpFieldName = (DropDownList)grdRuleConditions.Rows[e.NewEditIndex].Cells[0].FindControl("dpFieldName");
        DropDownList dpFieldComparison = (DropDownList)grdRuleConditions.Rows[e.NewEditIndex].FindControl("dpFieldComparison");

        LookupHandler.LoadFieldNames(dpFieldName);
        LookupHandler.LoadRuleOperators(dpFieldComparison);

        ListHandler.ListFindItem(dpFieldName, dpFieldName.Items.FindByText(fieldname).Value);
        ListHandler.ListFindItem(dpFieldComparison, dpFieldComparison.Items.FindByText(lbloperator).Value);
    }

    protected void grdRuleConditions_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        // update the rule condition
        XPCondition ruleCon = new XPCondition();
        DataRules data = new DataRules();
        Hashtable prms = new Hashtable();
        prms.Add("@ConditionID", grdRuleConditions.DataKeys[e.RowIndex].Values[0].ToString());
        ruleCon = data.GetConditions(prms)[0];

        TextBox dpFieldValue = (TextBox)grdRuleConditions.Rows[e.RowIndex].FindControl("dpFieldValue");
        DropDownList dpFieldName = (DropDownList)grdRuleConditions.Rows[e.RowIndex].FindControl("dpFieldName");
        DropDownList dpFieldComparison = (DropDownList)grdRuleConditions.Rows[e.RowIndex].FindControl("dpFieldComparison");

        ruleCon.FieldComparison = Convert.ToInt32(dpFieldComparison.SelectedValue);
        ruleCon.OperatorName = dpFieldComparison.SelectedItem.Text;
        ruleCon.FieldName = dpFieldName.SelectedItem.Text;
        ruleCon.FieldValue = dpFieldValue.Text;
        ruleCon.Active = true;
        ruleCon.FieldID = Convert.ToInt32(dpFieldName.SelectedItem.Value);

        if (validateField(ruleCon.FieldID.ToString(), ruleCon.FieldValue))
        {
            this.UpdateRuleCondition(ruleCon);
        }
        grdRuleConditions.EditIndex = -1;
        LoadRuleconditions();
    }

    protected void grdRuleConditions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdRuleConditions.EditIndex = -1;
        LoadRuleconditions();
    }

    protected void grdRuleConditions_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataSet dsRuleConditions = new DataSet();
        Hashtable prms = new Hashtable();
        switch (e.Row.RowType)
        {
            case DataControlRowType.DataRow:
                Image btn = (Image)e.Row.Cells[3].Controls[2];
                if (btn.AlternateText == "Delete")
                    btn.Attributes.Add("onclick", "if(!confirm('Are you certain you want to delete this condition?')) return false;");
                break;
        }
    }
}
