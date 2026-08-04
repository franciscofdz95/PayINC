using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Collections;

using PaymentXP.BusinessObjects;
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects.Tickets;

/// <summary>
/// Summary description for LookupHandler
/// </summary>
public class LookupHandler
{
    public static IList<GenericListItem> m_GatewayMode;
    private static List<GenericListItem> _EnabledFXPFilters = null;
    private static Dictionary<int, MerchantClass> m_MerchantClass;
    private static int _FxpTransTypeID;

    public static void LoadCurrencies(ListControl lst, bool SearchForm)
    {
        lst.Items.Clear();

        if (SearchForm)
            lst.Items.Add(new ListItem("All", "-1"));

        IList<CurrencyCode> list = DataAccess.DataCreditCardTransactionDao.GetAllowedCurrencies(Convert.ToInt32(UserSessions.CurrentMerchant.ID), 0);

        foreach (CurrencyCode c in list)
        {
            lst.Items.Add(new ListItem(c.Code, c.Code));
        }

    }

    public static void LoadCurrencies(ListControl lst, MerchantApp app)
    {
        lst.Items.Clear();

        foreach (MerchantCardCurrency c in app.AvailableCardCurrencies)
        {
            ListItem item = new ListItem(c.CurrencyCode, c.CurrencyCode);

            if(!lst.Items.Contains(item))
                lst.Items.Add(item);
        }

    }

    public static void LoadUsers(ListControl lst)
    {
        lst.Items.Clear();
        lst.Items.Add(new ListItem("All", "-1"));

        Hashtable prms = new Hashtable();
        prms.Add("@HookTableKeyUID", UserSessions.CurrentMerchant.MerchantAppUID);
        IList<User> users = DataAccess.DataUserDao.GetUsers(prms);
        foreach (User user in users)
        {
            lst.Items.Add(new ListItem(user.UserName, user.UserName));
        }

    }

    public static void LoadGatewayMode(ListControl lst)
    {
        Hashtable prms = new Hashtable();
        if (m_GatewayMode == null)
        {
            DataMerchantApp data = DataAccess.DataMerchantAppDao;
            m_GatewayMode = data.GetGatewayMode(prms);
        }

        lst.Items.Clear();

        //if (SearchForm)
        //{
        //    lst.Items.Add(new ListItem("All", string.Empty));
        //}
        //else
        //{
        //    lst.Items.Add(new ListItem("--Select--", "-1"));
        //}

        foreach (GenericListItem item in m_GatewayMode)
        {
            if (item.ItemValue.ToUpper() != "834FF582-BF50-4AD1-B927-B11A0A368497")
                lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadAVSResults(ListControl lst)
    {
        Hashtable prms = new Hashtable();

        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        IList<GenericListItem> list = DataAccess.DataCreditCardTransactionDao.GetAVSResults(prms);

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadCVV2Results(ListControl lst)
    {
        Hashtable prms = new Hashtable();

        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        IList<GenericListItem> list = DataAccess.DataCreditCardTransactionDao.GetCVV2Results(prms);

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadAVSResults(ListControl lst, bool isFraudXP)
    {
        Hashtable prms = new Hashtable();

        if (isFraudXP)
            prms.Add("@IsFraudXP", isFraudXP);

        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        IList<GenericListItem> list = DataAccess.DataCreditCardTransactionDao.GetAVSResults(prms);

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadCVV2Results(ListControl lst, bool isFraudXP)
    {
        Hashtable prms = new Hashtable();

        if (isFraudXP)
            prms.Add("@IsFraudXP", isFraudXP);

        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        IList<GenericListItem> list = DataAccess.DataCreditCardTransactionDao.GetCVV2Results(prms);

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadStatementPeriod(ListControl lst, int AchID)
    {
        AchMerchantFacade facade = new AchMerchantFacade();

        IList<GenericListItem> list = facade.GetStatementPeriod(AchID);
        
        lst.Items.Clear();
        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }

        //Here we are checking if the current merchant is migrated to Woodforest Bank from Wells or not. If merchant is migrated then get the
        //old ACH ID of the merchant along with other required merchant information using new ACH ID passed as parameter. Once old ACH ID is 
        //received then fetch the ACH statement periods for both the old and new ACH Ids of the merchant.If merchant not migrated then continue
        //to work with old Wells ACH Id statement period..

        MerchantFacade facadeMerchant = new MerchantFacade();
        IList<GenericListItem> listNew=null;

        Hashtable prmsNew = new Hashtable();
        prmsNew.Add("@NewACHId", AchID);
        Hashtable htNewApp = facadeMerchant.GetMerchantAppNewZID(prmsNew);
        if (htNewApp != null)
        {
            listNew = facade.GetStatementPeriod(Convert.ToInt32(htNewApp["NewZID"]));
        }

        if (listNew != null)
        {

            foreach (GenericListItem item in listNew)
            {
                lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
            }
        }

        
    }

    public static void LoadPaymentMethods(ListControl lst)
    {
        lst.Items.Clear();

        if (UserSessions.CurrentMerchant.GatewayAllowCC)
            lst.Items.Add(new ListItem("Credit Card", "CC"));

        if (UserSessions.CurrentMerchant.GatewayAllowACH)
            lst.Items.Add(new ListItem("ACH", "ACH"));

        if (UserSessions.CurrentMerchant.GatewayAllowPayPal)
            lst.Items.Add(new ListItem("PayPal", "PayPal"));
    }

    public static void LoadCreditCardAndACHPaymentMethods(ListControl lst)
    {
        lst.Items.Clear();

        if (UserSessions.CurrentMerchant.GatewayAllowCC)
            lst.Items.Add(new ListItem("Credit Card", "CC"));

        if (UserSessions.CurrentMerchant.GatewayAllowACH)
            lst.Items.Add(new ListItem("ACH", "ACH"));
    }

    public static void LoadCustomers(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        MerchantFacade facade = new MerchantFacade();
        prms.Add("@MerchantAppUID", UserSessions.CurrentMerchant.MerchantAppUID);
        IList<GenericListItem> list = facade.GetCustomersGeneric(prms);

        lst.Items.Clear();

        if (SearchForm)
            lst.Items.Add(new ListItem("All", "-1"));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadCCVoidTransTypeIDs(ListControl lst)
    {
        lst.Items.Clear();

        ListItem item = new ListItem("Auth Only", "310");
        item.Selected = true;
        lst.Items.Add(item);


        item = new ListItem("Sale", "312");
        item.Selected = true;
        lst.Items.Add(item);


        item = new ListItem("Credit", "314");
        item.Selected = true;
        lst.Items.Add(item);

        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowBlindCredits)
        {
            item = new ListItem("Blind Credit", "326");
            item.Selected = true;
            lst.Items.Add(item);
        }


    }

    public static void LoadCCTransTypeIDs(ListControl lst)
    {
        lst.Items.Clear();

        ListItem item = new ListItem("Auth Only", "310");
        item.Selected = true;
        lst.Items.Add(item);


        item = new ListItem("Sale", "312");
        item.Selected = true;
        lst.Items.Add(item);


        item = new ListItem("Credit", "314");
        item.Selected = true;
        lst.Items.Add(item);

        // Fady Massoud  03/23/2020       
        // PXP-13440
        // Implement Credit Reversal feature in PXP
        item = new ListItem("Void Credit", "343");
        item.Selected = true;
        lst.Items.Add(item);        

        item = new ListItem("Capture", "311");
        lst.Items.Add(item);

        item = new ListItem("Void", "313");
        lst.Items.Add(item);

        item = new ListItem("Capture Only", "331");
        lst.Items.Add(item);

        if (UserSessions.CurrentMerchant != null && UserSessions.CurrentMerchant.AllowBlindCredits)
        {
            item = new ListItem("Blind Credit", "326");
            item.Selected = true;
            lst.Items.Add(item);
        }


    }

    public static void LoadPayPalVoidTransTypeIDs(ListControl lst)
    {
        lst.Items.Clear();

        ListItem item = new ListItem("PayPal Auth", Convert.ToString((int)TransTypeID.PayPalAuth));
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("PayPal Sale", Convert.ToString((int)TransTypeID.PayPalSale));
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("PayPal Credit", Convert.ToString((int)TransTypeID.PayPalCredit));
        item.Selected = true;
        lst.Items.Add(item);




    }

    public static void LoadPayPalTransTypeIDs(ListControl lst)
    {
        lst.Items.Clear();

        ListItem item = new ListItem("PayPal Auth", Convert.ToString((int)TransTypeID.PayPalAuth));
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("PayPal Sale", Convert.ToString((int)TransTypeID.PayPalSale));
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("PayPal Order", Convert.ToString((int)TransTypeID.PayPalOrder));
        lst.Items.Add(item);

        item = new ListItem("PayPal Credit", Convert.ToString((int)TransTypeID.PayPalCredit));
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("PayPal Void", Convert.ToString((int)TransTypeID.PayPalVoid));
        lst.Items.Add(item);

        item = new ListItem("PayPal Capture", Convert.ToString((int)TransTypeID.PayPalCapture));
        lst.Items.Add(item);

    }

    public static void LoadACHTransTypeIDs(ListControl lst)
    {
        lst.Items.Clear();

        ListItem item = new ListItem("Sale Checking", "27");
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("Sale Savings", "37");
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("Credit Checking", "22");
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("Credit Savings", "32");
        item.Selected = true;
        lst.Items.Add(item);





    }

    public static void LoadSaleTransTypeIDs(ListControl lst, string paypalbillingid)
    {
        lst.Items.Clear();

        if (UserSessions.CurrentMerchant.GatewayAllowCC)
        {
            lst.Items.Add(new ListItem("Credit Card Sale", "312"));
            lst.Items.Add(new ListItem("Credit Card Authorization Only", "310"));
            lst.Items.Add(new ListItem("Credit Card Capture Only", "331"));
        }

        if (UserSessions.CurrentMerchant.GatewayAllowACH)
        {
            lst.Items.Add(new ListItem("ACH Sale - Checking Account", "27"));
            lst.Items.Add(new ListItem("ACH Sale - Savings Account", "37"));
        }

        if (UserSessions.CurrentMerchant.GatewayAllowPayPal
                && !string.IsNullOrEmpty(paypalbillingid)
                && paypalbillingid.Length > 5)
        {
            lst.Items.Add(new ListItem("PayPal Sale", Convert.ToString((int)TransTypeID.PayPalSale)));
            //lst.Items.Add(new ListItem("PayPal Auth", Convert.ToString((int)TransTypeID.PayPalAuth)));
        }



    }

    public static void LoadRecurringTransTypeIDs(ListControl lst)
    {
        lst.Items.Clear();

        if (UserSessions.CurrentMerchant.GatewayAllowCC)
            lst.Items.Add(new ListItem("Credit Card Sale", "312"));

        if (UserSessions.CurrentMerchant.GatewayAllowACH)
        {
            lst.Items.Add(new ListItem("ACH Sale - Checking Account", "27"));
            lst.Items.Add(new ListItem("ACH Sale - Savings Account", "37"));

            if (UserSessions.CurrentMerchant.AllowBlindCredits)
            {
                lst.Items.Add(new ListItem("ACH Credit - Checking Account", "22"));
                lst.Items.Add(new ListItem("ACH Credit - Savings Account", "32"));
            }
        }
    }

    public static void LoadBlindCreditTransTypeIDs(ListControl lst)
    {
        lst.Items.Clear();

        if (UserSessions.CurrentMerchant.GatewayAllowCC && UserSessions.CurrentMerchant.AllowBlindCredits)
            lst.Items.Add(new ListItem("Credit Card Credit", "326"));

        if (UserSessions.CurrentMerchant.GatewayAllowACH && UserSessions.CurrentMerchant.AllowBlindCredits)
        {
            lst.Items.Add(new ListItem("ACH Credit - Checking Account", "22"));
            lst.Items.Add(new ListItem("ACH Credit - Savings Account", "32"));
        }
    }

    public static void LoadRefcodes(ListControl lst, bool IsSearchForm)
    {
        AchMerchantFacade facade = new AchMerchantFacade();
        IList<GenericListItem> list = facade.GetRefcodes();

        lst.Items.Clear();

        if (IsSearchForm)
            lst.Items.Add(new ListItem("--All--", string.Empty));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadReturnReasons(ListControl lst, bool IsSearchForm)
    {
        AchTransactionFacade facade = new AchTransactionFacade();

        IList<GenericListItem> list = facade.GetReturnReasons(new Hashtable());

        lst.Items.Clear();

        if (IsSearchForm)
            lst.Items.Add(new ListItem("--All--", string.Empty));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));


        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadACHStatus(ListControl lst, bool IsSearchForm, bool IncludeDecline)
    {
        AchTransactionFacade facade = new AchTransactionFacade();
        Hashtable prms = new Hashtable();
        prms.Add("@Show", 1);
        IList<GenericListItem> list = facade.GetStatus(prms);

        lst.Items.Clear();

        if (IsSearchForm)
            lst.Items.Add(new ListItem("All", string.Empty));
        else
            lst.Items.Add(new ListItem("Select", "-1"));

        foreach (GenericListItem item in list)
        {
            if (item.ItemValue == "19" && !IncludeDecline) //Decline status
                return;

            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }
   
    public static void LoadCCStatus(ListControl lst, bool IsSearchForm)
    {
        Hashtable prms = new Hashtable();
        IList<GenericListItem> list = DataAccess.DataAchTransactionDao.GetCCStatus(prms);

        lst.Items.Clear();

        if (IsSearchForm)
            lst.Items.Add(new ListItem("All", string.Empty));
        else
            lst.Items.Add(new ListItem("Select", "-1"));

        foreach (GenericListItem item in list)
        {
            //Added code by Ashessh for PXP-8911
            if (item.ItemValue == Constant.RESULT_SUCCESS.ToString() || item.ItemValue == Constant.RESULT_PROVIDER_DENIAL.ToString() || item.ItemValue == Constant.RESULT_SYSTEM_ERROR.ToString() || item.ItemValue == Constant.RESULT_TIMEOUT.ToString() || item.ItemValue == Constant.RESULT_UNKNOWN.ToString())
                lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }
    //Added code by Ashessh for PXP-8911
    public static void LoadResponseMessage(ListControl lst, bool IsSearchForm)
    {
        Hashtable prms = new Hashtable();
        IList<GenericListItem> list = DataAccess.DataCreditCardTransactionDao.GetResponseMessage(prms);

        lst.Items.Clear();

        if (IsSearchForm)
            lst.Items.Add(new ListItem("All", string.Empty));
        else
            lst.Items.Add(new ListItem("Select", "-1"));

        foreach (GenericListItem item in list)
        {
            //Modify by asheesh PXP-9907
           lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    } 

    public static void LoadCCCardTypeIDs(ListControl lst)
    {
        lst.Items.Clear();

        ListItem item = new ListItem("Discover", "302");
        item.Selected = true;
        lst.Items.Add(item);
                  	     
        item = new ListItem("MC", "305,315");
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("Visa", "306");
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("Amex", "307");
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("JCB", "309");
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("Diners Club", "310");
        item.Selected = true;
        lst.Items.Add(item);

        item = new ListItem("Unknown", "0");
        item.Selected = true;
        lst.Items.Add(item);   
    }

    public static void LoadRuleOperators(ListControl lst)
    {
        Hashtable prms = new Hashtable();
        DataRules data = DataAccess.DataRulesDao;
        IList<GenericListItem> list = data.GetRuleOperators(prms);

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadFieldNames(ListControl lst)
    {
        Hashtable prms = new Hashtable();
        DataRules data = DataAccess.DataRulesDao;
        IList<GenericListItem> list = data.GetFieldNames(prms);

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
        lst.Items.Insert(0, new ListItem("--Select--", "-1"));
    }

    public static void LoadActions(ListControl lst)
    {
        Hashtable prms = new Hashtable();
        DataRules data = DataAccess.DataRulesDao;
        IList<GenericListItem> list = data.GetRuleActions(prms);

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void FraudReasons(ListControl lst)
    {
        Hashtable prms = new Hashtable();
        DataRisk data = DataAccess.DataRiskDao;
        IList<GenericListItem> list = data.GetFraudReasons(prms);

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void FraudReasons(ListControl lst, bool isWhiteList)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@IsWhiteList", isWhiteList);
        DataRisk data = DataAccess.DataRiskDao;

        IList<GenericListItem> list = data.GetFraudReasons(prms);

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadTicketStatusHistory(ListControl lst, IList<GenericListItem> glst)
    {
        DataTicket data = DataAccess.DataTicketDao;
        IList<GenericListItem> list = glst;

        lst.Items.Clear();

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    /// <summary>
    /// Specific look of departments for external ticket system.
    /// </summary>
    /// <param name="lst"></param>
    /// <param name="SearchForm"></param>
    public static void LoadPaymentXPTicketDepartments(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        DataTicket data = DataAccess.DataTicketDao;
        prms.Add("@ShowPaymentXP", 1);
        IList<TicketDepartment> list = data.GetTicketDepartments(prms);

        lst.Items.Clear();

        if (SearchForm)
            lst.Items.Add(new ListItem("All", "-1"));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (TicketDepartment item in list)
        {
            string department_display = item.Name;

            if (item.DepartmentID == 1)          // IT
            {
                department_display = "Tech Support";
            }
            else if (item.DepartmentID == 6)     // Client Services
            {
                department_display = "Customer Service";
            }

            lst.Items.Add(new ListItem(department_display, item.DepartmentID.ToString()));
        }
    }

    public static void LoadDepartments(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        DataTicket data = DataAccess.DataTicketDao;
        IList<TicketDepartment> list = data.GetTicketDepartments(prms);

        lst.Items.Clear();

        if (SearchForm)
            lst.Items.Add(new ListItem("All", "-1"));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (TicketDepartment item in list)
        {
            lst.Items.Add(new ListItem(item.Name, item.DepartmentID.ToString()));
        }
    }

    public static void LoadCategories(ListControl lst, bool SearchForm)
    {
        LoadCategories(lst, SearchForm, -1);
    }

    public static void LoadCategories(ListControl lst, bool SearchForm, int DepartmentID)
    {
        Hashtable prms = new Hashtable();

        if (DepartmentID != -1)
        {
            prms.Add("@DepartmentID", DepartmentID.ToString());
        }

        prms.Add("@ShowPaymentXP", "1");
        prms.Add("@ParentID", "0");

        DataTicket data = DataAccess.DataTicketDao;
        IList<TicketCategories> list = data.GetTicketCategories(prms);

        lst.Items.Clear();

        if (SearchForm)
        {
            lst.Items.Add(new ListItem("All", "-1"));
        }
        else
        {
            lst.Items.Add(new ListItem("--Select--", "-1"));
        }

        foreach (TicketCategories item in list)
        {
            lst.Items.Add(new ListItem(item.Name, item.CatID.ToString()));
        }
    }

    public static void LoadSubCategories(ListControl lst, bool SearchForm, int DepartmentID, int ParentID)
    {
        Hashtable prms = new Hashtable();

        if (DepartmentID != -1)
        {
            prms.Add("@DepartmentID", DepartmentID.ToString());
        }

        prms.Add("@ShowPaymentXP", "1");
        prms.Add("@ParentID", ParentID);
        DataTicket data = DataAccess.DataTicketDao;
        IList<TicketCategories> list = data.GetTicketCategories(prms);

        lst.Items.Clear();

        if (SearchForm)
        {
            lst.Items.Add(new ListItem("All", "-1"));
        }
        else
        {
            lst.Items.Add(new ListItem("--Select--", "-1"));
        }

        foreach (TicketCategories item in list)
        {
            lst.Items.Add(new ListItem(item.Name, item.CatID.ToString()));
        }
    }

    public static void MerchantAppStatus(ListControl lst, bool SearchForm, string Module)
    {
        Hashtable prms = new Hashtable();

        DataLead data = DataAccess.DataLeadDao;

        User user = UserSessions.CurrentUser;
        prms.Add("@UserName", user.UserName);

        if (Module != string.Empty)
            prms.Add("@StatusTypeName", Module);

        IList<Status> list = data.GetLeadStatus(prms);

        lst.Items.Clear();

        if (SearchForm)
            lst.Items.Add(new ListItem("All", "-1"));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (Status status in list)
        {
            lst.Items.Add(new ListItem(status.Name, status.StatusID));
        }
    }

    public static void LoadHour(ListControl lst)
    {
        lst.Items.Clear();

        DateTime StartTime = DateTime.Today;
        DateTime EndTime = DateTime.Today.AddDays(1);
        
        do
        {
            lst.Items.Add(new ListItem(StartTime.ToString("HH:mm tt"), StartTime.ToShortTimeString()));
            StartTime = StartTime.AddMinutes(60);
        } while (!(StartTime >= EndTime));
    }

    /// <summary>
    /// LoadFXPFilters is geared specifically towards the frmReview page and will only display
    /// FXP filters that can place a transaction in review
    /// </summary>
    /// <param name="lst"></param>
    /// <param name="merchantId"></param>
    //public static void LoadFXPFilters(ListControl lst)
    //{
    //    lst.Items.Clear();
    //    lst.Items.Add(new ListItem("All", "0"));

    //    IList<GenericListItem> list = LookupHandler.GetFXPFilters();

    //    foreach (GenericListItem item in list)
    //    {
    //        //do not populate card number white list (ID = 34) since this filter
    //        //will never place a transaction in review
    //        if(!item.ItemValue.Equals("34"))
    //            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
    //    }

    //}

    //private static IList<GenericListItem> GetFXPFilters()
    //{
    //    if (LookupHandler._EnabledFXPFilters != null)
    //        return LookupHandler._EnabledFXPFilters;

    //    SqlCommand cmd = new SqlCommand();

    //    cmd.CommandText = "sp_SelectFXPFilters";
    //    cmd.CommandType = CommandType.StoredProcedure;
    //    cmd.Parameters.AddWithValue("@Enabled", true);

    //    List<GenericListItem> list = new List<GenericListItem>();

    //    using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
    //    {
    //        while (rdr.Read())
    //            list.Add(new GenericListItem() { ItemText = rdr["FilterName"].ToString(), ItemValue = rdr["ID"].ToString(), Selected = false });

    //        rdr.Close();
    //    }

    //    LookupHandler._EnabledFXPFilters = list.ToList<GenericListItem>();

    //    //sort by 
    //    LookupHandler._EnabledFXPFilters.Sort((p1, p2) => string.Compare(p1.ItemText, p2.ItemText, true));

    //    return LookupHandler._EnabledFXPFilters;
    //}

    public static void LoadAvailableCountries(ListControl lst, bool SearchForm)
    {
        SqlDataReader dr = DataRisk.GetInstance().GetAvailableCountries(new Hashtable());
        lst.Items.Clear();

        if (SearchForm)
            lst.Items.Add(new ListItem("All", "-1"));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));

        while (dr.Read())
        {
            ListItem item = new ListItem(dr["CountryDesc"].ToString(), dr["CountryCode"].ToString());
            lst.Items.Add(item);
        }

        ListHandler.ListFindItem(lst, "USA");

        dr.Close();

    }

    public static Dictionary<int, MerchantClass> GetMerchantClass()
    {
        if (m_MerchantClass == null)
        {
            Hashtable prms = new Hashtable();
            m_MerchantClass = new Dictionary<int, MerchantClass>();

            m_MerchantClass = DataAccess.DataMerchantAppDao.GetMerchantClass(prms);

        }

        return m_MerchantClass;
    }

    /// <summary>
    /// LoadFXPFilters is geared specifically towards the frmReview page and will only display
    /// FXP filters that can place a transaction in review
    /// TransTypeID is to know if the filters are CC/ACH
    /// </summary>
    /// <param name="lst"></param>
    /// <param name="merchantId"></param>
    public static void LoadFXPFilters(ListControl lst, int FxpTransTypeID)
    {
        lst.Items.Clear();
        lst.Items.Add(new ListItem("All", "0"));
        
        IList<GenericListItem> list = LookupHandler.GetFXPFilters(FxpTransTypeID);

        foreach (GenericListItem item in list)
        {
            //do not populate card number white list (ID = 34) since this filter
            //will never place a transaction in review
            if (!item.ItemValue.Equals("34") || FxpTransTypeID != 1)
                lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }        

    }

    private static IList<GenericListItem> GetFXPFilters(int FxpTransTypeID)
    {
        if (LookupHandler._EnabledFXPFilters != null && _FxpTransTypeID == FxpTransTypeID)
            return LookupHandler._EnabledFXPFilters;

        SqlCommand cmd = new SqlCommand();

        cmd.CommandText = "sp_SelectFXPFilters";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Enabled", true);
        cmd.Parameters.AddWithValue("@PaymentTypeID", FxpTransTypeID);

        List<GenericListItem> list = new List<GenericListItem>();

        using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
        {
            while (rdr.Read())
                list.Add(new GenericListItem() { ItemText = rdr["FilterName"].ToString(), ItemValue = rdr["ID"].ToString(), Selected = false });

            rdr.Close();
        }

        LookupHandler._EnabledFXPFilters = list.ToList<GenericListItem>();
        _FxpTransTypeID = FxpTransTypeID;

        //sort by 
        LookupHandler._EnabledFXPFilters.Sort((p1, p2) => string.Compare(p1.ItemText, p2.ItemText, true));

        return LookupHandler._EnabledFXPFilters;
    }

}
