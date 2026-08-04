using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

internal class FXPConfiguration
{
    public const string CSS_SLIDER_ON = "fxpslideron";
    public const string CSS_SLIDER_OFF = "fxpslideroff";
    public const string BTN_DISABLE = "buttondisabled";
    public const string BTN_ENABLE = "button";

    /// <summary>
    /// This method will return the first rule set that contains a filter and threshold match. This method is
    /// primarily used for the Basic version of Fraud XP to retrieve an FXP configuration. This method can be
    /// deprecated once we move to .NET 4.0 and are able to use LINQ for in collection querying
    /// </summary>
    /// <param name="app"></param>
    /// <param name="type"></param>
    /// <param name="threshold"></param>
    /// <returns></returns>
    public static FXPRuleSet GetRuleSetByFilterAndThreshold(MerchantApp app, FilterType type, object threshold)
    {
        foreach (FXPRuleSet rs in app.FXPRuleSets)
        {
            foreach (FXPRule rule in rs.FXPRules)
            {
                if (rule.Filter == type && threshold.Equals(rule.Threshold))
                    return rs;
            }
        }

        return null;
    }

    /// <summary>
    /// Thie metho will return the first rule set that contains a filter match. Used for Basic version
    /// of Fraud XP. Will be deprecated when platform is migrated to .NET 4.0
    /// </summary>
    /// <param name="app"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public static FXPRuleSet GetRuleSetByFilter(MerchantApp app, FilterType type)
    {
        foreach (FXPRuleSet rs in app.FXPRuleSets)
        {
            foreach (FXPRule rule in rs.FXPRules)
            {
                if (rule.Filter == type)
                    return rs;
            }
        }

        return null;
    }

    public static void ShowBasicFXPRule(MerchantApp app, FXPMerchantFilter filter, DropDownList ddList, LinkButton lnkBtn, TextBox txt, bool edit)
    {
        FXPRuleSet rs = FXPConfiguration.GetRuleSetByFilter(app, filter.Filter);

        if (rs != null)
        {
            lnkBtn.CommandArgument = rs.Enabled.ToString();
            lnkBtn.CssClass = (rs.Enabled) ? CSS_SLIDER_ON : CSS_SLIDER_OFF;

            if (!rs.Action.ToString().Equals("0"))
                ddList.SelectedValue = rs.Action.ToString();

            if (txt != null && !string.IsNullOrEmpty(rs.FXPRules[0].Threshold.ToString()))
                txt.Text = CommonUtility.Util.if_s(rs.FXPRules[0].Threshold);
        }
        else if (filter != null && filter.GlobalEnabled)
        {
            lnkBtn.CommandArgument = "False";
            lnkBtn.CssClass = CSS_SLIDER_OFF;
            ddList.SelectedValue = "19";
        }
        else
        {
            //need to check to see if filter is enabled
            lnkBtn.CommandArgument = "False";
            lnkBtn.CssClass = CSS_SLIDER_OFF;
        }

        lnkBtn.Enabled = edit;
    }

    public static void ShowBasicFXPRule(MerchantApp app, FXPMerchantFilter filter, DropDownList ddList, DropDownList threshold, LinkButton lnkBtn, bool edit)
    {
        FXPRuleSet rs = FXPConfiguration.GetRuleSetByFilter(app, filter.Filter);

        if (rs != null)
        {
            lnkBtn.CommandArgument = rs.Enabled.ToString();
            lnkBtn.CssClass = (rs.Enabled) ? CSS_SLIDER_ON : CSS_SLIDER_OFF;

            if (!rs.Action.ToString().Equals("0"))
                ddList.SelectedValue = rs.Action.ToString();

            if (threshold != null && !string.IsNullOrEmpty(rs.FXPRules[0].Threshold.ToString()))
                threshold.SelectedValue = CommonUtility.Util.if_s(rs.FXPRules[0].Threshold);
        }
        else if (filter != null && filter.GlobalEnabled)
        {
            lnkBtn.CommandArgument = "False";
            lnkBtn.CssClass = CSS_SLIDER_OFF;
            ddList.SelectedValue = "19";

            if (threshold != null)
                threshold.SelectedIndex = 0;
        }
        else
        {
            //need to check to see if filter is enabled
            lnkBtn.CommandArgument = "False";
            lnkBtn.CssClass = CSS_SLIDER_OFF;
        }

        lnkBtn.Enabled = edit;
    }

    public static void ShowBasicFXPRule(FXPRuleSet rs, DropDownList ddList, LinkButton lnkBtn, TextBox txt, bool edit)
    {
        if (rs != null)
        {
            lnkBtn.CommandArgument = rs.Enabled.ToString();
            lnkBtn.CssClass = (rs.Enabled) ? CSS_SLIDER_ON : CSS_SLIDER_OFF;

            if (!rs.Action.ToString().Equals("0"))
                ddList.SelectedValue = rs.Action.ToString();

            if (txt != null && !string.IsNullOrEmpty(rs.FXPRules[0].Threshold.ToString()))
                txt.Text = CommonUtility.Util.if_s(rs.FXPRules[0].Threshold);
        }
        else
        {
            //need to check to see if filter is enabled
            lnkBtn.CommandArgument = "False";
            lnkBtn.CssClass = CSS_SLIDER_OFF;
            ddList.SelectedValue = "19";
        }

        lnkBtn.Enabled = edit;
    }

    public static bool SaveBasicFXPRule(MerchantApp app, FilterType fType, Operator op, string threshold, DropDownList ddl, bool enabled, string user)
    {
        return SaveBasicFXPRule(app, fType, op, threshold, Convert.ToInt32(ddl.SelectedValue), enabled, user, false);
    }

    public static bool SaveBasicFXPRule(MerchantApp app, FilterType fType, Operator op, string threshold, int action, bool enabled, string user)
    {
        return SaveBasicFXPRule(app, fType, op, threshold, action, enabled, user, false);
    }

    /// <summary>
    /// Saves basic FXP rule set. A basic rule set is a rule set with only one rule. An advanced rule set will
    /// have one or more rules in a rule set.
    /// </summary>
    /// <param name="app">merchant app</param>
    /// <param name="fType">the filter type</param>
    /// <param name="op">the operator to assign to a filter comparison</param>
    /// <param name="threshold">the threshold value for the rule</param>
    /// <param name="action">the action code (review = 33, decline = 19) assigned to the rule set</param>
    /// <param name="enabled">true to enable rule set</param>
    /// <param name="user">the user login that modified this rule set</param>
    /// <param name="findByThreshold">true to retrieve the rule set by threshold value and filter type from merchant's FXP configuration</param>
    /// <returns></returns>
    public static bool SaveBasicFXPRule(MerchantApp app, FilterType fType, Operator op, string threshold, int action, bool enabled, string user, bool findByThreshold)
    {
        bool saved = false;

        FXPRuleSet rs;

        if(findByThreshold)
            rs = FXPConfiguration.GetRuleSetByFilterAndThreshold(app, fType, threshold);
        else
            rs = FXPConfiguration.GetRuleSetByFilter(app, fType);

        if (rs != null)
        {
            //update fxp rule set
            rs.Clone();

            rs.Action = action;
            rs.Enabled = enabled;

            foreach (FXPRule rule in rs.FXPRules)
            {
                rule.Clone();

                if (rule.Filter == fType)
                    rule.Threshold = threshold;
            }

            saved = DataMerchantApp.GetInstance().SaveMerchantAppFXPRuleSet(rs, user) > 0;
        }
        else
        {
            //insert fxp rule set
            rs = new FXPRuleSet();
            rs.Clone();

            rs.MerchantID = int.Parse(app.ID);
            rs.Action = action;
            rs.Enabled = enabled;

            FXPRule rule = new FXPRule();
            rule.Clone();

            rule.FilterID = (int)fType;
            rule.Threshold = threshold;
            rule.Operator = (byte)op;

            rs.FXPRules.Add(rule);

            saved = DataMerchantApp.GetInstance().SaveMerchantAppFXPRuleSet(rs, user) > 0;
        }

        if (saved)
        {
            SaveLog(rs.GetDifferences());

            foreach (FXPRule rule in rs.FXPRules)
            {
                SaveLog(rule.GetDifferences());
            }
        }

        return saved;
    }

    public static bool DeleteBasicFXPRule(FXPRuleSet rs, string user)
    {
        bool deleted = DataMerchantApp.GetInstance().DeleteMerchantAppFXPRuleSet(rs, user) > 0;

        if (deleted)
        {
            string differenceLog = string.Format("Deleted Fraud XP Filter '{0}' with Threshold '{1}'.", rs.FXPRules[0].Filter.ToString(), rs.FXPRules[0].Threshold);

            SaveLog(differenceLog);
        }

        return deleted;
    }

    private static void SaveLog(string DifferenceLog)
    {
        if (!string.IsNullOrEmpty(DifferenceLog))
        {
            DataUser.GetInstance().InsertChangeLog(UserSessions.CurrentMerchant.BusinessDBAName
                , UserSessions.CurrentUser.UserName
                , UserSessions.CurrentMerchant.MerchantAppUID
                , Convert.ToInt32(UserSessions.CurrentMerchant.ID)
                , "FraudXP"
                , DifferenceLog
                , UserSessions.PortalUID
                );
        }
    }
}
