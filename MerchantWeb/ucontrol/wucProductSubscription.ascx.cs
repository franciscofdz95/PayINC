using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Data;
using System.Collections;
using System.Text;
using PaymentXP.Facade;
using System.Configuration;

/// <summary>
/// Given Merchant and Portal, this control pulls its own Merchant to set important identifiers (MerchantAppUID, AgentUID, etc)
/// </summary>
public partial class wucProductSubscription : System.Web.UI.UserControl
{
    #region Properties

    public int MerchantID { get; set; }
    public int PortalID { get; set; }
    public string PrivateLabelUID { get; set; }
    public Guid UserUID { get; set; }
    private bool isCompassMerchant { get; set; }

    private MerchantApp Merchant = null;

    private List<PaymentXP.BusinessObjects.Subscription> SubscriptionList = null;


    #endregion

    #region Constants

    const string VS_KEY_CONTROL_STATE = "ControlState";
    const string VS_KEY_PRODUCT_ID = "ProductID";
    private const string RDR_PRODUCT_ID = "92";
    private const string RDR_SETUP_PRODUCT_ID = "93";
    private readonly IReadOnlyList<int> rdrproducts = new List<int>() { 92, 93 };

    #endregion

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        this.NoData.Visible = false;

        this.ClearErrorPanel();

        if (MerchantID < 1)
        {
            throw new ArgumentNullException("MerchantID is Null");
        }

        this.Merchant = DataMerchantApp.GetInstance().GetMerchantApp(this.MerchantID);

        if (this.Merchant != null)
        {
            isCompassMerchant = (this.Merchant.AuthPlatformUID.ToUpper() == AuthorizationPlatforms.Compass
          && this.Merchant.SettlePlatformUID.ToUpper() == SettlementPlatforms.North);
            //wucMerchantProductRuleSetup1.SendChangesRulesClick += new EventHandler(wucMerchantProductRuleSetup_SendChangesRules);
            WucRDRProductRulesSetup1.SendChangesRulesClick += new EventHandler(wucMerchantProductRuleSetup_SendChangesRules);
            WucRDRProductRulesSetup1.MaxRulesUI = 3;
            WucRDRProductRulesSetup1.SendChangesRules_Visible = false;

        }

        if (!Page.IsPostBack)
        {
            this.InitializeControl();

            this.DisplayPanel(ProductListPanel);
            this.ProductList_Load();
        }
        else
        {
            if (Request["__EVENTARGUMENT"] != null &&
                Request["__EVENTARGUMENT"] != string.Empty)
            {
                ViewState[VS_KEY_PRODUCT_ID] = int.Parse(Request["__EVENTARGUMENT"].ToString());
                this.DisplayPanel(ProductDetailPanel);
                this.DisplayProductDetails("");
            }
        }
    }

    private void ClearErrorPanel()
    {
        this.ErrorPanel.Visible = false;
        this.ErrorMessage.Text = "";
    }

    #endregion

    #region Helper Functions
    //***************************************************
    private void ProductList_Load()
    {
        this.GetSubscriptionList();

        if (!Page.IsPostBack)
        {
            this.PopulateGrid();
        }
    }

    public void DisplayPanel(Panel ctrl)
    {
        ProductListPanel.Visible = false;
        ProductDetailPanel.Visible = false;
        ConfirmationPanel.Visible = false;
        WucRDRProductRulesSetup1.Visible = false;
        ctrl.Visible = true;
    }

    private string GetContractLink(List<Product> productList)
    {
        Product product = productList.FirstOrDefault(x => x.ProductId == int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString()));

        if (product != null)
        {
            if (product.Contract != null)
            {
                if (UserSessions.PrivateLabelUID != null)
                {
                    switch (UserSessions.PrivateLabelUID.ToUpper())
                    {
                        case PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_SECUREDACH:
                            return "";

                        case PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_EMC2BILING:
                            return "";

                        case PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_DEPOSITCHECKS:
                            return "";

                        case PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_AVANTUSMERCHANTSOLUTIONS:
                            return String.Format("<a target='_blank' href='{0}forms/Avantus/{1}'>Terms & Conditions</a>", WebUtil.GetBaseUrl(), product.Contract.Url);

                        case PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_GUARDIAN:
                            return String.Format("<a target='_blank' href='{0}forms/Guardian/{1}'>Terms & Conditions</a>", WebUtil.GetBaseUrl(), product.Contract.Url);

                        case PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_BLUEDOG:
                            return String.Format("<a target='_blank' href='{0}forms/BlueDog/{1}'>Terms & Conditions</a>", WebUtil.GetBaseUrl(), product.Contract.Url);

                        case PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_MCALLISTER:
                            return String.Format("<a target='_blank' href='{0}forms/McAllister/{1}'>Terms & Conditions</a>", WebUtil.GetBaseUrl(), product.Contract.Url);

                        case PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_CAPO:
                            return "";

                        default:
                            return String.Format("<a target='_blank' href='{0}forms/Meritus/{1}'>Terms & Conditions</a>", WebUtil.GetBaseUrl(), product.Contract.Url);
                    }
                }
                else
                {
                    if (product.ProductId == 92 || product.ProductId == 93)
                    {
                        return String.Format("<a target='_blank' href='{0}/{1}' onclick='Unlock()'>Terms & Conditions</a>", WebUtil.GetBaseUrl(), product.Contract.Url);
                    }
                    else
                    {
                        return String.Format("<a target='_blank' href='{0}forms/Meritus/{1}' onclick='Unlock()'>Terms & Conditions</a>", WebUtil.GetBaseUrl(), product.Contract.Url);
                    }
                }
            }
        }

        return "<a href='#'>Terms & Conditions</a>";
    }
    //***************************************************
    #endregion

    #region ProductList

    private void GetSubscriptionList(bool forceRefresh = false)
    {
        if (forceRefresh || SubscriptionList == null)
        {
            SubscriptionList = PaymentXP.DataObjects.DataProduct.GetMerchantCurrentProductSubscriptionList(int.Parse(this.Merchant.ID));
        }
    }

    private void PopulateGrid()
    {
        List<Product> productList = DataProduct.GetProductList(true);

        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("ProductID", typeof(System.Int32)));
        dt.Columns.Add(new DataColumn("Name", typeof(System.String)));
        dt.Columns.Add(new DataColumn("Description", typeof(System.String)));

        DataRow row = null;
        foreach (var x in productList)
        {
            if (!x.IsActive) { continue; }
            if (!x.IsVisibleOnPortal(this.PortalID)) { continue; }

            //hide products that we don't show on private labeled merchants
            if (PrivateLabelUID != string.Empty)
            {
                if (!x.IsVisibleOnPrivateLabel)
                {
                    continue;
                }
            }

            //hide Links that we don't show on MeritCard private labeled merchants
            if (UserSessions.CurrentPrivateLabel != null)
            {
                if (UserSessions.CurrentPrivateLabel.UID.ToUpper() == PrivateLabel.PRIVATELABEL_MID)
                {
                    if (x.Key == "CBMS")
                    {
                        row = dt.NewRow();
                        row["ProductID"] = x.ProductId;
                        row["Name"] = x.Name;
                        row["Description"] = x.Description;
                        dt.Rows.Add(row);
                        break;
                    }
                }
            }


            row = dt.NewRow();
            row["ProductID"] = x.ProductId;
            row["Name"] = x.Name;
            row["Description"] = x.Description;
            dt.Rows.Add(row);

        }

        ProductGrid.DataSource = dt;
        ProductGrid.DataBind();

        if (dt.Rows.Count == 0)
        {
            NoData.Visible = true;
        }
    }

    protected void ProductGrid_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Button subscribeButton = (Button)e.Item.FindControl("SubscriptionLink");
            HiddenField ProductIDControl = (HiddenField)e.Item.FindControl("ProductIDControl");

            subscribeButton.Text = "Subscribe";
            subscribeButton.OnClientClick = String.Format("__doPostBack('', {0});", ProductIDControl.Value);

            if (ProductIDControl.Value == string.Empty) { return; }

            if (SubscriptionList != null)
            {
                Subscription subscription = SubscriptionList.FirstOrDefault<Subscription>(x => x.Product.ProductId == int.Parse(ProductIDControl.Value.ToString()));
                if (subscription != null)
                {
                    if (subscription.IsActive)
                    {
                        subscribeButton.Text = "Active";
                    }
                }
            }

            if (CommonUtility.Util.if_i(ProductIDControl.Value, 0) == (int)ProductTypes.UPDATE_XP && !(this.Merchant.ID.Equals("10979")))
            {
                e.Item.Visible = (this.Merchant.Office == CommonUtility.Util.Offices.Irvine);
            }
        }
    }

    #endregion

    #region ProductDetails

    public void DisplayProductDetails(string ID)
    {
        List<Product> productList = DataProduct.GetAgentProductList(new Guid(this.Merchant.AgentUID), int.Parse(this.Merchant.ID));

        Product product = productList.FirstOrDefault<Product>(x => x.ProductId == int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString()));

        this.GetSubscriptionList();

        if (product == null) { return; }

        this.ProductName.Text = product.Name;
        this.MarketingContent.Text = product.MarketingContent;

        if (SubscriptionList != null)
        {
            Subscription subscription = SubscriptionList.FirstOrDefault<Subscription>(x => x.Product.ProductId == int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString()));
            if (subscription != null)
            {
                if (subscription.IsActive)
                {
                    this.AgreementPanel.Visible = false;
                }
            }
        }

        AgreementBox.Text = String.Format("I agree to the following {0}", GetContractLink(productList));

        //Submit.Attributes.Add("onclick", "return confirm(\"You are about to submit your request. Do you want to proceed?\");");

        //Exclude RDR Setup for event clickSubmit
        if (product.ProductId != 92)
        {
            Submit.Attributes.Add("onclick", "return clickSubmit()");
        }

        decimal updatexpPerMatch = 9.99M;
        decimal updatexpSetupFee = 3.00M;
        decimal updatexpMonthlyFee = 4.00M;
        pnlUpdateXP.Visible = false;

        if (product.FeeList != null)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("FeeName", typeof(System.String)));
            dt.Columns.Add(new DataColumn("MerchantCost", typeof(System.String)));

            DataRow row = null;
            foreach (var x in product.FeeList)
            {
                row = dt.NewRow();
                row["FeeName"] = x.Name;
                row["MerchantCost"] = x.MerchantCost;

                if (x.FeeId == 340) //updatexp Service Fee
                    updatexpMonthlyFee = x.MerchantCost;
                else if (x.FeeId == 341) //updatexpSetup Fee
                    updatexpSetupFee = x.MerchantCost;
                else if (x.FeeId == 344)// Update Xp Per Match Fee
                    updatexpPerMatch = x.MerchantCost;

                dt.Rows.Add(row);
            }


            if (product.ProductId == 16)
            {
                pnlUpdateXP.Visible = true;

                dt.Rows.Clear();

                dt.Rows.Add(new Object[] { "Monthly Fee", updatexpMonthlyFee.ToString("c") });
                dt.Rows.Add(new Object[] { "Setup Fee", updatexpSetupFee.ToString("c") });
                dt.Rows.Add(new Object[] { "Per Match Fee", updatexpPerMatch.ToString("c") });
            }

            //Add 3rd row for RDR Setup
            if (product.ProductId == 92)
            {
                pnlUpdateXP.Visible = true;
                WucRDRProductRulesSetup1.Visible = true;
                Product product2 = productList.FirstOrDefault<Product>(x => x.ProductId == 93);
                Fee product3 = product2.FeeList.FirstOrDefault(y => y.FeeId == 840);
                dt.Rows.Add(new Object[] { product3.Name, product3.MerchantCost });
                AgreementDiv.Visible = false;
                AgreementBox.Enabled = false;
                Submit.Enabled = false;
            }

            FeeGrid.DataSource = dt;
            FeeGrid.DataBind();
        }
        else
        {
            FeePanel.Visible = false;
            return;
        }
    }

    protected void Submit_Click(object sender, EventArgs e)
    {
        if (this.FormDataCheck())
        {
            if (this.FormSave())
            {
                this.DisplayPanel(ConfirmationPanel);
                this.DisplayConfirmation();
            }
        }
    }

    private void DisplayConfirmation()
    {

        PrivateLabel pl = DataMerchantApp.GetInstance().GetPrivateLabel(this.Merchant.PrivateLabelUID);

        int ProductID = int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString());

        if (!string.IsNullOrWhiteSpace(this.Merchant.BusinessEmailAddress))
        {
            if (ProductID == (int)ProductTypes.UPDATE_XP)
                WelcomePacketInfo.Text = String.Format("A confirmation email will be sent to {0} containing important information regarding your Update XP subscription. Should you have any questions or concerns please contact us at {1}.", this.Merchant.BusinessEmailAddress, pl.PLEmail);
            // start DM-3738 by Jorge Perez
            else if (ProductID == (int)ProductTypes.RDR)
            {
                SuccessCompletedInfo.Text = "Your request for enrollment into Rapid Dispute Resolution has been submitted.";

                WelcomePacketInfo.Text = String.Format(@"A confirmation email will be sent to {0}.
                    <br />
                    <br />
                    Please note that it can generally take up to 10 business days for enrollment to be completed and for your rule(s) to go into effect."
                    , this.Merchant.BusinessEmailAddress);

                AssistanceInfo.Text = String.Format("You may view the rule(s) you’ve requested enrollment with on the Home Page of this portal under ‘Rapid Dispute Resolution’, within the RDR Rules page. Future changes to your rules can be completed by contacting Merchant Support by email at <a href='mailto:{0}'>{0}</a>, or by phone at {1} Monday through Friday from 6am – 5pm PST."
                    , pl.PLEmail, pl.PLPhone);
            }
            // end DM-3738
            else
                WelcomePacketInfo.Text = String.Format("A confirmation email will be sent to {0} and contain support documentation that will help you get started now. Our services team will also contact you within the next business day to schedule your welcome call and training, if necessary.", this.Merchant.BusinessEmailAddress);
        }
        else
        {
            WelcomePacketInfo.Text = String.Format("Unfortunately we do not have your email address on file. If you would like to receive a Welcome Packet, please contact our Client Services department at {0}. Our services team will also contact you within the next business day to schedule your welcome call and training, if necessary.", pl.PLEmail);
        }

        PrivateLabelDBAName.Text = pl.PLCompanyName;
        PrivateLabelPhoneNumber.Text = pl.PLPhone;

    }

    public const string CBMS_PRODUCT_ID = "3";
    public const string CBMSPLUS_PRODUCT_ID = "12";

    public bool FormSave()
    {
        // subscribe the merchant to this product.
        List<Product> productList = DataProduct.GetAgentProductList(new Guid(this.Merchant.AgentUID), int.Parse(this.Merchant.ID));
        Product product = productList.FirstOrDefault<Product>(x => x.ProductId == int.Parse(ViewState[VS_KEY_PRODUCT_ID].ToString()));
        User user = DataUser.GetInstance().GetUser(this.UserUID.ToString());
        if (product != null && product.ProductId.ToString() == RDR_PRODUCT_ID)
        {
            foreach (Product _product in productList.Where(x => rdrproducts.Contains(x.ProductId))) //create 2 subscriptions for RDR and RDR_Setup (92 and 93)
            {
                PaymentXP.Facade.ProductSubscriptionService.Subscribe(this.Merchant, user, ePortals.MERCHANT, _product);
            }

            SendVerifiEmail(user.UserName);

            ProductSubscriptionService.SendMerchantSubscribeEmail(this.Merchant, user, ePortals.MERCHANT);

            if (UserSessions.CurrentMerchant != null)
            {
                UserSessions.CurrentMerchant.IsRDRSubscribed = true;
            }
        }
        else
        { //normal behaviour            
            PaymentXP.Facade.ProductSubscriptionService.Subscribe(this.Merchant, user, ePortals.MERCHANT, product);
        }
        // if we're adding cbmsplus, then also add in CBMS if its not already subscribed.
        if (product.ProductId == PaymentXP.BusinessObjects.Constants.PRODUCT_CBMS)
        {
            Product productcbms = productList.FirstOrDefault<Product>(x => x.ProductId == int.Parse(CBMS_PRODUCT_ID));
            this.GetSubscriptionList();
            Subscription objCBMSSubcr = this.SubscriptionList.FirstOrDefault<Subscription>(x => x.Product.ProductId == int.Parse(CBMS_PRODUCT_ID));

            if (objCBMSSubcr == null)
            {
                PaymentXP.Facade.ProductSubscriptionService.Subscribe(this.Merchant, user, ePortals.MERCHANT, productcbms);
                //PXP-10890:Sanidhya Start
                PaymentXP.Facade.ProductSubscriptionService.Cbms_CbmsPlusAutomaticSubscriptionOn(this.Merchant, productcbms.ProductId);
                //PXP-10890:Sanidhya end
            }
            else if (objCBMSSubcr != null && !objCBMSSubcr.IsActive)
            {
                PaymentXP.Facade.ProductSubscriptionService.Subscribe(this.Merchant, user, ePortals.MERCHANT, productcbms);
                //PXP-10890:Sanidhya Start
                PaymentXP.Facade.ProductSubscriptionService.Cbms_CbmsPlusAutomaticSubscriptionOn(this.Merchant, productcbms.ProductId);
                //PXP-10890:Sanidhya end
            }
        }



        return true;
    }

    private void SendVerifiEmail(string userName)
    {

        //DM-4168 Send email to Verifi requesting enrollment
        string excelPathFile = HttpContext.Current.Server.MapPath(ConstantFacade.RDR.INSIGHT.EXCEL_TEMPLATE_PATH);
        string excelFilename = string.Format(ConstantFacade.RDR.INSIGHT.EXCEL_TEMPLATE_FILENAME, SubscriptionAction.Enrollment.GetAttribute<ActionAttribute>().ActionText);
        Dictionary<string, byte[]> excelAttach = ProductSubscriptionService.CreateVerifiExcel(this.Merchant, ePortals.MERCHANT, true, int.Parse(RDR_SETUP_PRODUCT_ID), excelFilename, excelPathFile);
        if (excelAttach != null && excelAttach.ContainsKey(excelFilename))
        {
            var excelAttachHash = new Hashtable(excelAttach);
            var isSent = ProductSubscriptionService.SendVerifiRequestingEnrollmentEmail(this.Merchant, int.Parse(RDR_SETUP_PRODUCT_ID), userName, ePortals.MERCHANT, SubscriptionAction.Enrollment, excelAttachHash);
            if (!isSent)
            {
                this.ErrorMessage.Text = "Email to Verifi could not be sent.";
            }
            //Upload document to Zeus
            string filename = String.Format(ConstantFacade.RDR.INSIGHT.EXCEL_FILENAME, this.Merchant.ID, DateTime.Now.ToString("MMddyy_HHmmss"));
            var fu = new MerchantWeb.MDocWS.FileUpload();
            fu.Url = ConfigurationManager.AppSettings["MDocWS.fileupload"];
            byte[] _attach = excelAttach[excelFilename];
            MerchantWeb.MDocWS.UploadResponse resp = fu.UploadFileWithSourceAndUser(_attach, Convert.ToInt32(this.Merchant.ID), this.Merchant.MerchantAppUID, this.Merchant.AgentID, this.Merchant.AgentUID, (int)MDoc.eMDocType.Visa_RDR_Form, filename, "Insight", 0, SubscriptionAction.Enrollment.ToString(), "", Convert.ToInt32(this.Merchant.ID), (int)MDoc.eMDocSourceID.Merchant, userName);
            //DM-DM-4229
            byte[] rdrFile = ProductSubscriptionService.GetRDRTerms(HttpContext.Current.Server.MapPath(ConstantFacade.RDR.INSIGHT.EUSA_FILE_PATH));
            if (rdrFile != null)
            {
                MerchantWeb.MDocWS.UploadResponse resp2 = fu.UploadFileWithSourceAndUser(rdrFile, Convert.ToInt32(this.Merchant.ID), this.Merchant.MerchantAppUID, this.Merchant.AgentID, this.Merchant.AgentUID, (int)MDoc.eMDocType.Visa_RDR_Form, ConstantFacade.RDR.EUSA_FILE, "Insight", 0, ConstantFacade.RDR.INSIGHT.EUSA_FILE_VERSION, "", Convert.ToInt32(this.Merchant.ID), (int)MDoc.eMDocSourceID.Merchant, userName);
            }//DM-DM-4229 End

            //DM-2363
            try
            {
                ProductSubscriptionService.InsertProductRuleHistoryClick(Convert.ToInt32(Merchant.ID), UserSessions.CurrentUser.UserName, ePortals.MERCHANT, SubscriptionAction.Enrollment);
            }
            catch(Exception ex)
            {
                PaymentXP.BusinessObjects.Logging.XPLogger.InsightLog.InfoFormat("Merchant Website InsertProductRuleHistoryClick MerchantID:{0} Error:{1}", Merchant.ID, ex.Message);
            }
            //DM-2363
        }
        else
        {
            this.ErrorMessage.Text = "Created Verifi Excel failed.";
        }
        //End DM-4168
    }

    public bool FormDataCheck()
    {
        if (!AgreementBox.Checked)
        {
            DisplayError("You cannot subscribe without confirming that you agree to the Terms & Conditions. 'I Agree' is unchecked.");
            return false;
        }

        return true;
    }

    private void DisplayError(string p)
    {
        ErrorPanel.Visible = true;
        ErrorMessage.Text = p;
    }

    #endregion

    #region General Control Management
    private void InitializeControl()
    {
        if (ViewState[VS_KEY_CONTROL_STATE] == null)
            ViewState.Add(VS_KEY_CONTROL_STATE, GetActivePanel());

        if (ViewState[VS_KEY_PRODUCT_ID] == null)
            ViewState.Add(VS_KEY_PRODUCT_ID, int.MinValue);
    }

    private string GetActivePanel()
    {
        if (ProductListPanel.Visible) { return ProductListPanel.ID; }
        if (ProductDetailPanel.Visible) { return ProductDetailPanel.ID; }
        if (ConfirmationPanel.Visible) { return ConfirmationPanel.ID; }

        return string.Empty;
    }

    private void wucMerchantProductRuleSetup_SendChangesRules(object sender, EventArgs e)
    {
        int productId = 93;
        List<Product> productList = DataProduct.GetAgentProductList(new Guid(this.Merchant.AgentUID), int.Parse(this.Merchant.ID), false, this.Merchant.Brand);
        Product product = productList.FirstOrDefault<Product>(x => x.ProductId == productId);
    }
    #endregion
}