using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using PaymentXP.BusinessObjects;
using System.Collections.Generic;
using PaymentXP.Facade;
using PaymentXP.DataObjects;
using PaymentXP.BusinessObjects.App;

/// <summary>
/// Summary description for UserSessions
/// </summary>
public class UserSessions
{
    public UserSessions()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    //This session pertains to all search screens
    public static DataView SearchResultsDataView
    {
        get 
        {
            if (HttpContext.Current.Session["SearchResultsDataView"] == null)
                return null;
            else
                return (DataView)HttpContext.Current.Session["SearchResultsDataView"];
        }

        set { HttpContext.Current.Session["SearchResultsDataView"] = value; }
    }

    // PXP-10181 RThakur Dynamic Footer Message
    public static AppsFooterMessage CurrentFooterMessage
    {
        get
        {
            try
            {
                if (HttpContext.Current != null)
                {
                    if (HttpContext.Current.Session != null && HttpContext.Current.Session["CurrentFooterMessage"] != null)
                        return (AppsFooterMessage)HttpContext.Current.Session["CurrentFooterMessage"];
                    else
                        return null;    
                }
                else
                    return null;
            }
            catch { return null; }
        }

        set { try { HttpContext.Current.Session["CurrentFooterMessage"] = value; } catch { } }
    }

    public static string PL
    {
        get
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["PL"] != null)
                return HttpContext.Current.Session["PL"].ToString();
            else
                return null;
        }
        set { try { HttpContext.Current.Session["PL"] = value; } catch { } }
    }

    //This session pertains to search screens that need two sessions
    public static DataView SearchResultsDataView2
    {
        get
        {
            if (HttpContext.Current.Session["SearchResultsDataView2"] == null)
                return null;
            else
                return (DataView)HttpContext.Current.Session["SearchResultsDataView2"];
        }

        set { HttpContext.Current.Session["SearchResultsDataView2"] = value; }
    }

    public static string CurrentURL
    {
        get
        {
            if (HttpContext.Current.Session["CurrentURL"] == null)
                return "";
            else
                return HttpContext.Current.Session["CurrentURL"].ToString();
        }
        set { HttpContext.Current.Session["CurrentURL"] = value; }
    }

    //This session pertains to the master page for page title
    public static string CurrentPage
    {
        get
        {
            if (HttpContext.Current.Session["CurrentPage"] == null)
                return "";
            else
                return UserSessions.CurrentModule.ToString() + " --> " + UserSessions.SelectedNode.ToString();
        }
        set { HttpContext.Current.Session["CurrentPage"] = value; }   
    }

    //This session pertains to the master page for listbar control
    public static string CurrentModule
    {
        get
        {
            if (HttpContext.Current.Session["CurrentModule"] == null)
                return "Sales";
            else
                return HttpContext.Current.Session["CurrentModule"].ToString();
        }
        set { HttpContext.Current.Session["CurrentModule"] = value; }

    }

    //This session pertains to the master page for listbar control
    public static string CurrentModuleKey
    {
        get
        {
            if (HttpContext.Current.Session["CurrentModuleKey"] == null)
                return "ModSales";
            else
                return HttpContext.Current.Session["CurrentModuleKey"].ToString();
        }
        set { HttpContext.Current.Session["CurrentModuleKey"] = value; }

    }

    //This session pertains to the master page for all treeview controls
    public static string SelectedNode
    {
        get
        {
            if (HttpContext.Current.Session["SelectedNode"] == null)
                return "Leads";
            else
                return HttpContext.Current.Session["SelectedNode"].ToString();
        }
        set { HttpContext.Current.Session["SelectedNode"] = value; }

    }

    public static User CurrentUser
    {
        get
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["CurrentUser"] != null)
                return (User)HttpContext.Current.Session["CurrentUser"];
            else
                return null;
        }
        set { HttpContext.Current.Session["CurrentUser"] = value; }

    }

    public static Okta.Sdk.Model.User CurrentOktaUser
    {
        get
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["CurrentOktaUser"] != null)
                return (Okta.Sdk.Model.User)HttpContext.Current.Session["CurrentOktaUser"];
            else
                return null;
        }
        set { HttpContext.Current.Session["CurrentOktaUser"] = value; }
    }
    public static DataView LeadsCommunicationsDataView
    {
        get
        {
            if (HttpContext.Current.Session["LeadsCommunicationsDataView"] == null)
                return null;
            else
                return (DataView)HttpContext.Current.Session["LeadsCommunicationsDataView"];
        }
        set { HttpContext.Current.Session["LeadsCommunicationsDataView"] = value; }

    }

    public static Agent CurrentAgent
    {
        get
        {
            if (HttpContext.Current.Session["CurrentAgent"] == null)
                return null;
            else
                return (Agent)HttpContext.Current.Session["CurrentAgent"];
        }

        set { HttpContext.Current.Session["CurrentAgent"] = value; }
    }

    public static MerchantApp CurrentMerchant
    {
        get
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["CurrentMerchant"] != null)
                return (MerchantApp)HttpContext.Current.Session["CurrentMerchant"];
            else
                return null;
        }

        set { HttpContext.Current.Session["CurrentMerchant"] = value; }
    }

    public static string PortalUID
    {

        get { return "76411203-7f8e-4fc1-9cdc-9cf0c8084611 "; }

    }

    public static int PortalID
    {
        get { return PaymentXP.BusinessObjects.Constants.MERCHANT_PORTAL; }
    }

    public static string DeviceId { get; set; }

    public static string PrivateLabelUID
    {
        get
        {
            if (HttpContext.Current.Session["PrivateLabelUID"] == null)
                return null;
            else
                return HttpContext.Current.Session["PrivateLabelUID"].ToString();
        }

        set { HttpContext.Current.Session["PrivateLabelUID"] = value; }
    }

    public static PrivateLabel CurrentPrivateLabel
    {
        get
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["CurrentPrivateLabel"] != null)
                return (PrivateLabel)HttpContext.Current.Session["CurrentPrivateLabel"];
            else
                return null;
        }

        set { HttpContext.Current.Session["CurrentPrivateLabel"] = value; }
    }

    public static Ticket CurrentTicket
    {
        get
        {
            if (HttpContext.Current.Session["CurrentTicket"] == null)
                return null;
            else
                return (Ticket)HttpContext.Current.Session["CurrentTicket"];
        }
        set { HttpContext.Current.Session["CurrentTicket"] = value; }
    }

    //public static List<MerchantServices> CurrentMerchantServices
    //{
    //    get
    //    {
    //        if (HttpContext.Current.Session["CurrentMerchantServices"] == null)
    //            return null;
    //        else
    //            return (List<MerchantServices>)HttpContext.Current.Session["CurrentMerchantServices"];
    //    }
    //    set { HttpContext.Current.Session["CurrentMerchantServices"] = value; }
    //}

    public static Dictionary<string, CBReasonCodes> DiCBReasonCodes
    {
        get
        {
            if (HttpContext.Current.Session["DiCBReasonCodes"] != null)
                return (Dictionary<string, CBReasonCodes>)HttpContext.Current.Session["DiCBReasonCodes"];
            else
                return null;
        }
        set
        {
            HttpContext.Current.Session["DiCBReasonCodes"] = value;
        }
    }

    /// <summary>
    /// Group by universal reasoncode index.
    /// </summary>
    public static Dictionary<string, List<CBReasonCodes>> DiCBUniversal
    {
        get
        {
            if (HttpContext.Current.Session["DiCBUniversal"] != null)
                return (Dictionary<string, List<CBReasonCodes>>)HttpContext.Current.Session["DiCBUniversal"];
            else
                return null;
        }
        set
        {
            HttpContext.Current.Session["DiCBUniversal"] = value;
        }
    }


    public static Dictionary<Guid, CBRulesetBase> DiRuleset
    {
        get
        {
            if (HttpContext.Current.Session["DiRuleset"] == null)
            {

                Dictionary<Guid, CBRulesetBase> di = DataCBRuleset.SelectCBRulesetEntire(UserSessions.CurrentMerchant.SettlePlatformMid);
                HttpContext.Current.Session["DiRuleset"] = di;
            }

            return (Dictionary<Guid, CBRulesetBase>)HttpContext.Current.Session["DiRuleset"];
        }
        set
        {
            HttpContext.Current.Session["DiRuleset"] = value;
        }
    }

    public static PwdChangeConfig PasswordChangeConfig
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["PasswordChangeConfig"] == null)
                return null;
            else
                return (PwdChangeConfig)HttpContext.Current.Session["PasswordChangeConfig"];
        }
        set { HttpContext.Current.Session["PasswordChangeConfig"] = value; }
    }
}
