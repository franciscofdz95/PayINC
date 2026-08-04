using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Reflection;

namespace PaymentXP.WebControls.Editor
{
    [ParseChildren(false)]
    [PersistChildren(true)]
    [assembly: WebResource("PaymentXP.WebControls.fonts.fontawesome-webfont.eot", "application/vnd.ms-fontobject")]
    [assembly: WebResource("PaymentXP.WebControls.fonts.fontawesome-webfont.svg", "image/svg+xml")]
    [assembly: WebResource("PaymentXP.WebControls.fonts.fontawesome-webfont.ttf", "application/x-font-truetype")]
    [assembly: WebResource("PaymentXP.WebControls.fonts.fontawesome-webfont.woff", "application/x-font-woff")]
    [assembly: WebResource("PaymentXP.WebControls.fonts.fontawesome-webfont.otf", "application/x-font-opentype")]
    [assembly: WebResource("PaymentXP.WebControls.css.font-awesome.min.css", "text/css", PerformSubstitution = true)]
    public partial class wucRDRProductRulesSetup : UserControlBase
    {
        //private readonly User UseSession;
        //private readonly IList<string> AllowedRoles;

        public List<REF_Attribute> AttributesRules { get; private set; }
        public List<REF_Operator> Operators { get; private set; }
        public List<REF_AttributeUIControlValue> AttributeControlValues { get; private set; }
        public bool SendChangesRules_Visible
        {
            get { return SendChangesRules.Visible; }
            set { SendChangesRules.Visible = value; }
        }
        public bool SendChangesRules_Enabled
        {
            get { return SendChangesRules.Enabled; }
            set { SendChangesRules.Enabled = value; }
        }

        private bool _isSubcribed;
        public bool IsSubcribed
        {
            get { return bool.TryParse(Subcribed.Value, out _isSubcribed) && _isSubcribed; }
            set { Subcribed.Value = value.ToString(); }
        }
        public string SubscribeButton_Id
        {
            get { return SubscribeButtonId.Value; }
            set { SubscribeButtonId.Value = value; }
        }

        private int _maxRulesUI;
        public int MaxRulesUI
        {
            get
            {
                return int.TryParse(maxRules.Value, out _maxRulesUI) ? _maxRulesUI : 0;
            }
            set { maxRules.Value = value.ToString(); }
        }

        private bool _readOnlyMode;
        public bool ReadOnlyMode
        {
            get { return bool.TryParse(readOnlyMode.Value, out _readOnlyMode) && _readOnlyMode; }
            set { readOnlyMode.Value = value.ToString(); }
        }


        public string MessageBottom_text
        {
            get { return messageBottom_text.Value; }
            set { messageBottom_text.Value = value; }
        }

        private bool _messageBottom_visible;

        public bool MessageBottom_Visible
        {
            get { return bool.TryParse(messageBottom_visible.Value, out _messageBottom_visible) && MessageBottom_Visible; }
            set { messageBottom_visible.Value = value.ToString(); }
        }

        private double _attributes_Height;
        public double Attributes_Height
        {
            get
            {
                double.TryParse(attributes_Height.Value, out _attributes_Height);
                return _attributes_Height;
            }
            set { attributes_Height.Value = value.ToString(); }
        }

        public static List<REF_Attribute> GetAttributesRules()
        {
            return DataRDR.GetAttributes();
        }
        public static List<REF_Operator> GetOperators()
        {
            return DataRDR.GetOperators();
        }
        public static List<REF_AttributeUIControlValue> GetAttributeControlValues()
        {
            return DataRDR.GetControlValues();
        }
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            // DM-3477 .- Get Attributes, Operators and Values for UI
            AttributesRules = DataRDR.GetAttributes();
            Operators = DataRDR.GetOperators();
            AttributeControlValues = DataRDR.GetControlValues();

            #region Controls

            SendChangesRules = (LinkButton)this.FindControl("SendChangesRules");
            SendChangesRules.ClientIDMode = ClientIDMode.Static;
            (SendChangesRules as LinkButton).Click += SendChangesRules_Click;

            ParentUrlBase = (HiddenField)this.FindControl("ParentUrlBase");
            ParentUrlBase.ClientIDMode = ClientIDMode.Static;

            SubscribeButtonId = (HiddenField)this.FindControl("SubscribeButtonId");
            SubscribeButtonId.ClientIDMode = ClientIDMode.Static;

            Subcribed = (HiddenField)this.FindControl("Subcribed");
            Subcribed.ClientIDMode = ClientIDMode.Static;

            maxRules = (HiddenField)this.FindControl("maxRules");
            maxRules.ClientIDMode = ClientIDMode.Static;

            readOnlyMode = (HiddenField)this.FindControl("readOnlyMode");
            readOnlyMode.ClientIDMode = ClientIDMode.Static;

            messageBottom_text = (HiddenField)this.FindControl("messageBottom_text");
            messageBottom_text.ClientIDMode = ClientIDMode.Static;

            messageBottom_visible = (HiddenField)this.FindControl("messageBottom_visible");
            messageBottom_visible.ClientIDMode = ClientIDMode.Static;

            attributes_Height = (HiddenField)this.FindControl("attributes_Height");
            attributes_Height.ClientIDMode = ClientIDMode.Static;

            #endregion

            ParentUrlBase.Value = this.Parent.ResolveClientUrl(this.Parent.Page.AppRelativeVirtualPath);
        }
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            RegisterClientStyleResource(this.GetType(), "PaymentXP.WebControls.css.font-awesome.min.css");
            RegisterClientStyleResource(this.GetType(), "PaymentXP.WebControls.css.StyleCustom.css");
            Page.ClientScript.RegisterClientScriptResource(this.GetType(), "PaymentXP.WebControls.js.ProductsRules.js");
        }

        public event EventHandler SendChangesRulesClick;
        protected void SendChangesRules_Click(object sender, EventArgs e)
        {
            if (SendChangesRulesClick != null)
            {
                SendChangesRulesClick(this, EventArgs.Empty);
            }
        }

        protected override void WireControls(System.Web.UI.Control userControl) { }

        protected void RegisterClientStyleResource(Type type, string resourceName)
        {
            Page.ClientScript.RegisterClientScriptBlock(type, resourceName, "<link href=" + Page.ClientScript.GetWebResourceUrl(type, resourceName) + " rel=\"stylesheet\" type=\"text/css\" />", false);
        }

        public  static List<ProductRule> GetRulesByProducID(ePortals Portal, int ProductId, int AgentID = 0, int MerchantId = 0, int FeeID = 0, int RetrievalID = 0)
        {
            List<ProductRule> _list = DataRDR.GetProductRules(ProductId, Portal, MerchantId, RetrievalID, AgentID, FeeID);
            if (_list != null && _list.Count > 0)
            {
                foreach (var item in _list)
                {
                    item.RuleDetails = DataRDR.GetProductRuleDetails(item.Id, Portal);
                }
            }
            if (_list == null || _list.Count == 0)
            {
                var _MerchantProductRule = new ProductRule(Portal)
                {
                    Id = 0,
                    Name = "Rule 1",
                    RuleDetails = new List<ProductRuleDetail>(),
                };
                _MerchantProductRule.RuleDetails.Add(new ProductRuleDetail(Portal)
                {
                    Id = 0,
                    AttributeId = 3,
                    OperatorId = 6,
                    UIControlId = 2,
                    ControlValueId = 0,
                    UIControlValue = "100",
                });
                _list = new List<ProductRule>();
                _list.Add(_MerchantProductRule);
            }
            return _list;
        }
        public static ProductRuleView SaveAllRules(ProductRuleView rules, string UserCreated, int ProductId, ePortals Portal, int MerchantId, int AgentId = 0, int RetrievalID = 0, int FeeID = 0)
        {
            #region SaveAddedRules
            if (rules.RulesAdd != null && rules.RulesAdd.Any())
            {
                foreach (var rule in rules.RulesAdd)
                {
                    rule.RetrievalID = RetrievalID;
                    rule.ProductId = ProductId;
                    rule.UserCreated = UserCreated;
                    rule.PortalId = (int)Portal;
                    rule.MerchantID = MerchantId;
                    rule.AgentID = AgentId;
                    rule.FeeId = FeeID;

                    rule.Id = DataRDR.InsertProductRule(rule);

                    if (rule.Id > 0 && rule.RuleDetails != null && rule.RuleDetails.Any())
                    {
                        foreach (var detail in rule.RuleDetails)
                        {
                            detail.ProductRuleId = rule.Id;
                            detail.UserCreated = UserCreated;
                            detail.PortalId = (int)Portal;
                            detail.Id = DataRDR.InsertProductRuleDetail(detail);
                        }
                    }
                }
            }
            #endregion

            List<ProductRule> _list = GetRulesByProducID(Portal, ProductId, AgentId, MerchantId, FeeID, RetrievalID);
            var ruleIds = _list.Select(x => x.Id).Distinct();
            var ruleDetailIds = _list.SelectMany(x => x.RuleDetails.Select(p => p.Id)).Distinct();

            #region SaveEditedRules
            if (rules.RulesEdit.IsValid(ruleIds, ruleDetailIds))
            {
                foreach (var rule in rules.RulesEdit)
                {
                    if (rule.RuleDetails != null && rule.RuleDetails.Any())
                    {
                        rule.UserModified = UserCreated;
                        rule.PortalId = (int)Portal;
                        DataRDR.UpdateProductRule(rule);

                        foreach (var detail in rule.RuleDetails.Where(p => p.Id > 0))
                        {
                            detail.ProductRuleId = rule.Id;
                            detail.UserModified = UserCreated;
                            detail.PortalId = (int)Portal;
                            DataRDR.UpdateProductRuleDetail(detail);
                        }

                        foreach (var detail in rule.RuleDetails.Where(p => p.Id == 0))
                        {
                            detail.ProductRuleId = rule.Id;
                            detail.UserCreated = UserCreated;
                            detail.PortalId = (int)Portal;
                            detail.Id = DataRDR.InsertProductRuleDetail(detail);
                        }
                    }
                }
            }
            #endregion

            #region DeleteRules
            if (rules.RulesDelete.IsValid(ruleIds))
            {
                foreach (var rule in rules.RulesDelete)
                {
                    DataRDR.DeleteProductRule(rule, UserCreated, Portal);
                    DataRDR.DeleteProductRuleDetail(0, UserCreated, Portal, rule);
                }

                if (rules.IsClearAllBtnClicked && (Portal == ePortals.ZEUS || Portal == ePortals.MERCHANT))
                {
                    DataRDR.InsertProductRuleHistory(new ProductRuleHistory
                    {
                        Portal = Portal,
                        MerchantId = MerchantId,
                        FilterId = ProductRuleHistoryFilter.Rules,
                        FieldId = 0,
                        FieldName = "Clear All",
                        Action = "Click",
                        OldValue = "0",
                        NewValue = "1",
                        UserCreated = UserCreated
                    });
                }
            }
            #endregion

            #region DeleteRuleDetails
            if (rules.DetailsDelete.IsValid(ruleDetailIds))
            {
                foreach (var detailID in rules.DetailsDelete)
                {
                    DataRDR.DeleteProductRuleDetail(detailID, UserCreated, Portal);
                }
            }
            #endregion

            return rules;
        }
        public void SetSubscribeID(string btn_ID)
        {
            SubscribeButtonId.Value = btn_ID;
        }
        public void SetButtonSubscribe(string status)
        {
            Subcribed.Value = status;
        }

        public void SetSubscribeButtonID(string ID)
        {
            SubscribeButtonId.Value = SubscribeButton_Id;
        }
        public void SetSubscribed(bool Subscribed)
        {
            IsSubcribed = Subscribed;
        }
    }
}