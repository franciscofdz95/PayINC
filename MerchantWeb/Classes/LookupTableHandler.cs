using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections;
using System.Collections.Generic;
/// <summary>
/// Summary description for LookupHandler
/// </summary>
/// 
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.Tickets;

public class LookupTableHandler
{
    private static Dictionary<int, MerchantClass> m_MerchantClass;

    public LookupTableHandler()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public static void LoadAgentStatus(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        DataLead data = DataAccess.DataLeadDao;

        User user = UserSessions.CurrentUser;
        prms.Add("@UserName", user.UserName);
        prms.Add("@StatusTypeUID", "613c7216-49b9-44af-89f4-06af9590f2b5");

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

    public static void LoadResidualRuns(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        DataResiduals data = DataAccess.DataResidualsDao;
        prms.Add("@Production", 1);
        IList<GenericListItem> list = data.GetResidualRuns(prms);

        lst.Items.Clear();

        //if (SearchForm)
        //    lst.Items.Add(new ListItem("All", string.Empty));
        //else
        //    lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadStates(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        DataLead data = DataAccess.DataLeadDao;
        IList<GenericListItem> list = data.GetStates(prms);

        lst.Items.Clear();

        if (SearchForm)
            lst.Items.Add(new ListItem("All", string.Empty));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadAgentTypes(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        DataAgent data = DataAccess.DataAgentDao;
        IList<GenericListItem> list = data.GetAgentTypes(prms);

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

    public static void LoadPlatforms(ListControl lst, bool SearchForm, string Type)
    {
        Hashtable prms = new Hashtable();

        prms.Add("@PlatformTypeUID", Type);

        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        IList<GenericListItem> list = data.GetPlatforms(prms);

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

    public static void LoadMerchantAppTypes(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        DataMerchantApp data = DataAccess.DataMerchantAppDao;
        IList<GenericListItem> list = data.GetMerchantAppTypes(prms);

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

    public static void LoadAgents(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        DataAgent data = DataAccess.DataAgentDao;
        IList<Agent> list = data.GetAgents(prms);

        lst.Items.Clear();

        if (SearchForm)
            lst.Items.Add(new ListItem("All", "-1"));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (Agent agent in list)
        {
            string AgentID = Convert.ToString("00000" + agent.AgentID);

            lst.Items.Add(new ListItem(AgentID.Substring(AgentID.Length - 5, 5) + ": " + agent.AgentDBA, agent.AgentID.ToString()));
        }
    }

    public static void LoadSubAgents(ListControl lst, bool SearchForm, string AgentUID)
    {
        Hashtable prms = new Hashtable();
        prms.Add("@AgentUID", AgentUID);

        DataAgent data = DataAccess.DataAgentDao;
        IList<GenericListItem> list = data.GetSubAgents2(prms);

        lst.Items.Clear();

        //if (SearchForm)
        //    lst.Items.Add(new ListItem("All", string.Empty));
        //else
        //    lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (GenericListItem item in list)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
    }

    public static void LoadPortals(ListControl lst, bool SearchForm)
    {
        //Hashtable prms = new Hashtable();

        //DataUser data = DataAccess.DataUserDao;
        //IList<UserPortal> list = data.GetPortalObjects(prms);

        //lst.Items.Clear();

        //if (SearchForm)
        //    lst.Items.Add(new ListItem("All", "-1"));

        //foreach (UserPortal item in list)
        //{
        //    UserSessions.CurrentUser.UserPortals.
        //    lst.Items.Add(new ListItem(item.Description , item.PortalID));
        //}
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
    public static void LoadMerchantTicketDepartments(ListControl lst, bool SearchForm)
    {
        Hashtable prms = new Hashtable();

        DataTicket data = DataAccess.DataTicketDao;
        prms.Add("@ShowMerchant", 1);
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
                department_display = "Support";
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

        prms.Add("@ShowMerchant", "1");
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
            lst.Items.Add(new ListItem(item.Name, item.CatID));
        }
    }

    public static void LoadSubCategories(ListControl lst, bool SearchForm, int DepartmentID, int ParentID)
    {
        Hashtable prms = new Hashtable();

        if (DepartmentID != -1)
        {
            prms.Add("@DepartmentID", DepartmentID.ToString());
        }

        prms.Add("@ShowMerchant", "1");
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
            lst.Items.Add(new ListItem(item.Name, item.CatID));
        }
    }

    public static void LoadCBReasonCodes(ListControl lst, bool SearchForm, int CardTypeID)
    {
        List<CBReasonCodes> li = GetCBResponseCodes(CardTypeID);

        lst.Items.Clear();

        lst.Items.Add(new ListItem(((SearchForm) ? "All" : "--Select--"), "-1"));

        if (li != null && li.Count > 0)
        {
            foreach (CBReasonCodes obj in li)
            {
                lst.Items.Add(new ListItem(string.Format("{0} - {1}", obj.id.ToString(), obj.description), obj.id));
            }
        }

    }

    public static void LoadCBReasonCodes(ListControl lst, bool SearchForm)
    {
        Dictionary<string, CBReasonCodes> di = GetCBReasonCodesAll();

        lst.Items.Clear();

        lst.Items.Add(new ListItem(((SearchForm) ? "All" : "--Select--"), "-1"));

        if (di != null && di.Count > 0)
        {
            foreach (KeyValuePair<string, CBReasonCodes> kvp in di)
            {
                lst.Items.Add(new ListItem(string.Format("{0}:{1} - {2}", kvp.Value.bankType, kvp.Value.id.ToString(), kvp.Value.name), kvp.Value.id));
            }
        }

    }

    private static List<CBReasonCodes> GetCBResponseCodes(int CardTypeID)
    {
        string banktype = "";
        switch (CardTypeID)
        {
            case 1:
                banktype = "VISA";
                break;

            case 2:
                banktype = "MC";
                break;

            case 4:
                banktype = "DIS";
                break;
        }

        string key = "GetCBResponseCodes_" + banktype;

        if (HttpContext.Current.Session[key] == null)
        {

            List<CBReasonCodes> li = new List<CBReasonCodes>();

            Dictionary<string, CBReasonCodes> di = GetCBReasonCodesAll();

            foreach (KeyValuePair<string, CBReasonCodes> kvp in di)
            {
                if (kvp.Value.bankType.ToUpper() == banktype)
                {
                    li.Add(kvp.Value);
                }
            }

            HttpContext.Current.Session[key] = li;
        }

        return (List<CBReasonCodes>)HttpContext.Current.Session[key];

    }

    // since the reason codes dont change that much, we store it in the session.
    public static Dictionary<string, CBReasonCodes> GetCBReasonCodesAll()
    {
        string key = "GetCBReasonCodesAll";

        if (UserSessions.DiCBReasonCodes == null)
        {
            UserSessions.DiCBReasonCodes = DataCBReasonCodes.GetCBResponseCodes();
        }

        return (Dictionary<string, CBReasonCodes>)UserSessions.DiCBReasonCodes;
    }

    public static Dictionary<string, List<CBReasonCodes>> GetCBUniversal()
    {
        if (UserSessions.DiCBReasonCodes == null)
        {
            LookupTableHandler.GetCBReasonCodesAll();
        }

        if (UserSessions.DiCBReasonCodes != null && UserSessions.DiCBUniversal == null)
        {
            UserSessions.DiCBUniversal = new Dictionary<string, List<CBReasonCodes>>();

            foreach (KeyValuePair<string, CBReasonCodes> kvp in UserSessions.DiCBReasonCodes)
            {
                if (!UserSessions.DiCBUniversal.ContainsKey(kvp.Value.UniversalDescription))
                {
                    UserSessions.DiCBUniversal.Add(kvp.Value.UniversalDescription, new List<CBReasonCodes>());
                }

                UserSessions.DiCBUniversal[kvp.Value.UniversalDescription].Add(kvp.Value);
            }

        }

        return UserSessions.DiCBUniversal;

    }

    // since the RR reason codes dont change that much, we store it in the session.
    public static Dictionary<string, CBReasonCodes> GetRRReasonCodesAll()
    {
        string key = "GetRRReasonCodesAll";

        if (HttpContext.Current.Session[key] == null)
        {
            Dictionary<string, CBReasonCodes> di = DataCBReasonCodes.GetRRResponseCodes();
            HttpContext.Current.Session.Add(key, di);
        }

        return (Dictionary<string, CBReasonCodes>)HttpContext.Current.Session[key];
    }

    public static CBReasonCodes GetCBReasonCode(string CBReasonCodeID)
    {
        CBReasonCodes obj = null;
        Dictionary<string, CBReasonCodes> di = GetCBReasonCodesAll();

        if (di.ContainsKey(CBReasonCodeID))
        {
            obj = di[CBReasonCodeID];
        }

        return obj;
    }

    public static CBReasonCodes GetRRReasonCode(string RRReasonCodeID)
    {
        CBReasonCodes obj = null;
        Dictionary<string, CBReasonCodes> di = GetRRReasonCodesAll();

        if (di.ContainsKey(RRReasonCodeID))
        {
            obj = di[RRReasonCodeID];
        }

        return obj;
    }

    public static void LoadCVVResponseCodes(ListControl lst, bool SearchForm)
    {

        DataCreditCardTransaction obj = new DataCreditCardTransaction();

        Hashtable prms = new Hashtable();

        string key = "LoadCVVResponseCodes" + CommonUtility.Security.GenerateMD5ForObject(prms);

        IList<GenericListItem> list = null;

        if (HttpContext.Current.Session[key] == null)
        {
            list = obj.GetCVV2Results(prms);
            HttpContext.Current.Session.Add(key, list);
        }
        else
        {
            list = (IList<GenericListItem>)HttpContext.Current.Session[key];
        }

        lst.Items.Clear();

        if (SearchForm)
        {
            lst.Items.Add(new ListItem("All", "-1"));
        }
        else
        {
            lst.Items.Add(new ListItem("--Select--", "-1"));
        }

        if (list != null)
        {
            foreach (GenericListItem item in list)
            {
                lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
            }
        }
    }

    public static Dictionary<string, string> LoadAVSResponseCodes()
    {
        DataCreditCardTransaction obj = new DataCreditCardTransaction();

        string key = "LoadAVSResponseCodes";

        IList<GenericListItem> list = null;

        Dictionary<string, string> di = null;

        if (HttpContext.Current.Session[key] == null)
        {
            list = obj.GetAVSResults(new Hashtable());
            di = new Dictionary<string, string>();

            foreach (GenericListItem kvp in list)
            {
                di.Add(kvp.ItemValue, kvp.ItemText);
            }

            HttpContext.Current.Session.Add(key, di);
        }


        return (Dictionary<string, string>)HttpContext.Current.Session[key];


    }

    public static void LoadAVSResponseCodes(ListControl lst, bool SearchForm)
    {

        DataCreditCardTransaction obj = new DataCreditCardTransaction();

        Hashtable prms = new Hashtable();

        string key = "LoadAVSResponseCodes" + CommonUtility.Security.GenerateMD5ForObject(prms);

        IList<GenericListItem> list = null;

        if (HttpContext.Current.Session[key] == null)
        {
            list = obj.GetAVSResults(prms);
            HttpContext.Current.Session.Add(key, list);
        }
        else
        {
            list = (IList<GenericListItem>)HttpContext.Current.Session[key];
        }

        lst.Items.Clear();

        if (SearchForm)
        {
            lst.Items.Add(new ListItem("All", "-1"));
        }
        else
        {
            lst.Items.Add(new ListItem("--Select--", "-1"));
        }

        if (list != null)
        {
            foreach (GenericListItem item in list)
            {
                lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
            }
        }
    }

    public static Dictionary<int, CBCaseStatus> GetCBCaseStatusAll(bool ShowVisible)
    {
        return LookupTableHandler.GetCBCaseStatusAll((ShowVisible) ? "1" : "0");
    }

    public static Dictionary<int, CBCaseStatus> GetCBCaseStatusAll()
    {
        return LookupTableHandler.GetCBCaseStatusAll("");
    }


    // since the case statuses rarely change, we store it in the session.
    private static Dictionary<int, CBCaseStatus> GetCBCaseStatusAll(string strShowVisible)
    {
        string key = "GetCBCaseStatusAll";

        if (HttpContext.Current.Session[key] == null)
        {
            Hashtable prms = new Hashtable();

            if (strShowVisible != "")
            {
                prms.Add("@Visbile", strShowVisible);
            }

            Dictionary<int, CBCaseStatus> di = DataCBCase.GetCBCaseStatusAll(prms);
            HttpContext.Current.Session.Add(key, di);
        }

        return (Dictionary<int, CBCaseStatus>)HttpContext.Current.Session[key];
    }

    public static void LoadCBCaseStatus(ListControl lst, bool SearchForm)
    {
        string key = "CBCaseStatusDataTable";

        lst.Items.Clear();

        DataTable dt = null;

        if (HttpContext.Current.Session[key] == null)
        {

            Hashtable prms = new Hashtable();
            prms.Add("@Visible", 1);
            dt = DataCBCase.GetCBCaseStatus(prms);
            HttpContext.Current.Session.Add(key, dt);
        }
        else
        {
            dt = (DataTable)HttpContext.Current.Session[key];
        }

        if (SearchForm)
        {
            lst.Items.Add(new ListItem("All", "-1"));
        }
        else
        {
            lst.Items.Add(new ListItem("--Select--", "-1"));
        }

        if (dt != null && dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if (Convert.ToInt32(dr["ID"]) == (int)CBCase.eCBCaseStatus.INPROCESS)
                {
                    lst.Items.Add(new ListItem("Sent to bank", dr["ID"].ToString()));
                }
                else
                {
                    lst.Items.Add(new ListItem(dr["CBCaseStatusNameNice"].ToString(), dr["ID"].ToString()));
                }

                
            }
        }
    }

    public static void LoadCBDocumentTypes(ListControl lst, bool SearchForm)
    {
        string key = "LoadCBDocumentTypes";
        bool IsBBVA = false;
        lst.Items.Clear();
        HttpContext.Current.Session[key] = null;
        Dictionary<int, MDocType> di = null;

        //PXP-13908 by Satyajit on 6/29/2020
        if (UserSessions.CurrentMerchant.MerchantAppTypeUID.ToUpper() == PaymentXP.BusinessObjects.Constants.BANK_BBVACOMPASS)
        {
            IsBBVA = true;
        }
        if (HttpContext.Current.Session[key] == null)
        {
            List<MDocType> results = new List<MDocType>();
            List<MDocType> li = new List<MDocType>();
            //PXP-13908
            results = DataDocuments.GetInstance().GetMDocType(MDoc.eMDocTypeGroup.Chargeback);

            if (IsBBVA)
            {
                for (var iter = 0; iter < results.Count; iter++)
                {
                    var listItem = results[iter];
                    if (listItem.DocTypeID != null && (listItem.DocTypeID == 18063 || listItem.DocTypeID == 18064 || listItem.DocTypeID == 18065))
                    {
                        li.Add(listItem);
                    }
                }
            }
            else
            {
                for (var iter = 0; iter < results.Count; iter++)
                {
                    var listItem = results[iter];
                    if (listItem.DocTypeID != null && (listItem.DocTypeID != 18063 && listItem.DocTypeID != 18064 && listItem.DocTypeID != 18065))
                    {
                        li.Add(listItem);
                    }
                }
            }

            if (li != null)
            {
                di = new Dictionary<int, MDocType>();

                foreach (MDocType obj in li)
                {
                    di.Add(obj.DocTypeID, obj);
                }
            }

            HttpContext.Current.Session.Add(key, di);
        }
        else
        {
            di = (Dictionary<int, MDocType>)HttpContext.Current.Session[key];
        }

        if (SearchForm)
        {
            lst.Items.Add(new ListItem("All", "-1"));
        }
        else
        {
            lst.Items.Add(new ListItem("--Select--", "-1"));
        }

        if (di != null && di.Count > 0)
        {
            //PXP-13908 by Satyajit on 6/29/2020
            if (CommonUtility.Util.if_b(IsBBVA,false))
            {
                foreach (KeyValuePair<int, MDocType> kvp in di)
                {
                    lst.Items.Add(new ListItem(kvp.Value.Name, kvp.Key.ToString()));
                }
            }
            else
            {
                foreach (KeyValuePair<int, MDocType> kvp in di)
                {
                    lst.Items.Add(new ListItem(kvp.Value.Description, kvp.Key.ToString()));
                }
            }
        }
    }


    public static void LoadCBDocumentTypesForEResponse(ListControl lst, bool SearchForm,Hashtable htparam)
    {
        string key = "LoadCBDocumentTypesForEResponse";

        lst.Items.Clear();
        HttpContext.Current.Session[key] = null;
        Dictionary<int, MDocType> di = null;

        if (HttpContext.Current.Session[key] == null)
        {
            List<MDocType> results = new List<MDocType>();
            List<MDocType> li = new List<MDocType>();
            //PXP-13908
            results = DataDocuments.GetInstance().GetMDocTypeForEResponse(htparam);
            if (results != null && results.Count > 0)
            {
                for (var iter = 0; iter < results.Count; iter++)
                {
                    var listItem = results[iter];
                    li.Add(listItem);

                }

                if (li != null)
                {
                    di = new Dictionary<int, MDocType>();

                    foreach (MDocType obj in li)
                    {
                        di.Add(obj.DocTypeID, obj);
                    }
                }

                HttpContext.Current.Session.Add(key, di);
            }
        }
        else
        {
            di = (Dictionary<int, MDocType>)HttpContext.Current.Session[key];
        }

        if (SearchForm)
        {
            lst.Items.Add(new ListItem("All", "-1"));
        }
        else
        {
            lst.Items.Add(new ListItem("--Select--", "-1"));
        }

        if (di != null && di.Count > 0)
        {
            foreach (KeyValuePair<int, MDocType> kvp in di)
            {
                lst.Items.Add(new ListItem(kvp.Value.Name, kvp.Key.ToString()));
            }

        }
    }


    public static void LoadComboCBReasonCodes(ListControl lst, bool SearchForm)
    {

        Dictionary<string, CBReasonCodes> di = LookupTableHandler.GetCBReasonCodesAll();

        if (SearchForm)
        {
            lst.Items.Add(new ListItem("All", "-1"));
        }
        else
        {
            lst.Items.Add(new ListItem("--Select--", "-1"));
        }

        foreach (KeyValuePair<string, CBReasonCodes> kvp in di)
        {
            string mytext = String.Format("{0}: {1}: {2}", kvp.Value.bankType, kvp.Value.id, kvp.Value.name);
            string myval = kvp.Key;

            lst.Items.Add(new ListItem(mytext, myval));
        }

    }

    public static void LoadComboRRReasonCodes(ListControl lst, bool SearchForm)
    {

        Dictionary<string, CBReasonCodes> di = LookupTableHandler.GetRRReasonCodesAll();

        if (SearchForm)
        {
            lst.Items.Add(new ListItem("All", "-1"));
        }
        else
        {
            lst.Items.Add(new ListItem("--Select--", "-1"));
        }

        foreach (KeyValuePair<string, CBReasonCodes> kvp in di)
        {
            if (!string.IsNullOrEmpty(kvp.Value.bankType))
            {
                string mytext = String.Format("{0}: {1}: {2}", kvp.Value.bankType, kvp.Value.name, kvp.Value.description);
                string myval = kvp.Key;
                lst.Items.Add(new ListItem(mytext, myval));
            }
        }

    }

    public static void LoadMerchantMIDs(ListControl lst, string MerchantAppUID, bool SearchForm)
    {
        DataMerchantApp data = new DataMerchantApp();
        IList<GenericListItem> app = new List<GenericListItem>();

        app = data.GetMerchantMIDs(MerchantAppUID);

        lst.Items.Clear();

        if (SearchForm)
            lst.Items.Add(new ListItem("All", "-1"));
        else
            lst.Items.Add(new ListItem("--Select--", "-1"));

        foreach (GenericListItem item in app)
        {
            lst.Items.Add(new ListItem(item.ItemText, item.ItemValue));
        }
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

}