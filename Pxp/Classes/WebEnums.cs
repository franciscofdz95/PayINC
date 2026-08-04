using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for WebEnums
/// </summary>
public class WebEnums
{
    public WebEnums()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public enum eMenu : int
    {
        NOTSET = 0,
        VT,
        VT_PostSale,
        VT_AuthOnly,
        VT_PostCredit,
        VT_VoidTransaction,
        VT_PostRecurring,
        VT_PostBlindCredit,
        VT_Check21,
        VT_Review,
        VT_LevelData,

        CV,
        CV_ManageCustomer,

        FXP,
        FXP_Review,
        FXP_BasicFilters,
        FXP_AdvancedFilters,
        FXP_IPGeolocation,
        FXP_DeviceReputation,
        FXP_RulesEngine,
        FXP_StatusSummary,

        R,
        R_TransactionDetail,
        R_BatchSummary,
        R_RecurringDetail,
        R_ACHReturnList,
        R_ACHStatement,
        R_ACHJournal,
        R_CustomerBalance,
        R_ExpiringCards,
        R_ChangeLogs,
        R_DeclineSummary,
        R_DeclineRecyclerSummary,
        R_FraudXPSummary,
        R_StatusSummary,
        R_ACHSummary,
        R_InterlinkInsight,

        IXP,
        IXP_AddNewCustomer,
        IXP_ManageInventory,
        IXP_ManageInvoice,
        
        AP,
        AP_ManagePresets,
        AP_ProcessPresets,
        AP_PresetHistory,
        
        BU,
        BU_BatchUpload,
        BU_BatchHistory,
        
        P,
        P_Profile,
        P_GatewayOptions,
        P_CustomerHostedOptions,
        P_ReceiptOptions,
        P_ChangePassword,
        P_AddUser,
        P_QuickBooks,
        P_BillRetry,
        P_Alerts,
        P_LevelOptions,

        AG,
        AG_ACHGuardFilters,
        
        S,
        S_FAQ,
        S_ContactSupport,
    
        T,
        T_CreateNewTicket,
        T_OpenTickets,
        T_RequiringAttention,
        T_InProgress,
        T_ClosedTickets,
        T_SearchTickets,

        AU,
        AU_TokenDetails,
        AU_ActivityReport,

    }
}
