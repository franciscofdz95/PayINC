using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.WebControls.Editor;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data;
using System.Web.Services;

public partial class frmProducts : frmBaseDataEntry
{
    //private static List<REF_Attribute> _attributesRules;
    //private static List<REF_Operator> _operators;
    //private static List<REF_AttributeUIControlValue> _attributeControlValues;
    private const int _productID = 93;
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Master.SetTopMenu = Enums.eTopMenu.Products;

        bool perform = UserSessions.CurrentUser.IsInternal || UserSessions.CurrentUser.IsSuperUser;

        if (perform == false)
            Response.Redirect("~/frmNoAccess.aspx");

        this.wucProductSubscription1.MerchantID = int.Parse(UserSessions.CurrentMerchant.ID);
        this.wucProductSubscription1.PortalID = PaymentXP.BusinessObjects.Constants.MERCHANT_PORTAL;
        this.wucProductSubscription1.PrivateLabelUID = UserSessions.CurrentMerchant.PrivateLabelUID;
        this.wucProductSubscription1.UserUID = new Guid(UserSessions.CurrentUser.UID);
        
        //DM-3477
        if (!this.IsPostBack)
        {
            //_attributesRules = DataRDR.GetAttributes();
            //_operators = DataRDR.GetOperators();
            //_attributeControlValues = DataRDR.GetControlValues();
        }
    }

    public override void FormShow(string ID)
    {
        throw new NotImplementedException();
    }

    public override void FormClear()
    {
        throw new NotImplementedException();
    }

    public override bool FormSave()
    {
        throw new NotImplementedException();
    }

    public override void FormNew()
    {
        throw new NotImplementedException();
    }

    public override bool FormDelete()
    {
        throw new NotImplementedException();
    }

    public override bool FormDataCheck()
    {
        throw new NotImplementedException();
    }

    public override void FormCancel()
    {
        throw new NotImplementedException();
    }

    public override void ToggleButtons()
    {
        throw new NotImplementedException();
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