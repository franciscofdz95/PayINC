using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;
using PaymentXP.BusinessObjects.Zeus;
using System.Reflection;
using PaymentXP.DataObjects.Collection;
using System.Configuration;
using System.Linq;
using CommonUtility;

namespace PaymentXP.DataObjects
{
    public class DataMerchantApp
    {
        private static DataMerchantApp m_Instance;

        public static DataMerchantApp GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataMerchantApp();

            return m_Instance;
        }

        public DataMerchantApp()
        { }


        public Dictionary<int, MerchantClass> GetMerchantClass(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAppClass";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            Dictionary<int, MerchantClass> list = new Dictionary<int, MerchantClass>();

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {

                while (dr.Read())
                {
                    MerchantClass mc = new MerchantClass();
                    mc.MerchantClassID = Convert.ToInt32(dr["MerchantClassID"]);
                    mc.MerchantID = Convert.ToInt32(dr["MerchantID"]);
                    mc.ClassName = dr["ClassName"].ToString();
                    mc.AuthorizedUsers = dr["AuthorizedUsers"].ToString().ToUpper();
                    list.Add(mc.MerchantID, mc);
                }

                dr.Close();
            }
            return list;
        }

        public int ActivatePaymentXP(string MerchantAppUID, string MerchantID, string mcc)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ActivatePaymentXP";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            //Added by Koshlendra for PXP-3529- Zeus: Set default Risk parameters for Active merchants start
            cmd.Parameters.Add(new SqlParameter("@Mcc", mcc));
            //Added by Koshlendra for PXP-3529- Zeus: Set default Risk parameters for Active merchants end
            return Convert.ToInt32(DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB()));
        }

        public int ActivateHostedPaymentPage(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertHostedPaymentToken";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return Convert.ToInt32(DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB()));
        }

        public int CheckMerchantApprovedStatusExists(string MerchantAppUID, bool IsACH)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_MerchantApprovedStatusExists";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@IsACH", IsACH));

            return Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
        }

        public int CheckMerchantStatusExists(string MerchantAppUID, string StatusUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_MerchantStatusExists";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MerchantAppUID", MerchantAppUID);
            cmd.Parameters.AddWithValue("@StatusUID", StatusUID);

            return Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
        }
        //PXP-3246
        public int CheckRoleExists(string UserName)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UserRoleExists";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", UserName);

            return Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
        }

        public IList<GenericListItem> GetMerchantAdjustmentFeeItems(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMerchantAdjustmentFeeItems";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["CardName"].ToString();
                item.ItemValue = dr["AchDescription"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetGatewayMode(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetGatewayMode";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //code added for PXPX-17782 by koshkendra Start

        /// <summary>
        /// UpdateQAAppError for updating QAAppError
        /// </summary>
        /// <param name="prms"></param>
        public void UpdateQAAppError(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateQAAppError";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        /// <summary>
        /// InsertQAAppError for adding new QAAppError
        /// </summary>
        /// <param name="prms"></param>
        public void InsertQAAppError(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertQAAppError";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        /// <summary>
        /// DeleteQAAppError for deleteing QAAppError
        /// </summary>
        /// <param name="prms"></param>
        public void DeleteQAAppError(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteQAAppError";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        /// <summary>
        /// Get Selected QAAppError detail
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public QAAppError GetSelectedQAAppError(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Sp_SearchQAAppError";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            QAAppError appError = null;
            if (dr.HasRows)
            {
                dr.Read();
                appError = new QAAppError();
                appError.QAAppErrorID = Convert.ToInt32(dr["QAAppErrorID"]);
                if (!dr["DateErrorFound"].ToString().Equals(string.Empty))
                    appError.DateErrorFound = Convert.ToDateTime(dr["DateErrorFound"]);
                appError.MID = dr["MID"].ToString();
                appError.Rep = dr["Rep"].ToString();
                appError.Dept = dr["Dept"].ToString();
                appError.ErrorFoundBy = dr["ErrorFoundBy"].ToString();
                appError.ErrorOccuredStage = dr["ErrorOccuredStage"].ToString();
                appError.Category = dr["Category"].ToString();
                appError.SubCategory = dr["SubCategory"].ToString();
                appError.Description = dr["Description"].ToString();
                if (!dr["DateCreated"].ToString().Equals(string.Empty))
                    appError.DateCreated = Convert.ToDateTime(dr["DateCreated"]);
                appError.UserCreated = dr["UserCreated"].ToString();
                if (!dr["DateUpdated"].ToString().Equals(string.Empty))
                    appError.DateUpdated = Convert.ToDateTime(dr["DateUpdated"]);
                appError.UserUpdated = dr["UserUpdated"].ToString();

            }
            dr.Close();

            return appError;
        }
        //code added for PXPX-17782 by koshkendra end
        public DataSet GetCustomers(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCustomers";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetNoteTypes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchNoteTypes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public IList<GenericListItem> GetCustomersGeneric(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCustomers";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();

                item.ItemText = dr["CustomerID"].ToString() + ": " + dr["CustomerName"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }


        public bool IsDuplicateMID(Hashtable prms, MerchantBrand Brand)
        {
            bool perform = false;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckDuplicateMID";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            if (dr.Read())
            {
                perform = true;
            }

            dr.Close();
            return perform;

        }

        public Customer GetCustomerWS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCustomer";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            Customer cust = null;

            if (dr.Read())
            {
                cust = new Customer();
                //cust.UID = dr["UID"].ToString();
                cust.CustomerID = dr["CustomerID"].ToString();
                //cust.MerchantAppUID = dr["MerchantAppUID"].ToString();
                cust.MerchantID = DataLayer.Field2Int(dr["MerchantID"]);
                cust.CustomerName = dr["CustomerName"].ToString();
                cust.BillingAddress = dr["BillingAddress"].ToString();
                cust.BillingZip = dr["BillingZip"].ToString();
                cust.BillingFirstName = dr["BillingFirstName"].ToString();
                cust.BillingLastName = dr["BillingLastName"].ToString();
                cust.BillingCity = dr["BillingCity"].ToString();
                cust.BillingState = dr["BillingState"].ToString();
                cust.BillingCountry = dr["BillingCountry"].ToString();
                cust.BillingPhone = dr["BillingPhone"].ToString();
                cust.BillingFax = dr["BillingFax"].ToString();
                cust.BillingEmail = dr["BillingEmail"].ToString();
                cust.ShippingFirstName = dr["ShippingFirstName"].ToString();
                cust.ShippingLastName = dr["ShippingLastName"].ToString();
                cust.ShippingAddress = dr["ShippingAddress1"].ToString();
                cust.ShippingAddress2 = dr["ShippingAddress2"].ToString();
                cust.ShippingCity = dr["ShippingCity"].ToString();
                cust.ShippingState = dr["ShippingState"].ToString();
                cust.ShippingZip = dr["ShippingZip"].ToString();
                cust.ShippingCountry = dr["ShippingCountry"].ToString();
                cust.BankName = dr["BankName"].ToString();
                cust.AccountName = dr["AccountName"].ToString();
                cust.RoutingNumber = dr["RoutingNumber"].ToString();
                //cust.AccountNumber = dr["AccountNumber"].ToString();
                cust.AccountNumberMask = dr["AccountNumberMask"].ToString();
                //cust.CardNumber = dr["CardNumber"].ToString();
                cust.CardNumberMask = dr["CardNumberMask"].ToString();
                cust.CardExpDate = dr["CardExpDate"].ToString();
                cust.UserCreated = dr["UserCreated"].ToString();
                cust.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                cust.UserUpdated = dr["UserUpdated"].ToString();
                cust.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                cust.BankAccountType = dr["BankAccountType"].ToString();

                cust.PayPalBillingID = dr["PayPalBillingID"].ToString();
                cust.PayPalEmail = dr["PayPalEmail"].ToString();

                cust.IsDeleted = DataLayer.Field2Bool(dr["IsDeleted"]);
            }
            dr.Close();
            return cust;
        }

        public Customer GetCustomer(string MerchantID, string CustomerID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);
            prms.Add("@CustomerID", CustomerID);

            return GetCustomer(prms);

        }

        public Customer GetCustomer(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCustomer";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            Customer cust = null;
            try
            {
                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
                if (dr.Read())
                {
                    cust = new Customer();
                    cust.UID = dr["UID"].ToString();
                    cust.CustomerID = dr["CustomerID"].ToString();
                    cust.MerchantAppUID = dr["MerchantAppUID"].ToString();
                    cust.MerchantID = DataLayer.Field2Int(dr["MerchantID"]);
                    cust.CustomerName = dr["CustomerName"].ToString();
                    cust.BillingAddress = dr["BillingAddress"].ToString();
                    cust.BillingZip = dr["BillingZip"].ToString();
                    cust.BillingFirstName = dr["BillingFirstName"].ToString();
                    cust.BillingLastName = dr["BillingLastName"].ToString();
                    cust.BillingCity = dr["BillingCity"].ToString();
                    cust.BillingState = dr["BillingState"].ToString();
                    cust.BillingCountry = dr["BillingCountry"].ToString();
                    cust.BillingPhone = dr["BillingPhone"].ToString();
                    cust.BillingFax = dr["BillingFax"].ToString();
                    cust.BillingEmail = dr["BillingEmail"].ToString();
                    cust.ShippingFirstName = dr["ShippingFirstName"].ToString();
                    cust.ShippingLastName = dr["ShippingLastName"].ToString();
                    cust.ShippingAddress = dr["ShippingAddress1"].ToString();
                    cust.ShippingAddress2 = dr["ShippingAddress2"].ToString();
                    cust.ShippingCity = dr["ShippingCity"].ToString();
                    cust.ShippingState = dr["ShippingState"].ToString();
                    cust.ShippingZip = dr["ShippingZip"].ToString();
                    cust.ShippingCountry = dr["ShippingCountry"].ToString();
                    cust.BankName = dr["BankName"].ToString();
                    cust.AccountName = dr["AccountName"].ToString();
                    cust.RoutingNumber = dr["RoutingNumber"].ToString();
                    cust.AccountNumber = dr["AccountNumber"].ToString();
                    cust.AccountNumberMask = dr["AccountNumberMask"].ToString();
                    cust.CardNumber = dr["CardNumber"].ToString();
                    cust.CardNumberMask = dr["CardNumberMask"].ToString();
                    cust.CardExpDate = dr["CardExpDate"].ToString();
                    cust.UserCreated = dr["UserCreated"].ToString();
                    cust.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                    cust.UserUpdated = dr["UserUpdated"].ToString();
                    cust.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                    cust.BankAccountType = dr["BankAccountType"].ToString();
                    cust.RecordID = DataLayer.Field2Int(dr["RecordID"]);
                    cust.IsDeleted = DataLayer.Field2Bool(dr["IsDeleted"]);

                    cust.PayPalEmail = dr["PayPalEmail"].ToString();
                    cust.PayPalBillingID = dr["PayPalBillingID"].ToString();
                    cust.PayPalBillingIDDisabled = CommonUtility.Util.if_b(dr["PayPalBillingIDDisabled"], false);
                    cust.L2L3Qualified = CommonUtility.Util.if_b(dr["L2L3Qualified"], false);
                    cust.PaymentTokenID = CommonUtility.Util.if_l(dr["PaymentTokenID"], 0);
                    //cust.UpdatedCardExpDate = dr["UpdatedCardExpMMYY"].ToString();
                    //cust.UpdatedCardNumber = dr["UpdatedCardNumber"].ToString();
                    //cust.UpdatedCardNumberMask = dr["UpdatedCardNumberMask"].ToString();
                }
                dr.Close();
            }
            catch (Exception ex)
            {
            }
            return cust;
        }

        public bool InsertCustomer(Customer cust)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCustomer";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@CustomerID", cust.CustomerID));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(cust.MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", cust.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@CustomerName", cust.CustomerName));
            cmd.Parameters.Add(new SqlParameter("@BillingAddress", cust.BillingAddress));
            cmd.Parameters.Add(new SqlParameter("@BillingZip", cust.BillingZip));
            cmd.Parameters.Add(new SqlParameter("@BillingFirstName", cust.BillingFirstName));
            cmd.Parameters.Add(new SqlParameter("@BillingLastName", cust.BillingLastName));
            cmd.Parameters.Add(new SqlParameter("@BillingCity", cust.BillingCity));
            cmd.Parameters.Add(new SqlParameter("@BillingState", cust.BillingState));
            cmd.Parameters.Add(new SqlParameter("@BillingCountry", cust.BillingCountry));
            cmd.Parameters.Add(new SqlParameter("@BillingPhone", cust.BillingPhone));
            cmd.Parameters.Add(new SqlParameter("@BillingFax", cust.BillingFax));
            cmd.Parameters.Add(new SqlParameter("@BillingEmail", cust.BillingEmail));
            cmd.Parameters.Add(new SqlParameter("@ShippingFirstName", cust.ShippingFirstName));
            cmd.Parameters.Add(new SqlParameter("@ShippingLastName", cust.ShippingLastName));
            cmd.Parameters.Add(new SqlParameter("@ShippingAddress1", cust.ShippingAddress));
            cmd.Parameters.Add(new SqlParameter("@ShippingAddress2", cust.ShippingAddress2));
            cmd.Parameters.Add(new SqlParameter("@ShippingCity", cust.ShippingCity));
            cmd.Parameters.Add(new SqlParameter("@ShippingState", cust.ShippingState));
            cmd.Parameters.Add(new SqlParameter("@ShippingZip", cust.ShippingZip));
            cmd.Parameters.Add(new SqlParameter("@ShippingCountry", cust.ShippingCountry));
            cmd.Parameters.Add(new SqlParameter("@BankName", cust.BankName));
            cmd.Parameters.Add(new SqlParameter("@AccountName", cust.AccountName));
            cmd.Parameters.Add(new SqlParameter("@RoutingNumber", cust.RoutingNumber));
            cmd.Parameters.Add(new SqlParameter("@AccountNumber", cust.AccountNumber));
            cmd.Parameters.Add(new SqlParameter("@CardNumber", cust.CardNumber));
            cmd.Parameters.Add(new SqlParameter("@CardExpDate", cust.CardExpDate));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", cust.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@BankAccountType", cust.BankAccountType));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            if (intRows > 0)
            {
                cust.UID = cmd.Parameters["@UID"].Value.ToString();
                cust.Response.Success = 1;
                return true;
            }
            else
            {
                cust.UID = "-1";
                cust.Response.Success = 3;
                cust.Response.Message = "Insert Failed";
                return false;
            }
        }


        public bool UpdateAppStatus(string MerchantAppUID, string StatusUID, string OrigStatusUID, string UserName)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateMerchantAppStatus2";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantAppUID));
                cmd.Parameters.Add(new SqlParameter("@StatusUID", StatusUID));
                cmd.Parameters.Add(new SqlParameter("@OrigStatusUID", OrigStatusUID));
                cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserName));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (rows > 0)
                {
                    perform = true;
                }
                else
                {
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdateCorporateAccount(string MerchantAppUID, string ParentID)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCorporateAccount";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantAppID", MerchantAppUID));

                if (ParentID == string.Empty)
                    cmd.Parameters.Add(new SqlParameter("@ParentID", DBNull.Value));
                else
                    cmd.Parameters.Add(new SqlParameter("@ParentID", ParentID));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (rows > 0)
                {
                    perform = true;
                }
                else
                {
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }
            return perform;
        }

        public bool UpdateAchAppStatus(string MerchantAppUID, string StatusUID, string OrigStatusUID, string UserName)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateMerchantAppStatus3";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantAppUID));
                cmd.Parameters.Add(new SqlParameter("@StatusUID", StatusUID));
                cmd.Parameters.Add(new SqlParameter("@OrigStatusUID", OrigStatusUID));
                cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserName));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (rows > 0)
                {
                    perform = true;
                }
                else
                {
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdateAppStatus(string MerchantAppUID, string StatusUID, string UserName)
        {
            bool perform = false;
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateMerchantAppStatus";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantAppUID));
                cmd.Parameters.Add(new SqlParameter("@StatusUID", StatusUID));
                cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserName));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (rows > 0)
                {
                    perform = true;
                }
                else
                {
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdateAppAssignTo(string MerchantAppUID, string AssignToUID, string UserName)
        {
            bool perform = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateMerchantAppAssignTo";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantAppUID));
                cmd.Parameters.Add(new SqlParameter("@AssignToUID", AssignToUID));
                cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserName));

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (rows > 0)
                {
                    perform = true;
                }
                else
                {
                    perform = false;
                }
            }
            catch (SqlException exc)
            {
                perform = false;
                throw exc;
            }

            return perform;
        }

        public bool UpdateCustomer(Customer cust)
        {
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCustomer";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@CardNumberMask", SqlDbType.VarChar, 20);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prm = new SqlParameter("@AccountNumberMask", SqlDbType.VarChar, 17);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prms.Add(new SqlParameter("@UID", cust.UID));
                cmd.Parameters.Add(new SqlParameter("@CustomerID", cust.CustomerID));
                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", cust.MerchantAppUID));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", cust.MerchantID));
                cmd.Parameters.Add(new SqlParameter("@CustomerName", cust.CustomerName));
                cmd.Parameters.Add(new SqlParameter("@BillingAddress", cust.BillingAddress));
                cmd.Parameters.Add(new SqlParameter("@BillingZip", cust.BillingZip));
                cmd.Parameters.Add(new SqlParameter("@BillingFirstName", cust.BillingFirstName));
                cmd.Parameters.Add(new SqlParameter("@BillingLastName", cust.BillingLastName));
                cmd.Parameters.Add(new SqlParameter("@BillingCity", cust.BillingCity));
                cmd.Parameters.Add(new SqlParameter("@BillingState", cust.BillingState));
                cmd.Parameters.Add(new SqlParameter("@BillingCountry", cust.BillingCountry));
                cmd.Parameters.Add(new SqlParameter("@BillingPhone", cust.BillingPhone));
                cmd.Parameters.Add(new SqlParameter("@BillingFax", cust.BillingFax));
                cmd.Parameters.Add(new SqlParameter("@BillingEmail", cust.BillingEmail));
                cmd.Parameters.Add(new SqlParameter("@ShippingFirstName", cust.ShippingFirstName));
                cmd.Parameters.Add(new SqlParameter("@ShippingLastName", cust.ShippingLastName));
                cmd.Parameters.Add(new SqlParameter("@ShippingAddress1", cust.ShippingAddress));
                cmd.Parameters.Add(new SqlParameter("@ShippingAddress2", cust.ShippingAddress2));
                cmd.Parameters.Add(new SqlParameter("@ShippingCity", cust.ShippingCity));
                cmd.Parameters.Add(new SqlParameter("@ShippingState", cust.ShippingState));
                cmd.Parameters.Add(new SqlParameter("@ShippingZip", cust.ShippingZip));
                cmd.Parameters.Add(new SqlParameter("@ShippingCountry", cust.ShippingCountry));
                cmd.Parameters.Add(new SqlParameter("@BankName", cust.BankName));
                cmd.Parameters.Add(new SqlParameter("@AccountName", cust.AccountName));
                cmd.Parameters.Add(new SqlParameter("@RoutingNumber", cust.RoutingNumber));
                cmd.Parameters.Add(new SqlParameter("@AccountNumber", cust.AccountNumber));
                cmd.Parameters.Add(new SqlParameter("@CardNumber", cust.CardNumber));
                cmd.Parameters.Add(new SqlParameter("@CardExpDate", cust.CardExpDate));
                cmd.Parameters.Add(new SqlParameter("@UserUpdated", cust.UserCreated));
                cmd.Parameters.Add(new SqlParameter("@BankAccountType", cust.BankAccountType));
                cmd.Parameters.Add(new SqlParameter("@IsDeleted", cust.IsDeleted));

                cmd.Parameters.Add(new SqlParameter("@PayPalEmail", cust.PayPalEmail));
                cmd.Parameters.Add(new SqlParameter("@PayPalBillingID", cust.PayPalBillingID));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (rows > 0)
                {
                    cust.CardNumberMask = cmd.Parameters["@CardNumberMask"].Value.ToString();
                    cust.AccountNumberMask = cmd.Parameters["@AccountNumberMask"].Value.ToString();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (SqlException exc)
            {
                return false;
            }
        }

        public bool UpdateCustomerWS(Customer cust, Hashtable prms)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCustomerWS";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter prm = new SqlParameter("@CardNumberMask", SqlDbType.VarChar, 20);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prm = new SqlParameter("@AccountNumberMask", SqlDbType.VarChar, 17);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                if (rows > 0)
                {
                    cust.CardNumberMask = cmd.Parameters["@CardNumberMask"].Value.ToString();
                    cust.AccountNumberMask = cmd.Parameters["@AccountNumberMask"].Value.ToString();
                    cust.Response.Success = 1;
                    return true;
                }
                else
                {
                    cust.UID = "-1";
                    cust.Response.Success = 3;
                    cust.Response.Message = "Update Customer Failed";
                    return false;
                }
            }
            catch (SqlException exc)
            {
                cust.UID = "-1";
                cust.Response.Success = 3;
                cust.Response.Message = "Update Customer Failed";
                return false;
            }
        }

        public bool UpdateCustomerWS(Customer cust)
        {
            try
            {
                ArrayList prms = new ArrayList();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCustomerWS";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@CustomerID", cust.CustomerID));
                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(cust.MerchantAppUID)));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", cust.MerchantID));
                cmd.Parameters.Add(new SqlParameter("@CustomerName", cust.CustomerName));
                cmd.Parameters.Add(new SqlParameter("@BillingAddress", cust.BillingAddress));
                cmd.Parameters.Add(new SqlParameter("@BillingZip", cust.BillingZip));
                cmd.Parameters.Add(new SqlParameter("@BillingFirstName", cust.BillingFirstName));
                cmd.Parameters.Add(new SqlParameter("@BillingLastName", cust.BillingLastName));
                cmd.Parameters.Add(new SqlParameter("@BillingCity", cust.BillingCity));
                cmd.Parameters.Add(new SqlParameter("@BillingState", cust.BillingState));
                cmd.Parameters.Add(new SqlParameter("@BillingCountry", cust.BillingCountry));
                cmd.Parameters.Add(new SqlParameter("@BillingPhone", cust.BillingPhone));
                cmd.Parameters.Add(new SqlParameter("@BillingFax", cust.BillingFax));
                cmd.Parameters.Add(new SqlParameter("@BillingEmail", cust.BillingEmail));
                cmd.Parameters.Add(new SqlParameter("@ShippingFirstName", cust.ShippingFirstName));
                cmd.Parameters.Add(new SqlParameter("@ShippingLastName", cust.ShippingLastName));
                cmd.Parameters.Add(new SqlParameter("@ShippingAddress1", cust.ShippingAddress));
                cmd.Parameters.Add(new SqlParameter("@ShippingAddress2", cust.ShippingAddress2));
                cmd.Parameters.Add(new SqlParameter("@ShippingCity", cust.ShippingCity));
                cmd.Parameters.Add(new SqlParameter("@ShippingState", cust.ShippingState));
                cmd.Parameters.Add(new SqlParameter("@ShippingZip", cust.ShippingZip));
                cmd.Parameters.Add(new SqlParameter("@ShippingCountry", cust.ShippingCountry));
                cmd.Parameters.Add(new SqlParameter("@BankName", cust.BankName));
                cmd.Parameters.Add(new SqlParameter("@AccountName", cust.AccountName));
                cmd.Parameters.Add(new SqlParameter("@RoutingNumber", cust.RoutingNumber));
                cmd.Parameters.Add(new SqlParameter("@AccountNumber", cust.AccountNumber));
                cmd.Parameters.Add(new SqlParameter("@CardNumber", cust.CardNumber));
                cmd.Parameters.Add(new SqlParameter("@CardExpDate", cust.CardExpDate));
                cmd.Parameters.Add(new SqlParameter("@UserUpdated", cust.UserCreated));
                cmd.Parameters.Add(new SqlParameter("@BankAccountType", cust.BankAccountType));

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                if (rows > 0)
                {
                    cust.Response.Success = 1;
                    return true;
                }
                else
                {
                    cust.UID = "-1";
                    cust.Response.Success = 3;
                    cust.Response.Message = "Update Customer Failed";
                    return false;
                }
            }
            catch (SqlException exc)
            {
                cust.UID = "-1";
                cust.Response.Success = 3;
                cust.Response.Message = "Update Customer Failed";
                return false;
            }
        }

        public DataSet GetMerchantAppByStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAppByStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetMerchantAppSummaryDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAppSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetTerminalTypesDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTerminalTypes2";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetMerchantNotesDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public MerchantNotes GetMerchantNotes(string UID, string user)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", UID));
            cmd.Parameters.Add(new SqlParameter("@UserName", user));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<MerchantNotes> list = new List<MerchantNotes>();
            MerchantNotes item = null;

            while (dr.Read())
            {
                item = new MerchantNotes();

                item.UID = dr["MerchantNotesUID"].ToString();
                item.MerchantAppUID = dr["MerchantAppUID"].ToString();
                item.MerchantNoteID = dr["ID"].ToString();
                item.Notes = dr["Notes"].ToString();
                item.RequiresCallback = DataLayer.Field2Bool(dr["RequiresCallback"]);
                item.Subject = dr["Subject"].ToString();
                item.Complaint = DataLayer.Field2Bool(dr["Complaint"]);
                item.RepeatIssue = DataLayer.Field2Bool(dr["RepeatIssue"]);
                item.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                item.UserCreated = dr["UserCreated"].ToString();
                item.UserUpdated = dr["UserUpdated"].ToString();
                item.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                item.Email_Agent = DataLayer.Field2Bool(dr["Email_Agent"]);
                item.View_MPSAll = DataLayer.Field2Bool(dr["View_MPSAll"]);
                item.View_Agent = DataLayer.Field2Bool(dr["View_Agent"]);
                item.View_Bank = DataLayer.Field2Bool(dr["View_Bank"]);

                list.Add(item);
            }

            dr.Close();
            return list[0];
        }

        public int GetMerchantNotesPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantNotes_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return Convert.ToInt32(rows);
        }

        public static DataTable GetMerchantNotesPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantNotes_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds.Tables[0];
        }

        public DataSet GetMerchantDocuments(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchDocumentImages";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringImageDBBuild());
            return ds;
        }

        public DataSet GetMeritusStatements(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMeritusStatements";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetMeritusStatements(int merchantId)
        {
            SqlCommand cmd = new SqlCommand();
            //cmd.CommandText = "sp_SelectMerchantStatements";//Prefixing the given SP name with "z" in below statement on request of Vishal for some production Testing.
            cmd.CommandText = "sp_SelectMerchantStatements";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MerchantID", merchantId);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public void UpdateBillingInsightVisible(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateInsghtVisibleStaging_BillingRDR";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

        }

        public DataSet GetPendingMerchantNotes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectPendingMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetMerchantNotesReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetMerchantAppsUnderwriting(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUnderwritingQueue";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantAppsUnderwritingKeyword(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchUnderwritingQueueKeyword";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetVerificationsMerchantApps(Hashtable prms)
        {
            // if the Merchant does not have existing record in VerificationsMerchantApps table the sp will insert all verifications
            // that are set to active, otherwise sp will return all verifications for this merchant.

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchVerificationsMerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetVerificationsMerchantAppsDetail(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchVerificationsMerchantAppDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetApplicationStatusReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportApplicationStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetRecentDecisonsQueuePaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportRecentDecisonsQueue_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetApplicationStatusReportPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportApplicationStatus_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public int GetApplicationStatusReportPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportApplicationStatus_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return Convert.ToInt32(rows);
        }

        public DataSet GetApplicationStatusByAgent(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportApplicationStatusByAgent";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantApps(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable GetCashAdvanceMerchants(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCashAdvanceMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public SqlDataReader GetCorporateAccounts(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCorporateAccount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }

        public SqlDataReader GetSearchMerchantApps_Fonality(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps_Fonality";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantAppsMerchantWebsite(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps_MerchantWebsite";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantAppsVT(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps_VT";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantStatusReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportMerchantStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantStatusReportHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportMerchantStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantStatusReportAchHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportMerchantStatusAchHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetUWMTDReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_UW_MTD";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchant(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetFDRBoardingFields(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FDT171Export";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetUWDetailsReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_UW_Details";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetUWDetailDeclinesReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Report_UW_Details_Declines";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetDealCountSummaryReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportDealCountSummary";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetSicCodes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchSicCodes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetQIRVendors(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectQIRVendor";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }


        public DataSet GetMerchantApps_UnderwritingApproved(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps_UnderwritingApproved";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantApps_UnderwritingPending(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps_UnderwritingPending";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public int UpdateVerificationsMerchantApps(VerificationsMerchantApps vmapps)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateVerificationsMerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@VerificationsUID", vmapps.VerificationUID));
            cmd.Parameters.Add(new SqlParameter("@MerchantUID", vmapps.MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@verified", vmapps.Verified));
            cmd.Parameters.Add(new SqlParameter("@adequate", vmapps.Adequate));
            cmd.Parameters.Add(new SqlParameter("@waived", vmapps.Waived));

            if (vmapps.Notes == null || vmapps.Notes.Length == 0)
                cmd.Parameters.Add(new SqlParameter("@notes", DBNull.Value));
            else
                cmd.Parameters.Add(new SqlParameter("@notes", vmapps.Notes));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }       

        public int UpdateCreditDetailVerifications(CreditDetailVerifications cdv)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateCreditDetailVerifications";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantUID", cdv.MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@VerificationUID", cdv.VerificationUID));
            cmd.Parameters.Add(new SqlParameter("@PersonalInformation", cdv.PersonalInformation));
            cmd.Parameters.Add(new SqlParameter("@Inquiries", cdv.Inquiries));
            cmd.Parameters.Add(new SqlParameter("@Bankruptcy", cdv.Bankruptcy));
            cmd.Parameters.Add(new SqlParameter("@Judgement", cdv.Judgement));
            cmd.Parameters.Add(new SqlParameter("@Alerts", cdv.Alerts));
            cmd.Parameters.Add(new SqlParameter("@FedTaxLiens", cdv.FedTaxLien));
            cmd.Parameters.Add(new SqlParameter("@CreditScore", cdv.CreditScore));
            cmd.Parameters.Add(new SqlParameter("@ScoreAdequate", cdv.ScoreAdequate));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public DataSet GetMerchantAppsKeyword(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantAppsKeyword";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantStatusHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        //PXP-7623 RThakur
        public DataSet GetMerchantDocumentHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchDocumentsChangeHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetMerchantCCStatusHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCCStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }


        public bool HasStatus(string merchantapp_uid, string status_uid)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppUID", merchantapp_uid);
            prms.Add("@StatusUID", status_uid);

            DataSet ds = DataMerchantApp.GetInstance().GetMerchantStatusHistory(prms);

            return (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0) ? true : false;
        }

        public DataSet GetMerchantApps(Lead lead)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@LeadsUID", lead.LeadID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public MerchantApp GetMerchantApp(int merchantID, string merchantKey)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Select_MerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;

            string ServerName = DataLayer.Field2Str(ConfigurationManager.AppSettings["ServerName"]);

            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", merchantID);

            switch (merchantKey.Length)
            {
                case 36:
                    prms.Add("@MerchantKey", merchantKey);
                    break;
                //case 0:
                //    break;
                default:
                    prms.Add("@MerchantPin", merchantKey);
                    break;
            }

            if (!string.IsNullOrWhiteSpace(ServerName))
                prms.Add("@ServerName", ServerName);

            return this.FillMerchantAppTransDB(prms);
        }

        public MerchantApp GetMerchantApp(Hashtable prms)
        {
            return this.FillMerchantAppTransDB(prms);
        }

        public MerchantApp FillMerchantAppTransDB(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Select_MerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            MerchantApp agreement = null;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (dr.Read())
                {
                    agreement = new MerchantApp();
                    agreement.MerchantAppUID = dr["UID"].ToString();
                    agreement.ID = dr["ID"].ToString();
                    agreement.MerchantKey = dr["MerchantKey"].ToString();
                    agreement.BusinessDBAName = dr["BusinessDBAName"].ToString();
                    agreement.AuthPlatformUID = dr["AuthPlatformUID"].ToString();
                    agreement.AuthPlatformMid = DataLayer.Field2Str(dr["AuthPlatformMID"]);
                    agreement.SettlePlatformUID = DataLayer.Field2Str(dr["SettlePlatformUID"]);
                    agreement.SettlePlatformMid = DataLayer.Field2Str(dr["SettlePlatformMID"]);
                    agreement.SettlePlatformTermID = DataLayer.Field2Str(dr["SettlePlatformTermID"]);
                    agreement.TID = DataLayer.Field2Str(dr["TID"]);
                    agreement.SicCode = DataLayer.Field2Str(dr["SicCode"]);
                    agreement.StatusUID = DataLayer.Field2Str(dr["StatusUID"]);
                    agreement.HostUserName = DataLayer.Field2Str(dr["HostUserName"]);
                    agreement.HostPassword = DataLayer.Field2Str(dr["HostPassword"]);
                    agreement.GatewayAllowCC = DataLayer.Field2Bool(dr["GatewayAllowCC"]);
                    agreement.GatewayAllowPayPal = DataLayer.Field2Bool(dr["GatewayAllowPayPal"]);
                    agreement.GatewayAllowACH = DataLayer.Field2Bool(dr["GatewayAllowACH"]);
                    agreement.AllowBlindCredits = DataLayer.Field2Bool(dr["AllowBlindCredits"]);

                    agreement.BusinessAddress = DataLayer.Field2Str(dr["BusinessAddress"]);
                    agreement.BusinessZip = DataLayer.Field2Str(dr["BusinessZip"]);
                    agreement.BusinessCity = DataLayer.Field2Str(dr["BusinessCity"]);
                    agreement.BusinessState = DataLayer.Field2Str(dr["BusinessState"]);
                    agreement.BusinessDBAPhone = DataLayer.Field2Str(dr["BusinessDBAPhone"]).Replace("-", "");
                    agreement.GatewayModeUID = DataLayer.Field2Str(dr["GatewayModeUID"]);


                    // velcocity checks (PrimusPayments..MerchantRisk)
                    agreement.PeformVelocityCheck = DataLayer.Field2Bool(dr["VelocityCheck"]);

                    //Required fields
                    agreement.OverrideRequiredFields = DataLayer.Field2Bool(dr["OverrideRequiredFields"]);
                    agreement.RequiredName = DataLayer.Field2Bool(dr["RequiredName"]);
                    agreement.RequiredAddress = DataLayer.Field2Bool(dr["RequiredAddress"]);
                    agreement.RequiredCity = DataLayer.Field2Bool(dr["RequiredCity"]);
                    agreement.RequiredState = DataLayer.Field2Bool(dr["RequiredState"]);
                    agreement.RequiredZipcode = DataLayer.Field2Bool(dr["RequiredZipcode"]);
                    agreement.RequiredCountry = DataLayer.Field2Bool(dr["RequiredCountry"]);
                    agreement.RequiredPhone = DataLayer.Field2Bool(dr["RequiredPhone"]);
                    agreement.RequiredEmail = DataLayer.Field2Bool(dr["RequiredEmail"]);
                    agreement.RequiredCVV = DataLayer.Field2Bool(dr["RequiredCVV"]);
                    agreement.RequiredIP = DataLayer.Field2Bool(dr["RequiredIP"]);

                    agreement.RequiredReferenceNo = DataLayer.Field2Bool(dr["RequiredReferenceNo"]);
                    agreement.RequiredOrderDesc = DataLayer.Field2Bool(dr["RequiredOrderDesc"]);
                    agreement.RequiredPurchaseNo = DataLayer.Field2Bool(dr["RequiredPurchaseNo"]);
                    agreement.RequiredShippingAmt = DataLayer.Field2Bool(dr["RequiredShippingAmt"]);
                    agreement.RequiredTaxAmt = DataLayer.Field2Bool(dr["RequiredTaxAmt"]);
                    agreement.RequiredMDF1 = DataLayer.Field2Bool(dr["RequiredMDF1"]);
                    agreement.RequiredMDF2 = DataLayer.Field2Bool(dr["RequiredMDF2"]);
                    agreement.RequiredMDF3 = DataLayer.Field2Bool(dr["RequiredMDF3"]);
                    agreement.RequiredMDF4 = DataLayer.Field2Bool(dr["RequiredMDF4"]);
                    agreement.RequiredMDF5 = DataLayer.Field2Bool(dr["RequiredMDF5"]);
                    agreement.RequiredMDF6 = DataLayer.Field2Bool(dr["RequiredMDF6"]);
                    agreement.RequiredMDF7 = DataLayer.Field2Bool(dr["RequiredMDF7"]);
                    agreement.RequiredMDF8 = DataLayer.Field2Bool(dr["RequiredMDF8"]);
                    agreement.RequiredMDF9 = DataLayer.Field2Bool(dr["RequiredMDF9"]);
                    agreement.RequiredMDF10 = DataLayer.Field2Bool(dr["RequiredMDF10"]);
                    agreement.RequiredMDF11 = DataLayer.Field2Bool(dr["RequiredMDF11"]);
                    agreement.RequiredMDF12 = DataLayer.Field2Bool(dr["RequiredMDF12"]);
                    agreement.RequiredMDF13 = DataLayer.Field2Bool(dr["RequiredMDF13"]);
                    agreement.RequiredMDF14 = DataLayer.Field2Bool(dr["RequiredMDF14"]);
                    agreement.RequiredMDF15 = DataLayer.Field2Bool(dr["RequiredMDF15"]);
                    agreement.RequiredMDF16 = DataLayer.Field2Bool(dr["RequiredMDF16"]);
                    agreement.RequiredMDF17 = DataLayer.Field2Bool(dr["RequiredMDF17"]);
                    agreement.RequiredMDF18 = DataLayer.Field2Bool(dr["RequiredMDF18"]);
                    agreement.RequiredMDF19 = DataLayer.Field2Bool(dr["RequiredMDF19"]);
                    agreement.RequiredMDF20 = DataLayer.Field2Bool(dr["RequiredMDF20"]);


                    agreement.URLSilentPost = dr["URLSilentPost"].ToString();

                    agreement.ReceiptEmailCustomer = DataLayer.Field2Bool(dr["ReceiptEmailCustomer"]);
                    agreement.ReceiptEmailMerchant = DataLayer.Field2Bool(dr["ReceiptEmailMerchant"]);

                    //Bin
                    //agreement.IsPrepaidCard = DataLayer.Field2Bool(dr["IsPrepaidCard"]);
                    //agreement.EnableCountryBINBlock = DataLayer.Field2Bool(dr["EnableCountryBINBlock"]);

                    //AVS CVV2
                    agreement.MeritusDeclineRule = DataLayer.Field2Bool(dr["MeritusDeclineRule"]);
                    agreement.ShowMeritusDeclineRule = DataLayer.Field2Bool(dr["ShowMeritusDeclineRule"]);
                    //agreement.AVSDeclineCodes = DataLayer.Field2Str(dr["AVSDeclineCodes"]);
                    //agreement.CVVDeclineCodes = DataLayer.Field2Str(dr["CVVDeclineCodes"]);
                    agreement.OverrideAVS = DataLayer.Field2Bool(dr["OverrideAVS"]);
                    agreement.OverrideCVV2 = DataLayer.Field2Bool(dr["OverrideCVV2"]);


                    //Validate Source
                    agreement.URLReferrer = DataLayer.Field2Str(dr["URLReferrer"]);
                    agreement.URLReferrerValidate = DataLayer.Field2Bool(dr["URLReferrerValidate"]);
                    agreement.HostIPAddress = DataLayer.Field2Str(dr["HostIPAddress"]);
                    agreement.HostIPAddressValidate = DataLayer.Field2Bool(dr["HostIPAddressValidate"]);
                    agreement.URLPostback = DataLayer.Field2Str(dr["URLPostback"]);

                    //Duplicate 
                    agreement.OverrideDuplicateCheck = DataLayer.Field2Bool(dr["OverrideDuplicateCheck"]);

                    //Iovation
                    agreement.DeviceDeclineCodes = dr["DeviceDeclineCodes"].ToString();
                    agreement.HighTicketDeviceThreshold = DataLayer.Field2Int(dr["HighTicketDeviceThreshold"]);
                    agreement.DeviceCheckOptions = DataLayer.Field2Str(dr["DeviceCheckOptions"]);

                    //MaxMind
                    agreement.IPGeoCheckOptions = DataLayer.Field2Str(dr["IPGeoCheckOptions"]);
                    agreement.TransProxy = DataLayer.Field2Bool(dr["TransProxy"]);
                    agreement.Score = DataLayer.Field2Int(dr["Score"]);
                    agreement.RiskScore = DataLayer.Field2Int(dr["RiskScore"]);
                    agreement.HighTicketIPGeoThreshold = DataLayer.Field2Int(dr["HighTicketIPGeoThreshold"]);

                    agreement.EnableWebsiteMonitoring = DataLayer.Field2Bool(dr["EnableWebsiteMonitoring"]);
                    agreement.TCID = DataLayer.Field2Int(dr["TCID"]);

                    agreement.PostAddress1 = DataLayer.Field2Str(dr["PostAddress1"]);
                    agreement.PostAddress2 = DataLayer.Field2Str(dr["PostAddress2"]);
                    agreement.PostAddressActive = DataLayer.Field2Int(dr["PostAddressActive"]);

                    agreement.BusinessEmailAddress = DataLayer.Field2Str(dr["BusinessEmailAddress"]);
                    agreement.Classification = DataLayer.Field2Str(dr["Classification"]);

                    agreement.FraudXPSubscribedBy = DataLayer.Field2Str(dr["FraudXPSubscribedBy"]);
                    agreement.FraudXPSubscriberDate = DataLayer.Field2Date(dr["FraudXPSubscriberDate"]);
                    agreement.FraudXPOn = DataLayer.Field2Bool(dr["FraudXPOn"]);
                    agreement.PrivateLabelUID = dr["PrivateLabelUID"].ToString();
                    agreement.PLEmail = DataLayer.Field2Str(dr["PLEmail"]);

                    agreement.AllowCredits = DataLayer.Field2Bool(dr["AllowCredits"]);
                    agreement.AllowSales = DataLayer.Field2Bool(dr["AllowSales"]);

                    /// <summary>
                    /// Fady Massoud 03-02-2021
                    /// PXP-16276
                    /// </summary>
                    agreement.AllowAmount = DataLayer.Field2Bool(dr["AllowAmount"]);
                    agreement.MinAllowedAmount = DataLayer.Field2Dec(dr["MinAllowedAmount"]);

                    agreement.Tsys_MerchantNumber = DataLayer.Field2Str(dr["Tsys_MerchantNumber"].ToString());
                    agreement.Tsys_AcquirerBin = DataLayer.Field2Str(dr["Tsys_AcquirerBin"].ToString());
                    agreement.Tsys_StoreNumber = DataLayer.Field2Str(dr["Tsys_StoreNumber"].ToString());
                    agreement.Tsys_LocationNumber = DataLayer.Field2Str(dr["Tsys_LocationNumber"].ToString());
                    agreement.Tsys_TerminalNumber = DataLayer.Field2Str(dr["Tsys_TerminalNumber"].ToString());
                    agreement.Tsys_AgentBank = DataLayer.Field2Str(dr["Tsys_AgentBank"].ToString());
                    agreement.Tsys_AgentChain = DataLayer.Field2Str(dr["Tsys_AgentChain"].ToString());
                    /// <summary>
                    /// AhmerBashir 16-03-2026
                    /// DM-7315
                    /// </summary>
                    agreement.Tsys_TID = DataLayer.Field2Str(dr["Tsys_TID"].ToString());
                    
                    agreement.PayPalEmail = dr["PayPalEmail"].ToString();
                    agreement.GatewayAllowPayPal = DataLayer.Field2Bool(dr["GatewayAllowPayPal"]);
                    agreement.PayPalPermToken = dr["PayPalPermToken"].ToString();
                    agreement.SettlementSchedule = dr["SettlementSchedule"].ToString();

                    agreement.AllowTips = DataLayer.Field2Bool(dr["AllowTips"]);

                    //code to populate new post address schema
                    agreement.AuthPlatform = new Platform();
                    agreement.AuthPlatform.PlatformPostID = DataLayer.Field2Int(dr["PlatformPostID"]);
                    agreement.AuthPlatform.PlatformUID = dr["PlatformUID"].ToString();
                    agreement.AuthPlatform.PostAddress = dr["PostAddress"].ToString();

                    agreement.DivisionNumber = dr["DivisionNumber"].ToString();
                    agreement.AccountUpdaterOn = DataLayer.Field2Bool(dr["AccountUpdaterOn"]);
                    agreement.ACHGuardOn = DataLayer.Field2Bool(dr["ACHGuardOn"]);

                    agreement.AllowDescriptorOverride = DataLayer.Field2Bool(dr["AllowDescriptorOverride"]);
                    agreement.CustomerServicePhone = dr["CustomerServicePhone"].ToString();
                    agreement.ParentID = DataLayer.Field2Int(dr["ParentID"]);

                    //Added by Chandra: For PXP-7447 [Add Nutra merchant checkbox on profile page]
                    agreement.IsNutraMerchant = DataLayer.Field2Bool(dr["IsNutraMerchant"]);

                    //Added by Chandra: For PXP-7450 [NMI Integration: Add 'NMI Setup' section on Deployment page]
                    agreement.NMIVendorUID = dr["NMIVendorUID"].ToString();
                    agreement.NMIProviderName = DataLayer.Field2Str(dr["NMIProviderName"]);
                    //code changes doen for PXP-12932 and PXP-12935 by koshlendra start
                    agreement.VisaSicCode = DataLayer.Field2Str(dr["VisaSicCode"]);
                    //code changes doen for PXP-12932 and PXP-12935 by koshlendra end
                    //Start Code added for PXP-14481
                    agreement.IsPCCSSwitch = DataLayer.Field2Bool(dr["IsPCCSSwitch"]);
                    //End Code added for PXP-14481

                    agreement.PCCSBusinessWebsite = dr["PCCSBusinessWebsite"].ToString();
                    agreement.PCCSCurrency = dr["PCCSCurrency"].ToString();
                    agreement.PCCSHighRiskMerchantDescriptor = DataLayer.Field2Str(dr["PCCSHighRiskMerchantDescriptor"]);

                    // Chandra: PXP-15890
                    agreement.AmexOB = DataLayer.Field2Bool(dr["AmexOB"]);
                    agreement.AmexOP = DataLayer.Field2Bool(dr["AmexOP"]);
                    agreement.Visa = DataLayer.Field2Bool(dr["Visa"]);
                    agreement.MasterCard = DataLayer.Field2Bool(dr["MasterCard"]);
                    agreement.DiscoverNovus = DataLayer.Field2Bool(dr["DiscoverNovus"]);
                    agreement.AmericanExpress = DataLayer.Field2Bool(dr["AmericanExpress"]);

                    //PXP-15753
                    //**Ani agreement.DisableVisaDesc = DataLayer.Field2Bool(dr["DisableVisaDesc"]);
                    agreement.DisableVisaDesc = DataLayer.Field2Bool(dr["DisableVisaDesc"]);
                    //DM-851 and DM-852 - Add Flag IsCOFEnabled
                    agreement.IsCOFEnabled = DataLayer.Field2Bool(dr["IsCOFEnabled"].ToString());
                    //DM-1055
                    agreement.NashvilleAPIVersion = DataLayer.Field2Int(dr["NashvilleAPIVersion"]);
                    //DM-1628
                    agreement.IsOnlineRefundEnabled = DataLayer.Field2Bool(dr["IsOnlineRefundEnabled"]);
                    //DM-2364
                    agreement.IsPartialAuthEnabled = DataLayer.Field2Bool(dr["IsPartialAuthEnabled"]);
                    agreement.CRMID = DataLayer.Field2Int(dr["CRMID"]);//DM-2403 Emanuel Enriquez
                    agreement.TransRateLimiterOn = DataLayer.Field2Bool(dr["TransRateLimiterOn"]);
                }

                dr.Close();
            }

            this.FillMerchantAppFXP(agreement);
            this.FillEnabledFXPRules(agreement);
            this.FillEnabledTransLimitFilters(agreement);

            return agreement;
        }

        private void FillEnabledTransLimitFilters(MerchantApp app)
        {
            if (app != null)
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "sp_SelectMerchantTransLimitFilters";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MerchantID", app.ID);

                app.TransLimitFilters.Clear();

                using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
                {
                    int merchantId = int.Parse(app.ID);

                    TransLimitFilters filter = new TransLimitFilters();

                    while (dr.Read())
                    {
                        filter = new TransLimitFilters();
                        filter.Enabled = DataLayer.Field2Bool(dr["Enabled"]);
                        filter.FilterName = DataLayer.Field2Str(dr["FilterName"]);
                        filter.KeyName = DataLayer.Field2Str(dr["KeyName"]);
                        filter.MerchantFilterEnabled = DataLayer.Field2Bool(dr["MerchantFilterEnabled"]);
                        filter.PaymentTypeID = DataLayer.Field2Int(dr["PaymentTypeID"]);
                        filter.ResponseCode = DataLayer.Field2Str(dr["ResponseCode"]);
                        filter.ResponseMsg = DataLayer.Field2Str(dr["ResponseMsg"]);
                        filter.ThresholdCount = DataLayer.Field2Int(dr["ThresholdCount"]);
                        filter.ThresholdDays = DataLayer.Field2Int(dr["ThresholdDays"]);
                        filter.TransLimitFilterID = DataLayer.Field2Int(dr["TransLimitFilterID"]);

                        app.TransLimitFilters.Add(filter);
                    }

                    dr.Close();
                }

            }
        }

        public string GetMerchantKey(Hashtable prms)
        {
            string MerchantKey = string.Empty;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            if (dr.Read())
                MerchantKey = dr["MerchantKey"].ToString();

            dr.Close();

            return MerchantKey;
        }

        public MerchantApp GetMerchantApp(int ZID)
        {

            Hashtable prms = new Hashtable();
            prms.Add("@ID", ZID);


            return FillMerchantApp(prms);
        }

        public MerchantApp GetMerchantAppCardFee(string MerchantAppUID)
        {
            return null;
        }

        public MerchantApp GetMerchantAppZeus(string MerchantAppUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@UID", MerchantAppUID);


            MerchantApp app = FillMerchantAppZeus(prms);

            if (app != null)
            {
                //merchant app needs to be filled for transdb no matter what, if it's not filled
                //we get a bug where all transdb merchant app attributes (Allow Gateway CC, ACH, etc.)
                //get overridden with default values assigned by the MerchantApp class constructor
                //when the merchant app gets updated
                this.FillMerchantAppZeusTransDB(MerchantAppUID, app);
            }

            return app;
        }

        public MerchantApp FillMerchantAppZeus(Hashtable prms)
        {


            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantAppsZeus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            MerchantApp agreement = null;

            if (dr.Read())
            {
                agreement = new MerchantApp();
                agreement.DSCFeeAcctUID = dr["DSCFeeAcctUID"].ToString();
                agreement.AssignToUID = dr["AssignToUID"].ToString();
                //PXP-8409 by sanidhya
                agreement.CRMCount = Convert.ToInt32(dr["CRMCount"].ToString());
                agreement.CRMStatus = (agreement.CRMCount == 1 && !String.IsNullOrEmpty(dr["CRMStatus"].ToString())) ? dr["CRMStatus"].ToString() : "blank";
                agreement.CRMAcceptTransactions = !String.IsNullOrEmpty(dr["CRMAcceptTransactions"].ToString()) ? Convert.ToBoolean(dr["CRMAcceptTransactions"].ToString()) : false;
                agreement.MerchantAppUID = dr["MerchantAppUID"].ToString();
                agreement.MerchantKey = dr["MerchantKey"].ToString();
                agreement.AchID = DataLayer.Field2Int(dr["AchID"]);
                agreement.MerchantAppTypeUID = dr["MerchantAppTypeUID"].ToString();
                agreement.AgentUID = dr["AgentUID"].ToString();
                agreement.StatusUID = dr["StatusUID"].ToString();
                agreement.StatusName = dr["StatusName"].ToString();
                agreement.ReportStatusGroup = dr["ReportStatusGroup"].ToString();
                agreement.ID = dr["ID"].ToString();
                agreement.AgentID = DataLayer.Field2Int(dr["AgentID"]);
                agreement.AgentDBA = dr["AgentFullName"].ToString();
                agreement.AgentFirstLastName = dr["AgentFirstLastName"].ToString();
                agreement.AgentPhone = dr["AgentPhone"].ToString();
                agreement.PrivateLabelUID = dr["PrivateLabelUID"].ToString();
                agreement.AgentEmail = dr["AgentEmail"].ToString();
                agreement.GatewayModeUID = dr["GatewayModeUID"].ToString();
                agreement.SettlementSchedule = dr["SettlementSchedule"].ToString();
                agreement.Referral = dr["Referral"].ToString();
                agreement.Source = dr["Source"].ToString();
                agreement.VTCardSwiper = DataLayer.Field2Bool(dr["VTCardSwiper"]);

                //Business Info
                agreement.BusinessDBAName = dr["BusinessDBAName"].ToString();
                agreement.BusinessLegalName = dr["BusinessLegalName"].ToString();
                agreement.BusinessAddress = dr["BusinessAddress"].ToString();
                agreement.BusinessAddressLine2 = dr["BusinessAddressLine2"].ToString();
                agreement.BusinessCity = dr["BusinessCity"].ToString();
                agreement.BusinessCounty = dr["BusinessCounty"].ToString();
                agreement.BusinessCountry = dr["BusinessCountry"].ToString();
                if (dr["BusinessCountry"].ToString().Trim().ToUpper().Equals("US") || string.IsNullOrWhiteSpace(dr["BusinessCountry"].ToString()))
                {
                    agreement.BusinessState = dr["BusinessState"].ToString();
                }
                else
                {
                    agreement.BusinessProvince = dr["BusinessState"].ToString();
                }
                agreement.BusinessZip = dr["BusinessZip"].ToString();
                agreement.BusinessMailingAddress = dr["BusinessMailingAddress"].ToString();
                agreement.BusinessMailingAddressLine2 = dr["BusinessMailingAddressLine2"].ToString();
                agreement.BusinessMailingCity = dr["BusinessMailingCity"].ToString();
                agreement.BusinessMailingCounty = dr["BusinessMailingCounty"].ToString();
                agreement.BusinessMailingCountry = dr["BusinessMailingCountry"].ToString();
                if (dr["BusinessMailingCountry"].ToString().Trim().ToUpper().Equals("US") || string.IsNullOrWhiteSpace(dr["BusinessMailingCountry"].ToString()))
                {
                    agreement.BusinessMailingState = dr["BusinessMailingState"].ToString();
                }
                else
                {
                    agreement.BusinessMailingProvince = dr["BusinessMailingState"].ToString();
                }
                agreement.BusinessMailingZip = dr["BusinessMailingZip"].ToString();
                agreement.BusinessDBAPhone = dr["BusinessDBAPhone"].ToString();
                agreement.BusinessFax = dr["BusinessFax"].ToString();

                /* these 4 are pulled from the view */
                agreement.BusinessPhone = dr["BusinessPhone"].ToString();
                agreement.BusinessContact = dr["BusinessContact"].ToString();
                agreement.BusinessContactTitle = dr["BusinessContactTitle"].ToString();
                agreement.BusinessEmailAddress = dr["BusinessEmailAddress"].ToString();
                agreement.BusinessAccessLevel = dr["BusinessAccessLevel"].ToString();

                agreement.BusinessWebsite = dr["BusinessWebsite"].ToString();
                agreement.BusinessTaxID = dr["BusinessTaxID"].ToString();
                agreement.BusinessLicense = dr["BusinessLicense"].ToString();
                agreement.BusinessStartDate = DataLayer.Field2Date(dr["BusinessStartDate"]);
                agreement.ReasonChangesUID = dr["ReasonChangesUID"].ToString();
                agreement.SicCode = dr["SicCode"].ToString();
                agreement.SicCodeDesc = dr["SicCodeDesc"].ToString();
                agreement.UWNotes = dr["UWNotes"].ToString();
                agreement.Notes = dr["Notes"].ToString();
                agreement.AgentMemo = dr["AgentMemo"].ToString();

                agreement.HostPassword = dr["HostPassword"].ToString();
                agreement.HostUserName = dr["HostUserName"].ToString();
                agreement.ETFAssessed = dr["ETFAssessed"].ToString();
                agreement.PlacedOnMATCH = DataLayer.Field2Bool(dr["PlacedOnMATCH"]);
                agreement.UWOverride = DataLayer.Field2Bool(dr["UWOverride"]);
                agreement.HighRisk = DataLayer.Field2Bool(dr["HighRisk"]);
                //agreement.FreeTerminal = DataLayer.Field2Bool(dr["FreeTerminal"]);
                agreement.ReturnPoliciesUID = dr["ReturnPoliciesUID"].ToString();
                agreement.MerchantSells = dr["MerchantSells"].ToString();
                agreement.AuthPlatformUID = dr["AuthPlatformUID"].ToString();
                agreement.SettlePlatformUID = dr["SettlePlatformUID"].ToString();
                agreement.AuthPlatformMid = dr["AuthPlatformMid"].ToString();
                agreement.SettlePlatformMid = dr["SettlePlatformMid"].ToString();
                agreement.BIN = dr["BIN"].ToString();
                agreement.CAID = dr["CAID"].ToString();
                agreement.TID = dr["TID"].ToString();
                agreement.UWMultOverride = DataLayer.Field2Bool(dr["UWMultOverride"]);
                agreement.ReasonForDecline = dr["ReasonForDecline"].ToString();
                agreement.MultiAccLink = DataLayer.Field2Bool(dr["MultiAccLink"]);
                agreement.AdvPymtAgreement = DataLayer.Field2Bool(dr["AdvPymtAgreement"]);
                agreement.CrossCorpGty = DataLayer.Field2Bool(dr["CrossCorpGty"]);
                agreement.Bank = DataLayer.Field2Str(dr["Bank"]);
                agreement.FirstTeam = DataLayer.Field2Bool(dr["FirstTeam"]);
                agreement.FirstTeamNotes = DataLayer.Field2Str(dr["FirstTeamNotes"]);
                agreement.MediaFunding = DataLayer.Field2Bool(dr["MediaFunding"]);

                //CREDIT / DEBIT AUTHORIZATION PROPERTIES
                agreement.BankName = dr["BankName"].ToString();
                agreement.AccountName = dr["AccountName"].ToString();
                agreement.RoutingNumber = dr["RoutingNumber"].ToString();
                agreement.AccountNumber = dr["AccountNumber"].ToString();
                agreement.AccountNumberMask = dr["AccountNumberMask"].ToString();
                agreement.ApplicationTypeUID = dr["ApplicationTypeUID"].ToString();
                agreement.BusinessStructureUID = dr["BusinessStructureUID"].ToString();

                //Code added for PXP-13771 by koshlendra start
                agreement.AccountNumberHashed = DataLayer.Field2Str(dr["AccountNumberHash"]);
                //Code added for PXP-13771 by koshlendra end
                //Other Services
                agreement.CheckServicesMid = DataLayer.Field2Str(dr["CheckServicesMid"]);
                agreement.AmericanExpress = DataLayer.Field2Bool(dr["AmericanExpress"]);
                agreement.DiscoverNovus = DataLayer.Field2Bool(dr["DiscoverNovus"]);
                agreement.Diners = DataLayer.Field2Bool(dr["Diners"]);
                agreement.Jcb = DataLayer.Field2Bool(dr["Jcb"]);
                agreement.Voyager = DataLayer.Field2Bool(dr["Voyager"]);
                agreement.WEX = DataLayer.Field2Bool(dr["WEX"]);
                agreement.OtherService = DataLayer.Field2Str(dr["OtherService"]);
                agreement.EBTFoodStamps = DataLayer.Field2Bool(dr["EBTFoodStamps"]);
                agreement.ACH = DataLayer.Field2Bool(dr["ACH"]);
                agreement.AllowBlindCredits = DataLayer.Field2Bool(dr["AllowBlindCredits"]);
                agreement.Visa = DataLayer.Field2Bool(dr["Visa"]);
                agreement.VisaElectron = DataLayer.Field2Bool(dr["VisaElectron"]);
                agreement.PinDebit = DataLayer.Field2Bool(dr["PinDebit"]);
                agreement.MasterCard = DataLayer.Field2Bool(dr["MasterCard"]);
                agreement.Maestro = DataLayer.Field2Bool(dr["Maestro"]);

                //TRANSACTION INFORMATION
                agreement.TinfoGrossYearlySalesVolume = DataLayer.Field2Dec(dr["TinfoGrossYearlySalesVolume"]);
                agreement.TinfoAverageYearlyVMCVolume = DataLayer.Field2Dec(dr["TinfoAverageYearlyVMCVolume"]);
                //Niranjan :PXP-4989 Zeus: Add fields in 'Transaction Information' section on Fees Page.         
                //Removed Niranjan's code as the volume is increasing everytime the merchant volume loads.
                agreement.TinfoAverageMonthlyVMCVolume = DataLayer.Field2Dec(dr["TinfoAverageMonthlyVMCVolume"]);
                agreement.TinfoAverageVMCTicket = DataLayer.Field2Dec(dr["TinfoAverageVMCTicket"]);
                agreement.TinfoHighestTicketAmount = DataLayer.Field2Dec(dr["TinfoHighestTicketAmount"]);
                agreement.TinfoSesonalHighestVolume = DataLayer.Field2Dec(dr["TinfoSesonalHighestVolume"]);
                agreement.TinfoStoreFrontSwipedPercent = DataLayer.Field2Dec(dr["TinfoStoreFrontSwipedPercent"]);
                agreement.TinfoInterntPercent = DataLayer.Field2Dec(dr["TinfoInterntPercent"]);
                agreement.TinfoMailOrderPercent = DataLayer.Field2Dec(dr["TinfoMailOrderPercent"]);
                agreement.TinfoTelephoneOrderPercent = DataLayer.Field2Dec(dr["TinfoTelephoneOrderPercent"]);
                //Niranjan :PXP-4989 Zeus: Add fields in 'Transaction Information' section on Fees Page.
                agreement.TinfoOffPremisePercent = DataLayer.Field2Dec(dr["TinfoOffPremisePercent"]);
                agreement.TinfoTradeShowPercent = DataLayer.Field2Dec(dr["TinfoTradeShowPercent"]);
                agreement.TinfoOtherPercent = DataLayer.Field2Dec(dr["TinfoOtherPercent"]);
                agreement.Specify = dr["Specify"].ToString();
                agreement.TinfoElectronicDataCaptureSwipedPercent = DataLayer.Field2Dec(dr["TinfoElectronicDataCaptureSwipedPercent"]);
                agreement.TinfoManualEntryWithImprintPercent = DataLayer.Field2Dec(dr["TinfoManualEntryWithImprintPercent"]);
                agreement.TinfoManualEntryNoCardNoImprintPercent = DataLayer.Field2Dec(dr["TinfoManualEntryNoCardNoImprintPercent"]);
                agreement.TinfoVoiceAuthPercent = DataLayer.Field2Dec(dr["TinfoVoiceAuthPercent"]);
                agreement.PLEnabled = DataLayer.Field2Bool(dr["PLEnabled"]);
                agreement.PLCompanyName = dr["PLCompanyName"].ToString();
                agreement.PLLogo = dr["PLLogo"].ToString();
                agreement.PLEmail = dr["PLEmail"].ToString();
                agreement.PLWebsite = dr["PLWebsite"].ToString();
                agreement.PLPhone = dr["PLPhone"].ToString();
                agreement.Descriptor = dr["Descriptor"].ToString();
                agreement.AltDescriptor = dr["AltDescriptor"].ToString();
                agreement.LeadsUID = dr["LeadsUID"].ToString();
                agreement.LeadsID = dr["LeadsID"].ToString();
                agreement.MonthlyTransCount = DataLayer.Field2IntSafe(dr["MonthlyTransCount"]);
                agreement.DaysHoldTypeID = DataLayer.Field2IntSafe(dr["DaysHoldTypeID"]);

                agreement.PetroleumWEXMid = dr["PetroleumWEXMid"].ToString();
                agreement.PetroleumWEXTransFee = DataLayer.Field2Dec(dr["PetroleumWEXTransFee"]);
                //PXP-6183 abarua
                // agreement.PetroleumVoyagerTransFee = DataLayer.Field2Dec(dr["PetroleumVoyagerTransFee"]);
                agreement.PetroleumVoyagerMid = dr["PetroleumVoyagerMid"].ToString();
                agreement.AMEXDiscountRate = DataLayer.Field2Dec(dr["AMEXDiscountRate"]);
                agreement.JCBDiscountRate = DataLayer.Field2Dec(dr["JCBDiscountRate"]);
                agreement.DiscoverDiscountRate = DataLayer.Field2Dec(dr["DiscoverDiscountRate"]);
                agreement.AMEXMid = dr["AMEXMid"].ToString();
                agreement.DiscoverMid = dr["DiscoverMid"].ToString();
                agreement.JCBMid = dr["JCBMid"].ToString();

                //SCHEDULE OF CHARGES / FEES
                agreement.VisaDiscountPercent = DataLayer.Field2Dec(dr["VisaDiscountPercent"]);
                agreement.VisaTransFee = DataLayer.Field2Dec(dr["VisaTransFee"]);
                agreement.MCDiscountPercent = DataLayer.Field2Dec(dr["MCDiscountPercent"]);
                agreement.MCTransFee = DataLayer.Field2Dec(dr["MCTransFee"]);
                agreement.AMEXMid = dr["AMEXMid"].ToString();
                agreement.AMEXTransFee = DataLayer.Field2Dec(dr["AMEXTransFee"]);
                agreement.DiscoverMid = dr["DiscoverMid"].ToString();
                agreement.DiscoverTransFee = DataLayer.Field2Dec(dr["DiscoverTransFee"]);
                agreement.JCBMid = dr["JCBMid"].ToString();
                agreement.JCBTransFee = DataLayer.Field2Dec(dr["JCBTransFee"]);
                agreement.OtherFeeName1 = dr["OtherFeeName1"].ToString();
                agreement.OtherFeeAmount1 = DataLayer.Field2Dec(dr["OtherFeeAmount1"]);
                agreement.OtherFeeName2 = dr["OtherFeeName2"].ToString();
                agreement.OtherFeeAmount2 = DataLayer.Field2Dec(dr["OtherFeeAmount2"]);
                agreement.MidQualifyingRatePercent = DataLayer.Field2Dec(dr["MidQualifyingRatePercent"]);
                agreement.NonQualifyingRatePercent = DataLayer.Field2Dec(dr["NonQualifyingRatePercent"]);
                agreement.IEFSMid = dr["IEFSMid"].ToString();
                agreement.EBTFCSMid = dr["EBTFCSMid"].ToString();
                agreement.EBTTransFee = DataLayer.Field2Dec(dr["EBTTransFee"]);
                agreement.EBTCashBackMax = DataLayer.Field2Dec(dr["EBTCashBackMax"]);
                agreement.DebitTransFee = DataLayer.Field2Dec(dr["DebitTransFee"]);
                agreement.DebitAccessFee = DataLayer.Field2Dec(dr["DebitAccessFee"]);
                agreement.DebitMonthlyFee = DataLayer.Field2Dec(dr["DebitMonthlyFee"]);
                agreement.DebitCashBackMax = DataLayer.Field2Dec(dr["DebitCashBackMax"]);
                agreement.ErrVisaDiscountRate = DataLayer.Field2Dec(dr["ErrVisaDiscountRate"]);
                agreement.ErrVisaNonQualRate = DataLayer.Field2Dec(dr["ErrVisaNonQualRate"]);
                agreement.ErrMCDiscountRate = DataLayer.Field2Dec(dr["ErrMCDiscountRate"]);
                agreement.ErrMCNonQualRate = DataLayer.Field2Dec(dr["ErrMCNonQualRate"]);
                agreement.ChargeBackFee = DataLayer.Field2Dec(dr["ChargeBackFee"]);
                agreement.ACHBatchFee = DataLayer.Field2Dec(dr["ACHBatchFee"]);
                agreement.AvsVoiceAuthFee = DataLayer.Field2Dec(dr["AvsVoiceAuthFee"]);
                agreement.AvsFee = DataLayer.Field2Dec(dr["AvsFee"]);
                agreement.StatementFee = DataLayer.Field2Dec(dr["StatementFee"]);
                agreement.RetrievalRequestFee = DataLayer.Field2Dec(dr["RetrievalRequestFee"]);
                agreement.MerchantClub = DataLayer.Field2Dec(dr["MerchantClub"]);
                agreement.MonthlyMinimumFee = DataLayer.Field2Dec(dr["MonthlyMinimumFee"]);
                agreement.WirelessPerTrans = DataLayer.Field2Dec(dr["WirelessPerTrans"]);
                agreement.WirelessServiceFee = DataLayer.Field2Dec(dr["WirelessServiceFee"]);
                agreement.ApplicationFee = DataLayer.Field2Dec(dr["ApplicationFee"]);
                agreement.AnnualFee = DataLayer.Field2Dec(dr["AnnualFee"]);
                agreement.VoiceAuthFee = DataLayer.Field2Dec(dr["VoiceAuthFee"]);
                agreement.ReturnItemFee = DataLayer.Field2Dec(dr["ReturnItemFee"]);
                agreement.ReservePercent = DataLayer.Field2Dec(dr["ReservePercent"]);
                agreement.PCIFee = DataLayer.Field2Dec(dr["PCIFee"]);
                agreement.InterchangePlus = DataLayer.Field2Dec(dr["InterchangePlus"]);
                agreement.InterchangePerItem = DataLayer.Field2Dec(dr["InterchangePerItem"]);
                agreement.CheckCardDiscountRate = DataLayer.Field2Dec(dr["CheckCardDiscountRate"]);
                agreement.CheckCardTransFee = DataLayer.Field2Dec(dr["CheckCardTransFee"]);
                agreement.GatewayMonthlyFee = DataLayer.Field2Dec(dr["GatewayMonthlyFee"]);
                agreement.GatewayTransFee = DataLayer.Field2Dec(dr["GatewayTransFee"]);
                agreement.GatewaySetupFee = DataLayer.Field2Dec(dr["GatewaySetupFee"]);
                agreement.HighRiskMonitoringFee = DataLayer.Field2IntSafe(dr["HighRiskMonitoringFee"]);//PXP-18232

                agreement.FraudXPTransFee = DataLayer.Field2Dec(dr["FraudXPTransFee"]);
                agreement.FraudXPMonthlyFee = DataLayer.Field2Dec(dr["FraudXPMonthlyFee"]);
                agreement.FraudXPSetupFee = DataLayer.Field2Dec(dr["FraudXPSetupFee"]);
                agreement.DebitDiscount = DataLayer.Field2Dec(dr["DebitDiscount"]);

                agreement.CBMSMonthly1 = DataLayer.Field2Dec(dr["CBMSMonthly1"]);
                agreement.CBMSMonthly2 = DataLayer.Field2Dec(dr["CBMSMonthly2"]);
                agreement.CBMSSetupFee = DataLayer.Field2Dec(dr["CBMSSetupFee"]);

                agreement.FraudXPSubscribedBy = DataLayer.Field2Str(dr["FraudXPSubscribedBy"]);
                agreement.FraudXPSubscriberDate = DataLayer.Field2Date(dr["FraudXPSubscriberDate"]);
                agreement.FraudXPOn = DataLayer.Field2Bool(dr["FraudXPOn"]);
                agreement.UploadBatch = DataLayer.Field2Bool(dr["UploadBatch"]);

                //Other info
                agreement.NamePhoneVerification = dr["NamePhoneVerification"].ToString();
                agreement.NameAddressTINVerification = dr["NameAddressTINVerification"].ToString();
                agreement.AddressSSNVerification = dr["AddressSSNVerification"].ToString();
                agreement.BVIVerifcation = dr["BVIVerifcation"].ToString();
                agreement.InstantIDRiskCode = dr["InstantIDRiskCode"].ToString();
                agreement.NegativeConsumer = dr["NegativeConsumer"].ToString();
                agreement.DandB = dr["DandB"].ToString();
                agreement.DelaysApproved = dr["DelaysApproved"].ToString();
                agreement.PCILevel = DataLayer.Field2Int(dr["PCILevel"]);
                agreement.MonthendApproved = DataLayer.Field2Bool(dr["MonthendApproved"]);
                agreement.AgentEmail = dr["AgentEmail"].ToString();
                agreement.MerchantClosureCodeUID = dr["MerchantClosureCodeUID"].ToString();
                agreement.ReleaseMethodUID = dr["ReleaseMethodUID"].ToString();
                agreement.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                agreement.UserCreated = dr["UserCreated"].ToString();
                agreement.UserUpdated = dr["UserUpdated"].ToString();
                agreement.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);

                //agreement.DiscountMethod = dr["DiscountMethod"].ToString();
                agreement.MerchantTag = dr["MerchantTag"].ToString();
                agreement.ETCTypeUID = dr["ETCTypeUID"].ToString();

                agreement.TrainingBy = dr["TrainingBy"].ToString();
                agreement.TrainingDate = DataLayer.Field2Date(dr["TrainingDate"]);
                agreement.NoEquipment = DataLayer.Field2Bool(dr["NoEquipment"]);
                agreement.WelcomeKitSent = DataLayer.Field2Bool(dr["WelcomeKitSent"]);
                agreement.QAPerformed = DataLayer.Field2Bool(dr["QAPerformed"]);
                agreement.ConditionalApproval = DataLayer.Field2Bool(dr["ConditionalApproval"]);
                agreement.ConditionalApprovalAP = DataLayer.Field2Bool(dr["ConditionalApprovalAP"]);
                agreement.ConditionalDueDate = DataLayer.Field2Date(dr["ConditionalDueDate"]);
                agreement.HasConditions = DataLayer.Field2Bool(dr["HasConditions"]);
                agreement.NotificationEmails = dr["NotificationEmails"].ToString();
                agreement.InvoiceSystemOn = DataLayer.Field2Bool(dr["InvoiceSystemOn"]);
                agreement.MonthlyProfit = DataLayer.Field2Dec(dr["MonthlyProfit"]);
                agreement.ParentID = DataLayer.Field2Int(dr["ParentID"]);
                agreement.UpfrontReserve = DataLayer.Field2Dec(dr["UpfrontReserve"]);
                agreement.ActivationCode = dr["ActivationCode"].ToString();

                agreement.UseCBMS = DataLayer.Field2Bool(dr["UseCBMS"]);
                agreement.UseAdvancedReporting = DataLayer.Field2Bool(dr["UseAdvancedReporting"]);

                agreement.SpecialRequest = dr["SpecialRequest"].ToString();

                agreement.PrimaryContactUID = dr["PrimaryContactUID"].ToString();
                agreement.SSQRep = dr["SSQRep"].ToString();
                agreement.VRUARUFee = DataLayer.Field2Dec(dr["VRUARUFee"]);
                agreement.OtherFeeName3 = dr["OtherFeeName3"].ToString();
                agreement.OtherFeeAmount3 = DataLayer.Field2Dec(dr["OtherFeeAmount3"]);
                agreement.OtherFeeName4 = dr["OtherFeeName4"].ToString();
                agreement.OtherFeeAmount4 = DataLayer.Field2Dec(dr["OtherFeeAmount4"]);
                agreement.WirelessStmntFee = DataLayer.Field2Dec(dr["WirelessStmntFee"]);

                agreement.FirstTeamRep = DataLayer.Field2Str(dr["FirstTeamMerchantUserFirstName"]) + " " + DataLayer.Field2Str(dr["FirstTeamMerchantUserLastName"]);
                agreement.FirstTeamRepUID = DataLayer.Field2Str(dr["FirstTeamMerchantUserUID"]);

                agreement.AmexOP = DataLayer.Field2Bool(dr["AmexOP"]);
                agreement.EarlyTerminationFee = DataLayer.Field2Dec(dr["EarlyTerminationFee"]);
                agreement.AgentTypeUID = DataLayer.Field2Str(dr["AgentTypeUID"]);

                agreement.FuelManMID = DataLayer.Field2Str(dr["FuelManMID"]);
                agreement.GiftCardMID = DataLayer.Field2Str(dr["GiftCardMID"]);

                agreement.DeploymentNotes = DataLayer.Field2Str(dr["DeploymentNotes"]);
                agreement.PrimaryContactEmail = DataLayer.Field2Str(dr["PrimaryContactEmail"]);
                agreement.MerchantClosureCode = dr["MerchantClosureCode"].ToString();
                agreement.RiskStatus = CommonUtility.Util.if_i(dr["RiskStatus"].ToString(), 0);

                //agreement.DivisionNumber = dr["DivisionNumber"].ToString();
                agreement.L2L3Data = DataLayer.Field2Bool(dr["L2L3Data"]);
                agreement.PricingTypeID = CommonUtility.Util.if_i(dr["PricingTypeID"], -1);
                agreement.CBRefundOn = DataLayer.Field2Bool(dr["CBRefundOn"]);

                agreement.ChainID = DataLayer.Field2Int(dr["ChainID"]);
                agreement.CheckCardMCPercent = DataLayer.Field2Dec(dr["MidQualCheckCardPercent"]);
                agreement.CheckCardDiscPercent = DataLayer.Field2Dec(dr["NonQualCheckCardPercent"]);

                agreement.CBMSPlusMerchantCosts = DataLayer.Field2Dec(dr["CBMSPlusMerchantCosts"]);
                agreement.AccountUpdaterOn = DataLayer.Field2Bool(dr["AccountUpdaterOn"]);
                agreement.ReasonForWithdrawn = dr["ReasonForWithdrawn"].ToString();

                agreement.SalesForceID = CommonUtility.Util.if_i(dr["SalesForceID"], 0);

                agreement.ACHGuardOn = DataLayer.Field2Bool(dr["ACHGuardOn"]);
                agreement.RegulatoryFee = DataLayer.Field2Dec(dr["RegulatoryFee"]);

                agreement.ACHGuardTransFee = DataLayer.Field2Dec(dr["ACHGuardTransFee"]);
                agreement.ACHGuardMonthlyFee = DataLayer.Field2Dec(dr["ACHGuardMonthlyFee"]);
                agreement.ACHGuardSetupFee = DataLayer.Field2Dec(dr["ACHGuardSetupFee"]);

                agreement.CustomerServicePhone = dr["CustomerServicePhone"].ToString();
                agreement.CustomerServicePhoneCallingCode = dr["CustomerServicePhoneCallingCode"].ToString();
                agreement.CustomerServiceEmail = dr["CustomerServiceEmail"].ToString();

                //Ani:START: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
                agreement.AUPerMatchFee = DataLayer.Field2Dec(dr["AUPerMatchFee"]);
                //Ani:START: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
                agreement.AUTransFee = DataLayer.Field2Dec(dr["AUTransFee"]);
                agreement.AUTransFeePercent = DataLayer.Field2Dec(dr["AUTransFeePercent"]);
                agreement.AUSetupFee = DataLayer.Field2Dec(dr["AUSetupFee"]);
                agreement.AUMonthlyFee = DataLayer.Field2Dec(dr["AUMonthlyFee"]);

                agreement.DeclineReasonID = CommonUtility.Util.if_i(dr["DeclineReasonID"], 0);
                agreement.CancellationDate = CommonUtility.Util.if_date(dr["CancellationDate"].ToString(), DateTime.MinValue);

                agreement.Currency = dr["Currency"].ToString();
                agreement.BankCurrency = dr["BankCurrency"].ToString();
                agreement.FMAID = CommonUtility.Util.if_l(dr["FMAID"], 0);
                agreement.Brand = (MerchantBrand)CommonUtility.Util.if_i(dr["MerchantBrandID"], 0);

                int officeid;
                if (int.TryParse(dr["OfficeID"].ToString(), out officeid))
                    agreement.Office = (CommonUtility.Util.Offices)officeid;

                agreement.Gatewayonly = DataLayer.Field2Bool(dr["Gatewayonly"]);
                agreement.LanguageID = CommonUtility.Util.if_i(dr["LanguageID"], 0);
                agreement.LegalEntityID = CommonUtility.Util.if_i(dr["LegalEntityID"], 0);

                agreement.FuelMan = DataLayer.Field2Bool(dr["FuelMan"]);
                agreement.GETI = DataLayer.Field2Bool(dr["GETI"]);
                agreement.Telecheck = DataLayer.Field2Bool(dr["Telecheck"]);
                agreement.EBTFCS = DataLayer.Field2Bool(dr["EBTFCS"]);
                agreement.AmexOPID = dr["AmexOPID"].ToString();
                agreement.MCPIndicator = (MCPIndicator)CommonUtility.Util.if_i(dr["MCPIndicatorID"], 0);
                agreement.BankIBAN = dr["BankIBAN"].ToString();
                agreement.BankSwiftID = dr["BankSwiftID"].ToString();
                agreement.BankTransitNumber = dr["BankTransitNumber"].ToString();
                agreement.AmexOB = DataLayer.Field2Bool(dr["AmexOB"]);
                agreement.AmexOBID = dr["AmexOBID"].ToString();

                agreement.ParentUID = dr["ParentUID"].ToString();
                agreement.ParentBusinessDBAName = dr["ParentBusinessDBAName"].ToString();

                agreement.ACHStatus = dr["ACHStatus"].ToString();
                agreement.WirelessPerDeviceFee = DataLayer.Field2Dec(dr["WirelessPerDeviceFee"]);

                agreement.SalesFlag = DataLayer.Field2Bool(dr["SalesFlag"]);
                agreement.IsInCollection = DataLayer.Field2Bool(dr["IsInCollection"]);
                agreement.IsRolloverAccount = DataLayer.Field2Bool(dr["IsRolloverAccount"]);
                //DM-5125
                agreement.IsDMAllocation = dr.GetValue<bool>("IsDMAllocation");

                //Added by Chandra: For PXP-7447 [Add Nutra merchant checkbox on profile page]
                agreement.IsNutraMerchant = DataLayer.Field2Bool(dr["IsNutraMerchant"]);

                //Added Business DBA and customer service phone country code and extentions
                agreement.BusinessDBAPhoneCountryCode = dr["BusinessDBAPhoneCountryCode"].ToString();
                agreement.BusinessDBAPhoneExt = dr["BusinessDBAPhoneExt"].ToString();
                agreement.CustomerServicePhoneExt = dr["CustomerServicePhoneExt"].ToString();

                //Added Business fax country code and extentions
                agreement.BusinessFaxCountryCode = dr["BusinessFaxCountryCode"].ToString();
                agreement.BusinessFaxExt = dr["BusinessFaxExt"].ToString();

                // Calling Method to get the merchant office Access information.
                agreement.listOfficeAccess = GetMerchantOfficeAccess(agreement.ID);

                //Calling Method to get the Owners information.
                agreement.Owners = this.GetOwners(agreement.MerchantAppUID);

                //PXP-11670 & PXP-11671  >> Rthakur
                agreement.RegisteredURLs = DataLayer.Field2Str(dr["RegisteredURLs"]);
                //Alik : START : PXP:11487
                agreement.AlternateEmail = DataLayer.Field2Str(dr["AlternateEmail"]);
                agreement.AdditionalRecipients = dr["AdditionalRecipients"] == DBNull.Value ? null : DataLayer.Field2Str(dr["AdditionalRecipients"]);
                //Alik : END : PXP:11487
                //6182 start

                string bankType = agreement.MerchantAppTypeUID.ToUpper();

                bool isValidBank;
                switch (bankType)
                {

                    case Constants.BANK_WOODFOREST:
                    case Constants.BANK_BBVACOMPASS:
                    case Constants.BANK_CITIZENS:
                    case Constants.BANK_CHESAPEAKE:
                    case Constants.BANK_WOODFOREST_SB:
                    case Constants.BANK_NEWPNC:
                        isValidBank = true;
                        break;

                    default:
                        isValidBank = false;
                        break;
                }

                if(isValidBank && agreement.Office.Equals(CommonUtility.Util.Offices.Irvine))
                {
                    //ANI : START : PXP:6614
                    agreement.WFReturnPoliciesUID = dr["WFReturnPoliciesUID"].ToString();
                    //ANI : END : PXP:6614
                    agreement.ReturnCancelPolicy = dr["ReturnCancelPolicy"].ToString();
                    agreement.RefundPolicyAwareness = dr["RefundPolicyAwareness"].ToString();
                    agreement.RefundPolicyAwarenessReason = dr["RefundPolicyAwarenessReason"].ToString();
                    agreement.Delivery07 = Convert.ToDecimal(dr["Delivery07"]);
                    agreement.Delivery08 = Convert.ToDecimal(dr["Delivery08"]);
                    agreement.Delivery15 = Convert.ToDecimal(dr["Delivery15"]);
                    agreement.Delivery30 = Convert.ToDecimal(dr["Delivery30"]);
                    agreement.Deposit_FutureServices = Convert.ToDecimal(dr["Deposit_FutureServices"]);
                    agreement.Cash_Carry = Convert.ToDecimal(dr["Cash_Carry"]);
                    agreement.GeographicAreas = dr["GeographicAreas"].ToString();
                }
                else
                {
                    agreement.WFReturnPoliciesUID = "-1";
                    agreement.ReturnCancelPolicy = string.Empty;
                    agreement.RefundPolicyAwareness = string.Empty;
                    agreement.RefundPolicyAwarenessReason = string.Empty;
                    agreement.Delivery07 = 0;
                    agreement.Delivery08 = 0;
                    agreement.Delivery15 = 0;
                    agreement.Delivery30 = 0;
                    agreement.Deposit_FutureServices = 0;
                    agreement.Cash_Carry = 0;
                    agreement.GeographicAreas = string.Empty;
                }

                //6182 end


                foreach (Owner item in agreement.Owners)
                {
                    if (item.OwnerCatagoryID == 1)
                    {
                        agreement.CorpBuzOwners = item;
                        agreement.Owners.Remove(item);
                        break;
                    }
                }
                //PXP-3014 Added EMVComplianceMerchant code and extentions
                agreement.EMVComplianceMerchant = dr["EMVComplianceMerchant"].ToString() == "" ? "" : Convert.ToInt32(DataLayer.Field2NullableBool(dr["EMVComplianceMerchant"])).ToString();

                //Added by Chandra: For PXP-7450 [NMI Integration: Add 'NMI Setup' section on Deployment page]
                agreement.NMIVendorUID = dr["NMIVendorUID"].ToString();
                agreement.NMIProviderName = DataLayer.Field2Str(dr["NMIProviderName"]);
                //PXP-8253:START: Added By Ali [Added new vertical checkbox on merchant profile]
                agreement.IsNewVertical = DataLayer.Field2Bool(dr["IsNewVertical"]);
                //PXP-8253:END: Added By Ali [Added new vertical checkbox on merchant profile]
                //Start: added by koshlendra for PXP-9145[Ability to generate and review High Risk Merchant registration request for Mastercardconnect] 
                agreement.MasterMRP = DataLayer.Field2Bool(dr["MasterMRP"]);
                //End : Added by koshlendra for PXP-9145[Ability to generate and review High Risk Merchant registration request for Mastercardconnect] 
                //Start: added by koshlendra for PXP-9310[Generate and save High Risk Merchant registration request in csv format] 
                agreement.SendMRPRequest = DataLayer.Field2Bool(dr["SendMRPRequest"]);
                agreement.MRPDateSubmitted = DataLayer.Field2Date(dr["MRPDateSubmitted"]);
                //End : Added by koshlendra for PXP-9310[Generate and save High Risk Merchant registration request in csv format]
                //Niranjan : PXP-9751
                agreement.HighRiskRegistered = DataLayer.Field2Bool(dr["HighRiskRegistered"]);

                //START:Added by Abarua for PXP-7866
                agreement.LockdownNMIId = DataLayer.Field2Int(dr["LockdownNMIId"]);
                agreement.LockdownPlanId = DataLayer.Field2Str(dr["LockdownPlanId"]);
                agreement.LockdownNMIUsername = DataLayer.Field2Str(dr["LockdownNMIUsername"]);
                agreement.LockdownKey = DataLayer.Field2Str(dr["LockdownKey"]);
                agreement.LockdownDate = DataLayer.Field2Date(dr["LockdownDate"]);

                agreement.AffiliateNMIId = DataLayer.Field2Int(dr["AffiliateNMIId"]);
                agreement.AffiliatePlanId = DataLayer.Field2Str(dr["AffiliatePlanId"]);
                agreement.AffiliateUsername = DataLayer.Field2Str(dr["AffiliateUsername"]);
                agreement.AffiliateKey = DataLayer.Field2Str(dr["AffiliateKey"]);
                agreement.AffiliateDate = DataLayer.Field2Date(dr["AffiliateDate"]);
                //END:Added by Abarua for PXP-7866
                //Code added for PXP-11701
                agreement.BillingMethodUID = DataLayer.Field2Str(dr["BillingMethodUID"]);
                agreement.SuppressProcessingStatements = DataLayer.Field2Bool(dr["SuppressProcessingStatements"]);
                agreement.ChargebackExcessiveFeeWaived = DataLayer.Field2Bool(dr["ChargebackExcessiveFeeWaived"]);
                agreement.WaiveOtherItemFee = DataLayer.Field2Bool(dr["WaiveOtherItemFee"]);
                //End Code added for PXP-11701
                //code changes for PXP-12932 and PXP-12935 by koshlendra start
                agreement.VisaSicCode = dr["VisaSicCode"].ToString();
                agreement.VisaSicCodeDesc = dr["VisaSicCodeDesc"].ToString();
                //code changes for PXP-12932 and PXP-12935 by koshlendra end
                //start code added for PXP-13345
                agreement.AccountClosureRisk = DataLayer.Field2Bool(dr["AccountClosureRisk"]);
                //end code added for PXP-13345
                //PXP-14480 by Satyajit 7/25/20
                agreement.IsPCCSSwitch = DataLayer.Field2Bool(dr["IsPCCSSwitch"]);
                //Start Code added for PXP-15331
                agreement.IsWithAgency = DataLayer.Field2Bool(dr["IsWithAgency"]);
                //End Code added for PXP-15331

                /// <summary>
                /// Fady Massoud 03-02-2021
                /// PXP-16276
                /// </summary>
                agreement.AllowAmount = DataLayer.Field2Bool(dr["AllowAmount"]);
                agreement.MinAllowedAmount = DataLayer.Field2Dec(dr["MinAllowedAmount"]);

                agreement.GatewayAllowC21 = DataLayer.Field2Bool(dr["GatewayAllowC21"]);
                //Code added for PXP-17188
                agreement.ChannelSalesManagerID = CommonUtility.Util.if_i(dr["ChannelSalesManagerID"], 0);

                //Code added for PXP-16386
                agreement.DisputeViaEResponse = DataLayer.Field2Bool(dr["DisputeViaEResponse"]);
                //DM-1055 Commented code
                //Code added for DM-855
                //agreement.IsCOFEnabled = DataLayer.Field2Bool(dr["IsCOFEnabled"].ToString());
                //agreement.NashvilleAPIVersion = DataLayer.Field2Int(dr["NashvilleAPIVersion"]);
                agreement.CRMID = DataLayer.Field2Int(dr["CRMID"]);//DM-2403 Emanuel Enriquez
                agreement.HighRiskDescriptor = DataLayer.Field2Str(dr["HighRiskDescriptor"]);  // DM-3671 Ariel M. Garcia

                //DM-2957 ini
                agreement.RDRTransFee = DataLayer.Field2Dec(dr["RDRTransFee"]);
                agreement.RDRMonthlyFee = DataLayer.Field2Dec(dr["RDRMonthlyFee"]);
                agreement.RDRSetupFee = DataLayer.Field2Dec(dr["RDRSetupFee"]);
                agreement.RDRHandlingFee = DataLayer.Field2Dec(dr["RDRHandlingFee"]);
                agreement.RDRTransWaived = DataLayer.Field2Bool(dr["RDRTransWaived"]);
                agreement.RDRMonthlyWaived = DataLayer.Field2Bool(dr["RDRMonthlyWaived"]);
                agreement.RDRSetupWaived = DataLayer.Field2Bool(dr["RDRSetupWaived"]);
                agreement.RDRHandlingWaived = DataLayer.Field2Bool(dr["RDRHandlingWaived"]);
                //DM-2957 end
                agreement.IsRDRSubscribed = dr.GetValue<bool>("IsRDRSubscribed");
                agreement.IsRDRChecked = dr.GetValue<bool>("IsRDRChecked");
                //DM-2948
                agreement.DisableRDRVerifi = dr.GetValue<bool>("DisableRDRVerifi");
                agreement.MasterVIRP = DataLayer.Field2Bool(dr["MasterVIRP"]);
                agreement.SendVIRPRequest = DataLayer.Field2Bool(dr["SendVIRPRequest"]);
                agreement.VIRPDateSubmitted = DataLayer.Field2Date(dr["VIRPDateSubmitted"]);
                agreement.VIRPRegisteredURLs = DataLayer.Field2Str(dr["VIRPRegisteredURLs"]);
                agreement.TransRateLimiterOn = DataLayer.Field2Bool(dr["TransRateLimiterOn"]);
                agreement.VIRPHighRiskRegistered = dr.GetValue<bool>("VIRPHighRiskRegistered");
                agreement.OktaUserID = DataLayer.Field2Str(dr["OktaUserID"]);
                agreement.IsMFAEnabled = DataLayer.Field2Bool(dr["IsMFAEnabled"]);
                agreement.MFAGroupID = DataLayer.Field2Str(dr["MFAGroupID"]);
                agreement.UserEmail = DataLayer.Field2Str(dr["UserEmail"]);
                //DM-5745 --raul vazquez
                agreement.SOSDivertStatus = dr.GetValue<bool>("SOSDivertStatus");
                agreement.RiskDivertStatus = dr.GetValue<bool>("RiskDivertStatus");
                agreement.AssociationNumber = dr["AssociationNumber"].ToString();
                agreement.DualPricing = DataLayer.Field2Bool(dr["DualPricing"]);


                // DM-7160 --Ahmer Bashir
                agreement.PHQUsername = DataLayer.Field2Str(dr["Username"]); 
                agreement.PHQPassword = DataLayer.Field2Str(dr["Password"]); 
                agreement.PHQDeviceId = DataLayer.Field2Str(dr["DeviceId"]);             

                // DM-7217 --Ahmer Bashir
                agreement.DepositAccountName = DataLayer.Field2Str(dr["DepositAccountName"]);
                agreement.DepositBankName = DataLayer.Field2Str(dr["DepositBankName"]);
                agreement.DepositRoutingNumber = DataLayer.Field2Str(dr["DepositRoutingNumber"]);
                agreement.DepositAccountNumber = DataLayer.Field2Str(dr["DepositAccountNumber"]);
                agreement.DepositAccountNumberMask = DataLayer.Field2Str(dr["DepositAccountNumberMask"]);
                agreement.DepositBankCurrency = DataLayer.Field2Str(dr["DepositBankCurrency"]);

                //DM-7233 -- Nisha Magnani
                agreement.IsTilled = DataLayer.Field2Bool(dr["IsTilled"]);
            }

            dr.Close();
            return agreement;
        }

        public MerchantApp FillMerchantAppZeusTransDB(string MerchantAppUID, MerchantApp agreement)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantAppsTransDB";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", MerchantAppUID));

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (dr.Read())
                {

                    agreement.GatewayAllowCC = DataLayer.Field2Bool(dr["GatewayAllowCC"]);
                    agreement.GatewayAllowACH = DataLayer.Field2Bool(dr["GatewayAllowACH"]);
                    agreement.GatewayAllowPayPal = DataLayer.Field2Bool(dr["GatewayAllowPayPal"]);
                    agreement.Classification = DataLayer.Field2Str(dr["Classification"]);
                    agreement.AllowCredits = DataLayer.Field2Bool(dr["AllowCredits"]);
                    agreement.AllowSales = DataLayer.Field2Bool(dr["AllowSales"]);
                    agreement.AllowTips = DataLayer.Field2Bool(dr["AllowTips"]);
                    agreement.MerchantPIN = dr["MerchantPIN"].ToString();
                    agreement.PayPalEmail = dr["PayPalEmail"].ToString();
                    agreement.PayPalPermToken = dr["PayPalPermToken"].ToString();
                    agreement.AllowDescriptorOverride = DataLayer.Field2Bool(dr["AllowDescriptorOverride"]);
                    agreement.DivisionNumber = dr["DivisionNumber"].ToString();

                    /// <summary>
                    /// Fady Massoud 03-02-2021
                    /// PXP-16276
                    /// </summary>
                    agreement.AllowAmount = DataLayer.Field2Bool(dr["AllowAmount"]);
                    agreement.MinAllowedAmount = DataLayer.Field2Dec(dr["MinAllowedAmount"]);

                    /// <summary>
                    /// alamadrid 02/28/2024
                    /// DM-4370
                    /// </summary>
                    agreement.IsCOFEnabled = DataLayer.Field2Bool(dr["IsCOFEnabled"]);
                    agreement.IsOnlineRefundEnabled = DataLayer.Field2Bool(dr["IsOnlineRefundEnabled"]);
                    agreement.IsPartialAuthEnabled = DataLayer.Field2Bool(dr["IsPartialAuthEnabled"]);

                    /// <summary>
                    /// Pavel Arias 08-11-2025
                    /// DM-6854
                    /// </summary>

                    agreement.Tsys_MerchantNumber = dr["Tsys_MerchantNumber"].ToString();
                    agreement.Tsys_AcquirerBin = dr["Tsys_AcquirerBin"].ToString();
                    agreement.Tsys_StoreNumber = dr["Tsys_StoreNumber"].ToString();
                    agreement.Tsys_LocationNumber = dr["Tsys_LocationNumber"].ToString();
                    agreement.Tsys_TerminalNumber = dr["Tsys_TerminalNumber"].ToString();
                    agreement.Tsys_AgentBank = dr["Tsys_AgentBank"].ToString();
                    agreement.Tsys_AgentChain = dr["Tsys_AgentChain"].ToString();
                    /// <summary>
                    /// AhmerBashir 16-03-2026
                    /// DM-7315
                    /// </summary>
                    agreement.Tsys_TID = dr["Tsys_TID"].ToString();                    
                }

                dr.Close();
            }

            return agreement;
        }

        public MerchantApp GetMerchantApp(string MerchantAppUID)
        {

            Hashtable prms = new Hashtable();
            prms.Add("@UID", MerchantAppUID);


            return FillMerchantApp(prms);
        }


        public Hashtable GetMerchantAppNewZID(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetNewMerchantZID";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = new DataSet();
            ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            Hashtable htNewApp = new Hashtable();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                htNewApp.Add("NewZID", ds.Tables[0].Rows[0]["NewZID"]);
                htNewApp.Add("UID", ds.Tables[0].Rows[0]["UID"]);
            }
            else
            {
                htNewApp = null;
            }


            return htNewApp;
        }

        public MerchantApp FillMerchantApp(Hashtable prms)
        {
            //Hashtable prms = new Hashtable();
            //prms.Add("@UID", MerchantAppUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantApps";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            MerchantApp agreement = null;

            if (dr.Read())
            {
                agreement = new MerchantApp();
                agreement.DSCFeeAcctUID = dr["DSCFeeAcctUID"].ToString();
                agreement.AssignToUID = dr["AssignToUID"].ToString();
                agreement.MerchantAppUID = dr["MerchantAppUID"].ToString();
                agreement.MerchantKey = dr["MerchantKey"].ToString();
                agreement.AchID = DataLayer.Field2Int(dr["AchID"]);
                agreement.MerchantAppTypeUID = dr["MerchantAppTypeUID"].ToString();
                agreement.AgentUID = dr["AgentUID"].ToString();
                agreement.StatusUID = dr["StatusUID"].ToString();
                agreement.StatusName = dr["StatusName"].ToString();
                agreement.ReportStatusGroup = dr["ReportStatusGroup"].ToString();
                agreement.ID = dr["ID"].ToString();
                agreement.AgentID = DataLayer.Field2Int(dr["AgentID"]);
                agreement.AgentDBA = dr["AgentFullName"].ToString();
                agreement.AgentFirstLastName = dr["AgentFirstLastName"].ToString();
                agreement.AgentPhone = dr["AgentPhone"].ToString();
                agreement.PrivateLabelUID = dr["PrivateLabelUID"].ToString();
                agreement.AgentEmail = dr["AgentEmail"].ToString();
                agreement.GatewayModeUID = dr["GatewayModeUID"].ToString();
                agreement.SettlementSchedule = dr["SettlementSchedule"].ToString();
                agreement.Referral = dr["Referral"].ToString();
                agreement.Source = dr["Source"].ToString();
                agreement.VTCardSwiper = DataLayer.Field2Bool(dr["VTCardSwiper"]);

                //Business Info
                agreement.BusinessDBAName = dr["BusinessDBAName"].ToString();
                agreement.BusinessLegalName = dr["BusinessLegalName"].ToString();
                agreement.BusinessAddress = dr["BusinessAddress"].ToString();
                agreement.BusinessAddressLine2 = dr["BusinessAddressLine2"].ToString();
                agreement.BusinessCity = dr["BusinessCity"].ToString();
                agreement.BusinessCounty = dr["BusinessCounty"].ToString();
                agreement.BusinessCountry = dr["BusinessCountry"].ToString();
                if (dr["BusinessCountry"].ToString().Trim().ToUpper().Equals("US"))
                {
                    agreement.BusinessState = dr["BusinessState"].ToString();
                }
                else
                {
                    agreement.BusinessProvince = dr["BusinessState"].ToString();
                }
                agreement.BusinessZip = dr["BusinessZip"].ToString();
                agreement.BusinessMailingAddress = dr["BusinessMailingAddress"].ToString();
                agreement.BusinessMailingAddressLine2 = dr["BusinessMailingAddressLine2"].ToString();
                agreement.BusinessMailingCity = dr["BusinessMailingCity"].ToString();
                agreement.BusinessMailingCounty = dr["BusinessMailingCounty"].ToString();
                agreement.BusinessMailingCountry = dr["BusinessMailingCountry"].ToString();
                if (dr["BusinessMailingCountry"].ToString().Trim().ToUpper().Equals("US"))
                {
                    agreement.BusinessMailingState = dr["BusinessMailingState"].ToString();
                }
                else
                {
                    agreement.BusinessMailingProvince = dr["BusinessMailingState"].ToString();
                }
                agreement.BusinessMailingZip = dr["BusinessMailingZip"].ToString();
                agreement.BusinessDBAPhone = dr["BusinessDBAPhone"].ToString();
                agreement.BusinessFax = dr["BusinessFax"].ToString();

                /* these 4 are pulled from the view */
                agreement.BusinessPhone = dr["BusinessPhone"].ToString();
                agreement.BusinessContact = dr["BusinessContact"].ToString();
                agreement.BusinessContactTitle = dr["BusinessContactTitle"].ToString();
                agreement.BusinessEmailAddress = dr["BusinessEmailAddress"].ToString();

                agreement.BusinessWebsite = dr["BusinessWebsite"].ToString();
                agreement.BusinessTaxID = dr["BusinessTaxID"].ToString();
                agreement.BusinessLicense = dr["BusinessLicense"].ToString();
                agreement.BusinessStartDate = DataLayer.Field2Date(dr["BusinessStartDate"]);
                agreement.ReasonChangesUID = dr["ReasonChangesUID"].ToString();
                agreement.SicCode = dr["SicCode"].ToString();
                agreement.SicCodeDesc = dr["SicCodeDesc"].ToString();
                agreement.UWNotes = dr["UWNotes"].ToString();
                agreement.Notes = dr["Notes"].ToString();
                agreement.AgentMemo = dr["AgentMemo"].ToString();
                //agreement.IsDSC = DataLayer.Field2Bool(dr["IsDSC"]);
                agreement.GatewayAllowCC = DataLayer.Field2Bool(dr["GatewayAllowCC"]);

                agreement.GatewayAllowPayPal = DataLayer.Field2Bool(dr["GatewayAllowPayPal"]);
                agreement.PayPalEmail = dr["PayPalEmail"].ToString();
                agreement.PayPalPermToken = dr["PayPalPermToken"].ToString();

                agreement.GatewayAllowACH = DataLayer.Field2Bool(dr["GatewayAllowACH"]);
                agreement.GatewayAllowC21 = DataLayer.Field2Bool(dr["GatewayAllowC21"]);
                agreement.HostPassword = dr["HostPassword"].ToString();
                agreement.HostUserName = dr["HostUserName"].ToString();
                agreement.ETFAssessed = dr["ETFAssessed"].ToString();
                agreement.PlacedOnMATCH = DataLayer.Field2Bool(dr["PlacedOnMATCH"]);
                agreement.UWOverride = DataLayer.Field2Bool(dr["UWOverride"]);
                agreement.HighRisk = DataLayer.Field2Bool(dr["HighRisk"]);
                //agreement.FreeTerminal = DataLayer.Field2Bool(dr["FreeTerminal"]);
                agreement.ReturnPoliciesUID = dr["ReturnPoliciesUID"].ToString();
                agreement.MerchantSells = dr["MerchantSells"].ToString();
                agreement.AuthPlatformUID = dr["AuthPlatformUID"].ToString();
                agreement.SettlePlatformUID = dr["SettlePlatformUID"].ToString();
                agreement.AuthPlatformMid = dr["AuthPlatformMid"].ToString();
                agreement.SettlePlatformMid = dr["SettlePlatformMid"].ToString();
                agreement.BIN = dr["BIN"].ToString();
                agreement.CAID = dr["CAID"].ToString();
                agreement.TID = dr["TID"].ToString();
                agreement.UWMultOverride = DataLayer.Field2Bool(dr["UWMultOverride"]);
                agreement.ReasonForDecline = dr["ReasonForDecline"].ToString();
                agreement.MultiAccLink = DataLayer.Field2Bool(dr["MultiAccLink"]);
                agreement.AdvPymtAgreement = DataLayer.Field2Bool(dr["AdvPymtAgreement"]);
                agreement.CrossCorpGty = DataLayer.Field2Bool(dr["CrossCorpGty"]);
                agreement.Bank = DataLayer.Field2Str(dr["Bank"]);
                agreement.FirstTeam = DataLayer.Field2Bool(dr["FirstTeam"]);
                agreement.FirstTeamNotes = DataLayer.Field2Str(dr["FirstTeamNotes"]);
                agreement.MediaFunding = DataLayer.Field2Bool(dr["MediaFunding"]);

                //CREDIT / DEBIT AUTHORIZATION PROPERTIES
                agreement.BankName = dr["BankName"].ToString();
                agreement.AccountName = dr["AccountName"].ToString();
                agreement.RoutingNumber = dr["RoutingNumber"].ToString();
                agreement.AccountNumber = dr["AccountNumber"].ToString();
                agreement.AccountNumberMask = dr["AccountNumberMask"].ToString();
                agreement.ApplicationTypeUID = dr["ApplicationTypeUID"].ToString();
                agreement.BusinessStructureUID = dr["BusinessStructureUID"].ToString();

                //Other Services
                agreement.CheckServicesMid = DataLayer.Field2Str(dr["CheckServicesMid"]);
                agreement.AmericanExpress = DataLayer.Field2Bool(dr["AmericanExpress"]);
                agreement.DiscoverNovus = DataLayer.Field2Bool(dr["DiscoverNovus"]);
                agreement.Diners = DataLayer.Field2Bool(dr["Diners"]);
                agreement.Jcb = DataLayer.Field2Bool(dr["Jcb"]);
                agreement.Voyager = DataLayer.Field2Bool(dr["Voyager"]);
                agreement.WEX = DataLayer.Field2Bool(dr["WEX"]);
                agreement.OtherService = DataLayer.Field2Str(dr["OtherService"]);
                agreement.EBTFoodStamps = DataLayer.Field2Bool(dr["EBTFoodStamps"]);
                agreement.ACH = DataLayer.Field2Bool(dr["ACH"]);
                agreement.AllowBlindCredits = DataLayer.Field2Bool(dr["AllowBlindCredits"]);
                agreement.Visa = DataLayer.Field2Bool(dr["Visa"]);
                agreement.VisaElectron = DataLayer.Field2Bool(dr["VisaElectron"]);
                agreement.PinDebit = DataLayer.Field2Bool(dr["PinDebit"]);
                agreement.MasterCard = DataLayer.Field2Bool(dr["MasterCard"]);
                agreement.Maestro = DataLayer.Field2Bool(dr["Maestro"]);


                //agreement.Ebt = DataLayer.Field2Bool(dr["Ebt"]);
                //agreement.MediFAX = DataLayer.Field2Bool(dr["MediFAX"]);                
                //agreement.Reprogram = DataLayer.Field2Bool(dr["Reprogram"]);
                //agreement.ChangeOfOwnership = DataLayer.Field2Bool(dr["ChangeOfOwnership"]);
                //agreement.StoredValuePrograms = DataLayer.Field2Bool(dr["StoredValuePrograms"]);
                //agreement.AdditionalLocation = DataLayer.Field2Bool(dr["AdditionalLocation"]);
                //agreement.AddTerminal = DataLayer.Field2Bool(dr["AddTerminal"]);
                //agreement.VisaMasterCard = DataLayer.Field2Bool(dr["VisaMasterCard"]);
                //agreement.AtmDebit = DataLayer.Field2Bool(dr["AtmDebit"]);               
                //agreement.Checks = DataLayer.Field2Bool(dr["Checks"]);
                //agreement.NMCMerClub = DataLayer.Field2Bool(dr["NMCMerClub"]);
                //agreement.Internet = DataLayer.Field2Bool(dr["Internet"]);
                //agreement.GiftCards = DataLayer.Field2Bool(dr["GiftCards"]);
                //agreement.PrePaidPhone = DataLayer.Field2Bool(dr["PrePaidPhone"]);
                //agreement.ACH_EFT = DataLayer.Field2Bool(dr["ACH_EFT"]);
                //agreement.Others = DataLayer.Field2Bool(dr["Others"]);
                //agreement.EBTCashback = DataLayer.Field2Bool(dr["EBTCashback"]);
                //agreement.NMCGateway = DataLayer.Field2Bool(dr["NMCGateway"]);
                //agreement.Wireless = DataLayer.Field2Bool(dr["Wireless"]);


                //TRANSACTION INFORMATION
                agreement.TinfoGrossYearlySalesVolume = DataLayer.Field2Dec(dr["TinfoGrossYearlySalesVolume"]);
                agreement.TinfoAverageYearlyVMCVolume = DataLayer.Field2Dec(dr["TinfoAverageYearlyVMCVolume"]);
                agreement.TinfoAverageMonthlyVMCVolume = DataLayer.Field2Dec(dr["TinfoAverageMonthlyVMCVolume"]);
                agreement.TinfoAverageVMCTicket = DataLayer.Field2Dec(dr["TinfoAverageVMCTicket"]);
                agreement.TinfoHighestTicketAmount = DataLayer.Field2Dec(dr["TinfoHighestTicketAmount"]);
                agreement.TinfoSesonalHighestVolume = DataLayer.Field2Dec(dr["TinfoSesonalHighestVolume"]);
                agreement.TinfoStoreFrontSwipedPercent = DataLayer.Field2Dec(dr["TinfoStoreFrontSwipedPercent"]);
                agreement.TinfoInterntPercent = DataLayer.Field2Dec(dr["TinfoInterntPercent"]);
                agreement.TinfoMailOrderPercent = DataLayer.Field2Dec(dr["TinfoMailOrderPercent"]);
                agreement.TinfoTelephoneOrderPercent = DataLayer.Field2Dec(dr["TinfoTelephoneOrderPercent"]);
                //Niranjan :PXP-4989 Zeus: Add fields in 'Transaction Information' section on Fees Page.
                agreement.TinfoOffPremisePercent = DataLayer.Field2Dec(dr["TinfoOffPremisePercent"]);
                agreement.TinfoTradeShowPercent = DataLayer.Field2Dec(dr["TinfoTradeShowPercent"]);
                agreement.TinfoOtherPercent = DataLayer.Field2Dec(dr["TinfoOtherPercent"]);
                agreement.Specify = dr["Specify"].ToString();
                agreement.TinfoElectronicDataCaptureSwipedPercent = DataLayer.Field2Dec(dr["TinfoElectronicDataCaptureSwipedPercent"]);
                agreement.TinfoManualEntryWithImprintPercent = DataLayer.Field2Dec(dr["TinfoManualEntryWithImprintPercent"]);
                agreement.TinfoManualEntryNoCardNoImprintPercent = DataLayer.Field2Dec(dr["TinfoManualEntryNoCardNoImprintPercent"]);
                agreement.TinfoVoiceAuthPercent = DataLayer.Field2Dec(dr["TinfoVoiceAuthPercent"]);
                agreement.PLEnabled = DataLayer.Field2Bool(dr["PLEnabled"]);
                agreement.PLCompanyName = dr["PLCompanyName"].ToString();
                agreement.PLLogo = dr["PLLogo"].ToString();
                agreement.PLEmail = dr["PLEmail"].ToString();
                agreement.PLWebsite = dr["PLWebsite"].ToString();
                agreement.PLPhone = dr["PLPhone"].ToString();
                agreement.Descriptor = dr["Descriptor"].ToString();
                agreement.AltDescriptor = dr["AltDescriptor"].ToString();
                agreement.LeadsUID = dr["LeadsUID"].ToString();
                agreement.LeadsID = dr["LeadsID"].ToString();

                //Required fields
                agreement.OverrideRequiredFields = DataLayer.Field2Bool(dr["OverrideRequiredFields"]);
                agreement.RequiredName = DataLayer.Field2Bool(dr["RequiredName"]);
                agreement.RequiredAddress = DataLayer.Field2Bool(dr["RequiredAddress"]);
                agreement.RequiredCity = DataLayer.Field2Bool(dr["RequiredCity"]);
                agreement.RequiredState = DataLayer.Field2Bool(dr["RequiredState"]);
                agreement.RequiredZipcode = DataLayer.Field2Bool(dr["RequiredZipcode"]);
                agreement.RequiredCountry = DataLayer.Field2Bool(dr["RequiredCountry"]);
                agreement.RequiredPhone = DataLayer.Field2Bool(dr["RequiredPhone"]);
                agreement.RequiredEmail = DataLayer.Field2Bool(dr["RequiredEmail"]);
                agreement.RequiredCVV = DataLayer.Field2Bool(dr["RequiredCVV"]);
                agreement.RequiredIP = DataLayer.Field2Bool(dr["RequiredIP"]);


                agreement.RequiredReferenceNo = DataLayer.Field2Bool(dr["RequiredReferenceNo"]);
                agreement.RequiredOrderDesc = DataLayer.Field2Bool(dr["RequiredOrderDesc"]);
                agreement.RequiredPurchaseNo = DataLayer.Field2Bool(dr["RequiredPurchaseNo"]);
                agreement.RequiredShippingAmt = DataLayer.Field2Bool(dr["RequiredShippingAmt"]);
                agreement.RequiredTaxAmt = DataLayer.Field2Bool(dr["RequiredTaxAmt"]);
                agreement.RequiredMDF1 = DataLayer.Field2Bool(dr["RequiredMDF1"]);
                agreement.RequiredMDF2 = DataLayer.Field2Bool(dr["RequiredMDF2"]);
                agreement.RequiredMDF3 = DataLayer.Field2Bool(dr["RequiredMDF3"]);
                agreement.RequiredMDF4 = DataLayer.Field2Bool(dr["RequiredMDF4"]);
                agreement.RequiredMDF5 = DataLayer.Field2Bool(dr["RequiredMDF5"]);
                agreement.RequiredMDF6 = DataLayer.Field2Bool(dr["RequiredMDF6"]);
                agreement.RequiredMDF7 = DataLayer.Field2Bool(dr["RequiredMDF7"]);
                agreement.RequiredMDF8 = DataLayer.Field2Bool(dr["RequiredMDF8"]);
                agreement.RequiredMDF9 = DataLayer.Field2Bool(dr["RequiredMDF9"]);
                agreement.RequiredMDF10 = DataLayer.Field2Bool(dr["RequiredMDF10"]);
                agreement.RequiredMDF11 = DataLayer.Field2Bool(dr["RequiredMDF11"]);
                agreement.RequiredMDF12 = DataLayer.Field2Bool(dr["RequiredMDF12"]);
                agreement.RequiredMDF13 = DataLayer.Field2Bool(dr["RequiredMDF13"]);
                agreement.RequiredMDF14 = DataLayer.Field2Bool(dr["RequiredMDF14"]);
                agreement.RequiredMDF15 = DataLayer.Field2Bool(dr["RequiredMDF15"]);
                agreement.RequiredMDF16 = DataLayer.Field2Bool(dr["RequiredMDF16"]);
                agreement.RequiredMDF17 = DataLayer.Field2Bool(dr["RequiredMDF17"]);
                agreement.RequiredMDF18 = DataLayer.Field2Bool(dr["RequiredMDF18"]);
                agreement.RequiredMDF19 = DataLayer.Field2Bool(dr["RequiredMDF19"]);
                agreement.RequiredMDF20 = DataLayer.Field2Bool(dr["RequiredMDF20"]);
                agreement.DisplayAddress = DataLayer.Field2Bool(dr["DisplayAddress"]);
                agreement.DisplayCity = DataLayer.Field2Bool(dr["DisplayCity"]);
                agreement.DisplayCountry = DataLayer.Field2Bool(dr["DisplayCountry"]);
                agreement.DisplayCVV = DataLayer.Field2Bool(dr["DisplayCVV"]);
                agreement.DisplayEmail = DataLayer.Field2Bool(dr["DisplayEmail"]);
                agreement.DisplayIP = DataLayer.Field2Bool(dr["DisplayIP"]);
                agreement.DisplayName = DataLayer.Field2Bool(dr["DisplayName"]);
                agreement.DisplayPhone = DataLayer.Field2Bool(dr["DisplayPhone"]);
                agreement.DisplayState = DataLayer.Field2Bool(dr["DisplayState"]);
                agreement.DisplayZipcode = DataLayer.Field2Bool(dr["DisplayZipcode"]);
                agreement.DisplayReferenceNo = DataLayer.Field2Bool(dr["DisplayReferenceNo"]);
                agreement.DisplayOrderDesc = DataLayer.Field2Bool(dr["DisplayOrderDesc"]);
                agreement.DisplayPurchaseNo = DataLayer.Field2Bool(dr["DisplayPurchaseNo"]);
                agreement.DisplayShippingAmt = DataLayer.Field2Bool(dr["DisplayShippingAmt"]);
                agreement.DisplayTaxAmt = DataLayer.Field2Bool(dr["DisplayTaxAmt"]);
                agreement.DisplayMDF1 = DataLayer.Field2Bool(dr["DisplayMDF1"]);
                agreement.DisplayMDF2 = DataLayer.Field2Bool(dr["DisplayMDF2"]);
                agreement.DisplayMDF3 = DataLayer.Field2Bool(dr["DisplayMDF3"]);
                agreement.DisplayMDF4 = DataLayer.Field2Bool(dr["DisplayMDF4"]);
                agreement.DisplayMDF5 = DataLayer.Field2Bool(dr["DisplayMDF5"]);
                agreement.DisplayMDF6 = DataLayer.Field2Bool(dr["DisplayMDF6"]);
                agreement.DisplayMDF7 = DataLayer.Field2Bool(dr["DisplayMDF7"]);
                agreement.DisplayMDF8 = DataLayer.Field2Bool(dr["DisplayMDF8"]);
                agreement.DisplayMDF9 = DataLayer.Field2Bool(dr["DisplayMDF9"]);
                agreement.DisplayMDF10 = DataLayer.Field2Bool(dr["DisplayMDF10"]);
                agreement.DisplayMDF11 = DataLayer.Field2Bool(dr["DisplayMDF11"]);
                agreement.DisplayMDF12 = DataLayer.Field2Bool(dr["DisplayMDF12"]);
                agreement.DisplayMDF13 = DataLayer.Field2Bool(dr["DisplayMDF13"]);
                agreement.DisplayMDF14 = DataLayer.Field2Bool(dr["DisplayMDF14"]);
                agreement.DisplayMDF15 = DataLayer.Field2Bool(dr["DisplayMDF15"]);
                agreement.DisplayMDF16 = DataLayer.Field2Bool(dr["DisplayMDF16"]);
                agreement.DisplayMDF17 = DataLayer.Field2Bool(dr["DisplayMDF17"]);
                agreement.DisplayMDF18 = DataLayer.Field2Bool(dr["DisplayMDF18"]);
                agreement.DisplayMDF19 = DataLayer.Field2Bool(dr["DisplayMDF19"]);
                agreement.DisplayMDF20 = DataLayer.Field2Bool(dr["DisplayMDF20"]);
                agreement.NameMDF1 = dr["NameMDF1"].ToString();
                agreement.NameMDF2 = dr["NameMDF2"].ToString();
                agreement.NameMDF3 = dr["NameMDF3"].ToString();
                agreement.NameMDF4 = dr["NameMDF4"].ToString();
                agreement.NameMDF5 = dr["NameMDF5"].ToString();
                agreement.NameMDF6 = dr["NameMDF6"].ToString();
                agreement.NameMDF7 = dr["NameMDF7"].ToString();
                agreement.NameMDF8 = dr["NameMDF8"].ToString();
                agreement.NameMDF9 = dr["NameMDF9"].ToString();
                agreement.NameMDF10 = dr["NameMDF10"].ToString();
                agreement.NameMDF11 = dr["NameMDF11"].ToString();
                agreement.NameMDF12 = dr["NameMDF12"].ToString();
                agreement.NameMDF13 = dr["NameMDF13"].ToString();
                agreement.NameMDF14 = dr["NameMDF14"].ToString();
                agreement.NameMDF15 = dr["NameMDF15"].ToString();
                agreement.NameMDF16 = dr["NameMDF16"].ToString();
                agreement.NameMDF17 = dr["NameMDF17"].ToString();
                agreement.NameMDF18 = dr["NameMDF18"].ToString();
                agreement.NameMDF19 = dr["NameMDF19"].ToString();
                agreement.NameMDF20 = dr["NameMDF20"].ToString();
                agreement.URLSilentPost = dr["URLSilentPost"].ToString();
                agreement.SearchField = dr["SearchField"].ToString();
                agreement.DisplayShippingInfo = DataLayer.Field2Bool(dr["DisplayShippingInfo"]);

                agreement.ReceiptEmailCustomer = DataLayer.Field2Bool(dr["ReceiptEmailCustomer"]);
                agreement.ReceiptEmailMerchant = DataLayer.Field2Bool(dr["ReceiptEmailMerchant"]);

                //Bin
                ////agreement.IsPrepaidCard = DataLayer.Field2Bool(dr["IsPrepaidCard"]);
                ////agreement.EnableCountryBINBlock = DataLayer.Field2Bool(dr["EnableCountryBINBlock"]);

                //AVS CVV2
                agreement.MeritusDeclineRule = DataLayer.Field2Bool(dr["MeritusDeclineRule"]);
                agreement.ShowMeritusDeclineRule = DataLayer.Field2Bool(dr["ShowMeritusDeclineRule"]);
                //agreement.AVSDeclineCodes = DataLayer.Field2Str(dr["AVSDeclineCodes"]);
                //agreement.CVVDeclineCodes = DataLayer.Field2Str(dr["CVVDeclineCodes"]);
                agreement.OverrideAVS = DataLayer.Field2Bool(dr["OverrideAVS"]);
                agreement.OverrideCVV2 = DataLayer.Field2Bool(dr["OverrideCVV2"]);

                //Validate Source
                agreement.URLReferrer = DataLayer.Field2Str(dr["URLReferrer"]);
                agreement.URLReferrerValidate = DataLayer.Field2Bool(dr["URLReferrerValidate"]);
                agreement.HostIPAddress = DataLayer.Field2Str(dr["HostIPAddress"]);
                agreement.HostIPAddressValidate = DataLayer.Field2Bool(dr["HostIPAddressValidate"]);
                agreement.URLPostback = DataLayer.Field2Str(dr["URLPostback"]);

                //Duplicate 
                agreement.OverrideDuplicateCheck = DataLayer.Field2Bool(dr["OverrideDuplicateCheck"]);
                //agreement.DuplicateCheck = DataLayer.Field2Bool(dr["DuplicateCheck"]);
                //agreement.DuplicateThreshold = DataLayer.Field2Int(dr["DuplicateThreshold"]);

                //Iovation
                agreement.DeviceDeclineCodes = dr["DeviceDeclineCodes"].ToString();
                agreement.HighTicketDeviceThreshold = DataLayer.Field2Int(dr["HighTicketDeviceThreshold"]);
                agreement.DeviceCheckOptions = DataLayer.Field2Str(dr["DeviceCheckOptions"]);

                //MaxMind
                agreement.IPGeoCheckOptions = DataLayer.Field2Str(dr["IPGeoCheckOptions"]);
                agreement.TransProxy = DataLayer.Field2Bool(dr["TransProxy"]);
                agreement.Score = DataLayer.Field2Int(dr["Score"]);
                agreement.RiskScore = DataLayer.Field2Int(dr["RiskScore"]);
                agreement.HighTicketIPGeoThreshold = DataLayer.Field2Int(dr["HighTicketIPGeoThreshold"]);
                agreement.EnableWebsiteMonitoring = DataLayer.Field2Bool(dr["EnableWebsiteMonitoring"]);
                agreement.TCID = DataLayer.Field2Int(dr["TCID"]);
                agreement.Classification = DataLayer.Field2Str(dr["Classification"]);
                agreement.AllowCredits = DataLayer.Field2Bool(dr["AllowCredits"]);
                agreement.AllowSales = DataLayer.Field2Bool(dr["AllowSales"]);

                /// <summary>
                /// Fady Massoud 03-02-2021
                /// PXP-16276
                /// </summary>
                agreement.AllowAmount = DataLayer.Field2Bool(dr["AllowAmount"]);
                agreement.MinAllowedAmount = DataLayer.Field2Dec(dr["MinAllowedAmount"]);

                /*
                agreement.GridInfoVisaCreditMpgID = dr["GridInfoVisaCreditMpgID"].ToString();
                agreement.GridInfoMCCreditMpgID = dr["GridInfoMCCreditMpgID"].ToString();
                agreement.GridInfoDebitMpgID = dr["GridInfoDebitMpgID"].ToString();
                agreement.GridInfoMCDebitMpgID = dr["GridInfoMCDebitMpgID"].ToString();
                agreement.GridInfoVisaTieredGridID = dr["GridInfoVisaTieredGridID"].ToString();
                agreement.GridInfoMCTieredGrid = dr["GridInfoMCTieredGrid"].ToString();
                agreement.GridInfoAuthGridID = dr["GridInfoAuthGridID"].ToString();
                agreement.GridInfoDefinedGridID = dr["GridInfoDefinedGridID"].ToString();

                //Equipment
                agreement.EquipmentProviderUID = dr["EquipmentProviderUID"].ToString();
                agreement.TerminalLeaseTerm = DataLayer.Field2Int(dr["TerminalLeaseTerm"]);
                agreement.TerminalTotalMonthlyLeaseCharge = DataLayer.Field2Dec(dr["TerminalTotalMonthlyLeaseCharge"]);
                agreement.TerminalAnnualTaxHandlingFee = DataLayer.Field2Dec(dr["TerminalAnnualTaxHandlingFee"]);
                agreement.TerminalManualImprinter = DataLayer.Field2Bool(dr["TerminalManualImprinter"]);
                agreement.ShippingMethodUID = dr["ShippingMethodUID"].ToString();
                agreement.ShipToLocationUID = dr["ShipToLocationUID"].ToString();
                agreement.RestaurantTips = DataLayer.Field2Bool(dr["RestaurantTips"]);
                agreement.RestaurantServer = DataLayer.Field2Bool(dr["RestaurantServer"]);
                agreement.RestaurantClerkID = DataLayer.Field2Bool(dr["RestaurantClerkID"]);
                agreement.PhoneCodeDialOut9 = DataLayer.Field2Bool(dr["PhoneCodeDialOut9"]);
                agreement.PhoneCodeDialOutOther = dr["PhoneCodeDialOutOther"].ToString();

                //Additional Info                
                agreement.LocationTypeUID = dr["LocationTypeUID"].ToString();
                agreement.SquareFootageUID = dr["SquareFootageUID"].ToString();
                agreement.AreaZoneUID = dr["AreaZoneUID"].ToString();
                agreement.BusinessPremisesOwnershipUID = dr["BusinessPremisesOwnershipUID"].ToString();
                agreement.LandlordName = dr["LandlordName"].ToString();
                agreement.LandlordTelephone = dr["LandlordTelephone"].ToString();
                agreement.StoreFrontNameMatchesDBA = DataLayer.Field2Bool(dr["StoreFrontNameMatchesDBA"]);
                agreement.StoreFrontNameNoMatchExplanation = dr["StoreFrontNameNoMatchExplanation"].ToString();
                agreement.AcceptPaymentBeforeProductDelivery = DataLayer.Field2Bool(dr["AcceptPaymentBeforeProductDelivery"]);
                agreement.AcceptPaymentBeforeProductDeliveryExplanation = dr["AcceptPaymentBeforeProductDeliveryExplanation"].ToString();
                agreement.MerchandiseConsistentWithBusiness = DataLayer.Field2Bool(dr["MerchandiseConsistentWithBusiness"]);
                agreement.MerchandiseNotConsistentWithBusinessExplanation = dr["MerchandiseNotConsistentWithBusinessExplanation"].ToString();                
                agreement.IsSeasonalBusiness = DataLayer.Field2Bool(dr["IsSeasonalBusiness"]);                
                agreement.HasRefundPolicy = DataLayer.Field2Bool(dr["HasRefundPolicy"]);
                agreement.RefundPolicyUID = dr["RefundPolicyUID"].ToString();
                agreement.RefundPeriodUID = dr["RefundPeriodUID"].ToString();
                agreement.Is24HourBusiness = DataLayer.Field2Bool(dr["Is24HourBusiness"]);
                agreement.WorkdaysStartTime = DataLayer.Field2Date(dr["WorkdaysStartTime"]);
                agreement.WorkdaysEndTime = DataLayer.Field2Date(dr["WorkdaysEndTime"]);
                agreement.SaturdayStartTime = DataLayer.Field2Date(dr["SaturdayStartTime"]);
                agreement.SaturdayEndTime = DataLayer.Field2Date(dr["SaturdayEndTime"]);
                agreement.SundayStartTime = DataLayer.Field2Date(dr["SundayStartTime"]);
                agreement.SundayEndTime = DataLayer.Field2Date(dr["SundayEndTime"]);
                agreement.TimeZone = dr["TimeZone"].ToString();
                agreement.MotoTotalSalesB2BPercent = DataLayer.Field2Dec(dr["MotoTotalSalesB2BPercent"]);
                agreement.MotoTotalSalesB2CPercent = DataLayer.Field2Dec(dr["MotoTotalSalesB2CPercent"]);
                agreement.MotoBankcardSalesB2BPercent = DataLayer.Field2Dec(dr["MotoBankcardSalesB2BPercent"]);
                agreement.MotoBankcardSalesB2CPercent = DataLayer.Field2Dec(dr["MotoBankcardSalesB2CPercent"]);
                agreement.MotoTransDelivery0to7DaysPercent = DataLayer.Field2Dec(dr["MotoTransDelivery0to7DaysPercent"]);
                agreement.MotoTransDelivery8to14DaysPercent = DataLayer.Field2Dec(dr["MotoTransDelivery8to14DaysPercent"]);
                agreement.MotoTransDelivery15to30DaysPercent = DataLayer.Field2Dec(dr["MotoTransDelivery15to30DaysPercent"]);
                agreement.MotoTransDeliveryOver30DaysPercent = DataLayer.Field2Dec(dr["MotoTransDeliveryOver30DaysPercent"]);
                agreement.MotoVisaMCDepositPeriodUID = dr["MotoVisaMCDepositPeriodUID"].ToString();
                agreement.MotoProductFulfillmentUID = dr["MotoProductFulfillmentUID"].ToString();
                agreement.SettlementAlternativeCutoffTime = DataLayer.Field2Date(dr["SettlementAlternativeCutoffTime"]);
                agreement.SettlementAlternativeCutoff = DataLayer.Field2Bool(dr["SettlementAlternativeCutoff"]);
                agreement.SettlementStandardCutoff = DataLayer.Field2Bool(dr["SettlementStandardCutoff"]);
                agreement.InspectionDate = DataLayer.Field2Date(dr["InspectionDate"]);                
                agreement.AMEXAcceptanceSignature = DataLayer.Field2Bool(dr["AMEXAcceptanceSignature"]);
                agreement.AMEXAcceptanceName = dr["AMEXAcceptanceName"].ToString();
                agreement.SettlePlatformTermID = dr["SettlePlatformTermID"].ToString();
                agreement.BusinessStateFiled = dr["BusinessStateFiled"].ToString();
                agreement.BusinessStartDate = DataLayer.Field2Date(dr["BusinessStartDate"]);
                agreement.TerminatedVMC = DataLayer.Field2Bool(dr["TerminatedVMC"]);
                agreement.TerminatedVMCDate = DataLayer.Field2Date(dr["TerminatedVMCDate"]);
                agreement.FiledBankruptcy = DataLayer.Field2Bool(dr["FiledBankruptcy"]);
                agreement.BankruptcyDate = DataLayer.Field2Date(dr["BankruptcyDate"]);
                agreement.CurrentlyAcceptVMC = DataLayer.Field2Bool(dr["CurrentlyAcceptVMC"]);
                agreement.ChangeOfOwnership = DataLayer.Field2Bool(dr["ChangeOfOwnership"]);
                agreement.Reprogram = DataLayer.Field2Bool(dr["Reprogram"]);
                agreement.UseThirdPartyToStoreCardData = DataLayer.Field2Bool(dr["UseThirdPartyToStoreCardData"]);
                agreement.ComplianceMerchantLevelUID = dr["ComplianceMerchantLevelUID"].ToString();
                agreement.RiskCategoryUID = dr["RiskCategoryUID"].ToString();
                agreement.OverrideRiskCategory = DataLayer.Field2Bool(dr["OverrideRiskCategory"]);
                agreement.OverrideComplianceMerchantLevel = DataLayer.Field2Bool(dr["OverrideComplianceMerchantLevel"]);
                agreement.JCBAcceptanceSignature = DataLayer.Field2Bool(dr["JCBAcceptanceSignature"]);
                agreement.AcceptVisaCreditTransOnly = DataLayer.Field2Bool(dr["AcceptVisaCreditTransOnly"]);
                agreement.AcceptVisaNonPinDebitTransOnly = DataLayer.Field2Bool(dr["AcceptVisaNonPinDebitTransOnly"]);
                agreement.AcceptMCCreditTransOnly = DataLayer.Field2Bool(dr["AcceptMCCreditTransOnly"]);
                agreement.AcceptMCNonPinDebitTransONLY = DataLayer.Field2Bool(dr["AcceptMCNonPinDebitTransONLY"]);                 

                agreement.PetroleumPayAtPump = DataLayer.Field2Bool(dr["PetroleumPayAtPump"]);
                agreement.PetroleumVerifoneRuby = DataLayer.Field2Bool(dr["PetroleumVerifoneRuby"]);
                agreement.PetroleumAutoGas = DataLayer.Field2Bool(dr["PetroleumAutoGas"]);
                agreement.PetroleumGasBoy = DataLayer.Field2Bool(dr["PetroleumGasBoy"]);
                agreement.PetroleumGilbarco = DataLayer.Field2Bool(dr["PetroleumGilbarco"]);
                agreement.PetroleumOther = DataLayer.Field2Bool(dr["PetroleumOther"]);
                 */

                agreement.PetroleumWEXMid = dr["PetroleumWEXMid"].ToString();
                agreement.PetroleumWEXTransFee = DataLayer.Field2Dec(dr["PetroleumWEXTransFee"]);
                //PXP-6183 abarua
                // agreement.PetroleumVoyagerTransFee = DataLayer.Field2Dec(dr["PetroleumVoyagerTransFee"]);
                agreement.PetroleumVoyagerMid = dr["PetroleumVoyagerMid"].ToString();
                agreement.AMEXDiscountRate = DataLayer.Field2Dec(dr["AMEXDiscountRate"]);
                agreement.JCBDiscountRate = DataLayer.Field2Dec(dr["JCBDiscountRate"]);
                agreement.DiscoverDiscountRate = DataLayer.Field2Dec(dr["DiscoverDiscountRate"]);
                agreement.AMEXMid = dr["AMEXMid"].ToString();
                agreement.DiscoverMid = dr["DiscoverMid"].ToString();
                agreement.JCBMid = dr["JCBMid"].ToString();

                //SCHEDULE OF CHARGES / FEES
                agreement.VisaDiscountPercent = DataLayer.Field2Dec(dr["VisaDiscountPercent"]);
                agreement.VisaTransFee = DataLayer.Field2Dec(dr["VisaTransFee"]);
                agreement.MCDiscountPercent = DataLayer.Field2Dec(dr["MCDiscountPercent"]);
                agreement.MCTransFee = DataLayer.Field2Dec(dr["MCTransFee"]);
                agreement.AMEXMid = dr["AMEXMid"].ToString();
                agreement.AMEXTransFee = DataLayer.Field2Dec(dr["AMEXTransFee"]);
                agreement.DiscoverMid = dr["DiscoverMid"].ToString();
                agreement.DiscoverTransFee = DataLayer.Field2Dec(dr["DiscoverTransFee"]);
                agreement.JCBMid = dr["JCBMid"].ToString();
                agreement.JCBTransFee = DataLayer.Field2Dec(dr["JCBTransFee"]);
                agreement.OtherFeeName1 = dr["OtherFeeName1"].ToString();
                agreement.OtherFeeAmount1 = DataLayer.Field2Dec(dr["OtherFeeAmount1"]);
                agreement.OtherFeeName2 = dr["OtherFeeName2"].ToString();
                agreement.OtherFeeAmount2 = DataLayer.Field2Dec(dr["OtherFeeAmount2"]);
                agreement.MidQualifyingRatePercent = DataLayer.Field2Dec(dr["MidQualifyingRatePercent"]);
                agreement.NonQualifyingRatePercent = DataLayer.Field2Dec(dr["NonQualifyingRatePercent"]);
                agreement.IEFSMid = dr["IEFSMid"].ToString();
                agreement.EBTFCSMid = dr["EBTFCSMid"].ToString();
                agreement.EBTTransFee = DataLayer.Field2Dec(dr["EBTTransFee"]);
                agreement.EBTCashBackMax = DataLayer.Field2Dec(dr["EBTCashBackMax"]);
                agreement.DebitTransFee = DataLayer.Field2Dec(dr["DebitTransFee"]);
                agreement.DebitAccessFee = DataLayer.Field2Dec(dr["DebitAccessFee"]);
                agreement.DebitMonthlyFee = DataLayer.Field2Dec(dr["DebitMonthlyFee"]);
                agreement.DebitCashBackMax = DataLayer.Field2Dec(dr["DebitCashBackMax"]);
                agreement.ErrVisaDiscountRate = DataLayer.Field2Dec(dr["ErrVisaDiscountRate"]);
                agreement.ErrVisaNonQualRate = DataLayer.Field2Dec(dr["ErrVisaNonQualRate"]);
                agreement.ErrMCDiscountRate = DataLayer.Field2Dec(dr["ErrMCDiscountRate"]);
                agreement.ErrMCNonQualRate = DataLayer.Field2Dec(dr["ErrMCNonQualRate"]);
                agreement.ChargeBackFee = DataLayer.Field2Dec(dr["ChargeBackFee"]);
                agreement.ACHBatchFee = DataLayer.Field2Dec(dr["ACHBatchFee"]);
                agreement.AvsVoiceAuthFee = DataLayer.Field2Dec(dr["AvsVoiceAuthFee"]);
                agreement.AvsFee = DataLayer.Field2Dec(dr["AvsFee"]);
                agreement.StatementFee = DataLayer.Field2Dec(dr["StatementFee"]);
                agreement.RetrievalRequestFee = DataLayer.Field2Dec(dr["RetrievalRequestFee"]);
                agreement.MerchantClub = DataLayer.Field2Dec(dr["MerchantClub"]);
                agreement.MonthlyMinimumFee = DataLayer.Field2Dec(dr["MonthlyMinimumFee"]);
                agreement.WirelessPerTrans = DataLayer.Field2Dec(dr["WirelessPerTrans"]);
                agreement.WirelessServiceFee = DataLayer.Field2Dec(dr["WirelessServiceFee"]);
                agreement.ApplicationFee = DataLayer.Field2Dec(dr["ApplicationFee"]);
                agreement.AnnualFee = DataLayer.Field2Dec(dr["AnnualFee"]);
                agreement.VoiceAuthFee = DataLayer.Field2Dec(dr["VoiceAuthFee"]);
                agreement.ReturnItemFee = DataLayer.Field2Dec(dr["ReturnItemFee"]);
                agreement.ReservePercent = DataLayer.Field2Dec(dr["ReservePercent"]);
                agreement.PCIFee = DataLayer.Field2Dec(dr["PCIFee"]);
                agreement.InterchangePlus = DataLayer.Field2Dec(dr["InterchangePlus"]);
                agreement.InterchangePerItem = DataLayer.Field2Dec(dr["InterchangePerItem"]);
                agreement.CheckCardDiscountRate = DataLayer.Field2Dec(dr["CheckCardDiscountRate"]);
                agreement.CheckCardTransFee = DataLayer.Field2Dec(dr["CheckCardTransFee"]);
                agreement.GatewayMonthlyFee = DataLayer.Field2Dec(dr["GatewayMonthlyFee"]);
                agreement.GatewayTransFee = DataLayer.Field2Dec(dr["GatewayTransFee"]);
                agreement.GatewaySetupFee = DataLayer.Field2Dec(dr["GatewaySetupFee"]);
                agreement.HighRiskMonitoringFee = DataLayer.Field2IntSafe(dr["HighRiskMonitoringFee"]);//PXP-18232

                agreement.FraudXPTransFee = DataLayer.Field2Dec(dr["FraudXPTransFee"]);
                agreement.FraudXPMonthlyFee = DataLayer.Field2Dec(dr["FraudXPMonthlyFee"]);
                agreement.FraudXPSetupFee = DataLayer.Field2Dec(dr["FraudXPSetupFee"]);
                agreement.DebitDiscount = DataLayer.Field2Dec(dr["DebitDiscount"]);

                agreement.CBMSMonthly1 = DataLayer.Field2Dec(dr["CBMSMonthly1"]);
                agreement.CBMSMonthly2 = DataLayer.Field2Dec(dr["CBMSMonthly2"]);
                agreement.CBMSSetupFee = DataLayer.Field2Dec(dr["CBMSSetupFee"]);

                agreement.FraudXPSubscribedBy = DataLayer.Field2Str(dr["FraudXPSubscribedBy"]);
                agreement.FraudXPSubscriberDate = DataLayer.Field2Date(dr["FraudXPSubscriberDate"]);
                agreement.FraudXPOn = DataLayer.Field2Bool(dr["FraudXPOn"]);
                agreement.UploadBatch = DataLayer.Field2Bool(dr["UploadBatch"]);

                //Other info
                agreement.NamePhoneVerification = dr["NamePhoneVerification"].ToString();
                agreement.NameAddressTINVerification = dr["NameAddressTINVerification"].ToString();
                agreement.AddressSSNVerification = dr["AddressSSNVerification"].ToString();
                agreement.BVIVerifcation = dr["BVIVerifcation"].ToString();
                agreement.InstantIDRiskCode = dr["InstantIDRiskCode"].ToString();
                agreement.NegativeConsumer = dr["NegativeConsumer"].ToString();
                agreement.DandB = dr["DandB"].ToString();
                agreement.DelaysApproved = dr["DelaysApproved"].ToString();
                agreement.PCILevel = DataLayer.Field2Int(dr["PCILevel"]);
                agreement.MonthendApproved = DataLayer.Field2Bool(dr["MonthendApproved"]);
                agreement.AgentEmail = dr["AgentEmail"].ToString();
                agreement.MerchantClosureCodeUID = dr["MerchantClosureCodeUID"].ToString();
                agreement.ReleaseMethodUID = dr["ReleaseMethodUID"].ToString();
                agreement.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                agreement.UserCreated = dr["UserCreated"].ToString();
                agreement.UserUpdated = dr["UserUpdated"].ToString();
                agreement.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);

                //agreement.DiscountMethod = dr["DiscountMethod"].ToString();
                agreement.MerchantTag = dr["MerchantTag"].ToString();
                agreement.ETCTypeUID = dr["ETCTypeUID"].ToString();

                agreement.TrainingBy = dr["TrainingBy"].ToString();
                agreement.TrainingDate = DataLayer.Field2Date(dr["TrainingDate"]);
                agreement.NoEquipment = DataLayer.Field2Bool(dr["NoEquipment"]);
                agreement.WelcomeKitSent = DataLayer.Field2Bool(dr["WelcomeKitSent"]);
                agreement.QAPerformed = DataLayer.Field2Bool(dr["QAPerformed"]);
                agreement.ConditionalApproval = DataLayer.Field2Bool(dr["ConditionalApproval"]);
                agreement.ConditionalApprovalAP = DataLayer.Field2Bool(dr["ConditionalApprovalAP"]);
                agreement.ConditionalDueDate = DataLayer.Field2Date(dr["ConditionalDueDate"]);
                agreement.HasConditions = DataLayer.Field2Bool(dr["HasConditions"]);
                agreement.NotificationEmails = dr["NotificationEmails"].ToString();
                agreement.InvoiceSystemOn = DataLayer.Field2Bool(dr["InvoiceSystemOn"]);
                agreement.MonthlyProfit = DataLayer.Field2Dec(dr["MonthlyProfit"]);
                agreement.ParentID = DataLayer.Field2Int(dr["ParentID"]);
                agreement.MerchantPIN = dr["MerchantPIN"].ToString();
                agreement.UpfrontReserve = DataLayer.Field2Dec(dr["UpfrontReserve"]);
                agreement.ActivationCode = dr["ActivationCode"].ToString();

                agreement.UseCBMS = DataLayer.Field2Bool(dr["UseCBMS"]);
                agreement.UseAdvancedReporting = DataLayer.Field2Bool(dr["UseAdvancedReporting"]);

                agreement.SpecialRequest = dr["SpecialRequest"].ToString();

                agreement.PrimaryContactUID = dr["PrimaryContactUID"].ToString();
                agreement.VRUARUFee = DataLayer.Field2Dec(dr["VRUARUFee"]);
                agreement.OtherFeeName3 = dr["OtherFeeName3"].ToString();
                agreement.OtherFeeAmount3 = DataLayer.Field2Dec(dr["OtherFeeAmount3"]);
                agreement.OtherFeeName4 = dr["OtherFeeName4"].ToString();
                agreement.OtherFeeAmount4 = DataLayer.Field2Dec(dr["OtherFeeAmount4"]);
                agreement.WirelessStmntFee = DataLayer.Field2Dec(dr["WirelessStmntFee"]);

                agreement.FirstTeamRep = DataLayer.Field2Str(dr["FirstTeamMerchantUserFirstName"]) + " " + DataLayer.Field2Str(dr["FirstTeamMerchantUserLastName"]);
                agreement.FirstTeamRepUID = DataLayer.Field2Str(dr["FirstTeamMerchantUserUID"]);

                agreement.AmexOP = DataLayer.Field2Bool(dr["AmexOP"]);
                agreement.AmexOB = DataLayer.Field2Bool(dr["AmexOB"]);

                agreement.AllowTips = DataLayer.Field2Bool(dr["AllowTips"]);
                agreement.EarlyTerminationFee = DataLayer.Field2Dec(dr["EarlyTerminationFee"]);
                agreement.AgentTypeUID = DataLayer.Field2Str(dr["AgentTypeUID"]);

                agreement.FuelManMID = DataLayer.Field2Str(dr["FuelManMID"]);
                agreement.GiftCardMID = DataLayer.Field2Str(dr["GiftCardMID"]);

                agreement.DeploymentNotes = DataLayer.Field2Str(dr["DeploymentNotes"]);
                agreement.PrimaryContactEmail = DataLayer.Field2Str(dr["PrimaryContactEmail"]);
                agreement.MerchantClosureCode = dr["MerchantClosureCode"].ToString();

                agreement.DivisionNumber = dr["DivisionNumber"].ToString();
                agreement.L2L3Data = DataLayer.Field2Bool(dr["L2L3Data"]);
                agreement.PricingTypeID = CommonUtility.Util.if_i(dr["PricingTypeID"], -1);
                agreement.CBRefundOn = DataLayer.Field2Bool(dr["CBRefundOn"]);

                agreement.ChainID = DataLayer.Field2Int(dr["ChainID"]);
                agreement.CheckCardMCPercent = DataLayer.Field2Dec(dr["MidQualCheckCardPercent"]);
                agreement.CheckCardDiscPercent = DataLayer.Field2Dec(dr["NonQualCheckCardPercent"]);

                agreement.CBMSPlusMerchantCosts = DataLayer.Field2Dec(dr["CBMSPlusMerchantCosts"]);
                agreement.AccountUpdaterOn = DataLayer.Field2Bool(dr["AccountUpdaterOn"]);
                agreement.ReasonForWithdrawn = dr["ReasonForWithdrawn"].ToString();

                agreement.SalesForceID = CommonUtility.Util.if_i(dr["SalesForceID"], 0);

                agreement.ACHGuardOn = DataLayer.Field2Bool(dr["ACHGuardOn"]);
                agreement.RegulatoryFee = DataLayer.Field2Dec(dr["RegulatoryFee"]);

                agreement.ACHGuardTransFee = DataLayer.Field2Dec(dr["ACHGuardTransFee"]);
                agreement.ACHGuardMonthlyFee = DataLayer.Field2Dec(dr["ACHGuardMonthlyFee"]);
                agreement.ACHGuardSetupFee = DataLayer.Field2Dec(dr["ACHGuardSetupFee"]);

                agreement.CustomerServicePhone = dr["CustomerServicePhone"].ToString();
                agreement.CustomerServicePhoneCallingCode = dr["CustomerServicePhoneCallingCode"].ToString();
                agreement.CustomerServiceEmail = dr["CustomerServiceEmail"].ToString();

                agreement.AUTransFee = DataLayer.Field2Dec(dr["AUTransFee"]);
                agreement.AUTransFeePercent = DataLayer.Field2Dec(dr["AUTransFeePercent"]);
                agreement.AUSetupFee = DataLayer.Field2Dec(dr["AUSetupFee"]);
                agreement.AUMonthlyFee = DataLayer.Field2Dec(dr["AUMonthlyFee"]);

                agreement.DeclineReasonID = CommonUtility.Util.if_i(dr["DeclineReasonID"], 0);
                agreement.AllowDescriptorOverride = CommonUtility.Util.if_b(dr["AllowDescriptorOverride"], false);
                agreement.CancellationDate = CommonUtility.Util.if_date(dr["CancellationDate"].ToString(), DateTime.MinValue);
                agreement.Currency = dr["Currency"].ToString();
                agreement.Gatewayonly = DataLayer.Field2Bool(dr["Gatewayonly"]);
                agreement.IsInCollection = DataLayer.Field2Bool(dr["IsInCollection"]);
                int officeid;
                if (int.TryParse(dr["OfficeID"].ToString(), out officeid))
                    agreement.Office = (CommonUtility.Util.Offices)officeid;

                agreement.IsNutraMerchant = DataLayer.Field2Bool(dr["IsNutraMerchant"]);

                agreement.listOfficeAccess = GetMerchantOfficeAccess(agreement.ID);
                //code changes doen for PXp-12932 and PXP-12935 by koshendra start
                agreement.VisaSicCode = dr["VisaSicCode"].ToString();
                agreement.VisaSicCodeDesc = dr["VisaSicCodeDesc"].ToString();
                //code changes doen for PXp-12932 and PXP-12935 by koshendra end

                //Start Code added for PXP-15362
                agreement.NMIVendorUID = DataLayer.Field2Str(dr["NMIVendorUID"]);
                agreement.NMIProviderName = DataLayer.Field2Str(dr["NMIProviderName"]);
                //End Code added for PXP-15362

                //Start code added for PXP-15361
                agreement.IsPCCSSwitch = DataLayer.Field2Bool(dr["IsPCCSSwitch"]);
                agreement.BusinessDBAPhoneCountryCode = DataLayer.Field2Str(dr["BusinessDBAPhoneCountryCode"]);
                agreement.BusinessDBAPhoneExt = DataLayer.Field2Str(dr["BusinessDBAPhoneExt"]);
                agreement.HighRiskRegistered = DataLayer.Field2Bool(dr["HighRiskRegistered"]);
                //end code added for PXP-15361
                //Start Code added for PXP-15331
                agreement.IsWithAgency = DataLayer.Field2Bool(dr["IsWithAgency"]);
                //End Code added for PXP-15331

                //Start code add for PXP-15978
                agreement.AUPerMatchFee = DataLayer.Field2Dec(dr["AUPerMatchFee"]);
                agreement.Brand = (MerchantBrand)CommonUtility.Util.if_i(dr["MerchantBrandID"], 0);
                agreement.DaysHoldTypeID = DataLayer.Field2IntSafe(dr["DaysHoldTypeID"]);
                agreement.MonthlyTransCount = DataLayer.Field2IntSafe(dr["MonthlyTransCount"]);
                agreement.BankCurrency = DataLayer.Field2Str(dr["BankCurrency"]);
                agreement.LegalEntityID = CommonUtility.Util.if_i(dr["LegalEntityID"], 0);
                agreement.FuelMan = DataLayer.Field2Bool(dr["FuelMan"]);
                agreement.GETI = DataLayer.Field2Bool(dr["GETI"]);
                agreement.Telecheck = DataLayer.Field2Bool(dr["Telecheck"]);
                agreement.AmexOPID = DataLayer.Field2Str(dr["AmexOPID"]);
                agreement.EBTFCS = DataLayer.Field2Bool(dr["EBTFCS"]);
                agreement.SalesFlag = DataLayer.Field2Bool(dr["SalesFlag"]);
                agreement.CustomerServicePhoneExt = DataLayer.Field2Str(dr["CustomerServicePhoneExt"]);
                agreement.BusinessFaxCountryCode = DataLayer.Field2Str(dr["BusinessFaxCountryCode"]);
                agreement.BusinessFaxExt = DataLayer.Field2Str(dr["BusinessFaxExt"]);
                agreement.EMVComplianceMerchant = dr["EMVComplianceMerchant"].ToString() == "" ? "" : Convert.ToInt32(DataLayer.Field2NullableBool(dr["EMVComplianceMerchant"])).ToString();
                agreement.RiskStatus = CommonUtility.Util.if_i(dr["RiskStatus"].ToString(), 0);

                bool isValid;

                switch (agreement.MerchantAppTypeUID.ToUpper())
                {
                    case Constants.BANK_WOODFOREST:
                    case Constants.BANK_WOODFOREST_SB:
                    case Constants.BANK_NEWPNC:
                    case Constants.BANK_BBVACOMPASS:
                    case Constants.BANK_CITIZENS:
                    case Constants.BANK_CHESAPEAKE:
                        isValid = true;
                        break;

                    default:
                        isValid = false;
                        break;
                }

                if (isValid && agreement.Office.Equals(CommonUtility.Util.Offices.Irvine))
                {

                    agreement.WFReturnPoliciesUID = DataLayer.Field2Str(dr["WFReturnPoliciesUID"]);
                    agreement.ReturnCancelPolicy = DataLayer.Field2Str(dr["ReturnCancelPolicy"]);
                    agreement.RefundPolicyAwareness = DataLayer.Field2Str(dr["RefundPolicyAwareness"]);
                    agreement.RefundPolicyAwarenessReason = DataLayer.Field2Str(dr["RefundPolicyAwarenessReason"]);
                    agreement.Delivery07 = Convert.ToDecimal(dr["Delivery07"]);
                    agreement.Delivery08 = Convert.ToDecimal(dr["Delivery08"]);
                    agreement.Delivery15 = Convert.ToDecimal(dr["Delivery15"]);
                    agreement.Delivery30 = Convert.ToDecimal(dr["Delivery30"]);
                    agreement.Deposit_FutureServices = Convert.ToDecimal(dr["Deposit_FutureServices"]);
                    agreement.Cash_Carry = Convert.ToDecimal(dr["Cash_Carry"]);
                    agreement.GeographicAreas = DataLayer.Field2Str(dr["GeographicAreas"]);
                }
                else
                {
                    agreement.WFReturnPoliciesUID = "-1";
                    agreement.ReturnCancelPolicy = string.Empty;
                    agreement.RefundPolicyAwareness = string.Empty;
                    agreement.RefundPolicyAwarenessReason = string.Empty;
                    agreement.Delivery07 = 0;
                    agreement.Delivery08 = 0;
                    agreement.Delivery15 = 0;
                    agreement.Delivery30 = 0;
                    agreement.Deposit_FutureServices = 0;
                    agreement.Cash_Carry = 0;
                    agreement.GeographicAreas = string.Empty;
                }

                agreement.MasterMRP = DataLayer.Field2Bool(dr["MasterMRP"]);
                agreement.SendMRPRequest = DataLayer.Field2Bool(dr["SendMRPRequest"]);
                agreement.MRPDateSubmitted = DataLayer.Field2Date(dr["MRPDateSubmitted"]);
                agreement.RegisteredURLs = DataLayer.Field2Str(dr["RegisteredURLs"]);
                agreement.AlternateEmail = DataLayer.Field2Str(dr["AlternateEmail"]);
                agreement.AdditionalRecipients = dr["AdditionalRecipients"] == DBNull.Value ? null : DataLayer.Field2Str(dr["AdditionalRecipients"]);
                agreement.BillingMethodUID = DataLayer.Field2Str(dr["BillingMethodUID"]);
                agreement.SuppressProcessingStatements = DataLayer.Field2Bool(dr["SuppressProcessingStatements"]);
                agreement.ChargebackExcessiveFeeWaived = DataLayer.Field2Bool(dr["ChargebackExcessiveFeeWaived"]);
                agreement.WaiveOtherItemFee = DataLayer.Field2Bool(dr["WaiveOtherItemFee"]);
                agreement.AccountClosureRisk = DataLayer.Field2Bool(dr["AccountClosureRisk"]);
                agreement.FMAID = CommonUtility.Util.if_l(dr["FMAID"], 0);
                agreement.BankIBAN = DataLayer.Field2Str(dr["BankIBAN"]);
                agreement.BankSwiftID = DataLayer.Field2Str(dr["BankSwiftID"]);
                agreement.BankTransitNumber = DataLayer.Field2Str(dr["BankTransitNumber"]);
                agreement.WirelessPerDeviceFee = DataLayer.Field2Dec(dr["WirelessPerDeviceFee"]);

                //End code add for PXP-15978
                //Code added for PXP-17188
                agreement.ChannelSalesManagerID = CommonUtility.Util.if_i(dr["ChannelSalesManagerID"], 0);
                //Code added for PXP-16386
                agreement.DisputeViaEResponse = DataLayer.Field2Bool(dr["DisputeViaEResponse"]);
                //DM-855 - Add Flag IsCOFEnabled
                agreement.IsCOFEnabled = DataLayer.Field2Bool(dr["IsCOFEnabled"].ToString());
                //DM-1055
                agreement.NashvilleAPIVersion = DataLayer.Field2Int(dr["NashvilleAPIVersion"]);
                //DM-1628
                agreement.IsOnlineRefundEnabled = DataLayer.Field2Bool(dr["IsOnlineRefundEnabled"]);
                //DM-2364
                agreement.IsPartialAuthEnabled = DataLayer.Field2Bool(dr["IsPartialAuthEnabled"]);
                agreement.CRMID = DataLayer.Field2Int(dr["CRMID"]);//DM-2403 Emanuel Enriquez
                agreement.IsRDRSubscribed = dr.GetValue<bool>("IsRDRSubscribed"); // DataLayer.Field2Bool(dr["IsRDRSubscribed"]);
                agreement.IsRDRChecked = dr.GetValue<bool>("IsRDRChecked"); // DataLayer.Field2Bool(dr["IsRDRChecked"]);  //DM-2948             
                agreement.IsDMAllocation = dr.GetValue<bool>("IsDMAllocation"); //DM-5467         
            }

            dr.Close();

            if (agreement != null)
            {
                agreement.Owners = this.GetOwners(agreement.MerchantAppUID);
                agreement.TradeReferences = this.GetTradeReferences(agreement.MerchantAppUID);


                //agreement.Equipments = this.GetPendingTerminals(agreement.MerchantAppUID);
                //agreement.AdvertisingMetods = this.GetMerchantAppAdvertisingMethods(agreement.MerchantAppUID);
                //agreement.SeasonalBusinessMonths = this.GetMerchantAppSeasonalBusinessMonths(agreement.MerchantAppUID);

                //agreement.AgentAlerts = DataAccess.DataAgentDao.LoadAgentAlerts(agreement.AgentID);
            }



            return agreement;
        }

        public IList<GenericListItem> GetBusinessStructures(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchBusinessStructures";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetPCIVendors(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchPCIVendors";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["VendorID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<ComplianceMerchantLevel> GetComplianceMerchantLevels(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchComplianceMerchantLevels";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<ComplianceMerchantLevel> list = new List<ComplianceMerchantLevel>();
            ComplianceMerchantLevel item = null;

            while (dr.Read())
            {
                item = new ComplianceMerchantLevel();
                item.ComplianceMerchantLevelID = dr["UID"].ToString();
                item.Level = DataLayer.Field2Int(dr["Level"]);
                item.MinYearlyTrasactionVolume = DataLayer.Field2Int(dr["MinYearlyTrasactionVolume"]);
                item.MaxYearlyTrasactionVolume = DataLayer.Field2Int(dr["MaxYearlyTrasactionVolume"]);
                item.PCI = DataLayer.Field2Bool(dr["PCI"]);
                item.Description = dr["Description"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<RiskCategory> GetRiskCategories(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRiskCategories";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<RiskCategory> list = new List<RiskCategory>();
            RiskCategory item = null;

            while (dr.Read())
            {
                item = new RiskCategory();
                item.RiskCategoryID = dr["UID"].ToString();
                item.Name = dr["Name"].ToString();
                item.Description = dr["Description"].ToString();
                item.PCI = DataLayer.Field2Bool(dr["PCI"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetSeasonalBusinessMonths(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchSeasonalBusinessMonths";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Description"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetAreaZones(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAreaZones";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetShipToLocations(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchShipToLocations";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetShippingMethods(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchShippingMethods";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetApplicationTypes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchApplicationTypes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetPlatforms(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchPlatforms";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetApplicationStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetSquareFootage(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchSquareFootage";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString() + " sq. ft.";
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetLocationTypes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLocationTypes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public DataSet GetMerchantAppTypesDS(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantAppTypes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public IList<GenericListItem> GetMerchantAppTypesOnline(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAgentBanks";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Bank"].ToString();
                item.ItemValue = dr["MerchantAppTypeUID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetMerchantAppTypes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantAppTypes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetMerchantClosureCodes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantClosureCodes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        //Start Code By Anuj for PXP-10756
        public IList<GenericListItem> GetMerchantRiskStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantRiskStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Eligibility"].ToString();
                item.ItemValue = dr["ID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public int GetEligibilityByUID(string UID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetEligibilityByUID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UID", UID);

            return Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
        }
        //End Code By Anuj for PXP-10756

        public IList<GenericListItem> GetReleaseMethods(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchReleaseMethods";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetAdvertisingMethods(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchAdvertisingMethods";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetMerchantAppAdvertisingMethods(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAppAdvertisingMethods";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                item.Selected = DataLayer.Field2Bool(dr["Checked"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetMerchantAppSeasonalBusinessMonths(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAppSeasonalBusinessMonths";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Description"].ToString();
                item.ItemValue = dr["UID"].ToString();
                item.Selected = DataLayer.Field2Bool(dr["Checked"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetMotoVisaMCDepositPeriods(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMotoVisaMCDepositPeriods";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetMotoProductFulfillments(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMotoProductFulfillments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetBusinessPremisesOwnerships(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchBusinessPremisesOwnerships";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetReasonChanges(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchReasonChanges";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetReturnPolicies(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchReturnPolicies";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetRefundPeriod(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRefundPeriod";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetRefundPolicies(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRefundPolicies";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetEquipmentProviders(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchEquipmentProviders";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetMerchantNoteCodes(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantNoteCodes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Description"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        //Niranjan :  PXP-3641 Zeus for Montreal: Option to Copy Documents and ACH tab when Copying a Profile.
        public void CopyDocument(string doclist, string MerchantID, string OldmerchantID, string UserName)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CopyDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@OldMerchantID", OldmerchantID));
            cmd.Parameters.Add(new SqlParameter("@doclist", doclist));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", UserName));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        public void InsertMerchantNotes(string MerchantAppUID, string Subject, string Notes, bool RequiresCallback, string UserName)//, bool IsPrivate, bool View_Bank, bool Email_Agent, bool View_MPSAll, bool View_Agent)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@Subject", Subject));
            cmd.Parameters.Add(new SqlParameter("@Notes", Notes));
            cmd.Parameters.Add(new SqlParameter("@Complaint", false));
            cmd.Parameters.Add(new SqlParameter("@RepeatIssue", false));
            cmd.Parameters.Add(new SqlParameter("@RequiresCallback", RequiresCallback));
            //cmd.Parameters.Add(new SqlParameter("@IsPrivate", IsPrivate));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", UserName));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void InsertMerchantNotesLegalName(string MerchantAppUID, string Subject, string Notes, bool RequiresCallback, string UserName)//,bool IsPrivate, bool View_Bank, bool Email_Agent, bool View_MPSAll, bool View_Agent)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantNotesLegalName";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@Subject", Subject));
            cmd.Parameters.Add(new SqlParameter("@Notes", Notes));
            cmd.Parameters.Add(new SqlParameter("@Complaint", false));
            cmd.Parameters.Add(new SqlParameter("@RepeatIssue", false));
            cmd.Parameters.Add(new SqlParameter("@RequiresCallback", RequiresCallback));
            //cmd.Parameters.Add(new SqlParameter("@IsPrivate", IsPrivate));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", UserName));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void InsertTicketMerchantNotes(string MerchantAppUID, string Subject, string Notes, bool RequiresCallback, string UserName, string TicketID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTicketMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@Subject", Subject));
            cmd.Parameters.Add(new SqlParameter("@Notes", Notes));
            cmd.Parameters.Add(new SqlParameter("@RequiresCallback", RequiresCallback));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", UserName));
            cmd.Parameters.Add(new SqlParameter("@TicketID", DataLayer.Int2Field(TicketID)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void UpdateMerchantNotes(string UID, string MerchantAppUID, bool RequiresCallback)//, bool IsPrivate, bool View_Bank, bool Email_Agent, bool View_MPSAll, bool View_Agent)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", DataLayer.UID2Field(UID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@RequiresCallback", RequiresCallback));
            //cmd.Parameters.Add(new SqlParameter("@IsPrivate", IsPrivate));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetOwnersDS(string MerchantAppUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppsUID", MerchantAppUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchOwners";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public IList<Owner> GetOwners(string MerchantAppUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppsUID", MerchantAppUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchOwners";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            return FillOwners(dr);

        }

        private List<Owner> FillOwners(SqlDataReader dr)
        {
            IList<Owner> list = new List<Owner>();
            Owner owner = null;

            while (dr.Read())
            {
                owner = new Owner();
                owner.OwnerID = dr["UID"].ToString();
                owner.MerchantAppsUID = dr["MerchantAppsUID"].ToString();
                owner.OwnershipType = DataLayer.Field2Int(dr["OwnershipType"]);
                owner.ChangeOfOwnership = DataLayer.Field2Bool(dr["ChangeOfOwnership"]);
                owner.FullName = dr["FullName"].ToString();
                owner.Suffix = dr["Suffix"].ToString();
                owner.Prefix = dr["Prefix"].ToString();
                owner.LastName = dr["LastName"].ToString();
                owner.FirstName = dr["FirstName"].ToString();
                owner.MiddleName = dr["MiddleName"].ToString();
                owner.SSN = dr["SSN"].ToString();
                owner.DOB = DataLayer.Field2Date(dr["DOB"]);
                owner.Title = dr["Title"].ToString();
                //code updated for PXP-8399 by koshlendra
                owner.PercentOwnership = DataLayer.Field2Dec(dr["PercentOwnership"]);
                owner.DriversLicense = dr["DriversLicense"].ToString();
                owner.DriversLicenseState = dr["DriversLicenseState"].ToString();
                owner.DriversLicenseExp = DataLayer.Field2Date(dr["DriversLicenseExp"]);
                owner.OwnProperty = DataLayer.Field2Bool(dr["OwnProperty"]);
                owner.RentProperty = DataLayer.Field2Bool(dr["RentProperty"]);
                owner.HowLongYrs = DataLayer.Field2Int(dr["HowLongYrs"]);
                owner.HowLongMths = DataLayer.Field2Int(dr["HowLongMths"]);
                owner.Address1 = dr["Address1"].ToString();
                owner.Address2 = dr["Address2"].ToString();
                owner.City = dr["City"].ToString();
                owner.County = dr["County"].ToString();
                owner.Country = dr["Country"].ToString();
                owner.State = dr["State"].ToString();
                owner.Zip = dr["Zip"].ToString();
                owner.HomePhone = dr["HomePhone"].ToString();
                owner.BusPhone = dr["BusPhone"].ToString();
                owner.BusPhoneExt = dr["BusPhoneExt"].ToString();
                owner.CellPhone = dr["CellPhone"].ToString();
                owner.Fax = dr["Fax"].ToString();
                owner.Email = dr["Email"].ToString();
                owner.Position = DataLayer.Field2Int(dr["Position"]);
                owner.NameAddressSSNSummary = dr["NameAddressSSNSummary"].ToString();
                owner.NameAddressPhoneSummary = dr["NameAddressPhoneSummary"].ToString();
                owner.MATCH = dr["MATCH"].ToString();
                owner.CreditScore = dr["CreditScore"].ToString();

                owner.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                owner.UserCreated = dr["UserCreated"].ToString();
                owner.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                owner.UserUpdated = dr["UserUpdated"].ToString();

                owner.TradeStatus = dr["TradeStatus"].ToString();
                owner.NoofTrades = DataLayer.Field2Int(dr["NoofTrades"]);
                owner.OldestTrade = DataLayer.Field2Date(dr["OldestTrade"]);
                owner.CreditDate = DataLayer.Field2Date(dr["CreditDate"]);
                owner.Inquiry = dr["Inquiry"].ToString();

                owner.TCreditScore = dr["TCreditScore"].ToString();
                owner.TTradeStatus = dr["TTradeStatus"].ToString();
                owner.TNoofTrades = DataLayer.Field2Int(dr["TNoofTrades"]);
                owner.TOldestTrade = DataLayer.Field2Date(dr["TOldestTrade"]);
                owner.TCreditDate = DataLayer.Field2Date(dr["TCreditDate"]);
                owner.PassportNumber = dr["PassportNumber"].ToString();
                owner.IDCardNumber = dr["IDCardNumber"].ToString();
                owner.IDNationality = dr["IDNationality"].ToString();
                owner.HomePhoneCountryCode = dr["HomePhoneCountryCode"].ToString();
                owner.HomePhoneExt = dr["HomePhoneExt"].ToString();

                //PXP-2891 Additional fields. Rohit Thakur
                owner.BeneficialOwner = DataLayer.Field2Bool(dr["BeneficialOwner"]);
                owner.AuthorizedSignature = DataLayer.Field2Bool(dr["AuthorizedSignature"]);

                //Added by Koshlendra for PXP-4979 start
                owner.CBRWaived = DataLayer.Field2Bool(dr["CBRWaived"]);
                //Added by Koshlendra for PXP-4979 end

                owner.TaxID = dr["TaxID"].ToString();
                owner.OwnerCatagoryID = DataLayer.Field2Int(dr["OwnerCategoryID"]);
                owner.SSNHashed = dr["SSNHash"].ToString();

                //added by alamadrid for DM-4646 start
                owner.PersonalGuarantor = DataLayer.Field2Bool(dr["PersonalGuarantor"]);
                //added by alamadrid for DM-4646 end
                list.Add(owner);
            }

            dr.Close();

            return (List<Owner>)list;

        }

        public Owner GetOwner(string UID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchOwners";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UID", UID);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<Owner> list = new List<Owner>();
            list = FillOwners(dr);

            return list[0];
        }

        public IList<TradeReference> GetTradeReferences(string MerchantAppUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppsUID", MerchantAppUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchTradeReferences";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<TradeReference> list = new List<TradeReference>();
            TradeReference vendor = null;

            while (dr.Read())
            {
                vendor = new TradeReference();
                vendor.TradeReferenceID = dr["TradeReferenceID"].ToString();
                vendor.MerchantAppsUID = dr["MerchantAppsUID"].ToString();
                vendor.VendorName = dr["VendorName"].ToString();
                vendor.AccountNumber = dr["AccountNumber"].ToString();
                vendor.ContactName = dr["ContactName"].ToString();
                vendor.PhoneNumber = dr["PhoneNumber"].ToString();
                vendor.Position = DataLayer.Field2Int(dr["Position"]);
                vendor.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                vendor.UserCreated = dr["UserCreated"].ToString();
                vendor.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                vendor.UserUpdated = dr["UserUpdated"].ToString();
                vendor.Address = dr["Address"].ToString();
                vendor.PhoneNumberCountryCode = dr["PhoneNumberCountryCode"].ToString();
                vendor.PhoneNumberExt = dr["PhoneNumberExt"].ToString();

                list.Add(vendor);
            }

            dr.Close();
            return list;
        }

        public IList<PendingTerminal> GetPendingTerminals(string MerchantAppUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppsUID", MerchantAppUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchPendingTerminals";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", MerchantAppUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<PendingTerminal> list = new List<PendingTerminal>();
            PendingTerminal equip = null;

            while (dr.Read())
            {

                equip = new PendingTerminal();
                equip.UID = dr["UID"].ToString();
                equip.MerchantAppsUID = dr["MerchantAppsUID"].ToString();
                equip.Type = dr["Type"].ToString();
                //equip.Model = dr["Model"].ToString();
                equip.SerialNumber = dr["SerialNumber"].ToString();
                equip.Quantity = DataLayer.Field2Int(dr["Quantity"]);
                equip.Position = DataLayer.Field2Int(dr["Position"]);
                equip.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                equip.UserCreated = dr["UserCreated"].ToString();
                equip.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                equip.UserUpdated = dr["UserUpdated"].ToString();

                list.Add(equip);
            }

            dr.Close();
            return list;
        }

        public string InsertCopyMerchantApp(MerchantApp agreement, string username)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCopyMerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@SourceZID", Convert.ToInt32(agreement.ID)));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", username));

            string new_uid = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return new_uid;
        }

        public void InsertCopyMerchantContact(string newID, string OldID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCopyMerchantContact";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@CopyMerchantID", OldID));
            cmd.Parameters.Add(new SqlParameter("@NewMerchantID", newID));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }

        public void InsertMerchantApp(MerchantApp agreement)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@LeadsUID", DataLayer.UID2Field(agreement.LeadsUID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppTypeUID", DataLayer.UID2Field(agreement.MerchantAppTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(agreement.AgentUID)));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", DataLayer.UID2Field(agreement.StatusUID)));
            cmd.Parameters.Add(new SqlParameter("@ID", DataLayer.Int2Field(agreement.ID)));
            cmd.Parameters.Add(new SqlParameter("@AssignToUID", DataLayer.UID2Field(agreement.AssignToUID)));
            cmd.Parameters.Add(new SqlParameter("@DSCFeeAcctUID", DataLayer.UID2Field(agreement.DSCFeeAcctUID)));
            cmd.Parameters.Add(new SqlParameter("@HighRisk", agreement.HighRisk));
            cmd.Parameters.Add(new SqlParameter("@Source", agreement.Source));
            cmd.Parameters.Add(new SqlParameter("@Referral", agreement.Referral));
            cmd.Parameters.Add(new SqlParameter("@Descriptor", agreement.Descriptor));
            cmd.Parameters.Add(new SqlParameter("@AltDescriptor", agreement.AltDescriptor));
            //cmd.Parameters.Add(new SqlParameter("@FreeTerminal", agreement.FreeTerminal));

            //Business Info
            cmd.Parameters.Add(new SqlParameter("@BusinessLegalName", agreement.BusinessLegalName));
            cmd.Parameters.Add(new SqlParameter("@BusinessDBAName", agreement.BusinessDBAName));
            cmd.Parameters.Add(new SqlParameter("@BusinessAddress", agreement.BusinessAddress));
            cmd.Parameters.Add(new SqlParameter("@BusinessAddressLine2", agreement.BusinessAddressLine2));
            cmd.Parameters.Add(new SqlParameter("@BusinessCity", agreement.BusinessCity));
            cmd.Parameters.Add(new SqlParameter("@BusinessCounty", agreement.BusinessCounty));
            cmd.Parameters.Add(new SqlParameter("@BusinessCountry", agreement.BusinessCountry));
            string state = agreement.BusinessCountry.Trim().ToUpper().Equals("US") ? agreement.BusinessState.Contains("--") ? string.Empty : agreement.BusinessState : agreement.BusinessProvince;
            cmd.Parameters.Add(new SqlParameter("@BusinessState", state));
            cmd.Parameters.Add(new SqlParameter("@BusinessZip", agreement.BusinessZip));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingAddress", agreement.BusinessMailingAddress));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingAddressLine2", agreement.BusinessMailingAddressLine2));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingCity", agreement.BusinessMailingCity));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingCounty", agreement.BusinessMailingCounty));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingCountry", agreement.BusinessMailingCountry));
            string mailingstate = agreement.BusinessMailingCountry.Trim().ToUpper().Equals("US") ? agreement.BusinessMailingState.Contains("--") ? string.Empty : agreement.BusinessMailingState : agreement.BusinessMailingProvince;
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingState", mailingstate));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingZip", agreement.BusinessMailingZip));
            //cmd.Parameters.Add(new SqlParameter("@BusinessPhone", agreement.BusinessPhone));
            cmd.Parameters.Add(new SqlParameter("@BusinessDBAPhone", agreement.BusinessDBAPhone));
            cmd.Parameters.Add(new SqlParameter("@BusinessFax", agreement.BusinessFax));
            //cmd.Parameters.Add(new SqlParameter("@BusinessContact", agreement.BusinessContact));
            //if (!(agreement.BusinessContactTitle.Contains("Select")))
            //    cmd.Parameters.Add(new SqlParameter("@BusinessContactTitle", agreement.BusinessContactTitle));
            //else
            //    cmd.Parameters.Add(new SqlParameter("@BusinessContactTitle", string.Empty));
            //cmd.Parameters.Add(new SqlParameter("@BusinessEmailAddress", agreement.BusinessEmailAddress));
            cmd.Parameters.Add(new SqlParameter("@BusinessWebsite", agreement.BusinessWebsite));
            cmd.Parameters.Add(new SqlParameter("@BusinessTaxID", agreement.BusinessTaxID));
            cmd.Parameters.Add(new SqlParameter("@BusinessLicense", agreement.BusinessLicense));
            cmd.Parameters.Add(new SqlParameter("@BusinessStartDate", DataLayer.Date2Field(agreement.BusinessStartDate)));
            cmd.Parameters.Add(new SqlParameter("@ReasonChangesUID", DataLayer.UID2Field(agreement.ReasonChangesUID)));
            cmd.Parameters.Add(new SqlParameter("@SicCode", agreement.SicCode));
            cmd.Parameters.Add(new SqlParameter("@GatewayAllowCC", agreement.GatewayAllowCC));
            cmd.Parameters.Add(new SqlParameter("@GatewayAllowACH", agreement.GatewayAllowACH));
            //cmd.Parameters.Add(new SqlParameter("@BusinessStateFiled", agreement.BusinessStateFiled));
            //cmd.Parameters.Add(new SqlParameter("@TerminatedVMC", agreement.TerminatedVMC));
            //cmd.Parameters.Add(new SqlParameter("@TerminatedVMCDate", DataLayer.Date2Field(agreement.TerminatedVMCDate)));
            //cmd.Parameters.Add(new SqlParameter("@FiledBankruptcy", agreement.FiledBankruptcy));
            //cmd.Parameters.Add(new SqlParameter("@BankruptcyDate", DataLayer.Date2Field(agreement.BankruptcyDate)));
            //cmd.Parameters.Add(new SqlParameter("@CurrentlyAcceptVMC", agreement.CurrentlyAcceptVMC));
            //cmd.Parameters.Add(new SqlParameter("@ChangeOfOwnership", agreement.ChangeOfOwnership));
            //cmd.Parameters.Add(new SqlParameter("@Reprogram", agreement.Reprogram));
            //cmd.Parameters.Add(new SqlParameter("@UseThirdPartyToStoreCardData", agreement.UseThirdPartyToStoreCardData)); 
            //cmd.Parameters.Add(new SqlParameter("@IsDSC", agreement.IsDSC));
            //PXP-17195 start
            cmd.Parameters.Add(new SqlParameter("@PrimaryContactUID", DataLayer.UID2Field(agreement.PrimaryContactUID)));
            //PXP-17195 end
            //Additional Info
            cmd.Parameters.Add(new SqlParameter("@BusinessStructureUID", DataLayer.UID2Field(agreement.BusinessStructureUID)));
            //cmd.Parameters.Add(new SqlParameter("@LocationTypeUID", DataLayer.UID2Field(agreement.LocationTypeUID)));
            //cmd.Parameters.Add(new SqlParameter("@AreaZoneUID", DataLayer.UID2Field(agreement.AreaZoneUID)));
            //cmd.Parameters.Add(new SqlParameter("@SquareFootageUID", DataLayer.UID2Field(agreement.SquareFootageUID)));
            //cmd.Parameters.Add(new SqlParameter("@BusinessPremisesOwnershipUID", DataLayer.UID2Field(agreement.BusinessPremisesOwnershipUID)));


            //cmd.Parameters.Add(new SqlParameter("@LandlordName", agreement.LandlordName));
            //cmd.Parameters.Add(new SqlParameter("@LandlordTelephone", agreement.LandlordTelephone));
            cmd.Parameters.Add(new SqlParameter("@MerchantSells", agreement.MerchantSells));
            cmd.Parameters.Add(new SqlParameter("@ReturnPoliciesUID", DataLayer.UID2Field(agreement.ReturnPoliciesUID)));

            //cmd.Parameters.Add(new SqlParameter("@StoreFrontNameMatchesDBA", agreement.StoreFrontNameMatchesDBA));
            //cmd.Parameters.Add(new SqlParameter("@AcceptPaymentBeforeProductDelivery", agreement.AcceptPaymentBeforeProductDelivery));
            //cmd.Parameters.Add(new SqlParameter("@MerchandiseConsistentWithBusiness", agreement.MerchandiseConsistentWithBusiness));
            //cmd.Parameters.Add(new SqlParameter("@StoreFrontNameNoMatchExplanation", agreement.StoreFrontNameNoMatchExplanation));
            //cmd.Parameters.Add(new SqlParameter("@AcceptPaymentBeforeProductDeliveryExplanation", agreement.AcceptPaymentBeforeProductDeliveryExplanation));
            //cmd.Parameters.Add(new SqlParameter("@MerchandiseNotConsistentWithBusinessExplanation", agreement.MerchandiseNotConsistentWithBusinessExplanation));
            //cmd.Parameters.Add(new SqlParameter("@IsSeasonalBusiness", agreement.IsSeasonalBusiness));
            //cmd.Parameters.Add(new SqlParameter("@HasRefundPolicy", agreement.HasRefundPolicy));
            //cmd.Parameters.Add(new SqlParameter("@RefundPolicyUID", DataLayer.UID2Field(agreement.RefundPolicyUID)));
            //cmd.Parameters.Add(new SqlParameter("@RefundPeriodUID", DataLayer.UID2Field(agreement.RefundPeriodUID)));

            //cmd.Parameters.Add(new SqlParameter("@Is24HourBusiness", agreement.Is24HourBusiness));
            //cmd.Parameters.Add(new SqlParameter("@WorkdaysStartTime", DataLayer.Date2Field(agreement.WorkdaysStartTime)));
            //cmd.Parameters.Add(new SqlParameter("@WorkdaysEndTime", DataLayer.Date2Field(agreement.WorkdaysEndTime)));
            //cmd.Parameters.Add(new SqlParameter("@SaturdayStartTime", DataLayer.Date2Field(agreement.SaturdayStartTime)));
            //cmd.Parameters.Add(new SqlParameter("@SaturdayEndTime", DataLayer.Date2Field(agreement.SaturdayEndTime)));
            //cmd.Parameters.Add(new SqlParameter("@SundayStartTime", DataLayer.Date2Field(agreement.SundayStartTime)));
            //cmd.Parameters.Add(new SqlParameter("@SundayEndTime", DataLayer.Date2Field(agreement.SundayEndTime)));
            //cmd.Parameters.Add(new SqlParameter("@TimeZone", agreement.TimeZone));

            //cmd.Parameters.Add(new SqlParameter("@MotoTotalSalesB2BPercent", agreement.MotoTotalSalesB2BPercent));
            //cmd.Parameters.Add(new SqlParameter("@MotoTotalSalesB2CPercent", agreement.MotoTotalSalesB2CPercent));
            //cmd.Parameters.Add(new SqlParameter("@MotoBankcardSalesB2BPercent", agreement.MotoBankcardSalesB2BPercent));
            //cmd.Parameters.Add(new SqlParameter("@MotoBankcardSalesB2CPercent", agreement.MotoBankcardSalesB2CPercent));
            //cmd.Parameters.Add(new SqlParameter("@MotoTransDelivery0to7DaysPercent", agreement.MotoTransDelivery0to7DaysPercent));
            //cmd.Parameters.Add(new SqlParameter("@MotoTransDelivery8to14DaysPercent", agreement.MotoTransDelivery8to14DaysPercent));
            //cmd.Parameters.Add(new SqlParameter("@MotoTransDelivery15to30DaysPercent", agreement.MotoTransDelivery15to30DaysPercent));
            //cmd.Parameters.Add(new SqlParameter("@MotoTransDeliveryOver30DaysPercent", agreement.MotoTransDeliveryOver30DaysPercent));

            //cmd.Parameters.Add(new SqlParameter("@MotoVisaMCDepositPeriodUID", DataLayer.UID2Field(agreement.MotoVisaMCDepositPeriodUID)));
            //cmd.Parameters.Add(new SqlParameter("@MotoProductFulfillmentUID", DataLayer.UID2Field(agreement.MotoProductFulfillmentUID)));

            //cmd.Parameters.Add(new SqlParameter("@SettlementStandardCutoffTime", agreement.SettlementStandardCutoffTime));
            //cmd.Parameters.Add(new SqlParameter("@SettlementAlternativeCutoffTime", DataLayer.Date2Field(agreement.SettlementAlternativeCutoffTime)));
            //cmd.Parameters.Add(new SqlParameter("@SettlementAlternativeCutoff", agreement.SettlementAlternativeCutoff));
            //cmd.Parameters.Add(new SqlParameter("@SettlementStandardCutoff", agreement.SettlementStandardCutoff));
            //cmd.Parameters.Add(new SqlParameter("@InspectionDate", DataLayer.Date2Field(agreement.InspectionDate)));
            cmd.Parameters.Add(new SqlParameter("@AuthPlatformUID", DataLayer.UID2Field(agreement.AuthPlatformUID)));
            cmd.Parameters.Add(new SqlParameter("@SettlePlatformUID", DataLayer.UID2Field(agreement.SettlePlatformUID)));
            cmd.Parameters.Add(new SqlParameter("@AuthPlatformMid", agreement.AuthPlatformMid));
            cmd.Parameters.Add(new SqlParameter("@SettlePlatformMid", agreement.SettlePlatformMid));
            cmd.Parameters.Add(new SqlParameter("@TID", agreement.TID));

            //cmd.Parameters.Add(new SqlParameter("@SettlePlatformTermID", agreement.SettlePlatformTermID));

            //Equipment
            cmd.Parameters.Add(new SqlParameter("@ApplicationTypeUID", DataLayer.UID2Field(agreement.ApplicationTypeUID)));
            //cmd.Parameters.Add(new SqlParameter("@EquipmentProviderUID", DataLayer.UID2Field(agreement.EquipmentProviderUID)));
            //cmd.Parameters.Add(new SqlParameter("@TerminalLeaseTerm", agreement.TerminalLeaseTerm));
            //cmd.Parameters.Add(new SqlParameter("@TerminalTotalMonthlyLeaseCharge", agreement.TerminalTotalMonthlyLeaseCharge));
            //cmd.Parameters.Add(new SqlParameter("@TerminalAnnualTaxHandlingFee", agreement.TerminalAnnualTaxHandlingFee));
            //cmd.Parameters.Add(new SqlParameter("@TerminalManualImprinter", agreement.TerminalManualImprinter));
            //cmd.Parameters.Add(new SqlParameter("@ShippingMethodUID", DataLayer.UID2Field(agreement.ShippingMethodUID)));
            //cmd.Parameters.Add(new SqlParameter("@ShipToLocationUID", DataLayer.UID2Field(agreement.ShipToLocationUID)));
            //cmd.Parameters.Add(new SqlParameter("@RestaurantTips", agreement.RestaurantTips));
            //cmd.Parameters.Add(new SqlParameter("@RestaurantServer", agreement.RestaurantServer));
            //cmd.Parameters.Add(new SqlParameter("@RestaurantClerkID", agreement.RestaurantClerkID));
            //cmd.Parameters.Add(new SqlParameter("@PhoneCodeDialOut9", agreement.PhoneCodeDialOut9));
            //cmd.Parameters.Add(new SqlParameter("@PhoneCodeDialOutOther", agreement.PhoneCodeDialOutOther));

            //Other Services
            cmd.Parameters.Add(new SqlParameter("@CheckServicesMid", agreement.CheckServicesMid));
            cmd.Parameters.Add(new SqlParameter("@AmericanExpress", agreement.AmericanExpress));
            cmd.Parameters.Add(new SqlParameter("@DiscoverNovus", agreement.DiscoverNovus));
            cmd.Parameters.Add(new SqlParameter("@Diners", agreement.Diners));
            cmd.Parameters.Add(new SqlParameter("@MasterCard", agreement.MasterCard));
            cmd.Parameters.Add(new SqlParameter("@Visa", agreement.Visa));
            cmd.Parameters.Add(new SqlParameter("@VisaElectron", agreement.VisaElectron));
            cmd.Parameters.Add(new SqlParameter("@PinDebit", agreement.PinDebit));
            cmd.Parameters.Add(new SqlParameter("@Jcb", agreement.Jcb));
            cmd.Parameters.Add(new SqlParameter("@Voyager", agreement.Voyager));
            cmd.Parameters.Add(new SqlParameter("@WEX", agreement.WEX));
            cmd.Parameters.Add(new SqlParameter("@OtherService", agreement.OtherService));
            cmd.Parameters.Add(new SqlParameter("@EBTFoodStamps", agreement.EBTFoodStamps));
            cmd.Parameters.Add(new SqlParameter("@ACH", agreement.ACH));
            cmd.Parameters.Add(new SqlParameter("@AllowBlindCredits", agreement.AllowBlindCredits));

            cmd.Parameters.Add(new SqlParameter("@FuelManMID", agreement.FuelManMID));
            cmd.Parameters.Add(new SqlParameter("@GiftCardMID", agreement.GiftCardMID));

            //cmd.Parameters.Add(new SqlParameter("@StoredValuePrograms", agreement.StoredValuePrograms));
            //cmd.Parameters.Add(new SqlParameter("@AdditionalLocation", agreement.AdditionalLocation));
            //cmd.Parameters.Add(new SqlParameter("@AddTerminal", agreement.AddTerminal));
            //cmd.Parameters.Add(new SqlParameter("@VisaMasterCard", agreement.VisaMasterCard));
            //cmd.Parameters.Add(new SqlParameter("@AtmDebit", agreement.AtmDebit));
            //cmd.Parameters.Add(new SqlParameter("@Ebt", agreement.Ebt));
            //cmd.Parameters.Add(new SqlParameter("@MediFAX", agreement.MediFAX));
            //cmd.Parameters.Add(new SqlParameter("@Checks", agreement.Checks));
            //cmd.Parameters.Add(new SqlParameter("@NMCMerClub", agreement.NMCMerClub));
            //cmd.Parameters.Add(new SqlParameter("@Internet", agreement.Internet));
            //cmd.Parameters.Add(new SqlParameter("@GiftCards", agreement.GiftCards));
            //cmd.Parameters.Add(new SqlParameter("@PrePaidPhone", agreement.PrePaidPhone));
            //cmd.Parameters.Add(new SqlParameter("@ACH_EFT", agreement.ACH_EFT));
            //cmd.Parameters.Add(new SqlParameter("@Others", agreement.Others));
            //cmd.Parameters.Add(new SqlParameter("@EBTCashback", agreement.EBTCashback));
            //cmd.Parameters.Add(new SqlParameter("@NMCGateway", agreement.NMCGateway));
            //cmd.Parameters.Add(new SqlParameter("@Wireless", agreement.Wireless));

            //CREDIT / DEBIT AUTHORIZATION PROPERTIES
            cmd.Parameters.Add(new SqlParameter("@BankName", agreement.BankName));
            cmd.Parameters.Add(new SqlParameter("@RoutingNumber", agreement.RoutingNumber));
            cmd.Parameters.Add(new SqlParameter("@AccountNumber", agreement.AccountNumber));
            cmd.Parameters.Add(new SqlParameter("@AccountName", agreement.AccountName));

            //TRANSACTION INFORMATION
            cmd.Parameters.Add(new SqlParameter("@TinfoGrossYearlySalesVolume", agreement.TinfoGrossYearlySalesVolume));
            cmd.Parameters.Add(new SqlParameter("@TinfoAverageYearlyVMCVolume", agreement.TinfoAverageYearlyVMCVolume));
            cmd.Parameters.Add(new SqlParameter("@TinfoAverageMonthlyVMCVolume", agreement.TinfoAverageMonthlyVMCVolume));
            cmd.Parameters.Add(new SqlParameter("@TinfoAverageVMCTicket", agreement.TinfoAverageVMCTicket));
            cmd.Parameters.Add(new SqlParameter("@TinfoHighestTicketAmount", agreement.TinfoHighestTicketAmount));
            cmd.Parameters.Add(new SqlParameter("@TinfoSesonalHighestVolume", agreement.TinfoSesonalHighestVolume));
            cmd.Parameters.Add(new SqlParameter("@TinfoStoreFrontSwipedPercent", agreement.TinfoStoreFrontSwipedPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoInterntPercent", agreement.TinfoInterntPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoMailOrderPercent", agreement.TinfoMailOrderPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoTelephoneOrderPercent", agreement.TinfoTelephoneOrderPercent));
            //Niranjan :PXP-4989 Zeus: Add fields in 'Transaction Information' section on Fees Page.
            cmd.Parameters.Add(new SqlParameter("@TinfoOffPremisePercent", agreement.TinfoOffPremisePercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoTradeShowPercent", agreement.TinfoTradeShowPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoOtherPercent", agreement.TinfoOtherPercent));
            cmd.Parameters.Add(new SqlParameter("@Specify", agreement.Specify));
            cmd.Parameters.Add(new SqlParameter("@TinfoElectronicDataCaptureSwipedPercent", agreement.TinfoElectronicDataCaptureSwipedPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoManualEntryWithImprintPercent", agreement.TinfoManualEntryWithImprintPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoManualEntryNoCardNoImprintPercent", agreement.TinfoManualEntryNoCardNoImprintPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoVoiceAuthPercent", agreement.TinfoVoiceAuthPercent));
            cmd.Parameters.Add(new SqlParameter("@AMEXDiscountRate", agreement.AMEXDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@JCBDiscountRate", agreement.JCBDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@DiscoverDiscountRate", agreement.DiscoverDiscountRate));
            //cmd.Parameters.Add(new SqlParameter("@GridInfoVisaCreditMpgID", agreement.GridInfoVisaCreditMpgID));
            //cmd.Parameters.Add(new SqlParameter("@GridInfoMCCreditMpgID", agreement.GridInfoMCCreditMpgID));
            //cmd.Parameters.Add(new SqlParameter("@GridInfoDebitMpgID", agreement.GridInfoDebitMpgID));
            //cmd.Parameters.Add(new SqlParameter("@GridInfoMCDebitMpgID", agreement.GridInfoMCDebitMpgID));
            //cmd.Parameters.Add(new SqlParameter("@GridInfoVisaTieredGridID", agreement.GridInfoVisaTieredGridID));
            //cmd.Parameters.Add(new SqlParameter("@GridInfoMCTieredGrid", agreement.GridInfoMCTieredGrid));
            //cmd.Parameters.Add(new SqlParameter("@GridInfoAuthGridID", agreement.GridInfoAuthGridID));
            //cmd.Parameters.Add(new SqlParameter("@GridInfoDefinedGridID", agreement.GridInfoDefinedGridID));         
            //cmd.Parameters.Add(new SqlParameter("@AMEXAcceptanceSignature", agreement.AMEXAcceptanceSignature));
            //cmd.Parameters.Add(new SqlParameter("@AMEXAcceptanceName", agreement.AMEXAcceptanceName));            
            //cmd.Parameters.Add(new SqlParameter("@JCBAcceptanceSignature", agreement.JCBAcceptanceSignature));            
            //cmd.Parameters.Add(new SqlParameter("@AcceptVisaCreditTransOnly", agreement.AcceptVisaCreditTransOnly));
            //cmd.Parameters.Add(new SqlParameter("@AcceptVisaNonPinDebitTransOnly", agreement.AcceptVisaNonPinDebitTransOnly));
            //cmd.Parameters.Add(new SqlParameter("@AcceptMCCreditTransOnly", agreement.AcceptMCCreditTransOnly));
            //cmd.Parameters.Add(new SqlParameter("@AcceptMCNonPinDebitTransONLY", agreement.AcceptMCNonPinDebitTransONLY));

            //SCHEDULE OF CHARGES / FEES
            cmd.Parameters.Add(new SqlParameter("@IEFSMid", agreement.IEFSMid));
            cmd.Parameters.Add(new SqlParameter("@VisaDiscountPercent", agreement.VisaDiscountPercent));
            cmd.Parameters.Add(new SqlParameter("@VisaTransFee", agreement.VisaTransFee));
            cmd.Parameters.Add(new SqlParameter("@MCDiscountPercent", agreement.MCDiscountPercent));
            cmd.Parameters.Add(new SqlParameter("@MCTransFee", agreement.MCTransFee));
            cmd.Parameters.Add(new SqlParameter("@AMEXMid", agreement.AMEXMid));
            cmd.Parameters.Add(new SqlParameter("@AMEXTransFee", agreement.AMEXTransFee));
            cmd.Parameters.Add(new SqlParameter("@DiscoverMid", agreement.DiscoverMid));
            cmd.Parameters.Add(new SqlParameter("@DiscoverTransFee", agreement.DiscoverTransFee));
            cmd.Parameters.Add(new SqlParameter("@JCBMid", agreement.JCBMid));
            cmd.Parameters.Add(new SqlParameter("@JCBTransFee", agreement.JCBTransFee));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeName1", agreement.OtherFeeName1));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeAmount1", agreement.OtherFeeAmount1));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeName2", agreement.OtherFeeName2));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeAmount2", agreement.OtherFeeAmount2));
            cmd.Parameters.Add(new SqlParameter("@MidQualifyingRatePercent", agreement.MidQualifyingRatePercent));
            cmd.Parameters.Add(new SqlParameter("@NonQualifyingRatePercent", agreement.NonQualifyingRatePercent));
            cmd.Parameters.Add(new SqlParameter("@EBTFCSMid", agreement.EBTFCSMid));
            cmd.Parameters.Add(new SqlParameter("@EBTCashBackMax", agreement.EBTCashBackMax));
            cmd.Parameters.Add(new SqlParameter("@EBTTransFee", agreement.EBTTransFee));
            cmd.Parameters.Add(new SqlParameter("@PetroleumVoyagerMid", agreement.PetroleumVoyagerMid));
            cmd.Parameters.Add(new SqlParameter("@PetroleumWEXMid", agreement.PetroleumWEXMid));
            //cmd.Parameters.Add(new SqlParameter("@PetroleumPayAtPump", agreement.PetroleumPayAtPump));
            //cmd.Parameters.Add(new SqlParameter("@PetroleumAutoGas", agreement.PetroleumAutoGas));
            //cmd.Parameters.Add(new SqlParameter("@PetroleumGasBoy", agreement.PetroleumGasBoy));
            //cmd.Parameters.Add(new SqlParameter("@PetroleumGilbarco", agreement.PetroleumGilbarco));
            //cmd.Parameters.Add(new SqlParameter("@PetroleumOther", agreement.PetroleumOther));
            //cmd.Parameters.Add(new SqlParameter("@PetroleumVerifoneRuby", agreement.PetroleumVerifoneRuby));           
            //PXP-6183 abarua
            //cmd.Parameters.Add(new SqlParameter("@PetroleumVoyagerTransFee", agreement.PetroleumVoyagerTransFee));
            cmd.Parameters.Add(new SqlParameter("@PetroleumWEXTransFee", agreement.PetroleumWEXTransFee));

            cmd.Parameters.Add(new SqlParameter("@DebitTransFee", agreement.DebitTransFee));
            cmd.Parameters.Add(new SqlParameter("@DebitAccessFee", agreement.DebitAccessFee));
            cmd.Parameters.Add(new SqlParameter("@DebitMonthlyFee", agreement.DebitMonthlyFee));
            cmd.Parameters.Add(new SqlParameter("@DebitCashBackMax", agreement.DebitCashBackMax));
            cmd.Parameters.Add(new SqlParameter("@ErrVisaDiscountRate", agreement.ErrVisaDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@ErrVisaNonQualRate", agreement.ErrVisaNonQualRate));
            cmd.Parameters.Add(new SqlParameter("@ErrMCDiscountRate", agreement.ErrMCDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@ErrMCNonQualRate", agreement.ErrMCNonQualRate));
            cmd.Parameters.Add(new SqlParameter("@ChargeBackFee", agreement.ChargeBackFee));
            cmd.Parameters.Add(new SqlParameter("@ACHBatchFee", agreement.ACHBatchFee));
            cmd.Parameters.Add(new SqlParameter("@AvsVoiceAuthFee", agreement.AvsVoiceAuthFee));
            cmd.Parameters.Add(new SqlParameter("@AvsFee", agreement.AvsFee));
            cmd.Parameters.Add(new SqlParameter("@StatementFee", agreement.StatementFee));
            cmd.Parameters.Add(new SqlParameter("@RetrievalRequestFee", agreement.RetrievalRequestFee));
            cmd.Parameters.Add(new SqlParameter("@MerchantClub", agreement.MerchantClub));
            cmd.Parameters.Add(new SqlParameter("@MonthlyMinimumFee", agreement.MonthlyMinimumFee));
            cmd.Parameters.Add(new SqlParameter("@WirelessPerTrans", agreement.WirelessPerTrans));
            cmd.Parameters.Add(new SqlParameter("@WirelessServiceFee", agreement.WirelessServiceFee));
            cmd.Parameters.Add(new SqlParameter("@ApplicationFee", agreement.ApplicationFee));
            cmd.Parameters.Add(new SqlParameter("@AnnualFee", agreement.AnnualFee));
            cmd.Parameters.Add(new SqlParameter("@VoiceAuthFee", agreement.VoiceAuthFee));
            cmd.Parameters.Add(new SqlParameter("@ReturnItemFee", agreement.ReturnItemFee));
            cmd.Parameters.Add(new SqlParameter("@ReservePercent", agreement.ReservePercent));
            cmd.Parameters.Add(new SqlParameter("PCIFee", agreement.PCIFee));
            cmd.Parameters.Add(new SqlParameter("InterchangePlus", agreement.InterchangePlus));
            cmd.Parameters.Add(new SqlParameter("InterchangePerItem", agreement.InterchangePerItem));
            cmd.Parameters.Add(new SqlParameter("CheckCardDiscountRate", agreement.CheckCardDiscountRate));
            cmd.Parameters.Add(new SqlParameter("CheckCardTransFee", agreement.CheckCardTransFee));
            cmd.Parameters.Add(new SqlParameter("GatewayMonthlyFee", agreement.GatewayMonthlyFee));
            cmd.Parameters.Add(new SqlParameter("GatewayTransFee", agreement.GatewayTransFee));
            cmd.Parameters.Add(new SqlParameter("GatewaySetupFee", agreement.GatewaySetupFee));
            cmd.Parameters.Add(new SqlParameter("@HighRiskMonitoringFee", agreement.HighRiskMonitoringFee));//PXP-18232
            cmd.Parameters.Add(new SqlParameter("PrivateLabelUID", DataLayer.UID2Field(agreement.PrivateLabelUID)));
            cmd.Parameters.Add(new SqlParameter("GatewayModeUID", DataLayer.UID2Field(agreement.GatewayModeUID)));
            cmd.Parameters.Add(new SqlParameter("@NamePhoneVerification", agreement.NamePhoneVerification));
            cmd.Parameters.Add(new SqlParameter("@NameAddressTINVerification", agreement.NameAddressTINVerification));
            cmd.Parameters.Add(new SqlParameter("@AddressSSNVerification", agreement.AddressSSNVerification));
            cmd.Parameters.Add(new SqlParameter("@BVIVerifcation", agreement.BVIVerifcation));
            cmd.Parameters.Add(new SqlParameter("@InstantIDRiskCode", agreement.InstantIDRiskCode));
            cmd.Parameters.Add(new SqlParameter("@NegativeConsumer", agreement.NegativeConsumer));
            cmd.Parameters.Add(new SqlParameter("@DandB", agreement.DandB));
            cmd.Parameters.Add(new SqlParameter("@DelaysApproved", agreement.DelaysApproved));
            cmd.Parameters.Add(new SqlParameter("@PCILevel", agreement.PCILevel));
            cmd.Parameters.Add(new SqlParameter("@MonthendApproved", agreement.MonthendApproved));
            cmd.Parameters.Add(new SqlParameter("@HostPassword", agreement.HostPassword));
            cmd.Parameters.Add(new SqlParameter("@HostUserName", agreement.HostUserName));
            cmd.Parameters.Add(new SqlParameter("@GatewayAllowC21", agreement.GatewayAllowC21));
            cmd.Parameters.Add(new SqlParameter("@ETFAssessed", agreement.ETFAssessed));
            cmd.Parameters.Add(new SqlParameter("@PlacedOnMATCH", agreement.PlacedOnMATCH));
            cmd.Parameters.Add(new SqlParameter("@Notes", agreement.Notes));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", agreement.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@ReasonForDecline", agreement.ReasonForDecline));
            cmd.Parameters.Add(new SqlParameter("@MultiAccLink", agreement.MultiAccLink));
            cmd.Parameters.Add(new SqlParameter("@AdvPymtAgreement", agreement.AdvPymtAgreement));
            cmd.Parameters.Add(new SqlParameter("@UWMultOverride", agreement.UWMultOverride));
            cmd.Parameters.Add(new SqlParameter("@CrossCorpGty", agreement.CrossCorpGty));
            // cmd.Parameters.Add(new SqlParameter("@DiscountMethod", DataLayer.UID2Field(agreement.DiscountMethod)));
            cmd.Parameters.Add(new SqlParameter("@ETCTypeUID", DataLayer.UID2Field(agreement.ETCTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantTag", agreement.MerchantTag));

            cmd.Parameters.Add(new SqlParameter("@TrainingBy", agreement.TrainingBy));
            cmd.Parameters.Add(new SqlParameter("@TrainingDate", DataLayer.Date2Field(agreement.TrainingDate)));
            cmd.Parameters.Add(new SqlParameter("@NoEquipment", DataLayer.Bool2Field(agreement.NoEquipment)));
            cmd.Parameters.Add(new SqlParameter("@NotificationEmails", agreement.NotificationEmails));
            cmd.Parameters.Add(new SqlParameter("@UWNotes", agreement.UWNotes));
            cmd.Parameters.Add(new SqlParameter("@MonthlyProfit", DataLayer.Decimal2Field(agreement.MonthlyProfit)));
            cmd.Parameters.Add(new SqlParameter("@LeadsID", DataLayer.Int2Field(agreement.LeadsID)));
            cmd.Parameters.Add(new SqlParameter("@UpfrontReserve", DataLayer.Decimal2Field(agreement.UpfrontReserve)));
            cmd.Parameters.Add(new SqlParameter("@ActivationCode", agreement.ActivationCode));
            cmd.Parameters.Add(new SqlParameter("@AmexOP", DataLayer.Field2Bool(agreement.AmexOP)));
            cmd.Parameters.Add(new SqlParameter("@AmexOB", DataLayer.Field2Bool(agreement.AmexOB)));
            cmd.Parameters.Add(new SqlParameter("@AmexOBID", agreement.AmexOBID));

            // cmd.Parameters.Add(new SqlParameter("@AmexOnePoint", agreement.AmexOnePoint));

            cmd.Parameters.Add(new SqlParameter("@VRUARUFee", agreement.VRUARUFee));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeName3", agreement.OtherFeeName3));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeAmount3", agreement.OtherFeeAmount3));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeName4", agreement.OtherFeeName4));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeAmount4", agreement.OtherFeeAmount4));
            cmd.Parameters.Add(new SqlParameter("@PricingTypeID", CommonUtility.Util.if_i(agreement.PricingTypeID, -1)));

            cmd.Parameters.Add(new SqlParameter("@CustomerServicePhone", agreement.CustomerServicePhone));
            cmd.Parameters.Add(new SqlParameter("@CustomerServicePhoneCallingCode", agreement.CustomerServicePhoneCallingCode));
            cmd.Parameters.Add(new SqlParameter("@CustomerServiceEmail", agreement.CustomerServiceEmail));

            cmd.Parameters.Add(new SqlParameter("@AUTransFee", agreement.AUTransFee));
            cmd.Parameters.Add(new SqlParameter("@AUTransFeePercent", agreement.AUTransFeePercent));
            cmd.Parameters.Add(new SqlParameter("@AUSetupFee", agreement.AUSetupFee));
            cmd.Parameters.Add(new SqlParameter("@AUMonthlyFee", agreement.AUMonthlyFee));

            cmd.Parameters.AddWithValue("@Currency", agreement.Currency);
            cmd.Parameters.AddWithValue("@BankCurrency", agreement.BankCurrency);
            cmd.Parameters.AddWithValue("@MerchantBrandID", agreement.Brand.GetHashCode());
            cmd.Parameters.Add(new SqlParameter("@OfficeID", (int)agreement.Office));
            cmd.Parameters.Add(new SqlParameter("@Gatewayonly", agreement.Gatewayonly));
            cmd.Parameters.AddWithValue("@LegalEntityID", agreement.LegalEntityID);
            cmd.Parameters.AddWithValue("@SpecialRequest", agreement.SpecialRequest);
            cmd.Parameters.Add(new SqlParameter("@IsIncollection", agreement.IsInCollection));
            cmd.Parameters.Add(new SqlParameter("@IsRolloverAccount", agreement.IsRolloverAccount));
            //DM-5125
            cmd.Parameters.Add(new SqlParameter("@IsDMAllocation", agreement.IsDMAllocation));

            //Added Business DBA and customer service phone country code and extentions
            cmd.Parameters.Add(new SqlParameter("@BusinessDBAPhoneCountryCode", agreement.BusinessDBAPhoneCountryCode));
            cmd.Parameters.Add(new SqlParameter("@BusinessDBAPhoneExt", agreement.BusinessDBAPhoneExt));
            cmd.Parameters.Add(new SqlParameter("@CustomerServicePhoneExt", agreement.CustomerServicePhoneExt));

            //Added Business fax country code and extentions
            cmd.Parameters.Add(new SqlParameter("@BusinessFaxCountryCode", agreement.BusinessFaxCountryCode));
            cmd.Parameters.Add(new SqlParameter("@BusinessFaxExt", agreement.BusinessFaxExt));
            //PXP-6182 start
            cmd.Parameters.Add(new SqlParameter("@WFReturnPoliciesUID", DataLayer.UID2Field(agreement.WFReturnPoliciesUID)));
            cmd.Parameters.Add(new SqlParameter("@ReturnCancelPolicy", agreement.ReturnCancelPolicy));
            cmd.Parameters.Add(new SqlParameter("@RefundPolicyAwareness", agreement.RefundPolicyAwareness));
            cmd.Parameters.Add(new SqlParameter("@RefundPolicyAwarenessReason", agreement.RefundPolicyAwarenessReason));
            cmd.Parameters.Add(new SqlParameter("@Delivery07", agreement.Delivery07));
            cmd.Parameters.Add(new SqlParameter("@Delivery08", agreement.Delivery08));
            cmd.Parameters.Add(new SqlParameter("@Delivery15", agreement.Delivery15));
            cmd.Parameters.Add(new SqlParameter("@Delivery30", agreement.Delivery30));
            cmd.Parameters.Add(new SqlParameter("@GeographicAreas", agreement.GeographicAreas));
            cmd.Parameters.Add(new SqlParameter("@Deposit_FutureServices", agreement.Deposit_FutureServices));
            cmd.Parameters.Add(new SqlParameter("@Cash_Carry", agreement.Cash_Carry));
            //PXP-6182 end

            //Added by Chandra: For PXP-7447 [Add Nutra merchant checkbox on profile page]
            cmd.Parameters.Add(new SqlParameter("@IsNutraMerchant", agreement.IsNutraMerchant));

            //PXP-8253:START: Added by Ali Khan [Add New Vertical checkbox on profile page]
            cmd.Parameters.Add(new SqlParameter("@IsNewVertical", agreement.IsNewVertical));
            //PXP-8253:END: Added by Ali Khan [Add New Vertical checkbox on profile page]

            //Start Code added for PXP-11701
            cmd.Parameters.Add(new SqlParameter("@BillingMethodUID", agreement.BillingMethodUID));
            cmd.Parameters.Add(new SqlParameter("@SuppressProcessingStatements", agreement.SuppressProcessingStatements));
            cmd.Parameters.Add(new SqlParameter("@ChargebackExcessiveFeeWaived", agreement.ChargebackExcessiveFeeWaived));
            cmd.Parameters.Add(new SqlParameter("@WaiveOtherItemFee", agreement.WaiveOtherItemFee));
            //end Code added for PXP-11701
            //code changes done by koshlendra for PXP-12932 and PXP-12935 start
            cmd.Parameters.Add(new SqlParameter("@VisaSicCode", agreement.VisaSicCode));
            //code changes done by koshlendra for PXP-12932 and PXP-12935 end
            //start code for PXP-13345
            cmd.Parameters.Add(new SqlParameter("@AccountClosureRisk", agreement.AccountClosureRisk));
            //end code for PXP-13345

            //Start Code added for PXP-15331
            cmd.Parameters.Add(new SqlParameter("@IsWithAgency", agreement.IsWithAgency));
            //End code added for PXP-15331

            //DM-2957 ini
            cmd.Parameters.Add(new SqlParameter("@RDRTransFee", agreement.RDRTransFee));
            cmd.Parameters.Add(new SqlParameter("@RDRMonthlyFee", agreement.RDRMonthlyFee));
            cmd.Parameters.Add(new SqlParameter("@RDRSetupFee", agreement.RDRSetupFee));
            cmd.Parameters.Add(new SqlParameter("@RDRHandlingFee", agreement.RDRHandlingFee));
            cmd.Parameters.Add(new SqlParameter("@RDRTransWaived", agreement.RDRTransWaived));
            cmd.Parameters.Add(new SqlParameter("@RDRMonthlyWaived", agreement.RDRMonthlyWaived));
            cmd.Parameters.Add(new SqlParameter("@RDRSetupWaived", agreement.RDRSetupWaived));
            cmd.Parameters.Add(new SqlParameter("@RDRHandlingWaived", agreement.RDRHandlingWaived));
            //DM-2957 end

            //DM-5745 --raul vazquez
            cmd.Parameters.Add(new SqlParameter("@RiskDivertStatus", agreement.RiskDivertStatus));
            cmd.Parameters.Add(new SqlParameter("@AssociationNumber", agreement.AssociationNumber));
            cmd.Parameters.Add(new SqlParameter("@DualPricing", agreement.DualPricing));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                agreement.MerchantAppUID = cmd.Parameters["@UID"].Value.ToString();
            else
                agreement.MerchantAppUID = "-1";
        }

        public int InsertTradeReference(TradeReference trade)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTradeReference";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", trade.MerchantAppsUID));
            cmd.Parameters.Add(new SqlParameter("@VendorName", trade.VendorName));
            cmd.Parameters.Add(new SqlParameter("@AccountNumber", trade.AccountNumber));
            cmd.Parameters.Add(new SqlParameter("@ContactName", trade.ContactName));
            cmd.Parameters.Add(new SqlParameter("@PhoneNumber", trade.PhoneNumber));
            cmd.Parameters.Add(new SqlParameter("@Position", trade.Position));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", trade.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@Address", trade.Address));

            //Added for phone Country Code and Extention 
            cmd.Parameters.Add(new SqlParameter("@PhoneNumberCountryCode", trade.PhoneNumberCountryCode));
            cmd.Parameters.Add(new SqlParameter("@PhoneNumberExt", trade.PhoneNumberExt));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int UpdateTradeReference(TradeReference trade)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateTradeReference";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", trade.TradeReferenceID));
            cmd.Parameters.Add(new SqlParameter("@VendorName", trade.VendorName));
            cmd.Parameters.Add(new SqlParameter("@AccountNumber", trade.AccountNumber));
            cmd.Parameters.Add(new SqlParameter("@ContactName", trade.ContactName));
            cmd.Parameters.Add(new SqlParameter("@PhoneNumber", trade.PhoneNumber));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", trade.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@Address", trade.Address));

            //Added for phone Country Code and Extention 
            cmd.Parameters.Add(new SqlParameter("@PhoneNumberCountryCode", trade.PhoneNumberCountryCode));
            cmd.Parameters.Add(new SqlParameter("@PhoneNumberExt", trade.PhoneNumberExt));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int UpdateMerchantAppAdvertisingMethod(string MerchantAppUID, string AdvertisingMethodUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAppAdvertisingMethod";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@AdvertisingMethodUID", AdvertisingMethodUID));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int InsertMerchantAppAdvertisingMethod(string MerchantAppUID, string AdvertisingMethodUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantAppAdvertisingMethod";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@AdvertisingMethodUID", AdvertisingMethodUID));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int UpdateMerchantAppStatus(string MerchantAppUID, string StatusUID, string UserUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAppStatus";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", StatusUID));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int UpdateMerchantAppAchID(int MerchantID, int AchID, string UserUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAppAchID";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@AchID", AchID));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int UpdateMerchantsAppSeasonalBusinessMonth(string MerchantAppUID, string SeasonalBusinessMonthUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAppSeasonalBusinessMonth";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@SeasonalBusinessMonthUID", SeasonalBusinessMonthUID));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int InsertMerchantsAppSeasonalBusinessMonth(string MerchantAppUID, string SeasonalBusinessMonthUID, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantAppSeasonalBusinessMonth";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@SeasonalBusinessMonthUID", SeasonalBusinessMonthUID));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int InsertEquipment(PendingTerminal equip)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertPendingTerminals";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", equip.MerchantAppsUID));
            cmd.Parameters.Add(new SqlParameter("@Position", equip.Position));
            cmd.Parameters.Add(new SqlParameter("@Type", equip.Type));
            cmd.Parameters.Add(new SqlParameter("@Quantity", equip.Quantity));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", equip.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int UpdateEquipment(PendingTerminal equip)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdatePendingTerminals";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", equip.UID));
            cmd.Parameters.Add(new SqlParameter("@Type", equip.Type));
            cmd.Parameters.Add(new SqlParameter("@Quantity", equip.Quantity));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", equip.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int InsertOwner(Owner owner)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertOwner";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", owner.MerchantAppsUID));

            cmd.Parameters.Add(new SqlParameter("@OwnershipType", owner.OwnershipType));
            cmd.Parameters.Add(new SqlParameter("@ChangeOfOwnership", owner.ChangeOfOwnership));
            cmd.Parameters.Add(new SqlParameter("@FullName", owner.FullName));
            cmd.Parameters.Add(new SqlParameter("@LastName", owner.LastName));
            cmd.Parameters.Add(new SqlParameter("@Suffix", (owner.Suffix.Contains("Select")) ? string.Empty : owner.Suffix));
            cmd.Parameters.Add(new SqlParameter("@Prefix", (owner.Prefix.Contains("Select")) ? string.Empty : owner.Prefix));
            cmd.Parameters.Add(new SqlParameter("@FirstName", owner.FirstName));
            cmd.Parameters.Add(new SqlParameter("@MiddleName", owner.MiddleName));
            cmd.Parameters.Add(new SqlParameter("@SSN", (owner.SSN.Contains("Label")) ? "- -" : owner.SSN));
            cmd.Parameters.Add(new SqlParameter("@DOB", DataLayer.Date2Field(owner.DOB)));
            cmd.Parameters.Add(new SqlParameter("@Title", (owner.Title.Contains("Select")) ? string.Empty : owner.Title));
            cmd.Parameters.Add(new SqlParameter("@PercentOwnership", owner.PercentOwnership));
            cmd.Parameters.Add(new SqlParameter("@DriversLicense", owner.DriversLicense));
            cmd.Parameters.Add(new SqlParameter("@DriversLicenseState", (owner.DriversLicenseState.Contains("Select")) ? string.Empty : owner.DriversLicenseState));
            cmd.Parameters.Add(new SqlParameter("@DriversLicenseExp", DataLayer.Date2Field(owner.DriversLicenseExp)));
            cmd.Parameters.Add(new SqlParameter("@OwnProperty", owner.OwnProperty));
            cmd.Parameters.Add(new SqlParameter("@RentProperty", owner.RentProperty));
            cmd.Parameters.Add(new SqlParameter("@HowLongYrs", owner.HowLongYrs));
            cmd.Parameters.Add(new SqlParameter("@HowLongMths", owner.HowLongMths));
            cmd.Parameters.Add(new SqlParameter("@Address1", owner.Address1));
            cmd.Parameters.Add(new SqlParameter("@Address2", owner.Address2));
            cmd.Parameters.Add(new SqlParameter("@City", owner.City));
            cmd.Parameters.Add(new SqlParameter("@County", owner.County));
            cmd.Parameters.Add(new SqlParameter("@Country", owner.Country));
            cmd.Parameters.Add(new SqlParameter("@State", (owner.State.Contains("Select")) ? string.Empty : owner.State));
            cmd.Parameters.Add(new SqlParameter("@Zip", owner.Zip));
            cmd.Parameters.Add(new SqlParameter("@HomePhone", owner.HomePhone));
            cmd.Parameters.Add(new SqlParameter("@BusPhone", owner.BusPhone));
            cmd.Parameters.Add(new SqlParameter("@BusPhoneExt", owner.BusPhoneExt));
            cmd.Parameters.Add(new SqlParameter("@CellPhone", owner.CellPhone));
            cmd.Parameters.Add(new SqlParameter("@Fax", owner.Fax));
            cmd.Parameters.Add(new SqlParameter("@Email", owner.Email));
            cmd.Parameters.Add(new SqlParameter("@Position", owner.Position));
            cmd.Parameters.Add(new SqlParameter("@NameAddressSSNSummary", owner.NameAddressSSNSummary));
            cmd.Parameters.Add(new SqlParameter("@NameAddressPhoneSummary", owner.NameAddressPhoneSummary));
            cmd.Parameters.Add(new SqlParameter("@MATCH", owner.MATCH));
            cmd.Parameters.Add(new SqlParameter("@CreditScore", owner.CreditScore));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", owner.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@NoofTrades", owner.NoofTrades));
            cmd.Parameters.Add(new SqlParameter("@OldestTrade", DataLayer.Date2Field(owner.OldestTrade)));
            cmd.Parameters.Add(new SqlParameter("@TradeStatus", owner.TradeStatus));
            cmd.Parameters.Add(new SqlParameter("@CreditDate", DataLayer.Date2Field(owner.CreditDate)));
            cmd.Parameters.Add(new SqlParameter("@Inquiry", owner.Inquiry));
            cmd.Parameters.Add(new SqlParameter("@PassportNumber", owner.PassportNumber));
            cmd.Parameters.Add(new SqlParameter("@IDCardNumber", owner.IDCardNumber));
            cmd.Parameters.Add(new SqlParameter("@IDNationality", owner.IDNationality));
            //cmd.Parameters.Add(new SqlParameter("@TNoofTrades", owner.TNoofTrades));
            //cmd.Parameters.Add(new SqlParameter("@TOldestTrade", DataLayer.Date2Field(owner.TOldestTrade)));
            //cmd.Parameters.Add(new SqlParameter("@TTradeStatus", owner.TTradeStatus));
            //cmd.Parameters.Add(new SqlParameter("@TCreditDate", DataLayer.Date2Field(owner.TCreditDate)));
            //cmd.Parameters.Add(new SqlParameter("@TCreditScore", owner.TCreditScore));           

            //Added for phone Country Code and Extention
            cmd.Parameters.Add(new SqlParameter("@HomePhoneCountryCode", owner.HomePhoneCountryCode));
            cmd.Parameters.Add(new SqlParameter("@HomePhoneExt", owner.HomePhoneExt));

            //PXP-2891 Additional fields. Rohit Thakur
            cmd.Parameters.Add(new SqlParameter("@BeneficialOwner", owner.BeneficialOwner));
            cmd.Parameters.Add(new SqlParameter("@AuthorizedSignature", owner.AuthorizedSignature));

            //code added by koshlendra for PXP-4979 start
            cmd.Parameters.Add(new SqlParameter("@CBRWaived", owner.CBRWaived));
            //code added by koshlendra for PXP-4979 end
            cmd.Parameters.Add(new SqlParameter("@TaxID", owner.TaxID));
            cmd.Parameters.Add(new SqlParameter("@OwnerCategoryID", owner.OwnerCatagoryID));
            cmd.Parameters.Add(new SqlParameter("@PersonalGuarantor", owner.PersonalGuarantor));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
                owner.OwnerID = cmd.Parameters["@UID"].Value.ToString();
            else
                owner.OwnerID = "-1";

            return intRows;
        }

        public int UpdateOwner(Owner owner)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateOwner";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", owner.OwnerID));
            cmd.Parameters.Add(new SqlParameter("@OwnershipType", owner.OwnershipType));
            cmd.Parameters.Add(new SqlParameter("@ChangeOfOwnership", owner.ChangeOfOwnership));
            cmd.Parameters.Add(new SqlParameter("@FullName", owner.FullName));
            cmd.Parameters.Add(new SqlParameter("@LastName", owner.LastName));
            cmd.Parameters.Add(new SqlParameter("@Suffix", (owner.Suffix.Contains("Select")) ? string.Empty : owner.Suffix));
            cmd.Parameters.Add(new SqlParameter("@Prefix", (owner.Prefix.Contains("Select")) ? string.Empty : owner.Prefix));
            cmd.Parameters.Add(new SqlParameter("@FirstName", owner.FirstName));
            cmd.Parameters.Add(new SqlParameter("@MiddleName", owner.MiddleName));
            cmd.Parameters.Add(new SqlParameter("@SSN", (owner.SSN.Contains("Label")) ? "- -" : owner.SSN));
            cmd.Parameters.Add(new SqlParameter("@DOB", DataLayer.Date2Field(owner.DOB)));
            cmd.Parameters.Add(new SqlParameter("@Title", (owner.Title.Contains("Select")) ? string.Empty : owner.Title));
            cmd.Parameters.Add(new SqlParameter("@PercentOwnership", owner.PercentOwnership));
            cmd.Parameters.Add(new SqlParameter("@DriversLicense", owner.DriversLicense));
            cmd.Parameters.Add(new SqlParameter("@DriversLicenseState", (owner.DriversLicenseState.Contains("Select")) ? string.Empty : owner.DriversLicenseState));
            cmd.Parameters.Add(new SqlParameter("@DriversLicenseExp", DataLayer.Date2Field(owner.DriversLicenseExp)));
            cmd.Parameters.Add(new SqlParameter("@OwnProperty", owner.OwnProperty));
            cmd.Parameters.Add(new SqlParameter("@RentProperty", owner.RentProperty));
            cmd.Parameters.Add(new SqlParameter("@HowLongYrs", owner.HowLongYrs));
            cmd.Parameters.Add(new SqlParameter("@HowLongMths", owner.HowLongMths));
            cmd.Parameters.Add(new SqlParameter("@Address1", owner.Address1));
            cmd.Parameters.Add(new SqlParameter("@Address2", owner.Address2));
            cmd.Parameters.Add(new SqlParameter("@City", owner.City));
            cmd.Parameters.Add(new SqlParameter("@County", owner.County));
            cmd.Parameters.Add(new SqlParameter("@Country", owner.Country));
            cmd.Parameters.Add(new SqlParameter("@State", (owner.State.Contains("Select")) ? string.Empty : owner.State));
            cmd.Parameters.Add(new SqlParameter("@Zip", owner.Zip));
            cmd.Parameters.Add(new SqlParameter("@HomePhone", owner.HomePhone));
            cmd.Parameters.Add(new SqlParameter("@BusPhone", owner.BusPhone));
            cmd.Parameters.Add(new SqlParameter("@BusPhoneExt", owner.BusPhoneExt));
            cmd.Parameters.Add(new SqlParameter("@CellPhone", owner.CellPhone));
            cmd.Parameters.Add(new SqlParameter("@Fax", owner.Fax));
            cmd.Parameters.Add(new SqlParameter("@Email", owner.Email));
            cmd.Parameters.Add(new SqlParameter("@Position", owner.Position));
            cmd.Parameters.Add(new SqlParameter("@NameAddressSSNSummary", owner.NameAddressSSNSummary));
            cmd.Parameters.Add(new SqlParameter("@NameAddressPhoneSummary", owner.NameAddressPhoneSummary));
            cmd.Parameters.Add(new SqlParameter("@MATCH", owner.MATCH));
            cmd.Parameters.Add(new SqlParameter("@CreditScore", owner.CreditScore));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", owner.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@NoofTrades", owner.NoofTrades));
            cmd.Parameters.Add(new SqlParameter("@OldestTrade", DataLayer.Date2Field(owner.OldestTrade)));
            cmd.Parameters.Add(new SqlParameter("@TradeStatus", owner.TradeStatus));
            cmd.Parameters.Add(new SqlParameter("@CreditDate", DataLayer.Date2Field(owner.CreditDate)));
            cmd.Parameters.Add(new SqlParameter("@Inquiry", owner.Inquiry));
            cmd.Parameters.Add(new SqlParameter("@TNoofTrades", owner.TNoofTrades));
            cmd.Parameters.Add(new SqlParameter("@TOldestTrade", DataLayer.Date2Field(owner.TOldestTrade)));
            cmd.Parameters.Add(new SqlParameter("@TTradeStatus", owner.TTradeStatus));
            cmd.Parameters.Add(new SqlParameter("@TCreditDate", DataLayer.Date2Field(owner.TCreditDate)));
            cmd.Parameters.Add(new SqlParameter("@TCreditScore", owner.TCreditScore));
            cmd.Parameters.Add(new SqlParameter("@PassportNumber", owner.PassportNumber));
            cmd.Parameters.Add(new SqlParameter("@IDCardNumber", owner.IDCardNumber));
            cmd.Parameters.Add(new SqlParameter("@IDNationality", owner.IDNationality));

            //Added for phone Country Code and Extention 
            cmd.Parameters.Add(new SqlParameter("@HomePhoneCountryCode", owner.HomePhoneCountryCode));
            cmd.Parameters.Add(new SqlParameter("@HomePhoneExt", owner.HomePhoneExt));

            //PXP-2891 Additional fields. Rohit Thakur
            cmd.Parameters.Add(new SqlParameter("@BeneficialOwner", owner.BeneficialOwner));
            cmd.Parameters.Add(new SqlParameter("@AuthorizedSignature", owner.AuthorizedSignature));
            //code added by koshlendra for PXP-4979 start
            cmd.Parameters.Add(new SqlParameter("@CBRWaived", owner.CBRWaived));
            //code added by koshlendra for PXP-4979 end

            cmd.Parameters.Add(new SqlParameter("@TaxID", owner.TaxID));
            cmd.Parameters.Add(new SqlParameter("@OwnerCategoryID", owner.OwnerCatagoryID));
            cmd.Parameters.Add(new SqlParameter("@PersonalGuarantor", owner.PersonalGuarantor));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        // Deletes Corporate Business Owners only
        public int DeleteOwner(Owner owner)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteOwners";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppsUID", owner.MerchantAppsUID));
            cmd.Parameters.Add(new SqlParameter("@Position", owner.Position));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }
        public int UpdateHostPassword(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateHostPassword";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }

        public int UpdateMerchantApp(MerchantApp agreement, int Page)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAppZeus";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", agreement.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppTypeUID", DataLayer.UID2Field(agreement.MerchantAppTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@AgentUID", DataLayer.UID2Field(agreement.AgentUID)));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", DataLayer.UID2Field(agreement.StatusUID)));
            cmd.Parameters.Add(new SqlParameter("@ID", DataLayer.Int2Field(agreement.ID)));
            cmd.Parameters.Add(new SqlParameter("@AssignToUID", DataLayer.UID2Field(agreement.AssignToUID)));
            cmd.Parameters.Add(new SqlParameter("@DSCFeeAcctUID", DataLayer.UID2Field(agreement.DSCFeeAcctUID)));
            cmd.Parameters.Add(new SqlParameter("@HighRisk", agreement.HighRisk));
            cmd.Parameters.Add(new SqlParameter("@Source", agreement.Source));
            cmd.Parameters.Add(new SqlParameter("@Referral", agreement.Referral));
            cmd.Parameters.Add(new SqlParameter("@Descriptor", agreement.Descriptor));
            cmd.Parameters.Add(new SqlParameter("@AltDescriptor", agreement.AltDescriptor));
            string state = agreement.BusinessCountry.Trim().ToUpper().Equals("US") ? agreement.BusinessState.Contains("--") ? string.Empty : agreement.BusinessState : agreement.BusinessProvince;
            cmd.Parameters.Add(new SqlParameter("@BusinessState", state));
            string mailingstate = agreement.BusinessMailingCountry.Trim().ToUpper().Equals("US") ? agreement.BusinessMailingState.Contains("--") ? string.Empty : agreement.BusinessMailingState : agreement.BusinessMailingProvince;
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingState", mailingstate));


            //if (!(agreement.BusinessContactTitle.Contains("Select")))
            //    cmd.Parameters.Add(new SqlParameter("@BusinessContactTitle", agreement.BusinessContactTitle));
            //else
            //    cmd.Parameters.Add(new SqlParameter("@BusinessContactTitle", string.Empty));

            cmd.Parameters.Add(new SqlParameter("@BusinessLegalName", agreement.BusinessLegalName));
            cmd.Parameters.Add(new SqlParameter("@BusinessDBAName", agreement.BusinessDBAName));
            cmd.Parameters.Add(new SqlParameter("@BusinessAddress", agreement.BusinessAddress));
            cmd.Parameters.Add(new SqlParameter("@BusinessAddressLine2", agreement.BusinessAddressLine2));
            cmd.Parameters.Add(new SqlParameter("@BusinessCity", agreement.BusinessCity));
            cmd.Parameters.Add(new SqlParameter("@BusinessCounty", agreement.BusinessCounty));
            cmd.Parameters.Add(new SqlParameter("@BusinessCountry", agreement.BusinessCountry));
            cmd.Parameters.Add(new SqlParameter("@BusinessZip", agreement.BusinessZip));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingAddress", agreement.BusinessMailingAddress));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingAddressLine2", agreement.BusinessMailingAddressLine2));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingCity", agreement.BusinessMailingCity));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingCounty", agreement.BusinessMailingCounty));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingCountry", agreement.BusinessMailingCountry));
            cmd.Parameters.Add(new SqlParameter("@BusinessMailingZip", agreement.BusinessMailingZip));
            //cmd.Parameters.Add(new SqlParameter("@BusinessPhone", agreement.BusinessPhone));
            cmd.Parameters.Add(new SqlParameter("@BusinessDBAPhone", agreement.BusinessDBAPhone));
            cmd.Parameters.Add(new SqlParameter("@BusinessFax", agreement.BusinessFax));
            //cmd.Parameters.Add(new SqlParameter("@BusinessContact", agreement.BusinessContact));
            //cmd.Parameters.Add(new SqlParameter("@BusinessEmailAddress", agreement.BusinessEmailAddress));
            cmd.Parameters.Add(new SqlParameter("@BusinessWebsite", agreement.BusinessWebsite));
            cmd.Parameters.Add(new SqlParameter("@BusinessTaxID", agreement.BusinessTaxID));
            cmd.Parameters.Add(new SqlParameter("@BusinessLicense", agreement.BusinessLicense));
            cmd.Parameters.Add(new SqlParameter("@BusinessStartDate", DataLayer.Date2Field(agreement.BusinessStartDate)));
            cmd.Parameters.Add(new SqlParameter("@ReasonChangesUID", DataLayer.UID2Field(agreement.ReasonChangesUID)));
            cmd.Parameters.Add(new SqlParameter("@SicCode", agreement.SicCode));
            cmd.Parameters.Add(new SqlParameter("@UWNotes", agreement.UWNotes));
            cmd.Parameters.Add(new SqlParameter("@Notes", agreement.Notes));
            cmd.Parameters.Add(new SqlParameter("@GatewayAllowCC", agreement.GatewayAllowCC));
            cmd.Parameters.Add(new SqlParameter("@GatewayAllowACH", agreement.GatewayAllowACH));
            cmd.Parameters.Add(new SqlParameter("@BusinessStructureUID", DataLayer.UID2Field(agreement.BusinessStructureUID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantSells", agreement.MerchantSells));
            cmd.Parameters.Add(new SqlParameter("@ReturnPoliciesUID", DataLayer.UID2Field(agreement.ReturnPoliciesUID)));
            cmd.Parameters.Add(new SqlParameter("@AuthPlatformUID", DataLayer.UID2Field(agreement.AuthPlatformUID)));
            cmd.Parameters.Add(new SqlParameter("@SettlePlatformUID", DataLayer.UID2Field(agreement.SettlePlatformUID)));
            cmd.Parameters.Add(new SqlParameter("@AuthPlatformMid", agreement.AuthPlatformMid));
            cmd.Parameters.Add(new SqlParameter("@SettlePlatformMid", agreement.SettlePlatformMid));
            cmd.Parameters.Add(new SqlParameter("@TID", agreement.TID));
            cmd.Parameters.Add(new SqlParameter("@SettlementSchedule", agreement.SettlementSchedule));
            cmd.Parameters.Add(new SqlParameter("@ApplicationTypeUID", DataLayer.UID2Field(agreement.ApplicationTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@CheckServicesMid", agreement.CheckServicesMid));
            cmd.Parameters.Add(new SqlParameter("@PetroleumVoyagerMid", agreement.PetroleumVoyagerMid));
            cmd.Parameters.Add(new SqlParameter("@PetroleumWEXMid", agreement.PetroleumWEXMid));
            cmd.Parameters.Add(new SqlParameter("@AmericanExpress", agreement.AmericanExpress));
            cmd.Parameters.Add(new SqlParameter("@DiscoverNovus", agreement.DiscoverNovus));
            cmd.Parameters.Add(new SqlParameter("@Diners", agreement.Diners));
            cmd.Parameters.Add(new SqlParameter("@Jcb", agreement.Jcb));
            cmd.Parameters.Add(new SqlParameter("@Voyager", agreement.Voyager));
            cmd.Parameters.Add(new SqlParameter("@WEX", agreement.WEX));
            cmd.Parameters.Add(new SqlParameter("@OtherService", agreement.OtherService));
            cmd.Parameters.Add(new SqlParameter("@EBTFoodStamps", agreement.EBTFoodStamps));
            cmd.Parameters.Add(new SqlParameter("@ACH", agreement.ACH));
            cmd.Parameters.Add(new SqlParameter("@MasterCard", agreement.MasterCard));
            cmd.Parameters.Add(new SqlParameter("@Visa", agreement.Visa));
            cmd.Parameters.Add(new SqlParameter("@VisaElectron", agreement.VisaElectron));
            cmd.Parameters.Add(new SqlParameter("@PinDebit", agreement.PinDebit));
            cmd.Parameters.Add(new SqlParameter("@AllowBlindCredits", agreement.AllowBlindCredits));
            cmd.Parameters.Add(new SqlParameter("@BankName", agreement.BankName));
            cmd.Parameters.Add(new SqlParameter("@RoutingNumber", agreement.RoutingNumber));
            cmd.Parameters.Add(new SqlParameter("@AccountNumber", agreement.AccountNumber));
            cmd.Parameters.Add(new SqlParameter("@AccountName", agreement.AccountName));
            cmd.Parameters.Add(new SqlParameter("@TinfoGrossYearlySalesVolume", agreement.TinfoGrossYearlySalesVolume));
            cmd.Parameters.Add(new SqlParameter("@TinfoAverageYearlyVMCVolume", agreement.TinfoAverageYearlyVMCVolume));
            cmd.Parameters.Add(new SqlParameter("@TinfoAverageMonthlyVMCVolume", agreement.TinfoAverageMonthlyVMCVolume));
            cmd.Parameters.Add(new SqlParameter("@TinfoAverageVMCTicket", agreement.TinfoAverageVMCTicket));
            cmd.Parameters.Add(new SqlParameter("@TinfoHighestTicketAmount", agreement.TinfoHighestTicketAmount));
            cmd.Parameters.Add(new SqlParameter("@TinfoSesonalHighestVolume", agreement.TinfoSesonalHighestVolume));
            cmd.Parameters.Add(new SqlParameter("@TinfoStoreFrontSwipedPercent", agreement.TinfoStoreFrontSwipedPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoInterntPercent", agreement.TinfoInterntPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoMailOrderPercent", agreement.TinfoMailOrderPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoTelephoneOrderPercent", agreement.TinfoTelephoneOrderPercent));
            //Niranjan :PXP-4989 Zeus: Add fields in 'Transaction Information' section on Fees Page.
            cmd.Parameters.Add(new SqlParameter("@TinfoOffPremisePercent", agreement.TinfoOffPremisePercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoTradeShowPercent", agreement.TinfoTradeShowPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoOtherPercent", agreement.TinfoOtherPercent));
            cmd.Parameters.Add(new SqlParameter("@Specify", agreement.Specify));
            cmd.Parameters.Add(new SqlParameter("@TinfoElectronicDataCaptureSwipedPercent", agreement.TinfoElectronicDataCaptureSwipedPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoManualEntryWithImprintPercent", agreement.TinfoManualEntryWithImprintPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoManualEntryNoCardNoImprintPercent", agreement.TinfoManualEntryNoCardNoImprintPercent));
            cmd.Parameters.Add(new SqlParameter("@TinfoVoiceAuthPercent", agreement.TinfoVoiceAuthPercent));
            cmd.Parameters.Add(new SqlParameter("@AMEXDiscountRate", agreement.AMEXDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@JCBDiscountRate", agreement.JCBDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@DiscoverDiscountRate", agreement.DiscoverDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@IEFSMid", agreement.IEFSMid));
            cmd.Parameters.Add(new SqlParameter("@VisaDiscountPercent", agreement.VisaDiscountPercent));
            cmd.Parameters.Add(new SqlParameter("@VisaTransFee", agreement.VisaTransFee));
            cmd.Parameters.Add(new SqlParameter("@MCDiscountPercent", agreement.MCDiscountPercent));
            cmd.Parameters.Add(new SqlParameter("@MCTransFee", agreement.MCTransFee));
            cmd.Parameters.Add(new SqlParameter("@AMEXMid", agreement.AMEXMid));
            cmd.Parameters.Add(new SqlParameter("@AMEXTransFee", agreement.AMEXTransFee));
            cmd.Parameters.Add(new SqlParameter("@DiscoverMid", agreement.DiscoverMid));
            cmd.Parameters.Add(new SqlParameter("@DiscoverTransFee", agreement.DiscoverTransFee));
            cmd.Parameters.Add(new SqlParameter("@JCBMid", agreement.JCBMid));
            cmd.Parameters.Add(new SqlParameter("@JCBTransFee", agreement.JCBTransFee));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeName1", agreement.OtherFeeName1));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeAmount1", agreement.OtherFeeAmount1));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeName2", agreement.OtherFeeName2));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeAmount2", agreement.OtherFeeAmount2));
            cmd.Parameters.Add(new SqlParameter("@MidQualifyingRatePercent", agreement.MidQualifyingRatePercent));
            cmd.Parameters.Add(new SqlParameter("@NonQualifyingRatePercent", agreement.NonQualifyingRatePercent));
            cmd.Parameters.Add(new SqlParameter("@EBTFCSMid", agreement.EBTFCSMid));
            cmd.Parameters.Add(new SqlParameter("@EBTCashBackMax", agreement.EBTCashBackMax));
            cmd.Parameters.Add(new SqlParameter("@EBTTransFee", agreement.EBTTransFee));
            //PXP-6183 abarua
            cmd.Parameters.Add(new SqlParameter("@PetroleumWEXTransFee", agreement.PetroleumWEXTransFee));
            // cmd.Parameters.Add(new SqlParameter("@PetroleumVoyagerTransFee", agreement.PetroleumVoyagerTransFee));
            cmd.Parameters.Add(new SqlParameter("@DebitTransFee", agreement.DebitTransFee));
            cmd.Parameters.Add(new SqlParameter("@DebitAccessFee", agreement.DebitAccessFee));
            cmd.Parameters.Add(new SqlParameter("@DebitMonthlyFee", agreement.DebitMonthlyFee));
            cmd.Parameters.Add(new SqlParameter("@DebitCashBackMax", agreement.DebitCashBackMax));
            cmd.Parameters.Add(new SqlParameter("@ErrVisaDiscountRate", agreement.ErrVisaDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@ErrVisaNonQualRate", agreement.ErrVisaNonQualRate));
            cmd.Parameters.Add(new SqlParameter("@ErrMCDiscountRate", agreement.ErrMCDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@ErrMCNonQualRate", agreement.ErrMCNonQualRate));
            cmd.Parameters.Add(new SqlParameter("@ChargeBackFee", agreement.ChargeBackFee));
            cmd.Parameters.Add(new SqlParameter("@ACHBatchFee", agreement.ACHBatchFee));
            cmd.Parameters.Add(new SqlParameter("@AvsVoiceAuthFee", agreement.AvsVoiceAuthFee));
            cmd.Parameters.Add(new SqlParameter("@AvsFee", agreement.AvsFee));
            cmd.Parameters.Add(new SqlParameter("@StatementFee", agreement.StatementFee));
            cmd.Parameters.Add(new SqlParameter("@RetrievalRequestFee", agreement.RetrievalRequestFee));
            cmd.Parameters.Add(new SqlParameter("@MerchantClub", agreement.MerchantClub));
            cmd.Parameters.Add(new SqlParameter("@MonthlyMinimumFee", agreement.MonthlyMinimumFee));
            cmd.Parameters.Add(new SqlParameter("@WirelessPerTrans", agreement.WirelessPerTrans));
            cmd.Parameters.Add(new SqlParameter("@WirelessServiceFee", agreement.WirelessServiceFee));
            cmd.Parameters.Add(new SqlParameter("@ApplicationFee", agreement.ApplicationFee));
            cmd.Parameters.Add(new SqlParameter("@AnnualFee", agreement.AnnualFee));
            cmd.Parameters.Add(new SqlParameter("@VoiceAuthFee", agreement.VoiceAuthFee));
            cmd.Parameters.Add(new SqlParameter("@ReturnItemFee", agreement.ReturnItemFee));
            cmd.Parameters.Add(new SqlParameter("@ReservePercent", agreement.ReservePercent));
            cmd.Parameters.Add(new SqlParameter("@PCIFee", agreement.PCIFee));
            cmd.Parameters.Add(new SqlParameter("@InterchangePlus", agreement.InterchangePlus));
            cmd.Parameters.Add(new SqlParameter("@InterchangePerItem", agreement.InterchangePerItem));
            cmd.Parameters.Add(new SqlParameter("@CheckCardDiscountRate", agreement.CheckCardDiscountRate));
            cmd.Parameters.Add(new SqlParameter("@CheckCardTransFee", agreement.CheckCardTransFee));
            cmd.Parameters.Add(new SqlParameter("@GatewayMonthlyFee", agreement.GatewayMonthlyFee));
            cmd.Parameters.Add(new SqlParameter("@GatewayTransFee", agreement.GatewayTransFee));
            cmd.Parameters.Add(new SqlParameter("@GatewaySetupFee", agreement.GatewaySetupFee));
            cmd.Parameters.Add(new SqlParameter("@HighRiskMonitoringFee", agreement.HighRiskMonitoringFee));//PXP-18232

            //ANI : START : PXP-6123
            cmd.Parameters.Add(new SqlParameter("@ThirdPartyMonthlyFee", agreement.ThirdPartyMonthlyFee));
            cmd.Parameters.Add(new SqlParameter("@ThirdPartyTransFee", agreement.ThirdPartyTransFee));
            cmd.Parameters.Add(new SqlParameter("@ThirdPartySetupFee", agreement.ThirdPartySetupFee));
            //ANI : END : PXP-6123

            cmd.Parameters.Add(new SqlParameter("@FraudXPTransFee", agreement.FraudXPTransFee));
            cmd.Parameters.Add(new SqlParameter("@FraudXPMonthlyFee", agreement.FraudXPMonthlyFee));
            cmd.Parameters.Add(new SqlParameter("@FraudXPSetupFee", agreement.FraudXPSetupFee));

            cmd.Parameters.Add(new SqlParameter("@CBMSMonthly1", agreement.CBMSMonthly1));
            cmd.Parameters.Add(new SqlParameter("@CBMSMonthly2", agreement.CBMSMonthly2));
            cmd.Parameters.Add(new SqlParameter("@CBMSSetupFee", agreement.CBMSSetupFee));

            cmd.Parameters.Add(new SqlParameter("@PrivateLabelUID", DataLayer.UID2Field(agreement.PrivateLabelUID)));
            cmd.Parameters.Add(new SqlParameter("@GatewayModeUID", DataLayer.UID2Field(agreement.GatewayModeUID)));
            cmd.Parameters.Add(new SqlParameter("@NamePhoneVerification", agreement.NamePhoneVerification));
            cmd.Parameters.Add(new SqlParameter("@NameAddressTINVerification", agreement.NameAddressTINVerification));
            cmd.Parameters.Add(new SqlParameter("@AddressSSNVerification", agreement.AddressSSNVerification));
            cmd.Parameters.Add(new SqlParameter("@BVIVerifcation", agreement.BVIVerifcation));
            cmd.Parameters.Add(new SqlParameter("@InstantIDRiskCode", agreement.InstantIDRiskCode));
            cmd.Parameters.Add(new SqlParameter("@NegativeConsumer", agreement.NegativeConsumer));
            cmd.Parameters.Add(new SqlParameter("@DandB", agreement.DandB));
            cmd.Parameters.Add(new SqlParameter("@DelaysApproved", agreement.DelaysApproved));
            cmd.Parameters.Add(new SqlParameter("@PCILevel", agreement.PCILevel));
            cmd.Parameters.Add(new SqlParameter("@MonthendApproved", agreement.MonthendApproved));
            cmd.Parameters.Add(new SqlParameter("@MerchantClosureCodeUID", DataLayer.UID2Field(agreement.MerchantClosureCodeUID)));
            cmd.Parameters.Add(new SqlParameter("@RiskStatus", agreement.RiskStatus));
            cmd.Parameters.Add(new SqlParameter("@ReleaseMethodUID", DataLayer.UID2Field(agreement.ReleaseMethodUID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantKey", DataLayer.UID2Field(agreement.MerchantKey)));
            cmd.Parameters.Add(new SqlParameter("@HostPassword", agreement.HostPassword));
            cmd.Parameters.Add(new SqlParameter("@HostUserName", agreement.HostUserName));
            cmd.Parameters.Add(new SqlParameter("@Classification", agreement.Classification));
            cmd.Parameters.Add(new SqlParameter("@GatewayAllowC21", agreement.GatewayAllowC21));
            cmd.Parameters.Add(new SqlParameter("@ETFAssessed", agreement.ETFAssessed));
            cmd.Parameters.Add(new SqlParameter("@PlacedOnMATCH", agreement.PlacedOnMATCH));
            cmd.Parameters.Add(new SqlParameter("@UWOverride", agreement.UWOverride));
            cmd.Parameters.Add(new SqlParameter("@ReceiptEmailCustomer", agreement.ReceiptEmailCustomer));
            cmd.Parameters.Add(new SqlParameter("@ReceiptEmailMerchant", agreement.ReceiptEmailMerchant));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", agreement.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@ReasonForDecline", agreement.ReasonForDecline));
            cmd.Parameters.Add(new SqlParameter("@MultiAccLink", agreement.MultiAccLink));
            cmd.Parameters.Add(new SqlParameter("@AdvPymtAgreement", agreement.AdvPymtAgreement));
            cmd.Parameters.Add(new SqlParameter("@UWMultOverride", agreement.UWMultOverride));
            cmd.Parameters.Add(new SqlParameter("@CrossCorpGty", agreement.CrossCorpGty));
            // cmd.Parameters.Add(new SqlParameter("@DiscountMethod", DataLayer.UID2Field(agreement.DiscountMethod)));
            cmd.Parameters.Add(new SqlParameter("@ETCTypeUID", DataLayer.UID2Field(agreement.ETCTypeUID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantTag", agreement.MerchantTag));

            cmd.Parameters.Add(new SqlParameter("@TrainingBy", agreement.TrainingBy));
            cmd.Parameters.Add(new SqlParameter("@TrainingDate", DataLayer.Date2Field(agreement.TrainingDate)));
            cmd.Parameters.Add(new SqlParameter("@NoEquipment", DataLayer.Bool2Field(agreement.NoEquipment)));
            cmd.Parameters.Add(new SqlParameter("@ConditionalApproval", DataLayer.Bool2Field(agreement.ConditionalApproval)));
            cmd.Parameters.Add(new SqlParameter("@ConditionalApprovalAP", DataLayer.Bool2Field(agreement.ConditionalApprovalAP)));
            cmd.Parameters.Add(new SqlParameter("@ConditionalDueDate", DataLayer.Date2Field(agreement.ConditionalDueDate)));
            cmd.Parameters.Add(new SqlParameter("@HasConditions", DataLayer.Bool2Field(agreement.HasConditions)));
            cmd.Parameters.Add(new SqlParameter("@DebitDiscount", DataLayer.Decimal2Field(agreement.DebitDiscount)));
            cmd.Parameters.Add(new SqlParameter("@NotificationEmails", agreement.NotificationEmails));
            cmd.Parameters.Add(new SqlParameter("@MonthlyProfit", DataLayer.Decimal2Field(agreement.MonthlyProfit)));
            cmd.Parameters.Add(new SqlParameter("@AllowCredits", agreement.AllowCredits));
            cmd.Parameters.Add(new SqlParameter("@AllowSales", agreement.AllowSales));

            /// <summary>
            /// Fady Massoud 03-02-2021
            /// PXP-16276
            /// </summary>
            cmd.Parameters.Add(new SqlParameter("@AllowAmount", agreement.AllowAmount));

            //cmd.Parameters.Add(new SqlParameter("@FreeTerminal", agreement.FreeTerminal));
            //cmd.Parameters.Add(new SqlParameter("@IsDSC", agreement.IsDSC)); 
            //cmd.Parameters.Add(new SqlParameter("@Reprogram", agreement.Reprogram));
            //cmd.Parameters.Add(new SqlParameter("@ChangeOfOwnership", agreement.ChangeOfOwnership));
            //cmd.Parameters.Add(new SqlParameter("@StoredValuePrograms", agreement.StoredValuePrograms));
            //cmd.Parameters.Add(new SqlParameter("@AdditionalLocation", agreement.AdditionalLocation));
            //cmd.Parameters.Add(new SqlParameter("@AddTerminal", agreement.AddTerminal));
            //cmd.Parameters.Add(new SqlParameter("@VisaMasterCard", agreement.VisaMasterCard));
            //cmd.Parameters.Add(new SqlParameter("@AtmDebit", agreement.AtmDebit));         
            //cmd.Parameters.Add(new SqlParameter("@Ebt", agreement.Ebt));
            //cmd.Parameters.Add(new SqlParameter("@MediFAX", agreement.MediFAX));
            //cmd.Parameters.Add(new SqlParameter("@Checks", agreement.Checks));
            //cmd.Parameters.Add(new SqlParameter("@NMCMerClub", agreement.NMCMerClub));
            //cmd.Parameters.Add(new SqlParameter("@Internet", agreement.Internet));
            //cmd.Parameters.Add(new SqlParameter("@GiftCards", agreement.GiftCards));
            //cmd.Parameters.Add(new SqlParameter("@PrePaidPhone", agreement.PrePaidPhone));
            //cmd.Parameters.Add(new SqlParameter("@ACH_EFT", agreement.ACH_EFT));
            //cmd.Parameters.Add(new SqlParameter("@Others", agreement.Others));   
            //cmd.Parameters.Add(new SqlParameter("@EBTCashback", agreement.EBTCashback));
            //cmd.Parameters.Add(new SqlParameter("@NMCGateway", agreement.NMCGateway));
            //cmd.Parameters.Add(new SqlParameter("@Wireless", agreement.Wireless));
            cmd.Parameters.Add(new SqlParameter("@LeadsID", DataLayer.Int2Field(agreement.LeadsID)));
            cmd.Parameters.Add(new SqlParameter("@FirstTeam", agreement.FirstTeam));
            cmd.Parameters.Add(new SqlParameter("@FirstTeamNotes", agreement.FirstTeamNotes));
            cmd.Parameters.Add(new SqlParameter("@LeadsUID", DataLayer.UID2Field(agreement.LeadsUID)));
            cmd.Parameters.Add(new SqlParameter("@UpfrontReserve", DataLayer.Decimal2Field(agreement.UpfrontReserve)));
            cmd.Parameters.Add(new SqlParameter("@Maestro", agreement.Maestro));
            cmd.Parameters.Add(new SqlParameter("@ActivationCode", agreement.ActivationCode));
            cmd.Parameters.Add(new SqlParameter("@VRUARUFee", agreement.VRUARUFee));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeName3", agreement.OtherFeeName3));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeAmount3", agreement.OtherFeeAmount3));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeName4", agreement.OtherFeeName4));
            cmd.Parameters.Add(new SqlParameter("@OtherFeeAmount4", agreement.OtherFeeAmount4));
            cmd.Parameters.Add(new SqlParameter("@WirelessStmntFee", agreement.WirelessStmntFee));

            //cmd.Parameters.Add(new SqlParameter("@AmexOnePoint", agreement.AmexOnePoint));
            cmd.Parameters.Add(new SqlParameter("@AmexOP", DataLayer.Bool2Field(agreement.AmexOP)));
            cmd.Parameters.Add(new SqlParameter("@AmexOB", DataLayer.Bool2Field(agreement.AmexOB)));
            cmd.Parameters.Add(new SqlParameter("@AllowTips", DataLayer.Bool2Field(agreement.AllowTips)));
            cmd.Parameters.Add(new SqlParameter("@EarlyTerminationFee", agreement.EarlyTerminationFee));
            cmd.Parameters.Add(new SqlParameter("@FuelManMID", agreement.FuelManMID));
            cmd.Parameters.Add(new SqlParameter("@GiftCardMID", agreement.GiftCardMID));

            // these write to the table "primuspayments.note"
            cmd.Parameters.Add(new SqlParameter("@DeploymentNotes", agreement.DeploymentNotes));
            cmd.Parameters.Add(new SqlParameter("@SpecialRequest", agreement.SpecialRequest));
            cmd.Parameters.Add(new SqlParameter("@PricingTypeID", CommonUtility.Util.if_i(agreement.PricingTypeID, -1)));

            cmd.Parameters.Add(new SqlParameter("@NonQualCheckCardPercent", agreement.CheckCardDiscPercent));
            cmd.Parameters.Add(new SqlParameter("@MidQualCheckCardPercent", agreement.CheckCardMCPercent));
            cmd.Parameters.Add(new SqlParameter("@CBMSPlusMerchantCosts", agreement.CBMSPlusMerchantCosts));
            cmd.Parameters.Add(new SqlParameter("@ReasonForWithdrawn", agreement.ReasonForWithdrawn));
            cmd.Parameters.Add(new SqlParameter("@RegulatoryFee", agreement.RegulatoryFee));

            cmd.Parameters.Add(new SqlParameter("@ACHGuardTransFee", agreement.ACHGuardTransFee));
            cmd.Parameters.Add(new SqlParameter("@ACHGuardMonthlyFee", agreement.ACHGuardMonthlyFee));
            cmd.Parameters.Add(new SqlParameter("@ACHGuardSetupFee", agreement.ACHGuardSetupFee));

            cmd.Parameters.Add(new SqlParameter("@CustomerServicePhone", agreement.CustomerServicePhone));
            cmd.Parameters.Add(new SqlParameter("@CustomerServicePhoneCallingCode", agreement.CustomerServicePhoneCallingCode));
            cmd.Parameters.Add(new SqlParameter("@CustomerServiceEmail", agreement.CustomerServiceEmail));

            //Ani:START: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
            cmd.Parameters.Add(new SqlParameter("@AUPerMatchFee", agreement.AUPerMatchFee));
            //Ani:END: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
            cmd.Parameters.Add(new SqlParameter("@AUTransFee", agreement.AUTransFee));
            cmd.Parameters.Add(new SqlParameter("@AUTransFeePercent", agreement.AUTransFeePercent));
            cmd.Parameters.Add(new SqlParameter("@AUSetupFee", agreement.AUSetupFee));
            cmd.Parameters.Add(new SqlParameter("@AUMonthlyFee", agreement.AUMonthlyFee));

            cmd.Parameters.Add(new SqlParameter("@AllowDescriptorOverride", agreement.AllowDescriptorOverride));

            cmd.Parameters.AddWithValue("@CancellationDate", DataLayer.Date2Field(agreement.CancellationDate));
            cmd.Parameters.AddWithValue("@Currency", agreement.Currency);
            cmd.Parameters.AddWithValue("@BankCurrency", agreement.BankCurrency);

            cmd.Parameters.Add(new SqlParameter("@CurrentPage", Page));
            cmd.Parameters.Add(new SqlParameter("@OfficeID", (int)agreement.Office));
            cmd.Parameters.Add(new SqlParameter("@MonthlyTransCount", agreement.MonthlyTransCount));
            cmd.Parameters.Add(new SqlParameter("@DaysHoldTypeID", agreement.DaysHoldTypeID));

            cmd.Parameters.Add(new SqlParameter("@Gatewayonly", agreement.Gatewayonly));

            if (agreement.LegalEntityID > 0)
                cmd.Parameters.Add(new SqlParameter("@LegalEntityID", agreement.LegalEntityID));

            cmd.Parameters.Add(new SqlParameter("@FuelMan", agreement.FuelMan));
            cmd.Parameters.Add(new SqlParameter("@GETI", agreement.GETI));
            cmd.Parameters.Add(new SqlParameter("@Telecheck", agreement.Telecheck));
            cmd.Parameters.Add(new SqlParameter("@EBTFCS", agreement.EBTFCS));
            cmd.Parameters.Add(new SqlParameter("@AmexOPID", agreement.AmexOPID));
            cmd.Parameters.Add(new SqlParameter("@AmexOBID", agreement.AmexOBID));
            cmd.Parameters.AddWithValue("@MerchantBrandID", agreement.Brand.GetHashCode());
            cmd.Parameters.Add(new SqlParameter("@SalesFlag", agreement.SalesFlag));
            cmd.Parameters.Add(new SqlParameter("@IsIncollection", agreement.IsInCollection));
            cmd.Parameters.Add(new SqlParameter("@IsRolloverAccount", agreement.IsRolloverAccount));
            //DM-5125
            cmd.Parameters.Add(new SqlParameter("@IsDMAllocation", agreement.IsDMAllocation));

            //Added by Chandra: For PXP-7447 [Add Nutra merchant checkbox on profile page]
            cmd.Parameters.Add(new SqlParameter("@IsNutraMerchant", agreement.IsNutraMerchant));

            //Added Business DBA and customer service phone country code and extentions
            cmd.Parameters.Add(new SqlParameter("@BusinessDBAPhoneCountryCode", agreement.BusinessDBAPhoneCountryCode));
            cmd.Parameters.Add(new SqlParameter("@BusinessDBAPhoneExt", agreement.BusinessDBAPhoneExt));
            cmd.Parameters.Add(new SqlParameter("@CustomerServicePhoneExt", agreement.CustomerServicePhoneExt));

            //Added Business fax country code and extentions
            cmd.Parameters.Add(new SqlParameter("@BusinessFaxCountryCode", agreement.BusinessFaxCountryCode));
            cmd.Parameters.Add(new SqlParameter("@BusinessFaxExt", agreement.BusinessFaxExt));
            if (!string.IsNullOrEmpty(agreement.EMVComplianceMerchant))
                cmd.Parameters.Add(new SqlParameter("@EMVComplianceMerchant", agreement.EMVComplianceMerchant));
            //PXP-6182 start
            if (agreement.WFReturnPoliciesUID != "-1")
                cmd.Parameters.Add(new SqlParameter("@WFReturnPoliciesUID", DataLayer.UID2Field(agreement.WFReturnPoliciesUID)));
            cmd.Parameters.Add(new SqlParameter("@ReturnCancelPolicy", agreement.ReturnCancelPolicy));
            cmd.Parameters.Add(new SqlParameter("@RefundPolicyAwareness", agreement.RefundPolicyAwareness));
            cmd.Parameters.Add(new SqlParameter("@RefundPolicyAwarenessReason", agreement.RefundPolicyAwarenessReason));
            cmd.Parameters.Add(new SqlParameter("@Delivery07", agreement.Delivery07));
            cmd.Parameters.Add(new SqlParameter("@Delivery08", agreement.Delivery08));
            cmd.Parameters.Add(new SqlParameter("@Delivery15", agreement.Delivery15));
            cmd.Parameters.Add(new SqlParameter("@Delivery30", agreement.Delivery30));
            cmd.Parameters.Add(new SqlParameter("@GeographicAreas", agreement.GeographicAreas));
            cmd.Parameters.Add(new SqlParameter("@Deposit_FutureServices", agreement.Deposit_FutureServices));
            cmd.Parameters.Add(new SqlParameter("@Cash_Carry", agreement.Cash_Carry));
            //PXP-6182 end

            //Added by Chandra: For PXP-7450 [NMI Integration: Add 'NMI Setup' section on Deployment page]
            cmd.Parameters.Add(new SqlParameter("@NMIVendorUID", DataLayer.UID2Field(agreement.NMIVendorUID)));
            cmd.Parameters.Add(new SqlParameter("@NMIProviderName", agreement.NMIProviderName));

            //PXP-8253:START:  Add new Vertical checkbox on Profile page in Zeus
            cmd.Parameters.Add(new SqlParameter("@IsNewVertical", agreement.IsNewVertical));
            //PXP-8253:END:  Add new Vertical checkbox on Profile page in Zeus

            //Added by Koshlendra: For PXP-9145 [Ability to generate and review High Risk Merchant registration request for Mastercardconnect] start
            cmd.Parameters.Add(new SqlParameter("@MasterMRP", agreement.MasterMRP));
            //Added by Koshlendra: For PXP-9145 [Ability to generate and review High Risk Merchant registration request for Mastercardconnect] end

            // Added by koshlendra for PXP-9310[Generate and save High Risk Merchant registration request in csv format] start
            cmd.Parameters.Add(new SqlParameter("@SendMRPRequest", agreement.SendMRPRequest));

            cmd.Parameters.Add(new SqlParameter("@MRPDateSubmitted", DataLayer.Date2Field(agreement.MRPDateSubmitted)));
            // Added by koshlendra for PXP-9310[Generate and save High Risk Merchant registration request in csv format] end
            //Niranjan : PXP-9312
            cmd.Parameters.Add(new SqlParameter("@HighRiskRegistered", agreement.HighRiskRegistered));
            //PXP-11670 & PXP-11671  >> Rthakur
            cmd.Parameters.Add(new SqlParameter("@RegisteredURLs", agreement.RegisteredURLs));

            //Start Code added for PXP-11701
            cmd.Parameters.Add(new SqlParameter("@BillingMethodUID", DataLayer.UID2Field(agreement.BillingMethodUID)));
            cmd.Parameters.Add(new SqlParameter("@SuppressProcessingStatements", agreement.SuppressProcessingStatements));
            cmd.Parameters.Add(new SqlParameter("@ChargebackExcessiveFeeWaived", agreement.ChargebackExcessiveFeeWaived));
            cmd.Parameters.Add(new SqlParameter("@WaiveOtherItemFee", agreement.WaiveOtherItemFee));
            //End Code added for PXP-11701
            //Ali : PXP-11487
            cmd.Parameters.Add(new SqlParameter("@AlternateEmail", agreement.AlternateEmail));
            cmd.Parameters.Add(new SqlParameter("@AdditionalRecipients", agreement.AdditionalRecipients));
            cmd.Parameters.Add(new SqlParameter("@VisaSicCode", agreement.VisaSicCode));//code added for PXP-12935 by koshlendra

            //start code for PXP-13345
            cmd.Parameters.Add(new SqlParameter("@AccountClosureRisk", agreement.AccountClosureRisk));
            //end code for PXP-13345
            //PXP-14480 by Satyajit
            cmd.Parameters.Add(new SqlParameter("@IsPCCSSwitch", agreement.IsPCCSSwitch));

            //Start Code added for PXP-15331
            cmd.Parameters.Add(new SqlParameter("@IsWithAgency", agreement.IsWithAgency));
            //End code added for PXP-15331    

            //PXP-17195 start           
            cmd.Parameters.Add(new SqlParameter("@PrimaryContactUID", DataLayer.UID2Field(agreement.PrimaryContactUID)));
            //PXP-17195 start

            //DM-1799
            cmd.Parameters.Add(new SqlParameter("@SsQaRep", DataLayer.UID2Field(agreement.SSQRep)));
            //DM-1799

            cmd.Parameters.Add(new SqlParameter("@DisputeViaEResponse", agreement.DisputeViaEResponse));

            cmd.Parameters.Add(new SqlParameter("@CRMID", agreement.CRMID)); //DM - 2403 Emanuel Tellez

            //DM-2957 ini
            cmd.Parameters.Add(new SqlParameter("@RDRTransFee", agreement.RDRTransFee));
            cmd.Parameters.Add(new SqlParameter("@RDRMonthlyFee", agreement.RDRMonthlyFee));
            cmd.Parameters.Add(new SqlParameter("@RDRSetupFee", agreement.RDRSetupFee));
            cmd.Parameters.Add(new SqlParameter("@RDRHandlingFee", agreement.RDRHandlingFee));
            cmd.Parameters.Add(new SqlParameter("@RDRTransWaived", agreement.RDRTransWaived));
            cmd.Parameters.Add(new SqlParameter("@RDRMonthlyWaived", agreement.RDRMonthlyWaived));
            cmd.Parameters.Add(new SqlParameter("@RDRSetupWaived", agreement.RDRSetupWaived));
            cmd.Parameters.Add(new SqlParameter("@RDRHandlingWaived", agreement.RDRHandlingWaived));
            //DM-2957 end
            cmd.Parameters.Add(new SqlParameter("@DisableRDRVerifi", agreement.DisableRDRVerifi));

            cmd.Parameters.Add(new SqlParameter("@MasterVIRP", agreement.MasterVIRP));
            cmd.Parameters.Add(new SqlParameter("@SendVIRPRequest", agreement.SendVIRPRequest));
            cmd.Parameters.Add(new SqlParameter("@VIRPDateSubmitted", DataLayer.Date2Field(agreement.VIRPDateSubmitted)));
            cmd.Parameters.Add(new SqlParameter("@VIRPRegisteredURLs", agreement.VIRPRegisteredURLs));

            //DM-5745 --raul vazquez
            cmd.Parameters.Add(new SqlParameter("@RiskDivertStatus", agreement.RiskDivertStatus));
            cmd.Parameters.Add(new SqlParameter("@AssociationNumber", agreement.AssociationNumber));
            cmd.Parameters.Add(new SqlParameter("@DualPricing", agreement.DualPricing));


            // DM-7160 --Ahmer Bashir          
            cmd.Parameters.Add(new SqlParameter("@PHQUsername", agreement.PHQUsername));
            cmd.Parameters.Add(new SqlParameter("@PHQPassword", agreement.PHQPassword));
            cmd.Parameters.Add(new SqlParameter("@PHQDeviceId", agreement.PHQDeviceId));

            // DM-7217 --Ahmer Bashir
            cmd.Parameters.Add(new SqlParameter("@DepositAccountName", agreement.DepositAccountName));
            cmd.Parameters.Add(new SqlParameter("@DepositBankName", agreement.DepositBankName));
            cmd.Parameters.Add(new SqlParameter("@DepositRoutingNumber", agreement.DepositRoutingNumber));
            cmd.Parameters.Add(new SqlParameter("@DepositAccountNumber", agreement.DepositAccountNumber));
            cmd.Parameters.Add(new SqlParameter("@DepositBankCurrency", agreement.DepositBankCurrency));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        // Method to insert office access
        public int SaveMerchantOfficeAccess(MerchantApp agreement)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantOfficeAccess";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MerchantID", agreement.ID);

            if (string.IsNullOrEmpty(agreement.ID.ToString()))
            {
                cmd.Parameters.AddWithValue("@MerchantAppUID", agreement.MerchantAppUID);
                cmd.Parameters.AddWithValue("@UserCreated", agreement.UserCreated);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UserCreated", agreement.UserUpdated);
            }
            agreement.listOfficeAccess.Remove((int)agreement.Office);
            cmd.Parameters.AddWithValue("@OfficeIDs", string.Join(",", agreement.listOfficeAccess));
            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet UpdateMerchantComplianceRiskCategory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantComplianceRiskCategory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }


        public int DeleteMerchantApp(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteMerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UID", MerchantAppUID));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public int DeleteMerchantAgentContract(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteMerchantAgentContract";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public bool ValidateMerchant(AchTransaction trans)
        {
            bool perform = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Select_AuthenticateMerchantID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MerchantID", trans.MerchantID);

            switch (trans.MerchantKey.Length)
            {
                case 36:
                    cmd.Parameters.AddWithValue("@MerchantKey", trans.MerchantKey);
                    break;
                default:
                    cmd.Parameters.AddWithValue("@MerchantPin", trans.MerchantKey);
                    break;
            }

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (dr.Read())
                {
                    trans.Merchant = GetMerchantApp(Int32.Parse(trans.MerchantID), trans.MerchantKey);
                    perform = true;
                }
                else
                {
                    perform = false;
                }

                dr.Close();
            }

            return perform;
        }

        public bool ValidateMerchant(string MerchantID, string MerchantKey)
        {
            bool perform = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Select_AuthenticateMerchantID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MerchantID", MerchantID);

            switch (MerchantKey.Length)
            {
                case 36:
                    cmd.Parameters.AddWithValue("@MerchantKey", MerchantKey);
                    break;
                default:
                    cmd.Parameters.AddWithValue("@MerchantPin", MerchantKey);
                    break;
            }

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (dr.Read())
                    perform = true;
                else
                    perform = false;

                dr.Close();
            }

            return perform;
        }

        public bool ValidateMerchant(string MerchantID, string MerchantKey, out string MerchantUID)
        {
            bool perform = false;
            MerchantUID = string.Empty;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Select_AuthenticateMerchantID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MerchantID", MerchantID);

            switch (MerchantKey.Length)
            {
                case 36:
                    cmd.Parameters.AddWithValue("@MerchantKey", MerchantKey);
                    break;
                default:
                    cmd.Parameters.AddWithValue("@MerchantPin", MerchantKey);
                    break;
            }

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                if (dr.Read())
                {
                    MerchantUID = dr["UID"].ToString();
                    perform = true;
                }
                else
                {
                    perform = false;
                }

                dr.Close();
            }

            return perform;
        }

        public SqlDataReader GetMerchantAchID(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAchID";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }



        //New Procedures for Merchant MultiLink Info

        public bool CheckMultiLinkInfo(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckMultiLinkAccount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlParameter prm = new SqlParameter("@isMultiLink", SqlDbType.Bit);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            //return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
            {
                return DataLayer.Field2Bool(cmd.Parameters["@isMultiLink"].Value);
            }

            return false;
        }

        public DataSet GetMultiAccLinkInfo(string Id)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMultiAccLinkInfo";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ID", Id));
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }



        //New Procedures for UWConditions

        public DataSet GetUWConditions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectUWConditions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetGMAAgents()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetGMAAgents";
            cmd.CommandType = CommandType.StoredProcedure;
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public IList<UWConditions> GetUWConditionsList(string merchantAppUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantAppUID", merchantAppUID);

            return DataConditions.GetUWConditionsList(prms);
        }

        public void UpdtateConditions(UWConditions condition)
        {
            DataConditions.UpdtateConditions(condition, null);
        }

        public void InsertConditions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertUWCondition";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public IList<Agent> GetPendingAccountAgents()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchPendingAccountAgents";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<Agent> list = new List<Agent>();
            Agent item = null;

            while (dr.Read())
            {
                item = new Agent();

                item.AgentID = DataLayer.Field2Int(dr["ID"].ToString());
                item.AgentUID = dr["AgentID"].ToString();
                //item.ContactEmail = dr["Email"].ToString();
                item.Email = dr["Email"].ToString();
                item.NotificationEmails = dr["NotificationEmails"].ToString();
                item.AgentDBA = dr["DBA"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetPendingAccounts(string AgentID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchPendingAccounts";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AgentID", DataLayer.UID2Field(AgentID)));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();

                item.ItemText = dr["DBAName"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }



        /*Procedures for Invoice functionality */

        //public string GetInvoiceTax(string State)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_SearchInvoiceTax";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    SqlParameter prm = new SqlParameter("@State", State);
        //    cmd.Parameters.Add(prm);

        //    return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
        //}

        public InvoiceItem GetInvoiceItem(Hashtable prms)
        {
            IList<InvoiceItem> items = new List<InvoiceItem>();
            items = GetInvoiceItems(prms);
            if (items.Count > 0)
                return items[0];
            else
                return new InvoiceItem();
        }

        public IList<InvoiceItem> GetInvoiceItems(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchInvoiceItems";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
            IList<InvoiceItem> list = new List<InvoiceItem>();
            InvoiceItem item = null;

            while (dr.Read())
            {
                item = new InvoiceItem();

                item.ItemID = DataLayer.Field2Int(dr["ItemID"].ToString());
                item.ItemUID = dr["UID"].ToString();
                item.Description = dr["Description"].ToString();
                item.Name = dr["Name"].ToString();
                item.UserCreated = dr["UserCreated"].ToString();
                item.UserUpdated = dr["UserUpdated"].ToString();

                item.MerchantID = DataLayer.Field2Int(dr["MerchantID"].ToString());
                item.Quantity = DataLayer.Field2Int(dr["Quantity"]);

                item.UnitCost = DataLayer.Field2Dec(dr["UnitCost"]);
                item.ShippingCost = DataLayer.Field2Dec(dr["ShippingCost"].ToString());
                //item.Tax = DataLayer.Field2Dec(dr["Tax"].ToString());

                item.Active = Convert.ToBoolean(dr["Active"].ToString());

                item.Deleted = DataLayer.Field2Bool(dr["Deleted"]);
                item.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                item.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);

                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public bool InsertInvoiceInventory(InvoiceItem objInvoiceItem)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertInvoiceInventory";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@ItemID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantID", objInvoiceItem.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@Name", objInvoiceItem.Name));
            cmd.Parameters.Add(new SqlParameter("@Description", objInvoiceItem.Description));
            cmd.Parameters.Add(new SqlParameter("@UnitCost", DataLayer.Decimal2Field(objInvoiceItem.UnitCost)));
            cmd.Parameters.Add(new SqlParameter("@Quantity", DataLayer.Decimal2Field(objInvoiceItem.Quantity)));
            //cmd.Parameters.Add(new SqlParameter("@Tax", DataLayer.Decimal2Field(objInvoiceItem.Tax)));
            cmd.Parameters.Add(new SqlParameter("@ShippingCost", DataLayer.Decimal2Field(objInvoiceItem.ShippingCost)));
            cmd.Parameters.Add(new SqlParameter("@Active", DataLayer.Bool2Field(objInvoiceItem.Active)));
            cmd.Parameters.Add(new SqlParameter("@Deleted", DataLayer.Bool2Field(objInvoiceItem.Deleted)));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", objInvoiceItem.UserCreated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            if (intRows > 0)
            {
                objInvoiceItem.ItemID = DataLayer.Field2Int(cmd.Parameters["@ItemID"].Value);
                objInvoiceItem.ItemUID = cmd.Parameters["@UID"].Value.ToString();
                return true;
            }
            else
            {
                objInvoiceItem.ItemID = -1;
                objInvoiceItem.ItemUID = "-1";
                return false;
            }
        }

        public bool UpdateInvoiceInventory(InvoiceItem objInvoiceItem)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateInvoiceInventory";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ItemID", DataLayer.Int2Field(objInvoiceItem.ItemID)));
            cmd.Parameters.Add(new SqlParameter("@UID", DataLayer.UID2Field(objInvoiceItem.ItemUID)));
            cmd.Parameters.Add(new SqlParameter("@Name", objInvoiceItem.Name));
            cmd.Parameters.Add(new SqlParameter("@Description", objInvoiceItem.Description));
            cmd.Parameters.Add(new SqlParameter("@UnitCost", DataLayer.Decimal2Field(objInvoiceItem.UnitCost)));
            cmd.Parameters.Add(new SqlParameter("@Quantity", DataLayer.Decimal2Field(objInvoiceItem.Quantity)));
            //cmd.Parameters.Add(new SqlParameter("@Tax", DataLayer.Decimal2Field(objInvoiceItem.Tax)));            
            cmd.Parameters.Add(new SqlParameter("@ShippingCost", DataLayer.Decimal2Field(objInvoiceItem.ShippingCost)));
            cmd.Parameters.Add(new SqlParameter("@Active", DataLayer.Bool2Field(objInvoiceItem.Active)));
            cmd.Parameters.Add(new SqlParameter("@Deleted", DataLayer.Bool2Field(objInvoiceItem.Deleted)));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", objInvoiceItem.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertInvoiceDetails(InvoiceDetails objInvoiceDetails)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertInvoiceDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@InvoiceDetailID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@InvoiceID", objInvoiceDetails.InvoiceID));
            cmd.Parameters.Add(new SqlParameter("@ItemID", objInvoiceDetails.ItemID));
            cmd.Parameters.Add(new SqlParameter("@Description", objInvoiceDetails.Description));
            cmd.Parameters.Add(new SqlParameter("@UnitCost", DataLayer.Decimal2Field(objInvoiceDetails.UnitCost)));
            cmd.Parameters.Add(new SqlParameter("@Quantity", DataLayer.Decimal2Field(objInvoiceDetails.Quantity)));
            //cmd.Parameters.Add(new SqlParameter("@Tax", DataLayer.Decimal2Field(objInvoiceDetails.Tax)));
            cmd.Parameters.Add(new SqlParameter("@ShippingCost", DataLayer.Decimal2Field(objInvoiceDetails.ShippingCost)));
            cmd.Parameters.Add(new SqlParameter("@LineTotal", DataLayer.Decimal2Field(objInvoiceDetails.LineTotal)));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", objInvoiceDetails.UserCreated));
            if (objInvoiceDetails.DeletedDate != null && objInvoiceDetails.DeletedDate != DateTime.MinValue)
                cmd.Parameters.Add(new SqlParameter("@DeletedDate", DataLayer.Date2Field(objInvoiceDetails.DeletedDate)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            if (intRows > 0)
            {
                objInvoiceDetails.InvoiceDetailID = DataLayer.Field2Int(cmd.Parameters["@InvoiceDetailID"].Value);
                return true;
            }
            else
            {
                objInvoiceDetails.InvoiceDetailID = -1;
                return false;
            }
        }

        public bool UpdateInvoiceDetails(InvoiceDetails objInvoiceDetails)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateInvoiceDetails";
            cmd.CommandType = CommandType.StoredProcedure;

            //cmd.Parameters.Add(new SqlParameter("@InvoiceDetailID", DataLayer.Int2Field(objInvoiceDetails.InvoiceDetailID)));
            cmd.Parameters.Add(new SqlParameter("@InvoiceID", DataLayer.Int2Field(objInvoiceDetails.InvoiceID)));
            cmd.Parameters.Add(new SqlParameter("@ItemID", DataLayer.Int2Field(objInvoiceDetails.ItemID)));
            cmd.Parameters.Add(new SqlParameter("@Description", objInvoiceDetails.Description));
            cmd.Parameters.Add(new SqlParameter("@UnitCost", DataLayer.Decimal2Field(objInvoiceDetails.UnitCost)));
            cmd.Parameters.Add(new SqlParameter("@Quantity", DataLayer.Decimal2Field(objInvoiceDetails.Quantity)));
            //cmd.Parameters.Add(new SqlParameter("@Tax", DataLayer.Decimal2Field(objInvoiceDetails.Tax)));
            cmd.Parameters.Add(new SqlParameter("@ShippingCost", DataLayer.Decimal2Field(objInvoiceDetails.ShippingCost)));
            cmd.Parameters.Add(new SqlParameter("@LineTotal", DataLayer.Decimal2Field(objInvoiceDetails.LineTotal)));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", objInvoiceDetails.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@DeletedDate", DataLayer.Date2Field(objInvoiceDetails.DeletedDate)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            if (intRows > 0)
                return true;
            else
                return false;
        }

        public bool InsertInvoice(Invoice objInvoice)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertInvoice";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@InvoiceID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            //prm = new SqlParameter("@InvoiceUID", SqlDbType.UniqueIdentifier);
            //prm.Direction = ParameterDirection.Output;
            //cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantID", objInvoice.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@CustomerID", objInvoice.CustomerID));
            cmd.Parameters.Add(new SqlParameter("@CustomerName", objInvoice.CustomerName));
            cmd.Parameters.Add(new SqlParameter("@Description", objInvoice.Address));
            cmd.Parameters.Add(new SqlParameter("@SentDate", DataLayer.Date2Field(objInvoice.SentDate)));
            cmd.Parameters.Add(new SqlParameter("@PaidDate", DataLayer.Date2Field(objInvoice.PaidDate)));
            cmd.Parameters.Add(new SqlParameter("@DueDate", DataLayer.Date2Field(objInvoice.DueDate)));
            cmd.Parameters.Add(new SqlParameter("@SubTotal", DataLayer.Decimal2Field(objInvoice.SubTotal)));
            cmd.Parameters.Add(new SqlParameter("@InvoiceTotal", DataLayer.Decimal2Field(objInvoice.InvoiceTotal)));
            cmd.Parameters.Add(new SqlParameter("@TaxTotal", DataLayer.Decimal2Field(objInvoice.TaxTotal)));
            cmd.Parameters.Add(new SqlParameter("@PaidtoDate", DataLayer.Decimal2Field(objInvoice.PaidtoDate)));
            cmd.Parameters.Add(new SqlParameter("@PONumber", objInvoice.PONumber));
            cmd.Parameters.Add(new SqlParameter("@StatusID", objInvoice.StatusID));
            cmd.Parameters.Add(new SqlParameter("@CustomInfo1", objInvoice.CustomInfo1));
            cmd.Parameters.Add(new SqlParameter("@CustomInfo2", objInvoice.CustomInfo2));
            cmd.Parameters.Add(new SqlParameter("@CustomInfo3", objInvoice.CustomInfo3));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", objInvoice.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@CustomerEmail", objInvoice.CustomerEmail));
            cmd.Parameters.Add(new SqlParameter("@ShippingAddress1", objInvoice.ShippingAddress1));
            cmd.Parameters.Add(new SqlParameter("@ShippingAddress2", objInvoice.ShippingAddress2));
            cmd.Parameters.Add(new SqlParameter("@ShippingCity", objInvoice.ShippingCity));
            cmd.Parameters.Add(new SqlParameter("@ShippingZip", objInvoice.ShippingZip));
            cmd.Parameters.Add(new SqlParameter("@ShippingState", objInvoice.ShippingState));
            cmd.Parameters.Add(new SqlParameter("@ShippingCountry", objInvoice.ShippingCountry));
            cmd.Parameters.Add(new SqlParameter("@TaxPercent", DataLayer.Decimal2Field(objInvoice.TaxPercent)));
            cmd.Parameters.Add(new SqlParameter("@ShippingTotal", DataLayer.Decimal2Field(objInvoice.ShippingTotal)));
            cmd.Parameters.Add(new SqlParameter("@DiscountPercent", DataLayer.Decimal2Field(objInvoice.DiscountPercent)));
            cmd.Parameters.Add(new SqlParameter("@DiscountAmount", DataLayer.Decimal2Field(objInvoice.DiscountAmount)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            if (intRows > 0)
            {
                objInvoice.InvoiceID = DataLayer.Field2Int(cmd.Parameters["@InvoiceID"].Value);
                //objInvoice.InvoiceUID = cmd.Parameters["@InvoiceUID"].Value.ToString();
                return true;
            }
            else
            {
                objInvoice.InvoiceID = -1;
                return false;
            }
        }

        public bool UpdateInvoice(Invoice objInvoice)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateInvoice";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@InvoiceID", DataLayer.Int2Field(objInvoice.InvoiceID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(objInvoice.MerchantID)));
            cmd.Parameters.Add(new SqlParameter("@CustomerID", objInvoice.CustomerID));
            cmd.Parameters.Add(new SqlParameter("@CustomerName", objInvoice.CustomerName));
            cmd.Parameters.Add(new SqlParameter("@Description", objInvoice.Address));
            cmd.Parameters.Add(new SqlParameter("@SentDate", DataLayer.Date2Field(objInvoice.SentDate)));
            cmd.Parameters.Add(new SqlParameter("@PaidDate", DataLayer.Date2Field(objInvoice.PaidDate)));
            cmd.Parameters.Add(new SqlParameter("@DeletedDate", DataLayer.Date2Field(objInvoice.DeletedDate)));
            cmd.Parameters.Add(new SqlParameter("@ArchivedDate", DataLayer.Date2Field(objInvoice.ArchivedDate)));
            cmd.Parameters.Add(new SqlParameter("@DueDate", DataLayer.Date2Field(objInvoice.DueDate)));
            cmd.Parameters.Add(new SqlParameter("@SubTotal", objInvoice.SubTotal));
            cmd.Parameters.Add(new SqlParameter("@InvoiceTotal", DataLayer.Decimal2Field(objInvoice.InvoiceTotal)));
            cmd.Parameters.Add(new SqlParameter("@TaxTotal", DataLayer.Decimal2Field(objInvoice.TaxTotal)));
            cmd.Parameters.Add(new SqlParameter("@PaidtoDate", DataLayer.Decimal2Field(objInvoice.PaidtoDate)));
            cmd.Parameters.Add(new SqlParameter("@PONumber", objInvoice.PONumber));
            cmd.Parameters.Add(new SqlParameter("@StatusID", DataLayer.Int2Field(objInvoice.StatusID)));
            cmd.Parameters.Add(new SqlParameter("@CustomInfo1", objInvoice.CustomInfo1));
            cmd.Parameters.Add(new SqlParameter("@CustomInfo2", objInvoice.CustomInfo2));
            cmd.Parameters.Add(new SqlParameter("@CustomInfo3", objInvoice.CustomInfo3));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", objInvoice.UserUpdated));
            cmd.Parameters.Add(new SqlParameter("@CustomerEmail", objInvoice.CustomerEmail));
            cmd.Parameters.Add(new SqlParameter("@ShippingAddress1", objInvoice.ShippingAddress1));
            cmd.Parameters.Add(new SqlParameter("@ShippingAddress2", objInvoice.ShippingAddress2));
            cmd.Parameters.Add(new SqlParameter("@ShippingCity", objInvoice.ShippingCity));
            cmd.Parameters.Add(new SqlParameter("@ShippingZip", objInvoice.ShippingZip));
            cmd.Parameters.Add(new SqlParameter("@ShippingState", objInvoice.ShippingState));
            cmd.Parameters.Add(new SqlParameter("@ShippingCountry", objInvoice.ShippingCountry));
            cmd.Parameters.Add(new SqlParameter("@TaxPercent", DataLayer.Decimal2Field(objInvoice.TaxPercent)));
            cmd.Parameters.Add(new SqlParameter("@ShippingTotal", DataLayer.Decimal2Field(objInvoice.ShippingTotal)));
            cmd.Parameters.Add(new SqlParameter("@DiscountPercent", DataLayer.Decimal2Field(objInvoice.DiscountPercent)));
            cmd.Parameters.Add(new SqlParameter("@DiscountAmount", DataLayer.Decimal2Field(objInvoice.DiscountAmount)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            if (intRows > 0)
                return true;
            else
                return false;
        }

        public DataSet SearchInvoices(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchInvoice";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }

        public Invoice lstSearchInvoice(Hashtable prms)
        {
            //SqlCommand cmd = new SqlCommand();
            //cmd.CommandText = "sp_SearchInvoice";
            //cmd.CommandType = CommandType.StoredProcedure;
            //DataLayer.AppendParamters(cmd, prms);

            IList<Invoice> list = new List<Invoice>();
            list = SearchInvoiceList(prms);

            if (list.Count > 0)
                return list[0];
            else
                return new Invoice();
        }

        public IList<Invoice> SearchInvoiceList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchInvoice";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
            IList<Invoice> list = new List<Invoice>();
            Invoice item = new Invoice();

            while (dr.Read())
            {
                item = new Invoice();

                item.InvoiceUID = dr["UID"].ToString();
                item.Address = dr["Description"].ToString();
                item.CustomerName = dr["CustomerName"].ToString();
                item.CustomerEmail = dr["CustomerEmail"].ToString();
                item.CustomInfo1 = dr["CustomInfo1"].ToString();
                item.CustomInfo2 = dr["CustomInfo2"].ToString();
                item.CustomInfo3 = dr["CustomInfo3"].ToString();
                item.UserCreated = dr["UserCreated"].ToString();
                item.UserUpdated = dr["UserUpdated"].ToString();

                item.InvoiceID = DataLayer.Field2Int(dr["InvoiceID"]);
                item.CustomerID = dr["CustomerID"].ToString();
                item.MerchantID = DataLayer.Field2Int(dr["MerchantID"]);
                item.PONumber = dr["PONumber"].ToString();
                item.StatusID = DataLayer.Field2Int(dr["StatusID"]);
                item.MerchantKey = dr["MerchantKey"].ToString();

                item.DeletedDate = DataLayer.Field2Date(dr["DeletedDate"]);
                item.ArchivedDate = DataLayer.Field2Date(dr["ArchivedDate"]);
                item.InvoiceDate = DataLayer.Field2Date(dr["InvoiceDate"]);
                item.PaidDate = DataLayer.Field2Date(dr["PaidDate"]);
                item.SentDate = DataLayer.Field2Date(dr["SentDate"]);
                item.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                item.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                item.DueDate = DataLayer.Field2Date(dr["DueDate"]);

                item.InvoiceDetails = this.GetInvoiceDetails(prms);

                item.InvoiceTotal = DataLayer.Field2Dec(dr["InvoiceTotal"].ToString());
                item.PaidtoDate = DataLayer.Field2Dec(dr["PaidtoDate"].ToString());
                item.SubTotal = DataLayer.Field2Dec(dr["SubTotal"].ToString());
                item.TaxTotal = DataLayer.Field2Dec(dr["TaxTotal"].ToString());
                item.ShippingAddress1 = dr["ShippingAddress1"].ToString();
                item.ShippingAddress2 = dr["ShippingAddress2"].ToString();
                item.ShippingCity = dr["ShippingCity"].ToString();
                item.ShippingZip = dr["ShippingZip"].ToString();
                item.ShippingState = dr["ShippingState"].ToString();
                item.ShippingCountry = dr["ShippingCountry"].ToString();
                item.TaxPercent = DataLayer.Field2Dec(dr["TaxPercent"]);
                item.ShippingTotal = DataLayer.Field2Dec(dr["ShippingTotal"]);
                item.DiscountPercent = DataLayer.Field2Dec(dr["DiscountPercent"]);
                item.DiscountAmount = DataLayer.Field2Dec(dr["DiscountAmount"]);

                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<InvoiceDetails> GetInvoiceDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchInvoiceDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
            IList<InvoiceDetails> list = new List<InvoiceDetails>();
            InvoiceDetails item = null;

            while (dr.Read())
            {
                item = new InvoiceDetails();

                item.InvoiceDetailUID = dr["UID"].ToString();
                item.InvoiceDetailID = DataLayer.Field2Int(dr["InvoiceDetailID"]);
                item.InvoiceID = DataLayer.Field2Int(dr["InvoiceID"]);
                item.ItemID = DataLayer.Field2Int(dr["ItemID"]);
                item.Description = dr["Description"].ToString();
                item.Quantity = DataLayer.Field2Int(dr["Quantity"]);
                item.UnitCost = DataLayer.Field2Dec(dr["UnitCost"]);
                item.LineTotal = DataLayer.Field2Dec(dr["LineTotal"]);
                //item.Tax = DataLayer.Field2Dec(dr["Tax"].ToString());
                item.ShippingCost = DataLayer.Field2Dec(dr["ShippingCost"]);
                item.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                item.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
                item.UserCreated = dr["UserCreated"].ToString();
                item.UserUpdated = dr["UserUpdated"].ToString();
                item.DeletedDate = DataLayer.Field2Date(dr["DeletedDate"]);

                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public DataView SearchInvoicesPaging(Hashtable prms, int PageSize, int CurrentPage)
        {
            if (prms == null)
                return null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchInvoice_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
            DataView dv = ds.Tables[0].DefaultView;

            return dv;
        }

        public int SearchInvoicesPagingCount(Hashtable prms, int PageSize, int CurrentPage)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchInvoice_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringTransDB());
            return Convert.ToInt32(rows);
        }

        public DataSet GetInvoicePaymentHistory(string InvoiceID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchInvoicePayment";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@InvoiceID", InvoiceID));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());
        }



        //New Procedures for MerchantNotes

        public IDictionary<string, MerchantNoteCodes> LoadMerchantNoteCodes(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantNoteCodes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IDictionary<string, MerchantNoteCodes> list = new Dictionary<string, MerchantNoteCodes>();
            MerchantNoteCodes objMNCodes;

            while (dr.Read())
            {
                objMNCodes = new MerchantNoteCodes();
                objMNCodes.Description = dr["Description"].ToString();
                objMNCodes.MerchantCodeUID = dr["UID"].ToString();
                objMNCodes.TypeDesc = dr["TypeDesc"].ToString();
                objMNCodes.Type = dr["Type"].ToString();
                objMNCodes.NoteID = dr["NoteID"].ToString();
                objMNCodes.Email_Agent = Convert.ToBoolean(dr["Email_Agent"]);
                objMNCodes.View_Agent = Convert.ToBoolean(dr["View_Agent"]);
                objMNCodes.View_Bank = Convert.ToBoolean(dr["View_Bank"]);
                objMNCodes.View_MPSAll = Convert.ToBoolean(dr["View_MPSAll"]);
                list.Add(objMNCodes.MerchantCodeUID, objMNCodes);
            }

            dr.Close();
            return list;
        }

        public void InsertMerchantNotes(MerchantNotes objMerchantNotes)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(objMerchantNotes.MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@Subject", objMerchantNotes.Subject));
            cmd.Parameters.Add(new SqlParameter("@Notes", objMerchantNotes.Notes));
            cmd.Parameters.Add(new SqlParameter("@Complaint", false));
            cmd.Parameters.Add(new SqlParameter("@RepeatIssue", false));
            cmd.Parameters.Add(new SqlParameter("@RequiresCallback", objMerchantNotes.RequiresCallback));
            //cmd.Parameters.Add(new SqlParameter("@IsPrivate", objMerchantNotes.IsPrivate));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", objMerchantNotes.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@View_Bank", objMerchantNotes.View_Bank));
            cmd.Parameters.Add(new SqlParameter("@Email_Agent", objMerchantNotes.Email_Agent));
            cmd.Parameters.Add(new SqlParameter("@View_MPSAll", objMerchantNotes.View_MPSAll));
            cmd.Parameters.Add(new SqlParameter("@View_Agent", objMerchantNotes.View_Agent));
            cmd.Parameters.Add(new SqlParameter("@View_Merchant", objMerchantNotes.View_Merchant));
            //PXP-2959
            if (!string.IsNullOrEmpty(objMerchantNotes.NoteID))
            {
                cmd.Parameters.Add(new SqlParameter("@NoteID", objMerchantNotes.NoteID));
            }
            if (!string.IsNullOrEmpty(objMerchantNotes.TicketID) && CommonUtility.Util.if_i(objMerchantNotes.TicketID, 0) > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@TicketID", DataLayer.Int2Field(objMerchantNotes.TicketID)));
            }

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void InsertAgentNote(int condition_detail_id, string AgentNote)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentNote";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ConditionDetailID", condition_detail_id));
            cmd.Parameters.Add(new SqlParameter("@AgentNote", AgentNote));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void InsertMerchantNotesLegalName(MerchantNotes objMerchantNotes)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantNotesLegalName";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(objMerchantNotes.MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@Subject", objMerchantNotes.Subject));
            cmd.Parameters.Add(new SqlParameter("@Notes", objMerchantNotes.Notes));
            cmd.Parameters.Add(new SqlParameter("@Complaint", false));
            cmd.Parameters.Add(new SqlParameter("@RepeatIssue", false));
            cmd.Parameters.Add(new SqlParameter("@RequiresCallback", objMerchantNotes.RequiresCallback));
            //cmd.Parameters.Add(new SqlParameter("@IsPrivate", objMerchantNotes.IsPrivate));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", objMerchantNotes.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@View_Bank", objMerchantNotes.View_Bank));
            cmd.Parameters.Add(new SqlParameter("@Email_Agent", objMerchantNotes.Email_Agent));
            cmd.Parameters.Add(new SqlParameter("@View_MPSAll", objMerchantNotes.View_MPSAll));
            cmd.Parameters.Add(new SqlParameter("@View_Agent", objMerchantNotes.View_Agent));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void InsertTicketMerchantNotes(MerchantNotes objMerchantNotes)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertTicketMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(objMerchantNotes.MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@Subject", objMerchantNotes.Subject));
            cmd.Parameters.Add(new SqlParameter("@Notes", objMerchantNotes.Notes));
            cmd.Parameters.Add(new SqlParameter("@RequiresCallback", objMerchantNotes.RequiresCallback));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", objMerchantNotes.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@TicketID", DataLayer.Int2Field(objMerchantNotes.TicketID)));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void UpdateMerchantNotes(MerchantNotes objMerchantNotes)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", DataLayer.UID2Field(objMerchantNotes.UID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(objMerchantNotes.MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@RequiresCallback", objMerchantNotes.RequiresCallback));
            //cmd.Parameters.Add(new SqlParameter("@IsPrivate", objMerchantNotes.IsPrivate));
            cmd.Parameters.Add(new SqlParameter("@View_Bank", objMerchantNotes.View_Bank));
            cmd.Parameters.Add(new SqlParameter("@Email_Agent", objMerchantNotes.Email_Agent));
            cmd.Parameters.Add(new SqlParameter("@View_MPSAll", objMerchantNotes.View_MPSAll));
            cmd.Parameters.Add(new SqlParameter("@View_Agent", objMerchantNotes.View_Agent));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", objMerchantNotes.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }



        //New Procedures for ETFMerchants

        public DataSet GetETFDetails(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_LoadETFDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetETFMerchants(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchETFMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public ETF GetETFMerchant(string ETFUID, string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchETFMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ETFUID", DataLayer.UID2Field(ETFUID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            ETF objETF = null;

            while (dr.Read())
            {
                objETF = new ETF();
                objETF.UID = dr["UID"].ToString();
                objETF.ETFID = dr["ETFID"].ToString();
                objETF.MerchantAppUID = dr["MerchantAppUID"].ToString();
                objETF.MerchantID = dr["ID"].ToString();
                objETF.DBAName = dr["DBA"].ToString();
                objETF.MerchantClosureCodeUID = dr["MerchantClosureCodeUID"].ToString();
                objETF.ETFStatusUID = dr["StatusUID"].ToString();
                objETF.ETFStatus = dr["Status"].ToString();
                objETF.SuggestedETF = DataLayer.Field2Dec(dr["SuggestedETF"]);
                objETF.ActualETF = DataLayer.Field2Dec(dr["ActualETF"]);
                objETF.AvgMonthlyFees = DataLayer.Field2Dec(dr["AvgMonthlyFees"]);
                objETF.Balance = DataLayer.Field2Dec(dr["Balance"]);
                objETF.ContractMonths = DataLayer.Field2Int(dr["ContractMonths"]);
                objETF.RemainingMonths = DataLayer.Field2Int(dr["RemainingMonths"]);
                objETF.ApprovedDate = DataLayer.Field2Date(dr["ApprovedDate"]);
                //objETF.ETFApprovedDate = DataLayer.Field2Date(dr["ETFApprovedDate"]);
                objETF.UserCreated = dr["UserCreated"].ToString();
                objETF.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                objETF.UserUpdated = dr["UserUpdated"].ToString();
                objETF.DateUpdated = DataLayer.Field2Date(dr["DateUpdated"]);
            }

            dr.Close();
            return objETF;
        }

        public bool UpdateETFMerchant(ETF objETF)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateETFMerchant";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ETFUID", DataLayer.UID2Field(objETF.UID)));
            cmd.Parameters.Add(new SqlParameter("@ETFID", DataLayer.UID2Field(objETF.ETFID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(objETF.MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", DataLayer.UID2Field(objETF.ETFStatusUID)));
            cmd.Parameters.Add(new SqlParameter("@SuggestedETF", DataLayer.Decimal2Field(objETF.SuggestedETF)));
            cmd.Parameters.Add(new SqlParameter("@ActualETF", DataLayer.Decimal2Field(objETF.ActualETF)));
            cmd.Parameters.Add(new SqlParameter("@AvgMonthlyFees", DataLayer.Decimal2Field(objETF.AvgMonthlyFees)));
            cmd.Parameters.Add(new SqlParameter("@ContractMonths", DataLayer.Int2Field(objETF.ContractMonths)));
            cmd.Parameters.Add(new SqlParameter("@RemainingMonths", DataLayer.Int2Field(objETF.RemainingMonths)));
            cmd.Parameters.Add(new SqlParameter("@Balance", DataLayer.Decimal2Field(objETF.Balance)));
            //cmd.Parameters.Add(new SqlParameter("@ApprovedDate", DataLayer.Date2Field(objETF.ApprovedDate)));
            //cmd.Parameters.Add(new SqlParameter("@DateUpdated", DataLayer.Date2Field(objETF.DateUpdated)));
            //cmd.Parameters.Add(new SqlParameter("@ETFApprovedDate", DataLayer.Date2Field(objETF.ETFApprovedDate)));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", objETF.UserUpdated));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return (intRows > 0);
        }

        public void LoadCancelledAccounts()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_LoadCancelledAccounts";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public decimal GetSuggestedEtf(int ID, int ContractMonths)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetSuggestedETF";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ZID", ID));
            cmd.Parameters.Add(new SqlParameter("@ContractMonths", ContractMonths));

            decimal ds = Convert.ToDecimal(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
            return ds;
        }

        //public IList<ETFStatusHistory> GetETFStatus(Hashtable prms)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_GetETFStatusHistory";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);

        //    SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

        //    IList<ETFStatusHistory> list = new List<ETFStatusHistory>();
        //    ETFStatusHistory item = null;

        //    while (dr.Read())
        //    {
        //        item = new ETFStatusHistory();
        //        item.ETFUID = dr["ETFUID"].ToString();
        //        item.ETFID = dr["ETFID"].ToString();
        //        item.StatusUID = dr["StatusUID"].ToString();
        //        item.Status = dr["Status"].ToString();
        //        item.UserCreated = dr["UserCreated"].ToString();
        //        item.StatusChangedDate = Convert.ToDateTime(dr["StatusChangedDate"]);
        //        item.UserUID = dr["UserUID"].ToString();
        //        list.Add(item);
        //    }

        //    dr.Close();
        //    return list;
        //}

        public DataSet GetETFStatusHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetETFStatusHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public IList<GenericListItem> GetMerchantMIDs(string merchantappuid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCorporateSubs";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ParentUID", merchantappuid));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();

                item.ItemText = dr["SettlePlatformMid"].ToString();
                item.ItemValue = dr["SettlePlatformMid"].ToString();

                list.Add(item);
            }

            dr.Close();
            return list;
        }



        //New Procedures for MerchantPCI 

        public int InsertMerchantPCI(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantPCI";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            return intRows;
        }

        public int UpdateMerchantPCI(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantPCI";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            return intRows;
        }

        public bool UpdateMerchantPCIStatus()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantPCIStatus_90Days";
            cmd.CommandType = CommandType.StoredProcedure;
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return (intRows > 0);
        }

        public DataSet GetMerchantPCI(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantPCI_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }



        //New Procedures for Alerts

        public DataTable GetBatchDepositMerchants(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Alert_BatchDepositMerchant";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return dt;
        }

        public DataTable GetChargebackCaseAuto(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "dbo.sp_Alert_CBCaseAuto";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());
            return dt;
        }

        public DataSet GetCreditCardBatchReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Alert_CreditCardBatch";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
            return ds;
        }

        public DataSet GetNoActivityAlert()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Alert_NoActivity";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
            return ds;
        }

        public DataSet GetLowActivityAlert()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Alert_LowActivity";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
            return ds;
        }

        public DataSet GetHighSalesDay()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Alert_HighSalesDay";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
            return ds;
        }

        public DataSet GetActiveMerchant()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Alert_ActiveMerchant";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
            return ds;
        }

        public DataSet GetApprovedVolumeWarning()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_Alert_ApprovedVolume";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
            return ds;
        }

        public DataSet GetCurrentPending(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportCurrentPendingAccounts";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetPendingHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportSalesPendingHistoryAccounts";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetSalesOfficeActivity(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportSalesOfficeActivity";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
            return ds;
        }

        public DataSet GetLeadActivity(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportLeadActivity";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public DataSet GetPipelineStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ReportPipelineStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public SqlDataReader GetMerchantFXPDailyDigest(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetFraudXPReviewTransactions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }

        public string CheckActivationCode(string ActivationCode, string ZID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckActivationCode";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ActivationCode", ActivationCode));

            if (ZID != string.Empty)
                cmd.Parameters.Add(new SqlParameter("@MerchantID", ZID));

            SqlParameter prm = new SqlParameter("@ErrorString", SqlDbType.VarChar, 250);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            string ErrorString = string.Empty;

            int rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (cmd.Parameters["@ErrorString"].Value != null)
                ErrorString = cmd.Parameters["@ErrorString"].Value.ToString();

            return ErrorString;
        }

        public bool DisablePayPalBillingID(int MerchantID, string PayPalBillingID)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DisablePayPalBillingID";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();
                prms.Add("@MerchantID", MerchantID);
                prms.Add("@PayPalBillingID", PayPalBillingID);

                DataLayer.AppendParamters(cmd, prms);

                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                if (rows > 0)
                    return true;
                else
                    return false;
            }
            catch (SqlException exc)
            {
                return false;
            }
        }

        public int UpdateMerchantUWNotes(string MerchantAppUID, string Notes)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantUWNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@Notes", Notes));

            int intRows;
            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception exc)
            {
                throw exc;
            }
            return intRows;
        }

        public IList<GenericListItem> GetMerchantUWNotes(string MerchantAppUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantUWNotes";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();

                item.ItemText = dr["Notes"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetMerchantUWEmailBody(string MerchantAppUID, string Queue)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantUWEmailBody";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));

            if (Queue == "SS" || Queue == "CU") // changed the status queue from AP to RM
                cmd.Parameters.Add(new SqlParameter("@type", Queue));

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();

                item.ItemText = dr["Email"].ToString();
                item.ItemValue = dr["AllInfoReceived"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public int UpdateMerchantUWNotes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantUWNotes";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            int intRows;
            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception exc)
            {
                throw exc;
            }
            return intRows;
        }

        public IList<GenericListItem> GetShippingServices(Hashtable prms)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public int UpdateMerchantUsers(string merchantAppUID, string roleUID, string userUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantUsers";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", merchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@RoleUID", roleUID));

            if (userUID.Length > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@UserUID", userUID));
            }
            int intRows = Convert.ToInt32(DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild()));
            return intRows;
        }

        //public void LoadGatewayModes(Hashtable prms)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_ReportCurrentPendingAccounts";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    DataLayer.AppendParamters(cmd, prms);
        //    DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        //    return ds;
        //}

        public void FillEnabledFXPRules(MerchantApp app)
        {
            if (app != null)
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "sp_SelectFraudXPRules";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MerchantID", app.ID);

                app.FXPRuleSets.Clear();

                using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
                {
                    int merchantId = int.Parse(app.ID);
                    int prevRuleSetId = 0;
                    int curRuleSetId = 0;
                    FXPRuleSet ruleset = null;

                    while (dr.Read())
                    {
                        curRuleSetId = int.Parse(dr["RuleSetID"].ToString());

                        if (prevRuleSetId != curRuleSetId)
                        {
                            if (ruleset != null)
                            {
                                app.FXPRuleSets.Add(ruleset);
                                ruleset = null;
                            }

                            //create new rule set
                            ruleset = new FXPRuleSet();
                            ruleset.RuleSetID = curRuleSetId;
                            ruleset.Sequence = int.Parse(dr["SequenceID"].ToString());
                            ruleset.MerchantID = merchantId;
                            ruleset.Enabled = bool.Parse(dr["IsEnabled"].ToString());
                            ruleset.Action = int.Parse(dr["ActionStatusID"].ToString());
                        }

                        FXPRule rule = new FXPRule();
                        rule.RuleID = int.Parse(dr["RuleID"].ToString());
                        rule.FilterID = int.Parse(dr["FilterID"].ToString());
                        rule.Filter = (FilterType)rule.FilterID;
                        rule.FilterKey = DataFXPFilter._FXPKeys[rule.Filter];
                        rule.Operator = byte.Parse(dr["OperatorID"].ToString());
                        rule.ResponseCode = dr["ResponseCode"].ToString();
                        rule.Threshold = dr["Threshold"];
                        rule.ThresholdType = (DataType)dr["DataTypeID"];
                        rule.GlobalEnabled = true;
                        rule.PaymentType = (FraudXPPaymentType)int.Parse(dr["PaymentTypeID"].ToString());

                        ruleset.FXPRules.Add(rule);
                        prevRuleSetId = curRuleSetId;
                    }

                    dr.Close();

                    if (ruleset != null)
                    {
                        app.FXPRuleSets.Add(ruleset);
                    }
                }

            }
        }

        public void FillAllFXPRules(MerchantApp app)
        {
            if (app != null)
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "sp_SelectAllFraudXPRules";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MerchantID", app.ID);

                app.FXPRuleSets.Clear();

                using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
                {
                    int merchantId = int.Parse(app.ID);
                    int prevRuleSetId = 0;
                    int curRuleSetId = 0;
                    FXPRuleSet ruleset = null;

                    while (dr.Read())
                    {
                        curRuleSetId = int.Parse(dr["RuleSetID"].ToString());

                        if (prevRuleSetId != curRuleSetId)
                        {
                            if (ruleset != null)
                            {
                                app.FXPRuleSets.Add(ruleset);
                                ruleset = null;
                            }

                            //create new rule set
                            ruleset = new FXPRuleSet();
                            ruleset.RuleSetID = curRuleSetId;
                            ruleset.Sequence = int.Parse(dr["SequenceID"].ToString());
                            ruleset.MerchantID = merchantId;
                            ruleset.Enabled = bool.Parse(dr["IsEnabled"].ToString());
                            ruleset.Action = int.Parse(dr["ActionStatusID"].ToString());
                        }

                        FXPRule rule = new FXPRule();
                        rule.RuleID = int.Parse(dr["RuleID"].ToString());
                        rule.FilterID = int.Parse(dr["FilterID"].ToString());
                        rule.Filter = (FilterType)rule.FilterID;
                        rule.FilterKey = DataFXPFilter._FXPKeys[rule.Filter];
                        rule.Operator = byte.Parse(dr["OperatorID"].ToString());
                        rule.ResponseCode = dr["ResponseCode"].ToString();
                        rule.Threshold = dr["Threshold"];
                        rule.ThresholdType = (DataType)dr["DataTypeID"];
                        rule.GlobalEnabled = true;

                        ruleset.FXPRules.Add(rule);
                        prevRuleSetId = curRuleSetId;
                    }

                    dr.Close();

                    if (ruleset != null)
                    {
                        app.FXPRuleSets.Add(ruleset);
                    }
                }

            }
        }

        /// <summary>
        /// Get all rules that are enabled and advanced
        /// </summary>
        /// <param name="app"></param>
        public void FillMerchantAppFXP(MerchantApp app)
        {
            this.FillMerchantAppOnFXPEnable(app, 1, 0);
        }

        /// <summary>
        /// Get all rules regardless of whether the rule is enabled or basic.
        /// </summary>
        /// <param name="app"></param>
        public void FillMerchantAppFXPAll(MerchantApp app, FraudXPPaymentType paymenttype)
        {
            this.FillMerchantAppOnFXPEnable(app, -1, -1, paymenttype);
        }

        public void FillMerchantAppFXPAll(MerchantApp app)
        {
            this.FillMerchantAppOnFXPEnable(app, -1, -1, FraudXPPaymentType.CC);
        }

        public void FillMerchantAppFXPBasic(MerchantApp app)
        {
            this.FillMerchantAppFXP(app, -1, -1);
        }

        /// <summary>
        /// Gets all fraud rules for that merchant
        /// </summary>
        /// <param name="app"></param>
        /// <param name="LoadAllRules">if true, returns all rules. if false, only returns rules that are enabled.</param>
        private void FillMerchantAppOnFXPEnable(MerchantApp app, int IsEnabled, int IsBasic)
        {
            this.FillMerchantAppOnFXPEnable(app, IsEnabled, IsBasic, FraudXPPaymentType.CC);
        }

        private void FillMerchantAppOnFXPEnable(MerchantApp app, int IsEnabled, int IsBasic, FraudXPPaymentType ePaymentType)
        {
            //if we retrieved a MerchantApp record and the MErchantApp has FraudXPOn
            //then retrieve the Merchant FraudXP filters
            if (app != null)
            {
                if ((ePaymentType == FraudXPPaymentType.CC && app.FraudXPOn) || (ePaymentType == FraudXPPaymentType.ACH && app.ACHGuardOn))
                    FillMerchantAppFXP(app, IsEnabled, IsBasic, ePaymentType);
            }
        }

        private void FillMerchantAppFXP(MerchantApp app, int IsEnabled, int IsBasic)
        {
            this.FillMerchantAppFXP(app, IsEnabled, IsBasic, FraudXPPaymentType.CC);
        }

        private void FillMerchantAppFXP(MerchantApp app, int IsEnabled, int IsBasic, FraudXPPaymentType ePaymentType)
        {
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_SelectFXPFilters";
            cmd.CommandType = CommandType.StoredProcedure;

            if (IsBasic >= 0)
            {
                cmd.Parameters.AddWithValue("@Basic", IsBasic);
            }

            if (IsEnabled >= 0)
            {
                cmd.Parameters.AddWithValue("@Enabled", CommonUtility.Util.if_b(IsEnabled, false));
            }

            if (ePaymentType != FraudXPPaymentType.NotSet)
            {
                cmd.Parameters.AddWithValue("@PaymentTypeID", (int)ePaymentType);
            }


            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());

            //since FillMerchantAppFXP is a public method, a developer can call this method
            //and pass in a merchant app that already has FraudFilters populated. this can
            //cause a bug so we'll need to clear the Fraud filters for the merchant before
            //populating the Fraud filters
            app.FraudFilters.Clear();

            while (dr.Read())
            {
                FXPMerchantFilter fxpFilter = new FXPMerchantFilter();

                fxpFilter.Filter = (FilterType)DataLayer.Field2Int(dr["ID"]);
                fxpFilter.FilterName = DataLayer.Field2Str(dr["FilterName"]);
                fxpFilter.ResponseCode = DataLayer.Field2Str(dr["ResponseCode"]);
                fxpFilter.ThresholdType = (DataType)DataLayer.Field2Int(dr["DataTypeID"]);
                fxpFilter.Sequence = DataLayer.Field2Int(dr["DefaultSequence"]);
                fxpFilter.FilterID = DataLayer.Field2Int(dr["ID"]);
                fxpFilter.GlobalEnabled = DataLayer.Field2Bool(dr["GlobalEnabled"]);

                app.AddFraudFilter(DataLayer.Field2Str(dr["KeyName"]), fxpFilter);
            }

            dr.Close();
        }

        public int UpdateMerchantAlertContact(int alertId, int merchantId, int contactEmailId, bool enabled)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAlertContact";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@AlertID", alertId));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantId));
            cmd.Parameters.Add(new SqlParameter("@ContactEmailID", contactEmailId));
            cmd.Parameters.Add(new SqlParameter("@Enabled", enabled));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }


        public int UpdateMerchantContactAlerts(int alertId, int merchantId, string updateIds, bool enabled)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantContactAlerts";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@AlertID", alertId));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantId));
            cmd.Parameters.Add(new SqlParameter("@ContactEmailIDs", updateIds));
            cmd.Parameters.Add(new SqlParameter("@Enabled", enabled));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        //PXP-10890:Sanidhya
        public int UpdateMerchantSubscriptionAlerts(string alertIDList, int merchantId, bool enabled, bool isOnlyPrimaryEmail, bool IsSubscribe, string emailList)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantSubscriptionAlerts";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@AlertIDList", alertIDList));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantId));
            cmd.Parameters.Add(new SqlParameter("@Enabled", enabled));
            cmd.Parameters.Add(new SqlParameter("@EmailAddressList", emailList));
            cmd.Parameters.Add(new SqlParameter("@IsOnlyPrimaryEmail", isOnlyPrimaryEmail));
            cmd.Parameters.Add(new SqlParameter("@IsSubscription", IsSubscribe));
            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public int DeleteMerchantAlertContact(int alertId, int merchantId, int contactEmailId)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteMerchantAlertContact";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@AlertID", alertId));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantId));
            cmd.Parameters.Add(new SqlParameter("@ContactEmailID", contactEmailId));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public IList<GenericListItem> GetFXPFilters()
        {
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_SelectFXPFilters";
            cmd.CommandType = CommandType.StoredProcedure;

            List<GenericListItem> list = new List<GenericListItem>();

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                while (rdr.Read())
                    list.Add(new GenericListItem() { ItemText = rdr["FilterName"].ToString(), ItemValue = rdr["ID"].ToString(), Selected = false });

                rdr.Close();
            }

            //sort by 
            list.Sort((p1, p2) => string.Compare(p1.ItemText, p2.ItemText, true));

            return list;
        }
        //To get Merchantusers for all merchants by given RoleUID
        public SqlDataReader GetMerchantUsersByRole(string roleUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantUsers";
            cmd.CommandType = CommandType.StoredProcedure;

            if (roleUID.Length > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@RoleUID", roleUID));
            }

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }

        public User GetMerchantUser(string merchantAppUID, string roleUID)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_GetMerchantUser";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", merchantAppUID));
                cmd.Parameters.Add(new SqlParameter("@RoleUID", roleUID));

                using (SqlDataReader reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    if (reader.Read())
                    {
                        return new User()
                        {
                            FirstName = DataLayer.Field2Str(reader["FirstName"]),
                            LastName = DataLayer.Field2Str(reader["LastName"]),
                            UserName = DataLayer.Field2Str(reader["UserName"]),
                            Email = DataLayer.Field2Str(reader["Email"])
                        };
                    }
                }
            }
            return null;
        }

        public PrivateLabel GetSelectedPrivateLabel(string PL)
        {
            string PrivateLabelUID = string.Empty;
            PrivateLabel CurrentPrivateLabel = null;

            if (PL.IndexOf("SECUREDACH") != -1)
                PrivateLabelUID = PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_SECUREDACH;
            else if (PL.IndexOf("AMCARD") != -1)
                PrivateLabelUID = PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_AVANTUSMERCHANTSOLUTIONS;
            else if (PL.IndexOf("BLUE-DOG") != -1)
                PrivateLabelUID = PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_BLUEDOG;
            else if (PL.IndexOf("CAPO") != -1)
                PrivateLabelUID = PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_CAPO;
            else if (PL.IndexOf("MCALLISTER") != -1)
                PrivateLabelUID = PaymentXP.BusinessObjects.PrivateLabel.PRIVATELABEL_MCALLISTER;

            if (!string.IsNullOrEmpty(PrivateLabelUID))
                CurrentPrivateLabel = PaymentXP.DataObjects.DataAccess.DataMerchantAppDao.GetPrivateLabel(PrivateLabelUID);

            return CurrentPrivateLabel;
        }

        //Conditional Approved Merchants
        public static DataSet GetConditionalApprovedMerchants(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectConditionalApprovedMerchantApp";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable SelectMerchantAppsByUser(string UserUID)
        {
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_SelectMerchantAppsByUser";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserUID", UserUID);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        public bool CheckMultiLinkInfoV2(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckMultiLinkAccountV2";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlParameter prm = new SqlParameter("@isMultiLink", SqlDbType.Bit);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            //return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return DataLayer.Field2Bool(cmd.Parameters["@isMultiLink"].Value);
        }

        /// <summary>
        /// Returns list of Portals that Merchant has subscribed to [PaymentXp, Merchant Portal, etc.]
        /// </summary>
        /// <param name="merchantApp"></param>
        /// <returns></returns>
        public IList<UserPortal> GetSubscribedPortals(MerchantApp merchantApp, bool forceRefresh)
        {
            if (merchantApp == null) { throw new ArgumentNullException("merchantApp is Null"); }

            if (merchantApp.SubscribedPortals == null)
            {
                return GetSubscribedPortals(merchantApp);
            }
            else
            {
                if (forceRefresh)
                {
                    return GetSubscribedPortals(merchantApp);
                }
                else
                {
                    return merchantApp.SubscribedPortals;
                }
            }
        }

        private IList<UserPortal> GetSubscribedPortals(MerchantApp merchantApp)
        {
            Hashtable dataUserPrms = new Hashtable();
            dataUserPrms.Add("@UserName", merchantApp.ID);
            IList<User> users = DataUser.GetInstance().GetUsers(dataUserPrms);

            if (users == null || users.Count == 0) { return null; /*throw new System.Exception("No Users Found");*/ }

            Hashtable prms = new Hashtable();
            prms.Add("@UserUID", users[0].UID);

            return DataUser.GetInstance().GetUserPortals(prms);
        }

        public int SaveMerchantAppFXPRuleSet(FXPRuleSet rs, string user)
        {
            int rowsAffected = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;

            if (rs.RuleSetID == 0)
            {
                cmd.CommandText = "sp_InsertFraudXPRuleSet";

                cmd.Parameters.Add(new SqlParameter("@StatusID", rs.Action));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", rs.MerchantID));
                cmd.Parameters.Add(new SqlParameter("@FilterID", rs.FXPRules[0].FilterID));
                cmd.Parameters.Add(new SqlParameter("@OperatorID", rs.FXPRules[0].Operator));
                cmd.Parameters.Add(new SqlParameter("@Threshold", rs.FXPRules[0].Threshold));
                cmd.Parameters.Add(new SqlParameter("@IsEnabled", rs.Enabled));
                cmd.Parameters.Add(new SqlParameter("@UserCreated", user));

                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
            else
            {
                cmd.CommandText = "sp_UpdateFraudXPRuleSet";

                //update rule set first
                cmd.Parameters.Add(new SqlParameter("@RuleSetID", rs.RuleSetID));
                cmd.Parameters.Add(new SqlParameter("@StatusID", rs.Action));
                cmd.Parameters.Add(new SqlParameter("@IsEnabled", rs.Enabled));

                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

                foreach (FXPRule rule in rs.FXPRules)
                {
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add(new SqlParameter("@RuleID", rule.RuleID));
                    cmd.Parameters.Add(new SqlParameter("@FilterID", rule.FilterID));
                    cmd.Parameters.Add(new SqlParameter("@OperatorID", rule.Operator));
                    cmd.Parameters.Add(new SqlParameter("@Threshold", rule.Threshold));
                    cmd.Parameters.Add(new SqlParameter("@UserCreated", user));

                    cmd.CommandText = "sp_UpdateFraudXPRule";

                    rowsAffected += DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
                }
            }

            return rowsAffected;
        }

        public DataSet GetVerticalMarkets(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectVerticalMarkets";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public int InsertMerchantVerticalData(string merchantid, string VerticalMarketID, string userid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertVerticalMarkets";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@VerticalMarketID", VerticalMarketID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantid));
            cmd.Parameters.Add(new SqlParameter("@userid", userid));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public int DeleteMerchantVerticalData(string merchantId, string VerticalMarketID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteVerticalMarkets";
            cmd.CommandType = CommandType.StoredProcedure;

            if (VerticalMarketID != string.Empty)
                cmd.Parameters.Add(new SqlParameter("@VerticalMarketID", VerticalMarketID));

            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantId));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void GetFXPSetting(MerchantApp app)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAppFXPSetting";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MerchantID", app.ID);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                while (rdr.Read())
                {
                    app.FraudXPSetting.ReviewAction = (FXPReviewAction)int.Parse(rdr["ReviewAction"].ToString());
                    app.FraudXPSetting.ReviewExpiration = int.Parse(rdr["ReviewExpiration"].ToString());
                }

                rdr.Close();
            }
        }

        public bool UpdateFXPSetting(MerchantApp app)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAppFXPSetting";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MerchantID", app.ID);
            cmd.Parameters.AddWithValue("@ReviewAction", app.FraudXPSetting.ReviewAction.GetHashCode());
            cmd.Parameters.AddWithValue("@ReviewExpiration", app.FraudXPSetting.ReviewExpiration);

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB()) > 0;
        }

        public int DeleteMerchantAppFXPRuleSet(FXPRuleSet rs, string user)
        {
            int rowsAffected = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;

            if (rs.RuleSetID > 0)
            {
                cmd.CommandText = "sp_DeleteFraudXPRuleSet";

                cmd.Parameters.Add(new SqlParameter("@FraudXPRuleSetID", rs.RuleSetID));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", rs.MerchantID));

                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }

            return rowsAffected;
        }

        public DataTable GetExistingMatchingDescriptors(string descriptor, int officeID, int TypeID) //PXP-13243 code change done by koshlendra for HR Descriptor Validation at 17 Characters
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetExistingMerchantDescriptors";
            cmd.CommandType = CommandType.StoredProcedure;
            //PXP-4299 code change done by koshlendra for modify search descriptor name criteria on 02/22/2018 start            
            if (officeID == (int)CommonUtility.Util.Offices.Irvine)
            {
                cmd.Parameters.Add(new SqlParameter("@Desc", descriptor));
                cmd.Parameters.Add(new SqlParameter("@OfficeID", officeID));
                //PXP-13243 code change done by koshlendra for HR Descriptor Validation at 17 Characters for Irvine and High Risk type only start
                cmd.Parameters.Add(new SqlParameter("@TypeID", TypeID));
                //PXP-13243 code change done by koshlendra for HR Descriptor Validation at 17 Characters for Irvine and High Risk type only End
            }
            else
            {
                string[] Split = descriptor.Split('*');
                cmd.Parameters.Add(new SqlParameter("@Desc", Split[0]));
                cmd.Parameters.Add(new SqlParameter("@OfficeID", officeID));
            }
            //PXP-4299 code change done by koshlendra for modify search descriptor name criteria on 02/22/2018 end 
            return DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
        }

        public int InsertMerchantDescriptor(MerchantDescriptor objDes)
        {
            int MerchantDescriptorID = 0;

            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertMerchantDescriptor";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@MerchantID", objDes.MerchantID));
                cmd.Parameters.Add(new SqlParameter("@Descriptor", objDes.Descriptor));
                cmd.Parameters.Add(new SqlParameter("@Descriptor2", objDes.Descriptor2));
                cmd.Parameters.Add(new SqlParameter("@UserCreated", objDes.UserName));
                cmd.Parameters.Add(new SqlParameter("@MerchantDescriptorTypeID", DataLayer.Int2Field(objDes.MerchantDescriptorTypeID)));

                SqlParameter prm = new SqlParameter("@MerchantDescriptorID", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (intRows > 0)
                {
                    int.TryParse(cmd.Parameters["@MerchantDescriptorID"].Value.ToString(), out MerchantDescriptorID);
                }
                else
                {
                    MerchantDescriptorID = -1;
                }


            }
            catch (SqlException exc)
            {
                MerchantDescriptorID = -1;
                throw exc;
            }

            return MerchantDescriptorID;
        }

        public bool DeleteMerchantDescriptor(int MerchantDescriptorID, string MerchantID)
        {

            int rowsAffected = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.CommandText = "sp_DeleteMerchantDescriptor";

            cmd.Parameters.Add(new SqlParameter("@MerchantDescriptorID", MerchantDescriptorID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));

            rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return (rowsAffected > 0);

        }

        public DataSet GetMerchantDescriptors(string MerchantID, int TypeID = 0)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantDescriptor";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            if (TypeID > 0)
                cmd.Parameters.Add(new SqlParameter("@TypeID", TypeID));

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds;
        }

        public LevelDataFields GetMerchantLevelSettings(string MerchantID)
        {
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "sp_GetL2L3GatewaySetting";
            cmd.CommandType = CommandType.StoredProcedure;

            if (CommonUtility.Util.if_s(MerchantID) != string.Empty)
                cmd.Parameters.Add(new SqlParameter("MerchantID", MerchantID));

            LevelDataFields list = new LevelDataFields();

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                while (rdr.Read())
                {
                    //list.DefaultAlternateTaxAmount = rdr["DefaultAlternateTaxAmount"].ToString();
                    list.DefaultCustomerRefNumber = rdr["DefaultCustomerRefNumber"].ToString();
                    list.DefaultDescription = rdr["DefaultDescription"].ToString();
                    list.DefaultDestinationCountryCode = rdr["DefaultDestinationCountryCode"].ToString();
                    list.DefaultDestinationZipCode = rdr["DefaultDestinationZipCode"].ToString();
                    list.DefaultDutyAmount = rdr["DefaultDutyAmount"].ToString();
                    list.DefaultFreightAmount = rdr["DefaultFreightAmount"].ToString();
                    //list.DefaultItemCommodityCode = rdr["DefaultItemCommodityCode"].ToString();
                    list.DefaultProductCode = rdr["DefaultProductCode"].ToString();
                    list.DefaultQuantity = rdr["DefaultQuantity"].ToString();
                    list.DefaultSalesTaxAmount = rdr["DefaultSalesTaxAmount"].ToString();
                    list.DefaultShipFromZip = rdr["DefaultShipFromZip"].ToString();
                    list.DefaultTaxRate = rdr["DefaultTaxRate"].ToString();
                    //list.DefaultUnitofMeasure = rdr["DefaultUnitofMeasure"].ToString();
                    //list.DefaultDiscountAmount = rdr["DefaultDiscountAmount"].ToString();

                    //list.DisplayAlternateTaxAmount = DataLayer.Field2Bool(rdr["DisplayAlternateTaxAmount"]);
                    list.DisplayCustomerRefNumber = DataLayer.Field2Bool(rdr["DisplayCustomerRefNumber"]);
                    list.DisplayDescription = DataLayer.Field2Bool(rdr["DisplayDescription"]);
                    list.DisplayDestinationCountryCode = DataLayer.Field2Bool(rdr["DisplayDestinationCountryCode"]);
                    list.DisplayDestinationZipCode = DataLayer.Field2Bool(rdr["DisplayDestinationZipCode"]);
                    list.DisplayDutyAmount = DataLayer.Field2Bool(rdr["DisplayDutyAmount"]);
                    list.DisplayFreightAmount = DataLayer.Field2Bool(rdr["DisplayFreightAmount"]);
                    //list.DisplayItemCommodityCode = DataLayer.Field2Bool(rdr["DisplayItemCommodityCode"]);
                    list.DisplayProductCode = DataLayer.Field2Bool(rdr["DisplayProductCode"]);
                    list.DisplayQuantity = DataLayer.Field2Bool(rdr["DisplayQuantity"]);
                    list.DisplaySalesTaxAmount = DataLayer.Field2Bool(rdr["DisplaySalesTaxAmount"]);
                    list.DisplayShipFromZip = DataLayer.Field2Bool(rdr["DisplayShipFromZip"]);
                    list.DisplayTaxRate = DataLayer.Field2Bool(rdr["DisplayTaxRate"]);
                    //list.DisplayUnitofMeasure = DataLayer.Field2Bool(rdr["DisplayUnitofMeasure"]);
                    //list.DisplayDiscountAmount = DataLayer.Field2Bool(rdr["DisplayDiscountAmount"]);

                    //list.RequiredAlternateTaxAmount = DataLayer.Field2Bool(rdr["RequiredAlternateTaxAmount"]);
                    list.RequiredCustomerRefNumber = DataLayer.Field2Bool(rdr["RequiredCustomerRefNumber"]);
                    list.RequiredDescription = DataLayer.Field2Bool(rdr["RequiredDescription"]);
                    list.RequiredDestinationCountryCode = DataLayer.Field2Bool(rdr["RequiredDestinationCountryCode"]);
                    list.RequiredDestinationZipCode = DataLayer.Field2Bool(rdr["RequiredDestinationZipCode"]);
                    list.RequiredDutyAmount = DataLayer.Field2Bool(rdr["RequiredDutyAmount"]);
                    list.RequiredFreightAmount = DataLayer.Field2Bool(rdr["RequiredFreightAmount"]);
                    //list.RequiredItemCommodityCode = DataLayer.Field2Bool(rdr["RequiredItemCommodityCode"]);
                    list.RequiredProductCode = DataLayer.Field2Bool(rdr["RequiredProductCode"]);
                    list.RequiredQuantity = DataLayer.Field2Bool(rdr["RequiredQuantity"]);
                    list.RequiredSalesTaxAmount = DataLayer.Field2Bool(rdr["RequiredSalesTaxAmount"]);
                    list.RequiredShipFromZip = DataLayer.Field2Bool(rdr["RequiredShipFromZip"]);
                    list.RequiredTaxRate = DataLayer.Field2Bool(rdr["RequiredTaxRate"]);
                    //list.RequiredDiscountAmount = DataLayer.Field2Bool(rdr["RequiredDiscountAmount"]);                   
                    //list.RequiredUnitofMeasure = DataLayer.Field2Bool(rdr["RequiredUnitofMeasure"]);

                    list.MerchantID = DataLayer.Field2Int(rdr["MerchantID"]);

                }

                rdr.Close();
            }

            return list;
        }


        /**** PrivateLabel Methods *****/

        public DataTable GetPrivateLabeledMerchantList()
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_GetPrivateLabeledMerchants";
                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
                return dt;
            }
        }

        public PrivateLabel GetAgentPrivateLabel(string AgentUID)
        {

            Hashtable prms = new Hashtable();
            prms.Add("@AgentUID", DataLayer.UID2Field(AgentUID));

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetPrivateLabelByAgent";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            PrivateLabel pl = null;

            pl = FillPrivateLabel(dr);

            return pl;

        }

        public PrivateLabel FillPrivateLabel(SqlDataReader dr)
        {
            PrivateLabel pl = null;

            if (dr.Read())
            {
                pl = new PrivateLabel();
                pl.UID = dr["UID"].ToString();
                pl.PLEnabled = dr["PLEnabled"].ToString();
                pl.PLCompanyName = dr["PLCompanyName"].ToString();
                pl.PLLogo = dr["PLLogo"].ToString();
                pl.PLEmail = dr["PLEmail"].ToString();
                pl.PLWebsite = dr["PLWebsite"].ToString();
                pl.PLPhone = dr["PLPhone"].ToString();
                pl.VTURL = dr["VTURL"].ToString();
                pl.TermofUse = dr["TermofUse"].ToString();
                pl.PrivatePolicy = dr["PrivatePolicy"].ToString();
                pl.MerchantPortalUrl = dr["MerchantPortalUrl"].ToString();
                pl.AgentPortalUrl = dr["AgentPortalUrl"].ToString();
                pl.PLVTProductName = dr["VTProductName"].ToString();
                pl.PLFooterLogo = dr["PLFooterLogo"].ToString();
                pl.PLHeaderLogo = dr["PLHeaderLogo"].ToString();
                pl.AgentUID = dr["AgentUID"].ToString();
                pl.PLFooter = dr["PLFooter"].ToString();
                pl.ApplicationXPUrl = dr["ApplicationXPUrl"].ToString();
                pl.PLCompanyAddress = dr["PLCompanyAddress"].ToString();
            }

            dr.Close();

            return pl;

        }

        private List<PL_LinkControl> GetPLControls(string PrivateLabelUID)
        {
            List<PL_LinkControl> list = new List<PL_LinkControl>();
            PL_LinkControl item = null;

            Hashtable prms = new Hashtable();
            prms.Add("@PrivateLabelUID", DataLayer.UID2Field(PrivateLabelUID));

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetPLControlsToHide";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (dr.Read())
                {
                    item = new PL_LinkControl();
                    item.PLLinkName = dr["LinkName"].ToString();
                    item.PLPortalUID = dr["PortalUID"].ToString();
                    item.PLStatus = dr["Status"].ToString();

                    list.Add(item);
                }

                dr.Close();
            }

            return list;
        }
        public PrivateLabel GetPrivateLabelByUrl(string index)
        {
            if (String.IsNullOrWhiteSpace(index))
            {
                return GetDefaultPrivateLabel();
            }

            Hashtable prms = new Hashtable();
            prms.Add("@Index", DataLayer.Str2Field(index));

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetPrivateLabels";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            PrivateLabel pl = null;

            pl = FillPrivateLabel(dr);

            if (pl != null)
                pl.PL_LinkControl = GetPLControls(pl.UID); //get controls id to hide or disable for private label

            return pl;
        }

        public PrivateLabel GetPrivateLabel(string PrivateLabelUID)
        {
            Guid guid;

            if (String.IsNullOrWhiteSpace(PrivateLabelUID) || !Guid.TryParse(PrivateLabelUID, out guid))
            {
                return GetDefaultPrivateLabel();
            }

            Hashtable prms = new Hashtable();
            prms.Add("@UID", DataLayer.UID2Field(PrivateLabelUID));

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetPrivateLabels";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            PrivateLabel pl = null;

            pl = FillPrivateLabel(dr);

            return pl;
        }

        public PrivateLabel GetDefaultPrivateLabel()
        {
            return new PrivateLabel()
            {
                PLCompanyName = DataAppResource.GetAppResourceValue("MeritusCompanyName"),
                PLEmail = Constants.CLIENT_SERVICE_EMAIL,
                PLPhone = "888-851-7558",
                PLVTProductName = "Payment XP",
                VTURL = Constants.PXP_URL,
                AgentPortalUrl = Constants.APEX_URL + "/",
                MerchantPortalUrl = Constants.INSIGHT_URL,
                PLHeaderLogo = DataAppResource.GetAppResourceValue("MeritusBannerUrl")
            };
        }

        public IList<GenericListItem> GetPrivateLabels(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetPrivateLabels";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["PLCompanyname"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }



        /// <summary>
        /// Merchant ChainID management
        /// </summary>
        /// <param name="ChainDescription"></param>
        /// <param name="UserCreated"></param>
        /// <returns></returns>
        public int InsertChainId(int ChainID, string ChainDescription, string UserCreated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertChain";
            cmd.CommandType = CommandType.StoredProcedure;

            if (ChainID > 0)
                cmd.Parameters.Add(new SqlParameter("@ChainID", ChainID));

            cmd.Parameters.Add(new SqlParameter("@ChainDescription", ChainDescription));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", UserCreated));

            return CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);
        }

        public DataSet GetChainID(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectChain";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public SqlDataReader GetMerchantChainID(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantChain";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }

        public int InsertMerchantChain(int ZID, int ChainID, string UserCreated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantChain";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ChainID", DataLayer.Int2Field(ChainID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(ZID)));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", UserCreated));

            return CommonUtility.Util.if_i(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()), 0);
        }

        public int DeleteMerchantChainID(int chainID, int ZID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteMerchantChain";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ChainID", DataLayer.Int2Field(chainID)));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", DataLayer.Int2Field(ZID)));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        //Account updater Token Details Report - Core function to hit data layer once
        public DataTable GetAUBatchRecordDetails(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_SearchAUBatchRecord";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            return ds.Tables[0];
        }


        public SqlDataReader GetAccountUpdaterActivity()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_AU_SelectUpdateActivity";
            cmd.CommandType = CommandType.StoredProcedure;

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB());
        }


        public void UpdateMerchantLeadServices(string MerchantAppUID, string LeadsUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantLeadServices";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", DataLayer.UID2Field(MerchantAppUID)));
            cmd.Parameters.Add(new SqlParameter("@LeadsUID", DataLayer.UID2Field(LeadsUID)));

            int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }



        public Dictionary<string, string> GetMerchantDeclineReason(Guid StatusUID)
        {
            Dictionary<string, string> di = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectREFDeclineReason";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@StatusUID", StatusUID.ToString()));

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                di = new Dictionary<string, string>();

                foreach (DataRow dr in dt.Rows)
                {
                    di[dr["DeclineReasonID"].ToString()] = dr["Description"].ToString();
                }
            }

            return di;
        }

        public void ManageMerchantDeclineReason(int zid, int decline_reason_id)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_ManageMerchantDeclineReason";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantID", zid));
            cmd.Parameters.Add(new SqlParameter("@DeclineReasonID", decline_reason_id));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable GetMerchantPendingCancellation(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchPendingCancellationMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
            return ds.Tables[0];
        }

        public int UpdateMerchantStatus(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public void LogMerchantAuth(string login, string key, string ipAddress, string source, bool authSuccess)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertMerchantAuthLog";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Login", login);
                cmd.Parameters.AddWithValue("@MerchantKey", key);
                cmd.Parameters.AddWithValue("@IPAddress", ipAddress);
                cmd.Parameters.AddWithValue("@Source", source);
                cmd.Parameters.AddWithValue("@Success", authSuccess);

                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());
            }
            catch
            {
                //suppress exception so we do not affect transaction processing 
                //in the unlikely event an exception gets thrown 
            }
        }

        public void UpdateFMAMerchant(MerchantApp agreement, string userUpdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertFMAMerchant";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ZID", agreement.ID);
            cmd.Parameters.AddWithValue("@BankIBAN", agreement.BankIBAN);
            cmd.Parameters.AddWithValue("@BankSwiftID", agreement.BankSwiftID);
            cmd.Parameters.AddWithValue("@BankTransitNumber", agreement.BankTransitNumber);
            if (agreement.FMAID > 0)
            {
                cmd.Parameters.AddWithValue("@FMAID", agreement.FMAID);
            }
            cmd.Parameters.AddWithValue("@UserUpdated", userUpdated);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public bool FMAIDExists(int zid, long fmaId)
        {
            bool exist = false;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckExistingFMAMerchant";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ZID", zid);
            cmd.Parameters.AddWithValue("@FMAID", fmaId);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (rdr.Read())
                {
                    exist = DataLayer.Field2Bool(rdr["FMAExists"]);
                }

                rdr.Close();
            }

            return exist;
        }



        public MerchantProcessingFee GetMerchantAppProcessingFee(string MerchantAppZID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@ZID", MerchantAppZID);


            return FillMerchantAppProcessingFee(prms);
        }

        private MerchantProcessingFee FillMerchantAppProcessingFee(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantFeesCard";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);


            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            MerchantProcessingFee merchantprocessingfee = new MerchantProcessingFee(Convert.ToInt32(prms["@ZID"]));


            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    switch (dr["CardAccount"].ToString())
                    {
                        case "VISA_Credit":
                            merchantprocessingfee.VISACredit = MapMerchantCardFee(dr, merchantprocessingfee.VISACredit);
                            break;
                        case "VISA_Debit":
                            merchantprocessingfee.VISADebit = MapMerchantCardFee(dr, merchantprocessingfee.VISADebit);
                            break;
                        case "AMEX_Credit":
                            merchantprocessingfee.AmexCredit = MapMerchantCardFee(dr, merchantprocessingfee.AmexCredit);
                            break;
                        case "AMEX_Debit":
                            merchantprocessingfee.AmexDebit = MapMerchantCardFee(dr, merchantprocessingfee.AmexDebit);
                            break;
                        case "JCB_Credit":
                            merchantprocessingfee.JCBCredit = MapMerchantCardFee(dr, merchantprocessingfee.JCBCredit);
                            break;
                        case "JCB_Debit":
                            break;
                        case "DINERS_Credit":
                            merchantprocessingfee.DinersClubCredit = MapMerchantCardFee(dr, merchantprocessingfee.DinersClubCredit);
                            break;
                        case "DINERS_Debit":
                            break;
                        case "VISA Electron_Credit":
                            break;
                        case "VISA Electron_Debit":
                            merchantprocessingfee.VISAElectronDebit = MapMerchantCardFee(dr, merchantprocessingfee.VISAElectronDebit);
                            break;
                        case "Maestro_Credit":
                            break;
                        case "Maestro_Debit":
                            merchantprocessingfee.MaestroDebit = MapMerchantCardFee(dr, merchantprocessingfee.MaestroDebit);
                            break;
                        case "AMEX One Point_Credit":
                            merchantprocessingfee.AmexOPCredit = MapMerchantCardFee(dr, merchantprocessingfee.AmexOPCredit);
                            break;
                        case "AMEX One Point_Debit":
                            merchantprocessingfee.AmexOPDebit = MapMerchantCardFee(dr, merchantprocessingfee.AmexOPDebit);
                            break;
                        case "AMEX OptBlue_Credit":
                            merchantprocessingfee.AmexOBCredit = MapMerchantCardFee(dr, merchantprocessingfee.AmexOBCredit);
                            break;
                        case "AMEX OptBlue_Debit":
                            merchantprocessingfee.AmexOBDebit = MapMerchantCardFee(dr, merchantprocessingfee.AmexOBDebit);
                            break;
                        case "DISCOVER_Credit":
                            merchantprocessingfee.DiscoverCredit = MapMerchantCardFee(dr, merchantprocessingfee.DiscoverCredit);
                            break;
                        case "DISCOVER_Debit":
                            Console.WriteLine("Case 2");
                            merchantprocessingfee.DiscoverDebit = MapMerchantCardFee(dr, merchantprocessingfee.DiscoverDebit);
                            break;
                        case "MASTERCD_Credit":
                            merchantprocessingfee.MasterCardCredit = MapMerchantCardFee(dr, merchantprocessingfee.MasterCardCredit);
                            break;
                        case "MASTERCD_Debit":
                            merchantprocessingfee.MasterCardDebit = MapMerchantCardFee(dr, merchantprocessingfee.MasterCardDebit);
                            break;
                        default:
                            break;
                    }
                }
            }

            return merchantprocessingfee;

        }

        private MerchantCardFee MapMerchantCardFee(DataRow dr, MerchantCardFee merchantCardFee)
        {
            merchantCardFee.BatchTypeID = (BatchType)DataLayer.Field2Int(dr["BatchTypeID"]);
            merchantCardFee.PricingTypeID = (PricingType)DataLayer.Field2Int(dr["PricingTypeID"]);
            merchantCardFee.DiscountQual = merchantCardFee.PricingTypeID == PricingType.FlatRate ? DataLayer.Field2Decimal4(dr["DiscountQual"]) : DataLayer.Field2Decimal3(dr["DiscountQual"]);
            merchantCardFee.DiscountMidQual = DataLayer.Field2Decimal3(dr["DiscountMidQual"]);
            merchantCardFee.DiscountNonQual = DataLayer.Field2Decimal3(dr["DiscountNonQual"]);
            merchantCardFee.AuthApproved = DataLayer.Field2Decimal3(dr["AuthApproved"]);
            merchantCardFee.AuthReversal = DataLayer.Field2Decimal3(dr["AuthReversal"]);
            merchantCardFee.Chargebacks = DataLayer.Field2Decimal3(dr["Chargebacks"]);
            merchantCardFee.CreditCancelled = DataLayer.Field2Decimal3(dr["CreditCancelled"]);
            merchantCardFee.CreditCompleted = DataLayer.Field2Decimal3(dr["CreditCompleted"]);
            merchantCardFee.TDSEnrollments = DataLayer.Field2Decimal3(dr["TDSEnrollments"]);
            merchantCardFee.FailedRequests = DataLayer.Field2Decimal3(dr["FailedRequests"]);
            merchantCardFee.MisUseAuth = DataLayer.Field2Decimal3(dr["MisUseAuth"]);
            merchantCardFee.PaymentCancelled = DataLayer.Field2Decimal3(dr["PaymentCancelled"]);
            merchantCardFee.PaymentCompleted = DataLayer.Field2Decimal3(dr["PaymentCompleted"]);
            merchantCardFee.PaymentDeclined = DataLayer.Field2Decimal3(dr["PaymentDeclined"]);
            merchantCardFee.Retrieval = DataLayer.Field2Decimal3(dr["Retrieval"]);
            merchantCardFee.Reversal = DataLayer.Field2Decimal3(dr["Reversal"]);
            merchantCardFee.SettlementCancelled = DataLayer.Field2Decimal3(dr["SettlementCancelled"]);
            merchantCardFee.SettlementCompletedMidQual = DataLayer.Field2Decimal3(dr["SettlementCompletedMidQual"]);
            merchantCardFee.SettlementCompletedNonQual = DataLayer.Field2Decimal3(dr["SettlementCompletedNonQual"]);
            merchantCardFee.SettlementCompletedQual = DataLayer.Field2Decimal3(dr["SettlementCompletedQual"]);
            merchantCardFee.UncollectedInsurance = DataLayer.Field2Dec(dr["UncollectedInsurance"]);
            //PXP-4983 Abarua
            merchantCardFee.SettlementFee = DataLayer.Field2Decimal3(dr["SettlementFee"]);
            //DM-5078
            merchantCardFee.FraudDisputeFee = dr.GetValue<decimal>("FraudDisputeFee");
            return merchantCardFee;
        }

        //public DataRow ConvertProcessingFeetoTable(MerchantCardFee MerchantCardFee, DataRow dr)
        //{

        //}



        public void UpdateMerchantAppProcessingFee(MerchantProcessingFee MerchantProcessingFee, string UserName)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantFeesCard";
            cmd.CommandType = CommandType.StoredProcedure;

            DataTable dt = ProcFeeBusinessToDataobj(MerchantProcessingFee);

            SqlParameter param = new SqlParameter();
            param.ParameterName = "@MerchantFeesCardValues";
            param.SqlDbType = SqlDbType.Structured;
            param.Value = dt;
            param.Direction = ParameterDirection.Input;

            cmd.Parameters.Add(param);
            cmd.Parameters.AddWithValue("@UserModified", UserName);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }

        private DataTable ProcFeeBusinessToDataobj(MerchantProcessingFee MerchantProcessingFee)
        {
            DataTable dtMerchantProcessingFee = new DataTable("Merchant Processing Fee");
            dtMerchantProcessingFee.Columns.Add("ZID", typeof(Int32));
            dtMerchantProcessingFee.Columns.Add("CardTypeID", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("AccountTypeID", typeof(Double));

            dtMerchantProcessingFee.Columns.Add("PricingTypeID", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("BatchTypeID", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("DiscountQual", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("DiscountMidQual", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("DiscountNonQual", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("AuthApproved", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("AuthReversal", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("FailedRequests", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("TDSEnrollments", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("SettlementCompletedQual", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("SettlementCompletedMidQual", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("SettlementCompletedNonQual", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("SettlementCancelled", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("CreditCompleted", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("CreditCancelled", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("PaymentCompleted", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("PaymentCancelled", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("PaymentDeclined", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("Chargebacks", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("Reversal", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("Retrieval", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("UncollectedInsurance", typeof(Double));
            dtMerchantProcessingFee.Columns.Add("MisUseAuth", typeof(Double));
            //PXP-4983 Abarua
            dtMerchantProcessingFee.Columns.Add("SettlementFee", typeof(Double));
            //DM-5078
            dtMerchantProcessingFee.Columns.Add("FraudDisputeFee", typeof(Double));

            Type MerchantProcessingFeeType = MerchantProcessingFee.GetType();
            PropertyInfo[] MerchantProcessingFeePropertiesArray = MerchantProcessingFeeType.GetProperties();

            foreach (PropertyInfo MerchantProcessingFeeObjProp in MerchantProcessingFeePropertiesArray)
            {
                string MerchantCardFeeName = MerchantProcessingFeeObjProp.Name;
                MerchantCardFee TempCardFee = MerchantProcessingFee.FindMerchantCardFeeByName(MerchantCardFeeName);
                if (TempCardFee != null)
                {
                    DataRow dr = dtMerchantProcessingFee.NewRow();
                    Type objType = TempCardFee.GetType();
                    PropertyInfo[] objPropertiesArray = objType.GetProperties();
                    foreach (PropertyInfo prop in objPropertiesArray)
                    {
                        dr[prop.Name] = prop.GetValue(TempCardFee, null);
                    }
                    dtMerchantProcessingFee.Rows.Add(dr);
                }
            }

            return dtMerchantProcessingFee;
        }
        //PXP-16364:Code Changes:Start
        public int InsertAllowSalesRiskEvent(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertAllowSalesRiskEvent";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return intRows;
        }
        public DataTable GetAllowSalesRiskEvent(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAllowSalesRiskEvent";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return dt;
        }
        //PXP-16364:Code Changes:End
        public MerchantAccountFee GetMerchantAccountFee(int zid)
        {
            MerchantAccountFee accountFee = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAccountFee";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MerchantID", zid);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (rdr.Read())
                {
                    accountFee = new MerchantAccountFee()
                    {
                        ACHBatchFee = DataLayer.Field2Dec(rdr["ACHBatchFee"]),
                        AnnualFee = DataLayer.Field2Dec(rdr["AnnualFee"]),
                        ApplicationFee = DataLayer.Field2Dec(rdr["ApplicationFee"]),
                        AUMonthlyFee = DataLayer.Field2Dec(rdr["AUMonthlyFee"]),
                        AUSetupFee = DataLayer.Field2Dec(rdr["AUSetupFee"]),
                        //Ani:START: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
                        AUPerMatchFee = DataLayer.Field2Dec(rdr["AUPerMatchFee"]),
                        //Ani:END: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
                        AUTransFee = DataLayer.Field2Dec(rdr["AUTransFee"]),
                        AUTransFeePercent = DataLayer.Field2Dec(rdr["AUTransFeePercent"]),
                        AUMonthlyWaived = DataLayer.Field2Bool(rdr["AUMonthlyWaived"]),
                        AUSetupWaived = DataLayer.Field2Bool(rdr["AUSetupWaived"]),
                        AUTransPercentWaived = DataLayer.Field2Bool(rdr["AUTransPercentWaived"]),
                        AUTransWaived = DataLayer.Field2Bool(rdr["AUTransWaived"]),
                        AvsFee = DataLayer.Field2Dec(rdr["AvsFee"]),
                        AvsVoiceAuthFee = DataLayer.Field2Dec(rdr["AvsVoiceAuthFee"]),
                        BACSReturnFee = DataLayer.Field2Dec(rdr["BACSReturnFee"]),
                        BACSTransFee = DataLayer.Field2Dec(rdr["BACSTransFee"]),
                        CBInsuFee = DataLayer.Field2Dec(rdr["CBInsuFee"]),
                        CBMSMonthly1 = DataLayer.Field2Dec(rdr["CBMSMonthly1"]),
                        CBMSMonthly2 = DataLayer.Field2Dec(rdr["CBMSMonthly2"]),
                        CBMSSetupFee = DataLayer.Field2Dec(rdr["CBMSSetupFee"]),
                        CBMSMonthly1Waived = DataLayer.Field2Bool(rdr["CBMSMonthly1Waived"]),
                        CBMSMonthly2Waived = DataLayer.Field2Bool(rdr["CBMSMonthly2Waived"]),
                        CBMSSetupWaived = DataLayer.Field2Bool(rdr["CBMSSetupWaived"]),
                        CBMSPlusAlertFee = DataLayer.Field2Dec(rdr["CBMSPlusMerchantCosts"]),
                        CBMSPlusAlertWaived = DataLayer.Field2Bool(rdr["CBMSPlusAlertWaived"]),
                        DebitAccessFee = DataLayer.Field2Dec(rdr["DebitAccessFee"]),
                        DebitCashBackMax = DataLayer.Field2Dec(rdr["DebitCashBackMax"]),
                        DebitDiscount = DataLayer.Field2Dec(rdr["DebitDiscount"]),
                        DebitMonthlyFee = DataLayer.Field2Dec(rdr["DebitMonthlyFee"]),
                        DebitTransFee = DataLayer.Field2Dec(rdr["DebitTransFee"]),
                        DuesAssociationFee = DataLayer.Field2Bool(rdr["DuesAssessment"]),
                        EarlyTerminationFee = DataLayer.Field2Dec(rdr["EarlyTerminationFee"]),
                        EarlyTerminationWaived = DataLayer.Field2Bool(rdr["EarlyTerminationWaived"]),
                        EBTCashBackMax = DataLayer.Field2Dec(rdr["EBTCashBackMax"]),
                        EBTTransFee = DataLayer.Field2Dec(rdr["EBTTransFee"]),
                        //PXP-6183 abarua
                        PetroleumWEXTransFee = DataLayer.Field2Dec(rdr["PetroleumWEXTransFee"]),
                        EFTReturnFee = DataLayer.Field2Dec(rdr["EFTReturnFee"]),
                        EFTTransFee = DataLayer.Field2Dec(rdr["EFTTransFee"]),
                        FraudXPMonthlyFee = DataLayer.Field2Dec(rdr["FraudXPMonthlyFee"]),
                        FraudXPSetupFee = DataLayer.Field2Dec(rdr["FraudXPSetupFee"]),
                        FraudXPTransFee = DataLayer.Field2Dec(rdr["FraudXPTransFee"]),
                        FraudXPMonthlyWaived = DataLayer.Field2Bool(rdr["FraudXPMonthlyWaived"]),
                        FraudXPSetupWaived = DataLayer.Field2Bool(rdr["FraudXPSetupWaived"]),
                        FraudXPTransWaived = DataLayer.Field2Bool(rdr["FraudXPTransWaived"]),
                        GatewayMonthlyFee = DataLayer.Field2Dec(rdr["GatewayMonthlyFee"]),
                        GatewaySetupFee = DataLayer.Field2Dec(rdr["GatewaySetupFee"]),
                        GatewayTransFee = DataLayer.Field2Dec(rdr["GatewayTransFee"]),
                        GatewayMonthlyWaived = DataLayer.Field2Bool(rdr["GatewayMonthlyWaived"]),
                        GatewaySetupWaived = DataLayer.Field2Bool(rdr["GatewaySetupWaived"]),
                        GatewayTransWaived = DataLayer.Field2Bool(rdr["GatewayTransWaived"]),
                        GeneralInvoice = DataLayer.Field2Bool(rdr["GeneralInvoice"]),
                        GeneralInvoiceCurrency = DataLayer.Field2Str(rdr["GeneralInvoiceCurrency"]),
                        IntlAssociationFee = DataLayer.Field2Bool(rdr["IntAssessment"]),
                        MonthlyMinimumFee = DataLayer.Field2Dec(rdr["MonthlyMinimumFee"]),
                        MerchantClub = DataLayer.Field2Dec(rdr["MerchantClub"]),
                        OtherFeeAmount1 = DataLayer.Field2Dec(rdr["OtherFeeAmount1"]),
                        OtherFeeAmount2 = DataLayer.Field2Dec(rdr["OtherFeeAmount2"]),
                        OtherFeeAmount3 = DataLayer.Field2Dec(rdr["OtherFeeAmount3"]),
                        OtherFeeAmount4 = DataLayer.Field2Dec(rdr["OtherFeeAmount4"]),
                        OtherFeeName1 = rdr["OtherFeeName1"].ToString(),
                        OtherFeeName2 = rdr["OtherFeeName2"].ToString(),
                        OtherFeeName3 = rdr["OtherFeeName3"].ToString(),
                        OtherFeeName4 = rdr["OtherFeeName4"].ToString(),
                        PaymentReturnFee = DataLayer.Field2Dec(rdr["PaymentReturnFee"]),
                        PaymentTransFee = DataLayer.Field2Dec(rdr["PaymentTransFee"]),
                        PCIFee = DataLayer.Field2Dec(rdr["PCIFee"]),
                        PCIInsuFee = DataLayer.Field2Dec(rdr["PCIInsuFee"]),
                        PCINonComply = DataLayer.Field2Dec(rdr["PciNonComply"]),
                        RegulatoryFee = DataLayer.Field2Dec(rdr["RegulatoryFee"]),
                        RetrievalRequestFee = DataLayer.Field2Dec(rdr["RetrievalRequestFee"]),
                        ReturnItemFee = DataLayer.Field2Dec(rdr["ReturnItemFee"]),
                        Source = DataLayer.Field2Int(rdr["SourceFeeID"]),
                        StatementFee = DataLayer.Field2Dec(rdr["StatementFee"]),
                        VoiceAuthFee = DataLayer.Field2Dec(rdr["VoiceAuthFee"]),
                        VRUARUFee = DataLayer.Field2Dec(rdr["VRUARUFee"]),
                        WirelessPerTrans = DataLayer.Field2Dec(rdr["WirelessPerTrans"]),
                        WirelessServiceFee = DataLayer.Field2Dec(rdr["WirelessServiceFee"]),
                        WirelessStmntFee = DataLayer.Field2Dec(rdr["WirelessStmntFee"]),
                        WirelessPerTransWaived = DataLayer.Field2Bool(rdr["WirelessPerTransWaived"]),
                        WirelessServiceWaived = DataLayer.Field2Bool(rdr["WirelessServiceWaived"]),
                        WirelessStmntWaived = DataLayer.Field2Bool(rdr["WirelessStmntWaived"]),
                        WIREReturnFee = DataLayer.Field2Dec(rdr["WIREReturnFee"]),
                        WIRETransFee = DataLayer.Field2Dec(rdr["WIRETransFee"]),
                        MonthlyMinimumTypeID = DataLayer.Field2Int(rdr["MonthlyMinimumFeeTypeID"]),
                        WirelessPerDeviceFee = DataLayer.Field2Dec(rdr["WirelessPerDeviceFee"]),
                        WirelessPerDeviceWaived = DataLayer.Field2Bool(rdr["WirelessPerDeviceWaived"]),
                        HighRiskMonitoringFee = DataLayer.Field2IntSafe(rdr["HighRiskMonitoringFee"]),//PXP-18232
                        //ANI : START : PXP-6123
                        ThirdPartyMonthlyFee = DataLayer.Field2Dec(rdr["ThirdPartyMonthlyFee"]),
                        ThirdPartySetupFee = DataLayer.Field2Dec(rdr["ThirdPartySetupFee"]),
                        ThirdPartyTransFee = DataLayer.Field2Dec(rdr["ThirdPartyTransFee"]),
                        ThirdPartyMonthlyWaived = DataLayer.Field2Bool(rdr["ThirdPartyMonthlyWaived"]),
                        ThirdPartySetupWaived = DataLayer.Field2Bool(rdr["ThirdPartySetupWaived"]),
                        ThirdPartyTransWaived = DataLayer.Field2Bool(rdr["ThirdPartyTransWaived"]),
                        //ANI : END : PXP-6123
                        //Koshlendra Start: PXP-4513                        
                        EarlyTerminationFeeWaived = DataLayer.Field2Dec(rdr["EarlyTerminationFeeWaived"]),
                        GatewayMonthlyFeeWaived = DataLayer.Field2Dec(rdr["GatewayMonthlyFeeWaived"]),
                        GatewayTransFeeWaived = DataLayer.Field2Dec(rdr["GatewayTransFeeWaived"]),
                        GatewaySetupFeeWaived = DataLayer.Field2Dec(rdr["GatewaySetupFeeWaived"]),
                        FraudXPTransFeeWaived = DataLayer.Field2Dec(rdr["FraudXPTransFeeWaived"]),
                        FraudXPMonthlyFeeWaived = DataLayer.Field2Dec(rdr["FraudXPMonthlyFeeWaived"]),
                        FraudXPSetupFeeWaived = DataLayer.Field2Dec(rdr["FraudXPSetupFeeWaived"]),
                        CBMSMonthly1FeeWaived = DataLayer.Field2Dec(rdr["CBMSMonthly1FeeWaived"]),
                        CBMSMonthly2FeeWaived = DataLayer.Field2Dec(rdr["CBMSMonthly2FeeWaived"]),
                        CBMSSetupFeeWaived = DataLayer.Field2Dec(rdr["CBMSSetupFeeWaived"]),
                        AUTransFeeWaived = DataLayer.Field2Dec(rdr["AUTransFeeWaived"]),
                        AUTransFeePercentWaived = DataLayer.Field2Dec(rdr["AUTransFeePercentWaived"]),
                        AUPerMatchfeeWaived = DataLayer.Field2Dec(rdr["AUPerMatchfeeWaived"]),
                        AUMonthlyFeeWaived = DataLayer.Field2Dec(rdr["AUMonthlyFeeWaived"]),
                        AUSetupFeeWaived = DataLayer.Field2Dec(rdr["AUSetupFeeWaived"]),
                        CBMSPlusAlertFeeWaived = DataLayer.Field2Dec(rdr["CBMSPlusAlertFeeWaived"]),
                        WirelessPerTransFeeWaived = DataLayer.Field2Dec(rdr["WirelessPerTransFeeWaived"]),
                        WirelessServiceFeeWaived = DataLayer.Field2Dec(rdr["WirelessServiceFeeWaived"]),
                        WirelessStmntFeeWaived = DataLayer.Field2Dec(rdr["WirelessStmntFeeWaived"]),
                        WirelessPerDeviceFeeWaived = DataLayer.Field2Dec(rdr["WirelessPerDeviceFeeWaived"]),
                        AUPerMatchWaived = DataLayer.Field2Bool(rdr["AUPerMatchWaived"]),
                        //Koshlendra End: PXP-4513
                        //DM-2957 ini
                        RDRTransFee = DataLayer.Field2Dec(rdr["RDRTransFee"]),
                        RDRMonthlyFee = DataLayer.Field2Dec(rdr["RDRMonthlyFee"]),
                        RDRSetupFee = DataLayer.Field2Dec(rdr["RDRSetupFee"]),
                        RDRHandlingFee = DataLayer.Field2Dec(rdr["RDRHandlingFee"]),
                        RDRTransWaived = DataLayer.Field2Bool(rdr["RDRTransWaived"]),
                        RDRMonthlyWaived = DataLayer.Field2Bool(rdr["RDRMonthlyWaived"]),
                        RDRSetupWaived = DataLayer.Field2Bool(rdr["RDRSetupWaived"]),
                        RDRHandlingWaived = DataLayer.Field2Bool(rdr["RDRHandlingWaived"]),
                        //DM-2957 end
                        HighRiskMonitoringFeeWaived = rdr.GetValue<bool>("HighRiskMonitoringFeeWaived")
                    };
                }

                rdr.Close();
            }

            return accountFee;
        }

        public void UpdateMerchantAccountFee(string merchantAppUID, MerchantAccountFee accountFee)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAccountFee";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MerchantAppUID", merchantAppUID);
            cmd.Parameters.AddWithValue("@OtherFeeName1", accountFee.OtherFeeName1);
            cmd.Parameters.AddWithValue("@OtherFeeAmount1", accountFee.OtherFeeAmount1);
            cmd.Parameters.AddWithValue("@OtherFeeName2", accountFee.OtherFeeName2);
            cmd.Parameters.AddWithValue("@OtherFeeAmount2", accountFee.OtherFeeAmount2);
            cmd.Parameters.AddWithValue("@ACHBatchFee", accountFee.ACHBatchFee);
            cmd.Parameters.AddWithValue("@AvsVoiceAuthFee", accountFee.AvsVoiceAuthFee);
            cmd.Parameters.AddWithValue("@AvsFee", accountFee.AvsFee);
            cmd.Parameters.AddWithValue("@StatementFee", accountFee.StatementFee);
            cmd.Parameters.AddWithValue("@MonthlyMinimumFee", accountFee.MonthlyMinimumFee);
            cmd.Parameters.AddWithValue("@WirelessPerTrans", accountFee.WirelessPerTrans);
            cmd.Parameters.AddWithValue("@WirelessServiceFee", accountFee.WirelessServiceFee);
            cmd.Parameters.AddWithValue("@ApplicationFee", accountFee.ApplicationFee);
            cmd.Parameters.AddWithValue("@AnnualFee", accountFee.AnnualFee);
            cmd.Parameters.AddWithValue("@VoiceAuthFee", accountFee.VoiceAuthFee);
            cmd.Parameters.AddWithValue("@ReturnItemFee", accountFee.ReturnItemFee);
            cmd.Parameters.AddWithValue("@PCIFee", accountFee.PCIFee);
            cmd.Parameters.AddWithValue("@GatewayMonthlyFee", accountFee.GatewayMonthlyFee);
            cmd.Parameters.AddWithValue("@GatewayTransFee", accountFee.GatewayTransFee);
            cmd.Parameters.AddWithValue("@GatewaySetupFee", accountFee.GatewaySetupFee);
            cmd.Parameters.AddWithValue("@HighRiskMonitoringFee", accountFee.HighRiskMonitoringFee);//PXP-18232
            cmd.Parameters.AddWithValue("@FraudXPTransFee", accountFee.FraudXPTransFee);
            cmd.Parameters.AddWithValue("@FraudXPMonthlyFee", accountFee.FraudXPMonthlyFee);
            cmd.Parameters.AddWithValue("@FraudXPSetupFee", accountFee.FraudXPSetupFee);
            cmd.Parameters.AddWithValue("@CBMSMonthly1", accountFee.CBMSMonthly1);
            cmd.Parameters.AddWithValue("@CBMSMonthly2", accountFee.CBMSMonthly2);
            cmd.Parameters.AddWithValue("@CBMSSetupFee", accountFee.CBMSSetupFee);
            cmd.Parameters.AddWithValue("@OtherFeeAmount3", accountFee.OtherFeeAmount3);
            cmd.Parameters.AddWithValue("@OtherFeeAmount4", accountFee.OtherFeeAmount4);
            cmd.Parameters.AddWithValue("@VRUARUFee", accountFee.VRUARUFee);
            cmd.Parameters.AddWithValue("@OtherFeeName3", accountFee.OtherFeeName3);
            cmd.Parameters.AddWithValue("@OtherFeeName4", accountFee.OtherFeeName4);
            cmd.Parameters.AddWithValue("@MerchantClub", accountFee.MerchantClub);
            cmd.Parameters.AddWithValue("@WirelessStmntFee", accountFee.WirelessStmntFee);
            cmd.Parameters.AddWithValue("@EarlyTerminationFee", accountFee.EarlyTerminationFee);
            cmd.Parameters.AddWithValue("@EarlyTerminationWaived", accountFee.EarlyTerminationWaived);
            cmd.Parameters.AddWithValue("@RegulatoryFee", accountFee.RegulatoryFee);
            //Ani:START: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
            cmd.Parameters.AddWithValue("@AUPerMatchFee", accountFee.AUPerMatchFee);
            //Ani:END: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
            cmd.Parameters.AddWithValue("@AUTransFee", accountFee.AUTransFee);
            cmd.Parameters.AddWithValue("@AUMonthlyFee", accountFee.AUMonthlyFee);
            cmd.Parameters.AddWithValue("@AUSetupFee", accountFee.AUSetupFee);
            cmd.Parameters.AddWithValue("@AUTransFeePercent", accountFee.AUTransFeePercent);
            cmd.Parameters.AddWithValue("@CBMSPlusMerchantCosts", accountFee.CBMSPlusAlertFee);
            cmd.Parameters.AddWithValue("@IntAssessment", accountFee.IntlAssociationFee);
            cmd.Parameters.AddWithValue("@DuesAssessment", accountFee.DuesAssociationFee);
            cmd.Parameters.AddWithValue("@GeneralInvoice", accountFee.GeneralInvoice);
            cmd.Parameters.AddWithValue("@GeneralInvoiceCurrency", accountFee.GeneralInvoiceCurrency);
            cmd.Parameters.AddWithValue("@SourceFeeID", accountFee.Source);
            cmd.Parameters.AddWithValue("@CBInsuFee", accountFee.CBInsuFee);
            cmd.Parameters.AddWithValue("@PCIInsuFee", accountFee.PCIInsuFee);
            cmd.Parameters.AddWithValue("@PciNonComply", accountFee.PCINonComply);
            cmd.Parameters.AddWithValue("@BACSReturnFee", accountFee.BACSReturnFee);
            cmd.Parameters.AddWithValue("@BACSTransFee", accountFee.BACSTransFee);
            cmd.Parameters.AddWithValue("@EFTReturnFee", accountFee.EFTReturnFee);
            cmd.Parameters.AddWithValue("@EFTTransFee", accountFee.EFTTransFee);
            cmd.Parameters.AddWithValue("@PaymentReturnFee", accountFee.PaymentReturnFee);
            cmd.Parameters.AddWithValue("@PaymentTransFee", accountFee.PaymentTransFee);
            cmd.Parameters.AddWithValue("@WIREReturnFee", accountFee.WIREReturnFee);
            cmd.Parameters.AddWithValue("@WIRETransFee", accountFee.WIRETransFee);
            cmd.Parameters.AddWithValue("@DebitAccessFee", accountFee.DebitAccessFee);
            cmd.Parameters.AddWithValue("@DebitCashBackMax", accountFee.DebitCashBackMax);
            cmd.Parameters.AddWithValue("@DebitDiscount", accountFee.DebitDiscount);
            cmd.Parameters.AddWithValue("@DebitMonthlyFee", accountFee.DebitMonthlyFee);
            cmd.Parameters.AddWithValue("@DebitTransFee", accountFee.DebitTransFee);
            cmd.Parameters.AddWithValue("@EBTCashBackMax", accountFee.EBTCashBackMax);
            cmd.Parameters.AddWithValue("@EBTTransFee", accountFee.EBTTransFee);
            //PXP-6183 abarua
            cmd.Parameters.AddWithValue("@PetroleumWEXTransFee", accountFee.PetroleumWEXTransFee);
            cmd.Parameters.AddWithValue("@GatewayMonthlyWaived", accountFee.GatewayMonthlyWaived);
            cmd.Parameters.AddWithValue("@GatewayTransWaived", accountFee.GatewayTransWaived);
            cmd.Parameters.AddWithValue("@GatewaySetupWaived", accountFee.GatewaySetupWaived);
            cmd.Parameters.AddWithValue("@FraudXPTransWaived", accountFee.FraudXPTransWaived);
            cmd.Parameters.AddWithValue("@FraudXPMonthlyWaived", accountFee.FraudXPMonthlyWaived);
            cmd.Parameters.AddWithValue("@FraudXPSetupWaived", accountFee.FraudXPSetupWaived);
            cmd.Parameters.AddWithValue("@CBMSMonthly1Waived", accountFee.CBMSMonthly1Waived);
            cmd.Parameters.AddWithValue("@CBMSMonthly2Waived", accountFee.CBMSMonthly2Waived);
            cmd.Parameters.AddWithValue("@CBMSSetupWaived", accountFee.CBMSSetupWaived);
            cmd.Parameters.AddWithValue("@AUTransWaived", accountFee.AUTransWaived);
            cmd.Parameters.AddWithValue("@AUTransPercentWaived", accountFee.AUTransPercentWaived);
            cmd.Parameters.AddWithValue("@AUMonthlyWaived", accountFee.AUMonthlyWaived);
            cmd.Parameters.AddWithValue("@AUSetupWaived", accountFee.AUSetupWaived);
            cmd.Parameters.AddWithValue("@CBMSPlusAlertWaived", accountFee.CBMSPlusAlertWaived);
            cmd.Parameters.AddWithValue("@WirelessPerTransWaived", accountFee.WirelessPerTransWaived);
            cmd.Parameters.AddWithValue("@WirelessServiceWaived", accountFee.WirelessServiceWaived);
            cmd.Parameters.AddWithValue("@WirelessStmntWaived", accountFee.WirelessStmntWaived);


            cmd.Parameters.AddWithValue("@WirelessPerDeviceFee", accountFee.WirelessPerDeviceFee);
            cmd.Parameters.AddWithValue("@WirelessPerDeviceWaived", accountFee.WirelessPerDeviceWaived);

            if (accountFee.MonthlyMinimumTypeID > 0)
                cmd.Parameters.AddWithValue("@MonthlyMinimumFeeTypeID", accountFee.MonthlyMinimumTypeID);
            //ANI : START : PXP-6123
            cmd.Parameters.AddWithValue("@ThirdPartyMonthlyFee", accountFee.ThirdPartyMonthlyFee);
            cmd.Parameters.AddWithValue("@ThirdPartyTransFee", accountFee.ThirdPartyTransFee);
            cmd.Parameters.AddWithValue("@ThirdPartySetupFee", accountFee.ThirdPartySetupFee);
            cmd.Parameters.AddWithValue("@ThirdPartyMonthlyWaived", accountFee.ThirdPartyMonthlyWaived);
            cmd.Parameters.AddWithValue("@ThirdPartyTransWaived", accountFee.ThirdPartyTransWaived);
            cmd.Parameters.AddWithValue("@ThirdPartySetupWaived", accountFee.ThirdPartySetupWaived);
            //ANI : END : PXP-6123
            //Koshlendra Start: PXP-4513
            cmd.Parameters.AddWithValue("@AUPerMatchWaived", accountFee.AUPerMatchWaived);
            cmd.Parameters.AddWithValue("@EarlyTerminationFeeWaived", accountFee.EarlyTerminationFeeWaived);
            cmd.Parameters.AddWithValue("@GatewayMonthlyFeeWaived", accountFee.GatewayMonthlyFeeWaived);
            cmd.Parameters.AddWithValue("@GatewayTransFeeWaived", accountFee.GatewayTransFeeWaived);
            cmd.Parameters.AddWithValue("@GatewaySetupFeeWaived", accountFee.GatewaySetupFeeWaived);
            cmd.Parameters.AddWithValue("@FraudXPTransFeeWaived", accountFee.FraudXPTransFeeWaived);
            cmd.Parameters.AddWithValue("@FraudXPMonthlyFeeWaived", accountFee.FraudXPMonthlyFeeWaived);
            cmd.Parameters.AddWithValue("@FraudXPSetupFeeWaived", accountFee.FraudXPSetupFeeWaived);
            cmd.Parameters.AddWithValue("@CBMSMonthly1FeeWaived", accountFee.CBMSMonthly1FeeWaived);
            cmd.Parameters.AddWithValue("@CBMSMonthly2FeeWaived", accountFee.CBMSMonthly2FeeWaived);
            cmd.Parameters.AddWithValue("@CBMSSetupFeeWaived", accountFee.CBMSSetupFeeWaived);
            cmd.Parameters.AddWithValue("@AUTransFeeWaived", accountFee.AUTransFeeWaived);
            cmd.Parameters.AddWithValue("@AUTransFeePercentWaived", accountFee.AUTransFeePercentWaived);
            cmd.Parameters.AddWithValue("@AUPerMatchfeeWaived", accountFee.AUPerMatchfeeWaived);
            cmd.Parameters.AddWithValue("@AUMonthlyFeeWaived", accountFee.AUMonthlyFeeWaived);
            cmd.Parameters.AddWithValue("@AUSetupFeeWaived", accountFee.AUSetupFeeWaived);
            cmd.Parameters.AddWithValue("@CBMSPlusAlertFeeWaived", accountFee.CBMSPlusAlertFeeWaived);
            cmd.Parameters.AddWithValue("@WirelessPerTransFeeWaived", accountFee.WirelessPerTransFeeWaived);
            cmd.Parameters.AddWithValue("@WirelessServiceFeeWaived", accountFee.WirelessServiceFeeWaived);
            cmd.Parameters.AddWithValue("@WirelessStmntFeeWaived", accountFee.WirelessStmntFeeWaived);
            cmd.Parameters.AddWithValue("@WirelessPerDeviceFeeWaived", accountFee.WirelessPerDeviceFeeWaived);
            //Koshlendra End: PXP-4513
            //DM-2957 ini
            cmd.Parameters.AddWithValue("@RDRTransFee", accountFee.RDRTransFee);
            cmd.Parameters.AddWithValue("@RDRMonthlyFee", accountFee.RDRMonthlyFee);
            cmd.Parameters.AddWithValue("@RDRSetupFee", accountFee.RDRSetupFee);
            cmd.Parameters.AddWithValue("@RDRHandlingFee", accountFee.RDRHandlingFee);
            cmd.Parameters.AddWithValue("@RDRTransWaived", accountFee.RDRTransWaived);
            cmd.Parameters.AddWithValue("@RDRMonthlyWaived", accountFee.RDRMonthlyWaived);
            cmd.Parameters.AddWithValue("@RDRSetupWaived", accountFee.RDRSetupWaived);
            cmd.Parameters.AddWithValue("@RDRHandlingWaived", accountFee.RDRHandlingWaived);
            cmd.Parameters.AddWithValue("@HighRiskMonitoringFeeWaived", accountFee.HighRiskMonitoringFeeWaived);
            //DM-2957 end

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable GetMerchantAccountGroups(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAccountGroup";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return dt;
        }

        public DataTable GetAccountGroups(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectAccountGroup";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return dt;
        }

        public void UpdateAccountGroup(string AccountGroupID, string AccountGroup, string Description, bool Hide, string UserName)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAccountGroup";
            cmd.CommandType = CommandType.StoredProcedure;
            if (!string.IsNullOrEmpty(AccountGroupID))
            {
                cmd.Parameters.AddWithValue("@AccountGroupID", DataLayer.Field2Int(AccountGroupID));
            }
            cmd.Parameters.AddWithValue("@AccountGroup", AccountGroup);
            cmd.Parameters.AddWithValue("@Description", Description);
            cmd.Parameters.AddWithValue("@IsDisabled", DataLayer.Field2Bool(Hide));
            cmd.Parameters.AddWithValue("@UserUpdated", UserName);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }




        public void InsertMerchantAccountGroup(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantAccountGroup";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            cmd.Parameters.AddWithValue("@UserCreated", "sedavel");

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public List<GenericListItem> GetLegalEntities()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchLegalEntities";
            cmd.CommandType = CommandType.StoredProcedure;

            List<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            using (SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (dr.Read())
                {
                    item = new GenericListItem();
                    item.ItemValue = dr["LegalEntityID"].ToString();
                    item.ItemText = dr["LegalEntityName"].ToString();
                    list.Add(item);
                }

                dr.Close();
            }

            return list;
        }

        public List<GenericListItem> GetCurrencyCodes(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCurrencyCodes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            List<GenericListItem> list = new List<GenericListItem>();
            GenericListItem obj = new GenericListItem();


            using (SqlDataReader Reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                while (Reader.Read())
                {
                    obj = new GenericListItem();
                    obj.ItemText = Reader["CurrencyName"].ToString().Trim();
                    obj.ItemValue = Reader["CurrencyCode"].ToString().Trim();

                    list.Add(obj);
                }

                Reader.Close();
            }

            return list;
        }


        public DataTable GetMCPMerchants(int zid)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMCPMerchants";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ZID", zid);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());
            return dt;
        }

        public void RemoveMCPMerchant(int zid, string userupdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteMCPMerchant";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ZID", zid);
            cmd.Parameters.AddWithValue("@UserUpdated", userupdated);


            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public string AddMCPMerchant(int zID, int mcpZid, string userupdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMCPMerchant";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ZID", zID);
            cmd.Parameters.AddWithValue("@MCPZID", mcpZid);
            cmd.Parameters.AddWithValue("@UserUpdated", userupdated);

            string errMsg = "";

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (rdr.Read())
                {
                    errMsg = rdr["ErrMessage"].ToString();
                }

                rdr.Close();
            }

            return errMsg;
        }

        public string EnableMCP(int zid, bool enabled, string userupdated)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMCPMerchant";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ZID", zid);
            cmd.Parameters.AddWithValue("@EnableMCP", enabled);
            cmd.Parameters.AddWithValue("@UserUpdated", userupdated);


            string errMsg = "";

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (rdr.Read())
                {
                    errMsg = rdr["ErrorMessage"].ToString();
                }

                rdr.Close();
            }

            return errMsg;
        }

        public SqlDataReader GetCorporateAccountsFamily(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCorporateAccountFamily";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }

        public List<MerchantIPAccess> GetIPAccess()
        {
            List<MerchantIPAccess> access = new List<MerchantIPAccess>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantIPAccess";
            cmd.CommandType = CommandType.StoredProcedure;

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                while (rdr.Read())
                {
                    access.Add(new MerchantIPAccess()
                    {
                        IPAddress = rdr["IPAddress"].ToString(),
                        ZID = int.Parse(rdr["ZID"].ToString())
                    });
                }

                rdr.Close();
            }

            return access;
        }

        /// <summary>
        /// return a list of distinct MIDs for a merchant that has been migrated to a different bank
        /// </summary>
        /// <param name="zId">merchant ZID</param>
        /// <returns>list of distinct MIDs</returns>
        public List<string> GetMigratedMIDs(int zId)
        {
            List<string> mids = new List<string>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMigrationMID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ZID", zId);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringRawDataDBBuild()))
            {
                while (rdr.Read())
                {
                    if (!mids.Contains(rdr["NewMID"].ToString()))
                    {
                        mids.Add(rdr["NewMID"].ToString());
                    }
                    if (!mids.Contains(rdr["OldMID"].ToString()))
                    {
                        mids.Add(rdr["OldMID"].ToString());
                    }


                }

                rdr.Close();
            }

            return mids;
        }


        public int InsertLeadAsMerchant(int LeadID, string UserID)
        {
            int MerchantID = 0;

            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertLead2MerchantApp";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@LeadsID", LeadID);
                cmd.Parameters.AddWithValue("@UserID", UserID);

                SqlParameter prm = new SqlParameter("@ID", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                if (intRows > 0)
                {
                    int.TryParse(cmd.Parameters["@ID"].Value.ToString(), out MerchantID);
                }
                else
                {
                    MerchantID = -1;
                }


            }
            catch (SqlException exc)
            {
                MerchantID = -1;
                throw exc;
            }

            return MerchantID;
        }

        public void UpdateMerchantFTRepAssignment(string FtRepUserUID, string Zids, string Action, string UserName)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantFTRepAssignment";
            cmd.CommandType = CommandType.StoredProcedure;
            if (FtRepUserUID != "-1")
            {
                cmd.Parameters.AddWithValue("@FtRepUserUID", FtRepUserUID);
            }
            cmd.Parameters.AddWithValue("@Zids", Zids);
            cmd.Parameters.AddWithValue("@Action", Action);
            cmd.Parameters.AddWithValue("@UserName", UserName);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public DataTable GetMerchantAccessHistory(Hashtable prms)
        {

            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAccessHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }


        public int InsertMerchantAccessHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantAccessHistory";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows;

        }

        public string GenerateMID(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GenerateMID";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            string MID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return MID;
        }

        //START:PXP-9144 Autogenerated MID for Woodforest bank By Ali Khan
        public string GetNewMIDFromList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetNewMIDFromList";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            string MID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return MID;
        }
        //END:PXP-9144 Autogenerated MID for Woodforest bank By Ali Khan

        public string GetDiscoverMID(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetDiscoverMID";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);
            string MID = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());

            return MID;
        }

        public DataTable GetMIDMigrations()
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectNewMID";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }

        //   This method is created to get the office Access information of merchnat
        public List<int> GetMerchantOfficeAccess(string userID)
        {
            List<int> officeAccess = new List<int>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMerchantOfficeAccess";
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.AddWithValue("@ZID", userID);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    officeAccess.Add(int.Parse(rdr["OfficeID"].ToString()));
                }
                rdr.Close();

            }

            return officeAccess;
        }

        // Implemented the method to apply the GMA requirement.

        public bool GMAValidationCheck(User ObjUser, MerchantApp ObjMerchantApp)
        {
            bool validation = true;
            List<bool> listCheck = new List<bool>();

            List<CommonUtility.Util.Offices> MerchantOfficeSearch = new List<CommonUtility.Util.Offices>();
            foreach (int loop in ObjMerchantApp.listOfficeAccess)
            {
                MerchantOfficeSearch.Add((CommonUtility.Util.Offices)loop);
            }
            foreach (Office objUserOffice in ObjUser.OfficeAccess)
            {
                //if ((ObjMerchantApp.Office.Equals(CommonUtility.Util.Offices.LosAngeles)
                //                                  && (!objUserOffice.Name.Equals(CommonUtility.Util.Offices.LosAngeles)))
                //                                  && (MerchantOfficeSearch.Find(x => x.Equals((CommonUtility.Util.Offices)objUserOffice.OfficeID)) == 0))


                if ((ObjMerchantApp.Office.Equals(CommonUtility.Util.Offices.LosAngeles)
                                                  && (!((CommonUtility.Util.Offices)objUserOffice.OfficeID).Equals(CommonUtility.Util.Offices.LosAngeles)))
                                                  && (MerchantOfficeSearch.Find(x => x.Equals((CommonUtility.Util.Offices)objUserOffice.OfficeID)) == 0))
                {
                    listCheck.Add(false);
                }
            }
            if (listCheck.Count == ObjUser.OfficeAccess.Count)
            {
                validation = false;
            }
            return validation;

        }


        public ZeusMultiLinkages GetMultiLinkData(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMultilinkDecision";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            ZeusMultiLinkages multiLink = new ZeusMultiLinkages();

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (rdr.Read())
                {
                    multiLink = new ZeusMultiLinkages()
                    {
                        MultiLinkAccountCount = CommonUtility.Util.if_i(rdr["MultiLinkCount"], 0),
                        MultiLinkDecisionStatusCode = CommonUtility.Util.if_i(rdr["MultiLinkDecision"], 0),
                        MultiLinkDecisionID = CommonUtility.Util.if_i(rdr["MultiLinkDecisionID"], 0),
                        ZID = CommonUtility.Util.if_i(rdr["ZID"], 0)
                    };
                }

                rdr.Close();
            }

            return multiLink;
        }

        public DataTable GetZeus3DEData(Hashtable prms)
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetZeus3DEData";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }

            return dt;

        }

        public DataTable GetRecent3DEStatus(Hashtable prms)
        {

            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetRecent3DEStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }

            return dt;

        }

        /********Added by chandra for PXP-2716: to get the aggregate volume fields from response 
          table in the same procedure instead of making 2 DB calls *****/
        public DataSet GetZeusMultiLinkRefreshLog(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetZeusMultiLinkRefreshLog";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            return ds;

        }
        /******** end of PXP-2716 **************/

        public string GetMerchantTransactionType(string zid)
        {
            string merchantTransactionType = string.Empty;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMerchantTransactionType";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ZID", zid);


            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            if (dr.Read())
                merchantTransactionType = dr["Result"].ToString();

            dr.Close();

            return merchantTransactionType;
        }

        public void UpdateMerchantCheckListFor3DEVendors(string merchantAppUID, string userName)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantCheckListFor3DEVendors";
            cmd.CommandType = CommandType.StoredProcedure;
            if (!string.IsNullOrEmpty(merchantAppUID))
            {
                cmd.Parameters.AddWithValue("@MerchantAppUID", merchantAppUID);
                cmd.Parameters.AddWithValue("@UserName", userName);
            }
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public bool IsMeritCardUser(string agentUId, string meritcardParentAgentUID)
        {
            bool perform = false;
            Hashtable parms = new Hashtable();
            SqlCommand cmd = new SqlCommand();

            string meritcardAgent = meritcardParentAgentUID; //AgentUID for AgentID 6499  
            parms.Add("@AgentUID", meritcardAgent);

            DataTable table = DataAgent.GetSubAgents(parms);

            DataRow[] agentRow = table.Select("AgentUID='" + agentUId + "'");

            if (agentRow.Length > 0)
            {
                perform = true;
            }
            return perform;

        }

        public bool Is3DEResponseExist(string zid)
        {
            bool _return = false;
            try
            {
                Hashtable prms = new Hashtable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_Is3DEResponseExist";
                cmd.CommandType = CommandType.StoredProcedure;
                prms.Add("@zid", zid);
                DataLayer.AppendParamters(cmd, prms);

                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
                if (dr.Read())
                {
                    _return = Boolean.Parse(dr["ResponseExist"].ToString());
                }

                dr.Close();
            }
            catch
            { }
            return _return;
        }

        public void SaveUWFulfillment(MerchantApp agreement, string userName)
        {
            DataUnderwritng dataUW = DataAccess.DataUnderwritingDao;
            DataAgent dataAgent = DataAccess.DataAgentDao;
            UWFulfillment uwAgentFulfillmentDefault = dataAgent.GetAgentFulfillmentDefault(agreement.AgentID);
            if (uwAgentFulfillmentDefault != null)
            {
                //PXP:5768: Ani: Zeus: Rename 'Cambridge' office as 'London'
                if (agreement.Office.Equals(CommonUtility.Util.Offices.London))
                {
                    UWFulfillment uwfulfillment = new UWFulfillment(); //data.GetUWFulfillment(UserSessions.CurrentMerchantApp.ID);
                    uwfulfillment.ZID = Convert.ToInt32(agreement.ID);
                    uwfulfillment.RiskExposure = uwAgentFulfillmentDefault.RiskExposure;
                    uwfulfillment.Period1Volume = uwAgentFulfillmentDefault.Period1Volume;
                    uwfulfillment.Period1NDXDays = uwAgentFulfillmentDefault.Period1NDXDays;
                    uwfulfillment.RefundDays = uwAgentFulfillmentDefault.RefundDays;

                    dataUW.SaveUWFulfillment(uwfulfillment, userName);
                }
            }
        }

        //Added by Koshlendra for PXP-2206: In Zeus if two or more users are editing a ZID at the same time , display a notification message
        /// <summary>
        /// Get the user detail currently editing for ZID
        /// </summary>
        /// <param name="merchantappuid"></param>
        /// <returns>User detail editing ZID</returns>
        public string GetUserEditingForZID(string merchantAppUID)
        {
            string userNameEditingZID = string.Empty;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetUserNamesEditingForZID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MerchantAppUID", merchantAppUID);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            if (dr.Read())
                userNameEditingZID = dr["UserEditing"].ToString();
            dr.Close();
            return userNameEditingZID;
        }

        /// <summary>
        /// Get AppIDs current user who logged out
        /// </summary>
        /// <param name="UserEditing"></param
        /// <returns>appUIDs</returns>
        public string GetAppUIDForUserEditing(string UserEditing)
        {
            string appUIDs = string.Empty;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetAppUIDForUserEditing";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserEditing", UserEditing);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            while (dr.Read())
            {
                if (string.IsNullOrWhiteSpace(appUIDs))
                    appUIDs = dr["UID"].ToString();
                else
                    appUIDs = appUIDs + ',' + dr["UID"].ToString();
            }
            dr.Close();

            return appUIDs;
        }


        /// <summary>
        /// Update user detail currently editing  for ZID
        /// </summary>
        /// <param name="merchantappuid"></param>
        /// <param name="userNameEditingZID"></param
        /// <returns></returns>
        public int UpdateUserEditingForZID(string merchantAppUID, string userNameEditingZID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserEditingforZID";
            cmd.CommandType = CommandType.StoredProcedure;
            if (!string.IsNullOrEmpty(merchantAppUID))
            {
                cmd.Parameters.AddWithValue("@MerchantAppUID", merchantAppUID);
                cmd.Parameters.AddWithValue("@UserEditing", userNameEditingZID);
            }
            int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return rows;
        }
        /******** End of PXP-2206 **************/
        // Niranjan: PXP-4366 Move hard coded IPs into the Database.
        public DataTable GetWebHostValidIps()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectWebHostValidIPs";
            cmd.CommandType = CommandType.StoredProcedure;

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        /// <summary>
        /// PXP-6182 start
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public IList<GenericListItem> GetMerchantAppsPurchaseProductMethods(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantAppsPurchaseOrOrderProducts";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;
            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                item.Selected = DataLayer.Field2Bool(dr["Enabled"]);
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //code added by koshlendra for PXP-6013 start
        public void UpdateMerchantAppsPurchaseOrOrderProduct(Hashtable prms)
        {
            SqlCommand Cmd = new SqlCommand();

            Cmd.CommandText = "sp_UpdateMerchantAppsPurchaseOrOrderProducts";
            Cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(Cmd, prms);

            DataLayer.ExecuteSQL(Cmd, DataLayer.ConnectStringBuild());
        }
        /// <summary>
        /// PXP-6182 end
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>

        public IList<GenericListItem> GetNMIVendors(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetNMIVendors";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["CRMUID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //Niranjan PXP-8045
        public IList<GenericListItem> GetDeployType(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchDeployType";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["DeployType"].ToString();
                item.ItemValue = dr["ID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        //:START: Added Method to check record already exists in MerchantAppSevices table in DB PXP-8618 By Rohit Thakur
        public bool IsExistsMerchantAppServiceName(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_IsExistsMerchantAppServiceName";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()) == "1";
        }
        //PXP-8896 abarua//PXP-10067 abarua
        // Method to insert CRMConsentRequestLog
        public int SaveCRMConsentRequestLog(string NMITransID, string CRM, string UserCreated, string RequestData, string ResponseData)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCRMConsentRequestLog";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@NMITransID", NMITransID);
            cmd.Parameters.AddWithValue("@CRM", CRM);
            cmd.Parameters.AddWithValue("@UserCreated", UserCreated);
            cmd.Parameters.AddWithValue("@RequestData", RequestData);
            cmd.Parameters.AddWithValue("@ResponseData", ResponseData);
            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        /// <summary>
        /// Fady Massoud 
        /// PXP-16118 Development to ping Konnektive API
        /// </summary>
        /// <param name="CRMUID"></param>
        /// <returns></returns>
        public IEnumerable<long> GetCRMTransIDList(int TableID, string CRMUID)
        {
            IEnumerable<long> _return = Enumerable.Empty<long>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetCRMTransIDList";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TableID", TableID);
                cmd.Parameters.AddWithValue("@CRMUID", CRMUID);

                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
                IList<long> list = new List<long>();
                while (dr.Read())
                {
                    list.Add(Convert.ToInt64(dr["NMITransID"]));
                }
                dr.Close();
                return list;
            }
            catch (SqlException exc)
            {
            }
            return _return;
        }

        /// <summary>
        /// Fady Massoud 
        /// PXP-16118 Development to ping Konnektive API
        /// </summary>
        /// <param name="CRMUID"></param>
        /// <param name="NMITransID"></param>
        /// <param name="IsSuccess"></param>
        /// <param name="HttpStatusCode"></param>
        /// <param name="RequestData"></param>
        /// <param name="ResponseData"></param>
        /// <param name="UserModified"></param>
        /// <returns></returns>
        public bool UpdateCRMConsentLog(int TableID, string CRMUID, long NMITransID, bool IsSuccess, int HttpStatusCode, string RequestData, string ResponseData, string UserModified)
        {
            bool _return = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCRMConsentLog";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TableID", TableID);
                cmd.Parameters.AddWithValue("@CRMUID", CRMUID);
                cmd.Parameters.AddWithValue("@NMITransID", NMITransID);
                cmd.Parameters.AddWithValue("@IsSuccess", IsSuccess);
                cmd.Parameters.AddWithValue("@HttpStatusCode", HttpStatusCode);
                cmd.Parameters.AddWithValue("@RequestData", RequestData);
                cmd.Parameters.AddWithValue("@ResponseData", ResponseData);
                cmd.Parameters.AddWithValue("@UserModified", UserModified);
                int rows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                _return = (rows > 0) ? true : false;
            }
            catch (SqlException exc)
            {
            }
            return _return;
        }

        //PXP-7866 abarua
        // Method to insert NMIMerchantAPIResponse
        public int SaveNMIMerchantAPIResponse(string MerchantID, string APIType, string RequestString, string ResponseString)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Sp_insertnmimerchantapiresponse";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MerchantID", MerchantID);
            cmd.Parameters.AddWithValue("@Type", APIType);
            cmd.Parameters.AddWithValue("@RequestString", RequestString);
            cmd.Parameters.AddWithValue("@ResponseString", ResponseString);
            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        //PXP-7866 abarua
        // Method to insert NMIMerchantAPIResponse
        public int SaveNMIMerchantAPI(MerchantApp app)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Sp_InsertUpdateNmiMerchantApi";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MerchantID", app.ID);
            cmd.Parameters.AddWithValue("@LockdownNMIId", app.LockdownNMIId);
            cmd.Parameters.AddWithValue("@LockdownPlanId", app.LockdownPlanId);
            cmd.Parameters.AddWithValue("@LockdownNMIUsername", app.LockdownNMIUsername);
            cmd.Parameters.AddWithValue("@LockdownKey", app.LockdownKey);
            if (app.LockdownDate != null && app.LockdownDate != DateTime.MinValue)
                cmd.Parameters.AddWithValue("@LockdownDate", app.LockdownDate);
            cmd.Parameters.AddWithValue("@AffiliateNMIId", app.AffiliateNMIId);
            cmd.Parameters.AddWithValue("@AffiliatePlanId", app.AffiliatePlanId);
            cmd.Parameters.AddWithValue("@AffiliateUsername", app.AffiliateUsername);
            cmd.Parameters.AddWithValue("@AffiliateKey", app.AffiliateKey);
            if (app.AffiliateDate != null && app.AffiliateDate != DateTime.MinValue)
                cmd.Parameters.AddWithValue("@AffiliateDate", app.AffiliateDate);
            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        //:START: Added Method to Checks if Nmi Merchant Api Username already exsists for Type in database PXP-7866 By Abarua
        public bool IsExistsNmiMerchantApiUsername(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_IsExistsNmiMerchantApiUsername";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()) == "1";
        }
        //:END: Added Method to Checks if Nmi Merchant Api Username already exsists for Type in database for PXP-8417 By Abarua
        //PXP-8043 Sanidhya Start
        /// <summary>
        /// Get list of Active CRMs
        /// </summary>
        /// <param name="prms"></param>
        /// <returns></returns>
        public IList<NmiAffiliatePlanId> GetNmiAffiliatePlanIdList(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Sp_GetNMI_AffiliatePlanID";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<NmiAffiliatePlanId> list = new List<NmiAffiliatePlanId>();
            while (dr.Read())
            {
                NmiAffiliatePlanId nmiAffiliatePlanId = new NmiAffiliatePlanId();
                nmiAffiliatePlanId.Id = Convert.ToInt32(dr["Id"]);
                nmiAffiliatePlanId.PlanUID = dr["PlanUID"].ToString();
                nmiAffiliatePlanId.PlanId = dr["PlanId"].ToString();
                list.Add(nmiAffiliatePlanId);
            }
            dr.Close();
            return list;
        }
        //PXP-8043 Sanidhya End

        //:START: Added Method to get the MasterMRP Merchant ID for same MLE and TaxId for PXP-9145 By Koshlendra
        public string GetMasterMRPZIDForSameMLEandTaxID(Hashtable prms)
        {
            string masterMRPZID = string.Empty;
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetMasterMRPZIDForSameMLEandTaxID";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);


                SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

                while (dr.Read())
                {

                    masterMRPZID = dr["MasterMRPZID"].ToString();

                }
                dr.Close();
            }
            catch
            {
            }

            return masterMRPZID;
        }
        //:END: Added Method to get the MasterMRP Merchant ID for same MLE and TaxId for PXP-9145 By Koshlendra

        //code added by koshlendra for Populate Fixed fee from database start
        public IList<GenericListItem> PopulateBankFixedFees(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_PopulateBanksFixedFee";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["FeeValue"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //code added by koshlendra for Populate Fixed fee from database end
        //PXP-11701
        public IList<GenericListItem> GetbillingMethod(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchBillingMethod";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["BillingMethod"].ToString();
                item.ItemValue = dr["BillingMethodUID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //End PXP-11701
        //Code added for PXP-12596
        public IList<GenericListItem> GetChannelSalesManager(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectChannelSalesManager";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["UserName"].ToString();
                item.ItemValue = dr["UserID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //End Code added for PXP-12596
        //Code added for PXP-13345
        public bool CheckDuplicateTicketByTicketCategory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_CheckDuplicateTicketByTicketCategory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            return DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()) == "1";
        }
        //End code added for PXP-13345
        //Start Code added for PXP-14238
        public IList<GenericListItem> GetTicketApprovalManager(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectTicketApprovalManager";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["UserName"].ToString();
                item.ItemValue = dr["UserID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //End Code added for PXP-14238

        //Start Code added for PXP-15331
        public void UpdateMerchantWithAgencyFlag(string MerchantAppUID, bool IsWithAgency)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantWithAgencyFlag";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@IsWithAgency", IsWithAgency));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        //End code added for PXP-15331

        //start code for PXP-15978
        public int UpdateMerchantAppPXP(MerchantApp agreement)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantAppPXP";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UID", agreement.MerchantAppUID));
            cmd.Parameters.Add(new SqlParameter("@ID", DataLayer.Int2Field(agreement.ID)));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", DataLayer.UID2Field(agreement.StatusUID)));
            cmd.Parameters.Add(new SqlParameter("@GatewayModeUID", DataLayer.UID2Field(agreement.GatewayModeUID)));
            cmd.Parameters.Add(new SqlParameter("@SettlementSchedule", agreement.SettlementSchedule));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", agreement.UserUpdated));

            return DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }
        //end code for PXP-15978

        /// <summary>
        /// InsertPaymentXPDefaultSettings to Implement PXP-16593
        /// </summary>
        /// <param name="MerchantAppUID"></param>
        /// <param name="UserName"></param>
        /// <param name="Cheked"></param>
        public void InsertPaymentXPDefaultSettings(string MerchantID, string UserName, bool Checked)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertPaymentXPDefaultSettings";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantID", MerchantID));
            cmd.Parameters.Add(new SqlParameter("@UserName", UserName));
            cmd.Parameters.Add(new SqlParameter("@Checked", Checked));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public Dictionary<string, string> GetPortalConfigFromDB(string portalName, string componentName)
        {
            Dictionary<string, string> JobConfigKeyValueList = null;
            Hashtable prms = new Hashtable();
            prms.Add("@PortalName", portalName);
            prms.Add("@ComponentName", componentName);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectPortalConfig";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            using (SqlDataReader Reader = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                if (Reader.HasRows)
                {
                    JobConfigKeyValueList = new Dictionary<string, string>();

                    while (Reader.Read())
                        JobConfigKeyValueList.Add(Convert.ToString(Reader["Key"]), Convert.ToString(Reader["Value"]));
                }
            }

            return JobConfigKeyValueList;
        }

        //Start Code added for DM-107
        public IList<GenericListItem> GetQAAppErrorOccurredStage(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectQAAppErrorOccurredStage";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["ErrorOccurredStageName"].ToString();
                item.ItemValue = dr["ErrorOccurredStageID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetQAAppErrorFoundBy(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectQAAppErrorFoundBy";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["QAAppErrorFoundByName"].ToString();
                item.ItemValue = dr["QAAppErrorFoundByID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetQAAppDepartment(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectQAAppDepartment";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["QAAppDepartmentName"].ToString();
                item.ItemValue = dr["QAAppDepartmentID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetQAAppCategory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectQAAppCategory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["QAAppCategoryName"].ToString();
                item.ItemValue = dr["QAAppCategoryID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetQAAppSubCategory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectQAAppSubCategory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["QAAppSubCategoryName"].ToString();
                item.ItemValue = dr["QAAppSubCategoryID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //End Code added for DM-107

        //Start code for PXP-18162
        public IList<GenericListItem> GetQATicketCategory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectQATicketCategory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["TicketCategoryName"].ToString();
                item.ItemValue = dr["TicketCategoryID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        public IList<GenericListItem> GetQATicketSubCategory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectQATicketSubCategory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["TicketSubCategoryName"].ToString();
                item.ItemValue = dr["TicketSubCategoryID"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }
        //End code for PXP-18162

        // BEGIN - Functions for DM-3437
        public DataTable GetStatusByMerchantMID(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_MIDMapping_GetMIDValues";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());
            return dt;
        }

        public void UpdateCBXcaliberMID_ByUser(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_MIDMapping_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

        }
        // END - functions for DM-3437

        //Ani DM-5044
        public DataTable GetSecretKeys()
        {
            DataTable dt = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetSecretKeys";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringTransDB());

            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }

            return dt;
        }
        public bool UpdateUserEmailAsMerchant(string UserName, string HookTableKeyUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateUserEmailAsMerchant";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserName", UserName));
            cmd.Parameters.Add(new SqlParameter("@HookTableKeyUID", HookTableKeyUID));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows > 0;
        }

        //Ani: DM-5755
        public bool UpdateVendorMerchants(int vendorID, string merchantID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateVendorMerchants";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@VendorID", vendorID));
            cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantID));
            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return intRows > 0;
        }
    }
}