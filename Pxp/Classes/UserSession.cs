using System.Web;
using System.Collections.Generic;
using PaymentXP.BusinessObjects;
using PaymentXP.BusinessObjects.App;

/// <summary>
/// Summary description for UserSession
/// </summary>
public class UserSessions
{
    public UserSessions()
    {
        //
        // TODO: Add constructor logic here
        //
    }

   
    public static string PL
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["PL"] == null)
                return null;
            else
                return HttpContext.Current.Session["PL"].ToString();
        }
        set { HttpContext.Current.Session["PL"] = value; }
    }

    public static string PortalUID
    {
        get { return "4a77c310-4264-45c6-96c1-f7efe61c7d2e"; }
    }

    public static int PortalID
    {
        get { return PaymentXP.BusinessObjects.Constants.PAYMENTXP_PORTAL; }
    }
    
    public static string DeviceId { get; set; }

    public static IList<MeritusNews> CurrentNews
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentNews"] == null)
                return null;
            else
                return (IList<MeritusNews>)HttpContext.Current.Session["CurrentNews"];
        }

        set { HttpContext.Current.Session["CurrentNews"] = value; }
    }

    // PXP-10181 RThakur Dynamic Footer Message
    public static AppsFooterMessage CurrentFooterMessage
    {
        get
        {
            if (HttpContext.Current.Session["CurrentFooterMessage"] == null)
                return null;
            else
                return (AppsFooterMessage)HttpContext.Current.Session["CurrentFooterMessage"];
        }
        set { HttpContext.Current.Session["CurrentFooterMessage"] = value; }
    }

    public static MerchantApp CurrentMerchant
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentMerchant"] == null)
                return null;
            else
                return (MerchantApp)HttpContext.Current.Session["CurrentMerchant"];
        }

        set { HttpContext.Current.Session["CurrentMerchant"] = value; }
    }


    public static AchMerchant CurrentAchMerchant
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentAchMerchant"] == null)
                return null;
            else
                return (AchMerchant)HttpContext.Current.Session["CurrentAchMerchant"];
        }

        set { HttpContext.Current.Session["CurrentAchMerchant"] = value; }
    }

    public static string PrivateLabelUID
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["PrivateLabelUID"] == null)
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
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentPrivateLabel"] == null)
                return null;
            else
                return (PrivateLabel)HttpContext.Current.Session["CurrentPrivateLabel"];
        }

        set { HttpContext.Current.Session["CurrentPrivateLabel"] = value; }
    }

    public static string CurrentURL
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentURL"] == null)
                return null;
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
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentPage"] == null)
                return "Desktop";
            else
                return HttpContext.Current.Session["CurrentPage"].ToString();
        }
        set { HttpContext.Current.Session["CurrentPage"] = value; }
    }

    public static string GETIToken
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["GETIToken"] == null)
                return null;
            else
                return HttpContext.Current.Session["GETIToken"].ToString();
        }
        set { HttpContext.Current.Session["GETIToken"] = value; }
    }

    //This session pertains to the master page for listbar control
    public static string CurrentGroup
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentModule"] == null)
                return "Home";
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
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentModuleKey"] == null)
                return "Home";
            else
                return HttpContext.Current.Session["CurrentModuleKey"].ToString();
        }
        set { HttpContext.Current.Session["CurrentModuleKey"] = value; }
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

    public static IList<MeritusAlert> MeritusAlerts
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["MeritusAlerts"] == null)
                return null;
            else
                return (IList<MeritusAlert>)HttpContext.Current.Session["MeritusAlerts"];
        }
        set { HttpContext.Current.Session["MeritusAlerts"] = value; }
    }

    public static IList<MeritusNews> MeritusNews
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["MeritusNews"] == null)
                return null;
            else
                return (IList<MeritusNews>)HttpContext.Current.Session["MeritusNews"];
        }
        set { HttpContext.Current.Session["MeritusNews"] = value; }
    }

    public static Ticket CurrentTicket
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentTicket"] == null)
                return null;
            else
                return (Ticket)HttpContext.Current.Session["CurrentTicket"];
        }
        set { HttpContext.Current.Session["CurrentTicket"] = value; }
    }

    public static ReceiptConfiguration CurrentReceiptConfiguration
    {
        get
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["CurrentReceiptConfiguration"] == null)
                return null;
            else
                return (ReceiptConfiguration)HttpContext.Current.Session["CurrentReceiptConfiguration"];
        }

        set { HttpContext.Current.Session["CurrentReceiptConfiguration"] = value; }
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