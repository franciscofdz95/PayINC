using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;
using System.Web;

public class DataGridPaging
{
    private static string keyCount = "{0}_Count";
    private static string keyAmount = "{0}_Amount";

    public DataGridPaging()
    { }

    #region MerchantApps

    /* MerchantApps: Paging Count */
    public static int GetMerchantsPagingRowCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetMerchantAppsPagingRowCount_";

        string key_count = String.Format(keyCount, key);

        DataGridPaging.GetMerchantAppsCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }


    /* MerchantApps: Paging */
    public static DataTable GetMerchantsPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetMerchantAppsPaging_";
        string key_count = String.Format(keyCount, key);

        DataGridPaging.GetMerchantAppsCore(prms, PageSize, CurrentPage, key, key_count);

        return (DataTable)HttpContext.Current.Items[key];
    }


    /* MerchantApps: Core */
    public static void GetMerchantAppsCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count)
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

    #endregion

    #region BatchDepositDetails

    public static DataTable GetBatchDepositDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetBatchDepositDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetBatchDepositDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetBatchDepositDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetBatchDepositDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetBatchDepositDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static decimal GetBatchDepositDetailTotals(Hashtable prms)
    {
        string key = "GetBatchDepositDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetBatchDepositDetailCore(prms, 0, 0, key, key_count, key_amount);

        return (decimal)HttpContext.Current.Items[key_amount];
    }

    private static void GetBatchDepositDetailCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count, string key_amount)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count) || !HttpContext.Current.Items.Contains(key_amount))
        {
            DataTable dt = DataCCBatchDeposits.GetBatchDepositDetailPaging(prms, PageSize, CurrentPage);

            int _totalRecordCount = 0;
            decimal _totalTransAmount = 0;

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());
                    _totalTransAmount = decimal.Parse(dt.Rows[0]["TotalTransAmount"].ToString());

                }
            }

            HttpContext.Current.Items.Add(key, dt);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
            HttpContext.Current.Items.Add(key_amount, _totalTransAmount);
        }
    }

    #endregion

    #region BatchSummry

    public static DataTable GetBatchSummaryPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetBatchSummaryPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetBatchSummaryCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetBatchSummaryPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetBatchSummaryPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetBatchSummaryCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static decimal GetBatchSummaryTotals(Hashtable prms)
    {
        string key = "GetBatchSummaryPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetBatchSummaryCore(prms, 0, 0, key, key_count, key_amount);

        return (decimal)HttpContext.Current.Items[key_amount];
    }

    private static void GetBatchSummaryCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count, string key_amount)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count) || !HttpContext.Current.Items.Contains(key_amount))
        {
            DataTable dt = DataCCBatchDeposits.GetBatchSummaryPaging(prms);

            int _totalRecordCount = 0;
            decimal _totalTransAmount = 0;

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());
                    _totalTransAmount = decimal.Parse(dt.Rows[0]["TotalTransAmount"].ToString());

                }
            }

            HttpContext.Current.Items.Add(key, dt);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
            HttpContext.Current.Items.Add(key_amount, _totalTransAmount);
        }
    }


    #endregion

    #region ChargebackDetail

    public static DataTable GetChargebackDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetChargebackDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetChargebackDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetChargebackDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetChargebackDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetChargebackDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static decimal GetChargebackDetailTotals(Hashtable prms)
    {
        string key = "GetChargebackDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetChargebackDetailCore(prms, 0, 0, key, key_count, key_amount);

        return (decimal)HttpContext.Current.Items[key_amount];
    }

    private static void GetChargebackDetailCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count, string key_amount)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count) || !HttpContext.Current.Items.Contains(key_amount))
        {
            DataTable dt = DataCCChargeback.GetChargebackDetailPaging(prms, PageSize, CurrentPage);

            int _totalRecordCount = 0;
            decimal _totalTransAmount = 0;

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());
                    _totalTransAmount = decimal.Parse(dt.Rows[0]["TotalCBAmount2"].ToString());

                }
            }

            HttpContext.Current.Items.Add(key, dt);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
            HttpContext.Current.Items.Add(key_amount, _totalTransAmount);
        }
    }


    #endregion

    #region PreresolvedDetail

    public static DataTable GetPreresolvedDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetPreresolvedDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetPreresolvedDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetPreresolvedDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetPreresolvedDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetPreresolvedDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static decimal GetPreresolvedDetailTotals(Hashtable prms)
    {
        string key = "GetPreresolvedDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetPreresolvedDetailCore(prms, 0, 0, key, key_count, key_amount);

        return (decimal)HttpContext.Current.Items[key_amount];
    }

    private static void GetPreresolvedDetailCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count, string key_amount)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count) || !HttpContext.Current.Items.Contains(key_amount))
        {
            DataTable dt = DataCCPreresolved.GetPreresolvedDetailPaging(prms, PageSize, CurrentPage);

            int _totalRecordCount = 0;
            decimal _totalTransAmount = 0;

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());
                    _totalTransAmount = decimal.Parse(dt.Rows[0]["TotalCBAmount2"].ToString());

                }
            }

            HttpContext.Current.Items.Add(key, dt);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
            HttpContext.Current.Items.Add(key_amount, _totalTransAmount);
        }
    }


    #endregion

    #region FraudDetail

    public static DataTable GetFraudDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetFraudDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetFraudDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetFraudDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetFraudlDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetFraudDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static decimal GetFraudDetailTotals(Hashtable prms)
    {
        string key = "GetFraudDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetFraudDetailCore(prms, 0, 0, key, key_count, key_amount);

        return (decimal)HttpContext.Current.Items[key_amount];
    }

    private static void GetFraudDetailCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count, string key_amount)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count) || !HttpContext.Current.Items.Contains(key_amount))
        {
            DataTable dt = DataFraudDetails.GetFraudDetailPaging(prms, PageSize, CurrentPage);
            //DataTable dt = DataFraudDetails.GetFraudDetail(prms);
            int _totalRecordCount = 0;
            decimal _totalTransAmount = 0;

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());
                    _totalTransAmount = decimal.Parse(dt.Rows[0]["TotalFraudAmount"].ToString());

                }
            }

            HttpContext.Current.Items.Add(key, dt);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
            HttpContext.Current.Items.Add(key_amount, _totalTransAmount);
        }
    }
    public static DataTable GetFraudDetail(Hashtable prms)
    {
        string key = "GetFraudDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        DataTable dt = DataFraudDetails.GetFraudDetail(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);
        int _totalRecordCount = 0;
        decimal _totalTransAmount = 0;
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());
                _totalTransAmount = decimal.Parse(dt.Rows[0]["TotalAmount"].ToString());

            }
        }

        HttpContext.Current.Items.Add(key, dt);
        HttpContext.Current.Items.Add(key_count, _totalRecordCount);
        HttpContext.Current.Items.Add(key_amount, _totalTransAmount);
        return (DataTable)HttpContext.Current.Items[key];
    }
    public static DataTable GetFraudTypes(Hashtable prms)
    {
        //string key = "GetFraudTypes" + CommonUtility.Security.GenerateMD5ForObject(prms);
        DataTable dt = DataFraudDetails.GetFraudTypes(prms);
        //HttpContext.Current.Items.Add(key, dt);
        return dt;
            //HttpContext.Current.Items[key];
    }

    #endregion

    #region RetrievalDetail

    public static DataTable GetRetrievalDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetRetrievalDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetRetrievalDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetRetrievalDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetRetrievalDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetRetrievalDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static decimal GetRetrievalDetailTotals(Hashtable prms)
    {
        string key = "GetRetrievalDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetRetrievalDetailCore(prms, 0, 0, key, key_count, key_amount);

        return (decimal)HttpContext.Current.Items[key_amount];
    }

    private static void GetRetrievalDetailCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count, string key_amount)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count) || !HttpContext.Current.Items.Contains(key_amount))
        {
            DataTable dt = DataCCRetrievals.GetRetrievalDetailPaging(prms, PageSize, CurrentPage);

            int _totalRecordCount = 0;
            decimal _totalTransAmount = 0;

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());
                    _totalTransAmount = decimal.Parse(dt.Rows[0]["TotalAmount"].ToString());

                }
            }

            HttpContext.Current.Items.Add(key, dt);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
            HttpContext.Current.Items.Add(key_amount, _totalTransAmount);
        }
    }


    #endregion

    #region AdjustmentDetail

    public static DataTable GetAdjustmentDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetAdjustmentDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetAdjustmentDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetAdjustmentDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetAdjustmentDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetAdjustmentDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static Dictionary<string, decimal> GetAdjustmentDetailTotals(Hashtable prms)
    {
        string key = "GetAdjustmentDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetAdjustmentDetailCore(prms, 0, 0, key, key_count, key_amount);

        return (Dictionary<string, decimal>)HttpContext.Current.Items[key_amount];
    }

    private static void GetAdjustmentDetailCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count, string key_amount)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count) || !HttpContext.Current.Items.Contains(key_amount))
        {
            DataTable dt = DataCCBatchDeposits.GetAdjustmentDetailPaging(prms, PageSize, CurrentPage);

            int _totalRecordCount = 0;

            Dictionary<string, decimal> di = new Dictionary<string, decimal>();

            di.Add("TotalAmount", 0);
            di.Add("TotalReturnAmount", 0);
            di.Add("TotalPaymentsAmount", 0);
            di.Add("TotalPrepaidDiscount", 0);
            di.Add("TotalDiscountAmount", 0);
            di.Add("TotalNetAmount", 0);


            if (dt != null && dt.Rows.Count > 0)
            {


                _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());


                di["TotalAmount"] = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]);
                di["TotalReturnAmount"] = Convert.ToDecimal(dt.Rows[0]["TotalReturnAmount"]);
                di["TotalPaymentsAmount"] = Convert.ToDecimal(dt.Rows[0]["TotalPaymentsAmount"]);
                di["TotalPrepaidDiscount"] = Convert.ToDecimal(dt.Rows[0]["TotalPrepaidDiscount"]);
                di["TotalDiscountAmount"] = Convert.ToDecimal(dt.Rows[0]["TotalDiscountAmount"]);
                di["TotalNetAmount"] = Convert.ToDecimal(dt.Rows[0]["TotalNetAmount"]);



            }

            HttpContext.Current.Items.Add(key, dt);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
            HttpContext.Current.Items.Add(key_amount, di);
        }
    }




    #endregion

    #region Documents

    /* Used by Merchant and Agent Document Library */

    //Merchant Documents - getting result set
    public static List<MDoc> GetDocumentPaging(Hashtable prms, int pageSize, int currentPage)
    {
        string key = "GetCBDocumentPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetDocumentPagingCore(prms, pageSize, currentPage, key, key_count);

        return (List<MDoc>)HttpContext.Current.Items[key];
    }

    //Merchant Documents - getting count
    public static int GetDocumentPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetCBDocumentPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetDocumentPagingCore(prms, PageSize, CurrentPage, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    //Merchant Documents - Core function to hit data layer once
    private static void GetDocumentPagingCore(Hashtable prms, int pageSize, int currentPage, string key, string key_count)
    {
        int totalRecordCount = 0;
        if (!HttpContext.Current.Items.Contains(key))
        {
            List<MDoc> li = DataDocuments.GetInstance().GetDocuments_Paging(prms, out totalRecordCount);
            HttpContext.Current.Items.Add(key, li);
            HttpContext.Current.Items.Add(key_count, totalRecordCount);
        }
    }

    #endregion

    #region CorporateSummary

    public static int GetCorporateSummaryPagingRowCount(Hashtable prms, int PageSize, int CurrentPage)
    {

        string key = "GetCorporateSummaryPagingRowCount" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCorporateSummary_PagingCount1";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());
            HttpContext.Current.Items.Add(key, Convert.ToInt32(rows));
        }

        return (int)HttpContext.Current.Items[key];
    }

    public static DataView GetCorporateSummaryPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        if (prms == null)
        {
            return null;
        }

        string key = "GetCorporateSummaryPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (!HttpContext.Current.Items.Contains(key))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCorporateSummary_Paging1";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
            DataView dv = ds.Tables[0].DefaultView;
            HttpContext.Current.Items.Add(key, dv);
        }

        return (DataView)HttpContext.Current.Items[key];
    }

    public static DataTable GetCorporateSummaryTotals(Hashtable prms)
    {
        DataTable dt = null;
        SqlCommand cmd = new SqlCommand();

        cmd.CommandText = "sp_SearchCorporateSummary_Totals";
        cmd.CommandType = CommandType.StoredProcedure;

        DataLayer.AppendParamters(cmd, prms);
        dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

        return dt;
    }

    #endregion

    #region CBMS Related

    public static DataTable GetCBHistory(Hashtable prms)
    {
        string key = "GetCBHistory" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (HttpContext.Current.Items[key] == null)
        {
            DataTable dt = DataCBCase.SelectCBHistory(prms);
            HttpContext.Current.Items.Add(key, dt);
        }

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static Dictionary<string, string> GetCVVResponseCodes()
    {

        string key = "GetCVVResponseCodes";

        DataCreditCardTransaction obj = new DataCreditCardTransaction();

        IList<GenericListItem> list = null;

        Dictionary<string, string> di = null;

        if (HttpContext.Current.Session[key] == null)
        {
            list = obj.GetCVV2Results(new Hashtable());

            if (list != null)
            {
                di = new Dictionary<string, string>();

                foreach (GenericListItem gli in list)
                {
                    di.Add(gli.ItemValue, gli.ItemText);
                }
            }



            HttpContext.Current.Session.Add(key, di);
        }

        return (Dictionary<string, string>)HttpContext.Current.Session[key];
    }

    public static Dictionary<string, string> GetAVSResponseCodes()
    {
        // string key = "GetAVSResponseCodes" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key = "GetAVSResponseCodes";

        DataCreditCardTransaction obj = new DataCreditCardTransaction();

        IList<GenericListItem> list = null;

        Dictionary<string, string> di = null;

        if (HttpContext.Current.Session[key] == null)
        {
            list = obj.GetAVSResults(new Hashtable());

            if (list != null)
            {
                di = new Dictionary<string, string>();

                foreach (GenericListItem gli in list)
                {
                    di.Add(gli.ItemValue, gli.ItemText);
                }
            }



            HttpContext.Current.Session.Add(key, di);
        }

        return (Dictionary<string, string>)HttpContext.Current.Session[key];
    }

    #endregion

    #region TransactionBreakdown

    public static DataTable GetTransactionBreakdownAmountPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetTransactionBreakdownAmountPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (!HttpContext.Current.Items.Contains(key))
        {
            DataTable dt = DataCCBatchDeposits.GetTransactionBreakdownAmount_Paging(prms);
            HttpContext.Current.Items.Add(key, dt);
        }

        return (DataTable)HttpContext.Current.Items[key];

    }

    public static int GetTransactionBreakdownAmountPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetTransactionBreakdownAmountPagingCount" + CommonUtility.Security.GenerateMD5ForObject(prms);
        int count = 0;

        if (!HttpContext.Current.Items.Contains(key))
        {
            count = DataCCBatchDeposits.GetTransactionBreakdownAmount_PagingCount(prms);
            HttpContext.Current.Items.Add(key, count);
        }

        return (int)HttpContext.Current.Items[key];
    }

    public static DataTable GetTransactionBreakdownAVS(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetTransactionBreakdownAVS" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (!HttpContext.Current.Items.Contains(key))
        {
            DataTable dt = DataCCBatchDeposits.GetTransactionBreakdownAVS(prms);
            HttpContext.Current.Items.Add(key, dt);
        }

        return (DataTable)HttpContext.Current.Items[key];
    }

    #endregion

    #region AlertContacts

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

    #endregion

    #region Tickets

    /* Tickets: Paging */
    public static DataTable GetTicketsPaging(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetTicketsPaging_" + ControlID;
        string key_count = String.Format(keyCount, key);

        DataGridPaging.GetTicketsCore(prms, PageSize, CurrentPage, ControlID, key, key_count);

        return (DataTable)HttpContext.Current.Items[key];
    }

    /* Tickets: Count */
    public static int GetTicketsPagingCount(Hashtable prms, int PageSize, int CurrentPage, string ControlID)
    {
        string key = "GetTicketsPaging_" + ControlID;
        string key_count = String.Format(keyCount, key);

        DataGridPaging.GetTicketsCore(prms, PageSize, CurrentPage, ControlID, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    /* Tickets: Core */
    public static void GetTicketsCore(Hashtable prms, int PageSize, int CurrentPage, string ControlID, string key, string key_count)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count))
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTickets_Paging";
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

    #endregion

    #region ACHDetail

    public static DataTable GetACHDetailPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetACHDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetACHDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetACHDetailPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetACHDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetACHDetailCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static decimal GetACHDetailTotals(Hashtable prms)
    {
        string key = "GetACHDetailPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetACHDetailCore(prms, 0, 0, key, key_count, key_amount);

        return (decimal)HttpContext.Current.Items[key_amount];
    }

    private static void GetACHDetailCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count, string key_amount)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count) || !HttpContext.Current.Items.Contains(key_amount))
        {
            DataTable dt = DataACHReports.GetACHDetailPaging(prms, PageSize, CurrentPage);



            int _totalRecordCount = 0;
            decimal _totalTransAmount = 0;

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());
                    _totalTransAmount = decimal.Parse(dt.Rows[0]["TotalAmount"].ToString());

                }
            }

            HttpContext.Current.Items.Add(key, dt);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
            HttpContext.Current.Items.Add(key_amount, _totalTransAmount);
        }
    }

    #endregion

    #region CB Refund Alert Details

    public static DataTable GetAlertDetailsPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetAlertDetailsPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetAlertDetailsCore(prms, key, key_count);

        return (DataTable)HttpContext.Current.Items[key];
    }

    public static int GetAlertDetailsPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetAlertDetailsPagingCount" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);

        GetAlertDetailsCore(prms, key, key_count);

        return (int)HttpContext.Current.Items[key_count];
    }

    private static void GetAlertDetailsCore(Hashtable prms, string key, string key_count)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count))
        {
            DataTable dt = null;
            int _totalRecordCount = 0;

            if (prms != null && prms.Count > 0)
            {
                dt = DataCBCase.GetAlertDetailsPaging(prms);

                if (dt != null && dt.Rows.Count > 0)
                {
                    _totalRecordCount = CommonUtility.Util.if_i(dt.Rows[0]["TotalRecordCount"], 0);
                }
            }

            HttpContext.Current.Items.Add(key, dt);
            HttpContext.Current.Items.Add(key_count, _totalRecordCount);
        }
    }

    #endregion


    /// DM-6099 by Jorge
    #region BatchDepositDetails 

    public static DataTable GetDepositDetailsPaging(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetBatchDepositDetailsPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetDepositDetailsCore(prms, PageSize, CurrentPage, key, key_count, key_amount);
        DataTable dt = (DataTable)HttpContext.Current.Items[key];


        return dt;
    }

    public static int GetDepositDetailsPagingCount(Hashtable prms, int PageSize, int CurrentPage)
    {
        string key = "GetBatchDepositDetailsPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetDepositDetailsCore(prms, PageSize, CurrentPage, key, key_count, key_amount);

        return (int)HttpContext.Current.Items[key_count];
    }

    public static decimal GetDepositDetailsTotals(Hashtable prms)
    {
        string key = "GetBatchDepositDetailsPaging" + CommonUtility.Security.GenerateMD5ForObject(prms);
        string key_count = String.Format(keyCount, key);
        string key_amount = String.Format(keyAmount, key);

        DataGridPaging.GetDepositDetailsCore(prms, 0, 0, key, key_count, key_amount);

        return (decimal)HttpContext.Current.Items[key_amount];
    }

    private static void GetDepositDetailsCore(Hashtable prms, int PageSize, int CurrentPage, string key, string key_count, string key_amount)
    {
        if (!HttpContext.Current.Items.Contains(key) || !HttpContext.Current.Items.Contains(key_count) || !HttpContext.Current.Items.Contains(key_amount))
        {
            DataTable dt = DataCCBatchDeposits.GetBatchDepositDetailsReport(prms);

            int _totalRecordCount = 0;
            decimal _totalTransAmount = 0;

            if (dt != null && dt.Rows.Count > 0)
            {
                if (dt.Columns.Contains("TotalRecordCount"))
                    _totalRecordCount = int.Parse(dt.Rows[0]["TotalRecordCount"].ToString());

                if(dt.Columns.Contains("TotalTransAmount"))
                    _totalTransAmount = decimal.Parse(dt.Rows[0]["TotalTransAmount"].ToString());
            }

            if (!HttpContext.Current.Items.Contains(key)) HttpContext.Current.Items.Add(key, dt);
            if (!HttpContext.Current.Items.Contains(key_count)) HttpContext.Current.Items.Add(key_count, _totalRecordCount);
            if (!HttpContext.Current.Items.Contains(key_amount)) HttpContext.Current.Items.Add(key_amount, _totalTransAmount);
        }
    }


    #endregion
    

    //public static DataSet FraudDetailsReport(Hashtable prms)
    //{
    //    string key = "DefenderActivityReport" + CommonUtility.Security.GenerateMD5ForObject(prms);

    //    if (HttpContext.Current.Items[key] == null)
    //    {
    //        SqlCommand cmd = new SqlCommand();
    //        cmd.CommandText = "sp_ReportFraudDetails";
    //        cmd.CommandType = CommandType.StoredProcedure;

    //        DataLayer.AppendParamters(cmd, prms);

    //        DataSet ds = new DataSet();
    //        ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

    //        HttpContext.Current.Items.Add(key, ds);
    //    }

    //    return (DataSet)HttpContext.Current.Items[key];
    //}

    public static DataSet GetDefenderActivityReport(Hashtable prms)
    {
        string key = "DefenderActivityReport" + CommonUtility.Security.GenerateMD5ForObject(prms);

        if (HttpContext.Current.Items[key] == null)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CBDefAlertSummary";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = new DataSet();
            ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            HttpContext.Current.Items.Add(key, ds);
        }

        return (DataSet)HttpContext.Current.Items[key];
    }

}

