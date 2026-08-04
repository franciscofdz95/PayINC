using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Web;

using PaymentXP.Facade;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Linq;

public class DataGridPaging
{
    private static string keyCount = "{0}_Count";
    private static string keyTotal = "{0}_Total";
    private static string _KeyStats = "{0}_Stats";

    public DataGridPaging()
    { }

    public static DataView GetPendingACHPresets(Hashtable prms)
    {
        AchTransactionFacade facade = new AchTransactionFacade();
        DataSet ds = facade.GetPendingAchPresets(UserSessions.CurrentMerchant.ID, prms);

        DataView dv = ds.Tables[0].DefaultView;
        return dv;
    }

    public static DataView GetACHPresets(Hashtable prms)
    {
        AchTransactionFacade facade = new AchTransactionFacade();
        DataSet ds = facade.GetAchPresets(UserSessions.CurrentMerchant.ID, prms);

        DataView dv = ds.Tables[0].DefaultView;
        return dv;
    }

    /******************************************************************/
    //Customer - getting result set    
    public static DataView GetCustomersPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetCustomersPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetCustomersPagingCore(prms, pageSize, currentPage, key, key_count);

        return (DataView)HttpContext.Current.Items[key];
    }

    //Customer - getting count
    public static int GetCustomersPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetCustomersPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetCustomersPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }
    
    //Customer Paging - Core function to hit data layer once
    private static void GetCustomersPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;
       
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCustomers_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];

            }

            else
            {
                dv = null;
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);

        }
    }

    /******************************************************************/
    public static int GetItemsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchItems_PagingCount";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
        return Convert.ToInt32(rows);
    }

    public static List<string> GetAlertContacts(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_GetMerchantAlertContacts";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

        List<string> contacts = new List<string>();

        if (ds != null)
        {
            if (ds.Tables.Count > 0)
            {
                for(int i = 0;i <ds.Tables[0].Rows.Count;i++)
                contacts.Add(ds.Tables[0].Rows[i]["ID"].ToString());
            }
        }

        return contacts;
    }

    public static DataView GetItemsPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        if (prms == null)
            return null;

        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchItems_Paging";
        cmd.CommandType = CommandType.StoredProcedure;
        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        DataView dv = ds.Tables[0].DefaultView;

        return dv;
    }

    public static DataTable GetAchBatchesPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetAchBatchesPagingRowTotal_" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Batch_PagingTotal";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringACHBuild());

            HttpContext.Current.Items[key] = dt;
        }

        return (DataTable)HttpContext.Current.Items[key];

    }

    public static int GetAchBatchesPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetAchBatchesPagingRowCount_" + ControlID;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Batch_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringACHBuild());

            HttpContext.Current.Items[key] = CommonUtility.Util.if_i(rows, 0);
        }

        return (int)HttpContext.Current.Items[key];

    }

    public static DataView GetAchBatchesPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetAchBatchesPaging_" + ControlID;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Batch_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            DataView dv = ds.Tables[0].DefaultView;
            HttpContext.Current.Items[key] = dv;
        }

        return (DataView)HttpContext.Current.Items[key];
    }

    public static DataTable GetCCBatchesPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetCCBatchesPagingRowTotal_" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_Batch_PagingTotal";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            HttpContext.Current.Items[key] = dt;
        }

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetCCBatchesPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetCCBatchesPagingRowCount_" + ControlID;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_Batch_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
            HttpContext.Current.Items[key] = CommonUtility.Util.if_i(rows, 0);
        }

        return (int)HttpContext.Current.Items[key];
    }

    public static DataView GetCCBatchesPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetCCBatchesPaging_" + ControlID;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_Batch_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = ds.Tables[0].DefaultView;
            HttpContext.Current.Items[key] = dv;
        }

        return (DataView)HttpContext.Current.Items[key];
    }

    public static DataTable GetPayPalBatchesPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetPayPalBatchesPagingRowTotal_" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_BatchPayPal_PagingTotal";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());
            HttpContext.Current.Items[key] = dt;
        }

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetPayPalBatchesPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetPayPalBatchesPagingRowCount_" + ControlID;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_BatchPayPal_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
            HttpContext.Current.Items[key] = CommonUtility.Util.if_i(rows, 0);
        }

        return (int)HttpContext.Current.Items[key];
    }

    public static DataView GetPayPalBatchesPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetPayPalBatchesPaging_" + ControlID;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Search_BatchPayPal_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = ds.Tables[0].DefaultView;
            HttpContext.Current.Items[key] = dv;
        }

        return (DataView)HttpContext.Current.Items[key];
    }

    //public static int GetMerchantsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    //{
    //    string key = "GetMerchantsPagingRowCount_" + ControlID;

    //    if (HttpContext.Current.Items[key] == null)
    //    {
    //        SqlCommand cmd = new SqlCommand();
    //        cmd.CommandText = "sp_SearchMerchantApps_PagingCount";
    //        cmd.CommandType = CommandType.StoredProcedure;

    //        DataLayer.AppendParamters(cmd, prms);

    //        string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
    //        HttpContext.Current.Items[key] = CommonUtility.Util.if_i(rows, 0);
    //    }

    //    return (int)HttpContext.Current.Items[key];
    //}

    //public static DataView GetMerchantsPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    //{
    //    if (prms == null)
    //        return null;

    //    string key = "GetMerchantsPaging_" + ControlID;

    //    if (HttpContext.Current.Items[key] == null)
    //    {
    //        SqlCommand cmd = new SqlCommand();
    //        cmd.CommandText = "sp_SearchMerchantApps_Paging";
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        DataLayer.AppendParamters(cmd, prms);

    //        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

    //        DataView dv = ds.Tables[0].DefaultView;
    //        HttpContext.Current.Items[key] = dv;
    //    }

    //    return (DataView)HttpContext.Current.Items[key];
    //}

    public static DataTable GetMerchantsPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetMerchantAppsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        DataGridPaging.GetMerchantAppsCore(prms, PageSize, CurrentPage, ControlID, key, key_count);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetMerchantsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetMerchantAppsPagingRowCount_" + CommonUtility.Security.GenerateMD5ForObject(prms);

        string key_count = String.Format(keyCount, key);

        DataGridPaging.GetMerchantAppsCore(prms, PageSize, CurrentPage, ControlID, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    /* MerchantApps: Core */
    private static void GetMerchantAppsCore(Hashtable prms, int PageSize, int CurrentPage, string ControlID, string key, string key_count)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            int _totalRecordCount = 0;

            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        _totalRecordCount = int.Parse(ds.Tables[0].Rows[0]["TotalRecordCount"].ToString());
                    }
                }
            }

            HttpContext.Current.Items.Add(key, ds.Tables[0]);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
        }
    }

    public static int GetACHRecurringPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetCCRecurringPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetACHRecurringPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static DataView GetACHRecurringPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetCCRecurringPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetACHRecurringPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (DataView)HttpContext.Current.Items[key];
    }

    private static void GetACHRecurringPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Recurring_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
        }
    }

    public static DataView GetExpiringCards(Hashtable prms)
    {
        if (prms == null)
            return null;

        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchRecurringExpiringCards";
        //cmd.CommandText = "sp_SearchExpiringCards";
        cmd.CommandType = CommandType.StoredProcedure;
        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

        DataView dv = ds.Tables[0].DefaultView;
        return dv;
    }
    
    public static DataView GetExpiringCardsPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetExpiringCardsPaging_" + ControlID;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRecurringExpiringCards_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
            DataView dv = ds.Tables[0].DefaultView;
            HttpContext.Current.Items[key] = dv;
        }

        return (DataView)HttpContext.Current.Items[key];
    }

    public static int GetExpiringCardsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        if (prms == null)
            return 0;

        string key = "GetExpiringCardsPagingRowCount_" + ControlID;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRecurringExpiringCards_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
            HttpContext.Current.Items[key] = CommonUtility.Util.if_i(rows, 0);
        }

        return (int)HttpContext.Current.Items[key];
    }

    /******************************************************************/
    //ACH Returns - getting result set    
    public static DataView GetACHReturnsPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetACHReturnsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHReturnsPagingCore(prms, pageSize, currentPage, key, key_count, key_Total);

        return (DataView)HttpContext.Current.Items[key];
    }

    //ACH Returns - getting count
    // 08/05/2016   Rajesh Chandgothia  Added logic for checking merchant having new merchantid or not
    public static int GetACHReturnsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetACHReturnsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);
        GetACHReturnsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);
       return (int)HttpContext.Current.Items[key_count];
    }

    //ACH Returns - getting total maount
    public static decimal GetACHReturnsPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetACHReturnsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHReturnsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (decimal)HttpContext.Current.Items[key_Total];

    }

    //ACH Returns Paging - Core function to hit data layer once
    private static void GetACHReturnsPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_total)
    {
        int totalRecordCount = 0;
        decimal totalAmount = 0;
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
           // cmd.CommandText = "Ach_Search_Return_Paging";
            cmd.CommandText = "Ach_Search_Return_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
                totalAmount = (decimal)ds.Tables[0].Rows[0]["TotalReturnAmount"];

            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
            HttpContext.Current.Items.Add(key_total, totalAmount);

        }
    }
       
    /******************************************************************/
    //Modify the Merchantkey and ZID if you find a match on the ZID and merchant key on the request which came in.
    private static void GetMIDMigrationACHReturnsPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_total)
    {
        int totalRecordCount = 0;
        decimal totalAmount = 0;
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_MIDMigration_Search_Return_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
                totalAmount = (decimal)ds.Tables[0].Rows[0]["TotalReturnAmount"];

            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
            HttpContext.Current.Items.Add(key_total, totalAmount);

        }
    }

    /******************************************************************/
    //ACH Transactions - getting result set    
    public static DataView GetACHTransactionsPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetACHTransactionsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHTransactionsPagingCore(prms, pageSize, currentPage, key, key_count, key_Total);

        return (DataView)HttpContext.Current.Items[key];
    }

    //ACH Transactions - getting count
    public static int GetACHTransactionsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetACHTransactionsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHTransactionsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (int)HttpContext.Current.Items[key_count];
    }

    //ACH Transactions - getting total maount
    public static decimal GetACHTransactionsPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetACHTransactionsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHTransactionsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (decimal)HttpContext.Current.Items[key_Total];

    }

    //ACH Transactions Paging - Core function to hit data layer once
    private static void GetACHTransactionsPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_total)
    {
        int totalRecordCount = 0;
        decimal totalAmount = 0;
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_Transactions_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
                totalAmount = (decimal)ds.Tables[0].Rows[0]["TotalAmount"];

            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
            HttpContext.Current.Items.Add(key_total, totalAmount);

        }
    }


  
    /******************************************************************/
    //ACH TransVoidCredit - getting result set    
    public static DataView GetACHTransVoidCreditPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetACHTransVoidCreditPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHTransVoidCreditPagingCore(prms, pageSize, currentPage, key, key_count, key_Total);

        return (DataView)HttpContext.Current.Items[key];
    }

    //ACH TransVoidCredit - getting count
    public static int GetACHTransVoidCreditPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetACHTransVoidCreditPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHTransVoidCreditPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (int)HttpContext.Current.Items[key_count];
    }

    //ACH TransVoidCredit - getting total maount
    public static decimal GetACHTransVoidCreditPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetACHTransVoidCreditPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHTransVoidCreditPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (decimal)HttpContext.Current.Items[key_Total];

    }

    //ACH TransVoidCredit Paging - Core function to hit data layer once
    private static void GetACHTransVoidCreditPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_total)
    {
        int totalRecordCount = 0;
        decimal totalAmount = 0;
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_TransVoidCredit_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
                totalAmount = (decimal)ds.Tables[0].Rows[0]["TotalAmount"];

            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
            HttpContext.Current.Items.Add(key_total, totalAmount);

        }
    }


    /******************************************************************/
    //CC Transactions - getting result set    
    public static DataView GetCCTransactionsPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetCCTransactionsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetCCTransactionsPagingCore(prms, pageSize, currentPage, key, key_count, key_Total);

        return (DataView)HttpContext.Current.Items[key];
    }

    //CC Transactions - getting count
    public static int GetCCTransactionsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetCCTransactionsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetCCTransactionsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (int)HttpContext.Current.Items[key_count];
    }

    //CC Transactions - getting total maount
    public static decimal GetCCTransactionsPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetCCTransactionsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetCCTransactionsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (decimal)HttpContext.Current.Items[key_Total];

    }

    //CC Transactions Paging - Core function to hit data layer once
    private static void GetCCTransactionsPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_total)
    {
        int totalRecordCount = 0;
        decimal totalAmount = 0;
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTransactionsPaging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
                totalAmount = (decimal)ds.Tables[0].Rows[0]["TotalAmount"];
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
            HttpContext.Current.Items.Add(key_total, totalAmount);
            
        }
    }

    /******************************************************************/
    //CC TransVoidCredit - getting result set    
    public static DataView GetCCTransVoidCreditPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetCCTransVoidCreditPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetCCTransVoidCreditPagingCore(prms, pageSize, currentPage, key, key_count, key_Total);

        return (DataView)HttpContext.Current.Items[key];
    }

    //CC TransVoidCredit - getting count
    public static int GetCCTransVoidCreditPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetCCTransVoidCreditPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetCCTransVoidCreditPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (int)HttpContext.Current.Items[key_count];
    }

    //CC TransVoidCredit - getting total maount
    public static decimal GetCCTransVoidCreditPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetCCTransVoidCreditPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetCCTransVoidCreditPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (decimal)HttpContext.Current.Items[key_Total];

    }

    //CC TransVoidCredit Paging - Core function to hit data layer once
    private static void GetCCTransVoidCreditPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_total)
    {
        int totalRecordCount = 0;
        decimal totalAmount = 0;
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTransVoidCreditPaging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
                totalAmount = (decimal)ds.Tables[0].Rows[0]["TotalAmount"];

            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
            HttpContext.Current.Items.Add(key_total, totalAmount);

        }
    }

    /******************************************************************/


    //public static decimal GetCCTransVoidCreditPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    //{
    //    string key = "GetCCTransVoidCreditPagingRowTotal_" + CommonUtility.Security.GenerateMD5ForObject(prms);

    //    if (HttpContext.Current.Items[key] == null)
    //    {
    //        SqlCommand cmd = new SqlCommand();
    //        cmd.CommandText = "sp_SearchTransVoidCreditPagingTotal";
    //        cmd.CommandType = CommandType.StoredProcedure;

    //        DataLayer.AppendParamters(cmd, prms);

    //        string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());

    //        decimal val = Convert.ToDecimal((String.IsNullOrEmpty(rows)) ? "0" : rows);
    //        HttpContext.Current.Items[key] = val;
    //    }

    //    return (decimal)HttpContext.Current.Items[key];
    //}

    //public static int GetCCTransVoidCreditPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    //{
    //    string key = "GetCCTransVoidCreditPagingRowCount_" + ControlID;

    //    if (HttpContext.Current.Items[key] == null)
    //    {
    //        SqlCommand cmd = new SqlCommand();
    //        cmd.CommandText = "sp_SearchTransVoidCreditPagingCount";
    //        cmd.CommandType = CommandType.StoredProcedure;

    //        DataLayer.AppendParamters(cmd, prms);

    //        string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
    //        HttpContext.Current.Items[key] = CommonUtility.Util.if_i(rows, 0);
    //    }

    //    return (int)HttpContext.Current.Items[key];
    //}

    //public static DataView GetCCTransVoidCreditPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    //{
    //    if (prms == null)
    //        return null;

    //    string key = "GetCCTransVoidCreditPaging_" + ControlID;

    //    if (HttpContext.Current.Items[key] == null)
    //    {
    //        SqlCommand cmd = new SqlCommand();
    //        cmd.CommandText = "sp_SearchTransVoidCreditPaging";
    //        cmd.CommandType = CommandType.StoredProcedure;

    //        DataLayer.AppendParamters(cmd, prms);

    //        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

    //        DataView dv = ds.Tables[0].DefaultView;
    //        HttpContext.Current.Items[key] = dv;
    //    }

    //    return (DataView)HttpContext.Current.Items[key];
    //}

    public static int GetCCRecurringPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetCCRecurringPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetCCRecurringPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static DataView GetCCRecurringPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetCCRecurringPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetCCRecurringPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (DataView)HttpContext.Current.Items[key];
    }

    private static void GetCCRecurringPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRecurring_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
        }
    }

    public static DataSet GetQuickBooksBatch(Hashtable prms)
    {
        if (prms == null)
            return null;
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_Search_Batch_QuickBooks";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);
        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        return ds;
    }

    public static DataSet GetQuickBooksTrans(Hashtable prms)
    {
        if (prms == null)
            return null;
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SelectQuickTrans";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);
        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        return ds;
    }

    public static DataSet GetQuickBooksBatches(Hashtable prms)
    {
        if (prms == null)
            return null;
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SelectQuickBatch";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);
        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        return ds;
    }

    public static int GetChangeLogsPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {

        string key = "GetChangeLogsPagingCount_" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (HttpContext.Current.Items[key] == null)
        {
            HttpContext.Current.Items[key] = DataChangeLogs.SearchChangeLogs_PagingCount(prms);
        }

        return (int)HttpContext.Current.Items[key];
    }

    public static List<ChangeLogs> GetChangeLogsPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetChangeLogsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (HttpContext.Current.Items[key] == null)
        {
            HttpContext.Current.Items[key] = DataChangeLogs.SearchChangeLogs_Paging(prms);
        }

        return (List<ChangeLogs>)HttpContext.Current.Items[key];
    }

    public static DataSet GetDeclineSummary(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_ReportFraudXPSummary";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

        return ds;
    }

    public static DataSet GetACHSummary(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "Ach_SummaryReport";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        return ds;
    }
    public static DataSet GetMIDMigrationACHSummary(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "Ach_MIDMigrationSummaryReport";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        return ds;
    }
    public static DataView GetAlertContactsPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetAlertContactsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetAlertContactsPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (DataView)HttpContext.Current.Items[key];
    }

    public static int GetAlertContactsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        
        string key = "GetAlertContactsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetAlertContactsPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    private static void GetAlertContactsPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;
      
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMerchantAlertContacts";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
        }
    }

    public static DataView GetMerchantCardNumberBlocksPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetMerchantCardNumberBlocks_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetMerchantCardNumberBlocksPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (DataView)HttpContext.Current.Items[key];
    }

    public static int GetMerchantCardNumberBlocksCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetMerchantCardNumberBlocks_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetMerchantCardNumberBlocksPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    private static void GetMerchantCardNumberBlocksPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;
      
        if (!HttpContext.Current.Items.Contains(key) && prms != null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCardNumberBlocks";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
        }
    }

    public static DataView GetMerchantIPBlockPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetMerchantIPBlocks_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetMerchantIPBlockPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (DataView)HttpContext.Current.Items[key];
    }

    public static int GetMerchantIPBlockCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetMerchantIPBlocks_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetMerchantIPBlockPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    private static void GetMerchantIPBlockPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;

        if (!HttpContext.Current.Items.Contains(key) && prms != null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchIPBlocks";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
        }
    }

    public static DataSet GetFraudXPSummary(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchFXPFilteredTrans";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

        return ds;
    }

    public static DataSet GetTransactionStatus(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchMerchantTransactionStatus";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

        return ds;
    }

    public static DataSet GetIssuerDeclineTransactions(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchIssuerDeclineTrans";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

        return ds;
    }

    public static DataSet GetFXPReviewTransactions(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchFXPReviewTrans";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

        return ds;
    }

    public static DataSet GetFXPDeclineTransactions(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchFXPDeclineTrans";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

        return ds;
    }

    public static DataView GetMerchantBinBlockPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetMerchantBinBlock_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetMerchantBinBlockPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (DataView)HttpContext.Current.Items[key];
    }

    public static int GetMerchantBinBlockCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetMerchantBinBlock_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetMerchantBinBlockPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    private static void GetMerchantBinBlockPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;

        if (!HttpContext.Current.Items.Contains(key) && prms != null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantBinBlock_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
        }
    }


    /******************************************************************/
    //L2/L3 transactions - getting result set    
    public static DataView GetLevelDataTransPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetLevelDataTransPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetLevelDataTransPagingCore(prms, pageSize, currentPage, key, key_count);

        return (DataView)HttpContext.Current.Items[key];
    }

    //L2/L3 transactions - getting count
    public static int GetLevelDataTransPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetLevelDataTransPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetLevelDataTransPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    //L2/L3 transactions Paging - Core function to hit data layer once
    private static void GetLevelDataTransPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;

        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLevelDataTransPaging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];

            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);

        }
    }

    /******************************************************************/


    ///<summary>
    ///Account Updater Token Details Reports
    /// </summary>

    /******************************************************************/
    
    public static DataView GetAUTokenDetailsPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "TokenDetailsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetAUTokenDetailsPagingCore(prms, pageSize, currentPage, key, key_count);

        return (DataView)HttpContext.Current.Items[key];
    }

    //Account updater Token Details Report - getting count
    public static int GetAUTokenDetailsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "TokenDetailsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetAUTokenDetailsPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    //Account updater Token Details Report - Core function to hit data layer once
    private static void GetAUTokenDetailsPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;

        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_SearchAUBatchRecordPaging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];

            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);

        }
    }


    /******************************************************************/




    public static DataView GetAUReportActivityPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetAUReportActivityPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Stats = String.Format(DataGridPaging._KeyStats, key);

        GetAUReportActivityCore(prms, pageSize, currentPage, key, key_count, key_Stats);

        return (DataView)HttpContext.Current.Items[key];
    }
        
    public static int GetAUReportActivityCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetAUReportActivityPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Stats = String.Format(DataGridPaging._KeyStats, key);

        GetAUReportActivityCore(prms, PageSize, CurrentPage, key, key_count, key_Stats);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static DataView GetAUReportActivityStats(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetAUReportActivityPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Stats = String.Format(DataGridPaging._KeyStats, key);

        GetAUReportActivityCore(prms, PageSize, CurrentPage, key, key_count, key_Stats);

        return (DataView)HttpContext.Current.Items[key_Stats];
    }

    private static void GetAUReportActivityCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_stat)
    {
        int totalRecordCount = 0;

        if (!HttpContext.Current.Items.Contains(key) && prms.Count > 0)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_ReportActivity_Paging";
            
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();
            DataView dvStats = new DataView();

            if (ds.Tables.Count > 1)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    dv = ds.Tables[0].DefaultView;
                    totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
                }

                dvStats = ds.Tables[1].DefaultView;
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_stat, dvStats);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);

        }
    }




 /******************************************************************/

    //ACH Review Transactions - getting result set    
    public static DataView GetACHReviewTransactionsPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetACHReviewTransactionsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHReviewTransactionsPagingCore(prms, pageSize, currentPage, key, key_count, key_Total);

        return (DataView)HttpContext.Current.Items[key];
    }


    //ACH Review Transactions - getting count
    public static int GetACHReviewTransactionsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetACHReviewTransactionsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHReviewTransactionsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (int)HttpContext.Current.Items[key_count];
    }


    //ACH Review Transactions - getting total maount
    public static decimal GetACHReviewTransactionsPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetACHReviewTransactionsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetACHReviewTransactionsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (decimal)HttpContext.Current.Items[key_Total];

    }


    //ACH Review Transactions Paging - Core function to hit data layer once
    private static void GetACHReviewTransactionsPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_total)
    {
        int totalRecordCount = 0;
        decimal totalAmount = 0;
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Ach_Search_ReviewTransactions_Paging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
                totalAmount = (decimal)ds.Tables[0].Rows[0]["TotalAmount"];

            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
            HttpContext.Current.Items.Add(key_total, totalAmount);

        }
    }

    /******************************************************************/

    public static DataSet GetACHTransactionStatus(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchMerchantACHTransactionStatus";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        return ds;
    }

    public static DataSet GetFXPReviewACHTransactions(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchReviewACHTrans";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        return ds;
    }

    public static DataSet GetFXPDeclineACHTransactions(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchDeclineACHTrans";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        return ds;
    }


    public static DataSet GetIssuerDeclineACHTransactions(Hashtable prms)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "sp_SearchIssuerDeclineACHTrans";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);

        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringACHBuild());

        return ds;
    }

    /******************************************************************/

    //CC Transactions for CAU - getting result set    
    public static DataView GetAUTransDetailsPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetAUTransDetailsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetAUTransDetailsPagingCore(prms, pageSize, currentPage, key, key_count, key_Total);

        return (DataView)HttpContext.Current.Items[key];
    }

    //CC Transactions for CAU - getting count
    public static int GetAUTransDetailsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetAUTransDetailsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetAUTransDetailsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (int)HttpContext.Current.Items[key_count];
    }

    //CC Transactions for CAU - getting total maount
    public static decimal GetAUTransDetailsPagingRowTotal(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetAUTransDetailsPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Total = String.Format(keyTotal, key);

        GetAUTransDetailsPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Total);

        return (decimal)HttpContext.Current.Items[key_Total];

    }

    //CC Transactions for CAU Paging - Core function to hit data layer once
    private static void GetAUTransDetailsPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_total)
    {
        int totalRecordCount = 0;
        decimal totalAmount = 0;
        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAUTransactionsPaging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];
                totalAmount = (decimal)ds.Tables[0].Rows[0]["TotalAmount"];
            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
            HttpContext.Current.Items.Add(key_total, totalAmount);

        }
    }
    
    /******************************************************************/
    
    public static DataView GetAUSummaryPaging(Hashtable prms, int pageSize, int currentPage, string ControlID)
    {
        if (prms == null)
            return null;

        string key = "GetAUSummaryPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Stats = String.Format(DataGridPaging._KeyStats, key);

        GetAUSummaryPagingCore(prms, pageSize, currentPage, key, key_count, key_Stats);

        return (DataView)HttpContext.Current.Items[key];
    }

    //Account updater Summary Report - getting count
    public static int GetAUSummaryPagingRowCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetAUSummaryPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Stats = String.Format(DataGridPaging._KeyStats, key);

        GetAUSummaryPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Stats);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static DataView GetAUSummaryPagingStats(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetAUReportActivityPaging_" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_Stats = String.Format(DataGridPaging._KeyStats, key);

        GetAUSummaryPagingCore(prms, PageSize, CurrentPage, key, key_count, key_Stats);

        return (DataView)HttpContext.Current.Items[key_Stats];
    }

    //Account updater Summary Report - Core function to hit data layer once
    private static void GetAUSummaryPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count, string key_stat)
    {
        int totalRecordCount = 0;

        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_SearchAUSummaryPaging";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            DataView dv = new DataView();
            DataView dvStats = new DataView();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                dv = ds.Tables[0].DefaultView;
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];

                if (ds.Tables.Count > 1)
                {
                    dvStats = ds.Tables[1].DefaultView;
                }

            }

            HttpContext.Current.Items.Add(key, dv);
            HttpContext.Current.Items.Add(key_stat, dvStats);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);

        }
    }


    /******************************************************************/
}

