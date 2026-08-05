using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data.SqlClient;
using System.Web.Services;
using System.Linq;
using PaymentXP.WebControls.Editor;

public partial class frmRDRRules : frmBaseSearch
{
    private const int _productID = 93;
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.Home;
        this.Master.SetSideMenu = "RDR Rules";
        
    }

    [WebMethod]
    public static IReadOnlyList<REF_Attribute> GetRuleAttributes()
    {

        return wucRDRProductRulesSetup.GetAttributesRules();
    }

    [WebMethod]
    public static IReadOnlyList<REF_Operator> GetRuleOperators()
    {
        return wucRDRProductRulesSetup.GetOperators();
    }

    [WebMethod]
    public static IReadOnlyList<REF_AttributeUIControlValue> GetRuleControlValues()
    {
        return wucRDRProductRulesSetup.GetAttributeControlValues();
    }

    [WebMethod]
    public static IReadOnlyList<ProductRule> GetRulesByProducID()
    {
        List<ProductRule> _return = new List<ProductRule>();
        if (UserSessions.CurrentMerchant != null)
        {
            _return = wucRDRProductRulesSetup.GetRulesByProducID(ePortals.MERCHANT, _productID, 0, int.Parse(UserSessions.CurrentMerchant.ID), 0, 0);
        }
        return _return;
    }

    [WebMethod]
    public static ProductRuleView SaveAllRules(ProductRuleView rules)
    {
        ProductRuleView _return = rules;
        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentUser != null)
        {
            _return = wucRDRProductRulesSetup.SaveAllRules(rules, UserSessions.CurrentUser.UserName, _productID, ePortals.MERCHANT, int.Parse(UserSessions.CurrentMerchant.ID), 0, 0);
        }
        return _return;
    }



}