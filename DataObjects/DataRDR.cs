using CommonUtility;
using PaymentXP.BusinessObjects;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.DataObjects
{
    public static class DataRDR
    {

        #region - SELECT
        public static List<REF_Attribute> GetAttributes()
        {
            List<REF_Attribute> _list = new List<REF_Attribute>();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetProductRuleAttributes";
            cmd.CommandType = CommandType.StoredProcedure;
            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    _list.Add(new REF_Attribute()
                    {
                        ID = rdr.GetValue<int>("Id"),
                        Name = rdr.GetValue<string>("Name"),
                        Description = rdr.GetValue<string>("Description"),
                    });
                }
                rdr.Close();
            }
            return _list;
        }

        public static List<REF_Operator> GetOperators()
        {
            List<REF_Operator> _list = new List<REF_Operator>();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetProductRuleOperators";
            cmd.CommandType = CommandType.StoredProcedure;
            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    _list.Add(new REF_Operator()
                    {
                        ID = rdr.GetValue<int>("Id"),
                        Name = rdr.GetValue<string>("Name"),
                        Description = rdr.GetValue<string>("Description"),
                        AttributeId = rdr.GetValue<int>("AttributeId")
                    });
                }
                rdr.Close();
            }
            return _list;
        }

        public static List<REF_AttributeUIControlValue> GetControlValues()
        {
            List<REF_AttributeUIControlValue> _list = new List<REF_AttributeUIControlValue>();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetProductRuleUIControlValues";
            cmd.CommandType = CommandType.StoredProcedure;
            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    _list.Add(new REF_AttributeUIControlValue()
                    {
                        ID = rdr.GetValue<int>("Id"),
                        DefaultValue = rdr.GetValue<string>("DefaultValue"),
                        AttributeId = rdr.GetValue<int>("AttributeId")
                    });
                }
                rdr.Close();
            }
            return _list;
        }

        public static List<ProductRule> GetProductRules(int productID, ePortals portal, int merchantId = 0, int retrievalId = 0, int agentId = 0, int feeId = 0)
        {
            List<ProductRule> _list = new List<ProductRule>();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetProductRules";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ProductId", productID));
            cmd.Parameters.Add(new SqlParameter("@MerchantId", merchantId));
            cmd.Parameters.Add(new SqlParameter("@RetrievalId", retrievalId));
            cmd.Parameters.Add(new SqlParameter("@AgentId", agentId));
            cmd.Parameters.Add(new SqlParameter("@FeeId", feeId));
            cmd.Parameters.Add(new SqlParameter("@PortalId", (int)portal));
            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    _list.Add(new ProductRule(portal)
                    {
                        Id = rdr.GetValue<int>("ID"),
                        Name = rdr.GetValue<string>("Name"),
                        MerchantID = rdr.GetValue<int>("MerchantId"),
                        RetrievalID = rdr.GetValue<int>("RetrievalId"),
                        AgentID = rdr.GetValue<int>("AgentId"),
                        FeeId = rdr.GetValue<int>("FeeId"),
                        OrderId = rdr.GetValue<int>("OrderId")
                    });
                }
                rdr.Close();
            }
            return _list;
        }

        public static List<ProductRuleDetail> GetProductRuleDetails(int ruleID, ePortals portal)
        {
            List<ProductRuleDetail> _list = new List<ProductRuleDetail>();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetProductRuleDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@RuleID", ruleID));
            cmd.Parameters.Add(new SqlParameter("@PortalId", (int)portal));
            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    _list.Add(new ProductRuleDetail(portal)
                    {
                        Id = rdr.GetValue<int>("ID"),
                        AttributeId = rdr.GetValue<int>("AttributeId"),
                        OperatorId = rdr.GetValue<int>("OperatorId"),
                        UIControlId = rdr.GetValue<int>("UIControlId"),
                        ControlValueId = rdr.GetValue<int>("ControlValueId"),
                        UIControlValue = rdr.GetValue<string>("UIControlValue"),
                        OrderId = rdr.GetValue<int>("OrderId")
                    });
                }
                rdr.Close();
            }
            return _list;
        }
        #endregion

        #region - INSERT
        public static int InsertProductRule(ProductRule model)
        {
            int _ruleId = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertProductRule";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Name", model.Name));
            cmd.Parameters.Add(new SqlParameter("@ProductId", model.ProductId));
            cmd.Parameters.Add(new SqlParameter("@OrderId", model.OrderId));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", model.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@MerchantId", model.MerchantID));
            cmd.Parameters.Add(new SqlParameter("@RetrievalID", model.RetrievalID));
            cmd.Parameters.Add(new SqlParameter("@AgentID", model.AgentID));
            cmd.Parameters.Add(new SqlParameter("@FeeId", model.FeeId));
            cmd.Parameters.Add(new SqlParameter("@PortalId", model.PortalId));

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    _ruleId = rdr.GetValue<int>("RuleId");
                }
                rdr.Close();
            }
            return _ruleId;
        }

        public static int InsertProductRuleDetail(ProductRuleDetail model)
        {
            int _ruleDetail = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertProductRuleDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ProductRuleId", model.ProductRuleId));
            cmd.Parameters.Add(new SqlParameter("@AttributeId", model.AttributeId));
            cmd.Parameters.Add(new SqlParameter("@OperatorId", model.OperatorId));
            cmd.Parameters.Add(new SqlParameter("@UIControlId", model.UIControlId));
            cmd.Parameters.Add(new SqlParameter("@ControlValueId", model.ControlValueId));
            cmd.Parameters.Add(new SqlParameter("@UIControlValue", model.UIControlValue));
            cmd.Parameters.Add(new SqlParameter("@OrderId", model.OrderId));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", model.UserCreated));
            cmd.Parameters.Add(new SqlParameter("@PortalId", model.PortalId));

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    _ruleDetail = rdr.GetValue<int>("RuleDetailId");
                }
                rdr.Close();
            }
            return _ruleDetail;
        }
        #endregion

        #region - DELETE

        public static void DeleteProductRule(int Id, string UserModified, ePortals portal)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteProductRule";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Id", Id));
            cmd.Parameters.Add(new SqlParameter("@UserModified", UserModified));
            cmd.Parameters.Add(new SqlParameter("@PortalId", (int)portal));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        public static void DeleteProductRuleDetail(int Id, string UserModified, ePortals portal, int RuleId = 0)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DeleteProductRuleDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Id", Id));
            cmd.Parameters.Add(new SqlParameter("@RuleId", RuleId));
            cmd.Parameters.Add(new SqlParameter("@UserModified", UserModified));
            cmd.Parameters.Add(new SqlParameter("@PortalId", (int)portal));

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        #endregion

        #region _ UPDATE
        public static void UpdateProductRule(ProductRule model)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateProductRule";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Id", model.Id));
            cmd.Parameters.Add(new SqlParameter("@Name", model.Name));
            cmd.Parameters.Add(new SqlParameter("@OrderId", model.OrderId));
            cmd.Parameters.Add(new SqlParameter("@UserModified", model.UserModified));
            cmd.Parameters.Add(new SqlParameter("@PortalId", model.PortalId));
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        public static void UpdateProductRuleDetail(ProductRuleDetail model)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateProductRuleDetail";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Id", model.Id));
            cmd.Parameters.Add(new SqlParameter("@AttributeId", model.AttributeId));
            cmd.Parameters.Add(new SqlParameter("@OperatorId", model.OperatorId));
            cmd.Parameters.Add(new SqlParameter("@UIControlId", model.UIControlId));
            cmd.Parameters.Add(new SqlParameter("@ControlValueId", model.ControlValueId));
            cmd.Parameters.Add(new SqlParameter("@UIControlValue", model.UIControlValue));
            cmd.Parameters.Add(new SqlParameter("@OrderId", model.OrderId));
            cmd.Parameters.Add(new SqlParameter("@UserModified", model.UserModified));
            cmd.Parameters.Add(new SqlParameter("@PortalId", model.PortalId));
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }
        #endregion


        #region - AppXP 

        public static bool CopyAppsRulesToMerchantRules(string merchantId, string userName)
        {
            var _IsCopied = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_CopyAppsRulesToMerchantRules";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantId));
                cmd.Parameters.Add(new SqlParameter("@UserCreated", userName));
                using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    rdr.Read();
                    _IsCopied = rdr.GetValue<bool>("IsCopied");
                    rdr.Close();
                }
            }
            catch (Exception ex)
            {
            }

            return _IsCopied;
        }
        #endregion

        public static bool CopyAgentsRulesToAppsRules(int retrievalId, int agentId, int feeId, string userName)
        {
            var _IsCopied = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_CopyAgentRulesToAppsRules";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@RetrievalId", retrievalId));
                cmd.Parameters.Add(new SqlParameter("@AgentId", agentId));
                cmd.Parameters.Add(new SqlParameter("@FeeId", feeId));
                cmd.Parameters.Add(new SqlParameter("@UserCreated", userName));

                using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
                {
                    rdr.Read();
                    _IsCopied = rdr.GetValue<bool>("IsCopied");
                    rdr.Close();
                }
            }
            catch (Exception ex)
            {
            }

            return _IsCopied;
        }

        #region History
        public static void InsertProductRuleHistory(ProductRuleHistory model)
        {            
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertProductRuleHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@PortalId", (int)model.Portal));
            cmd.Parameters.Add(new SqlParameter("@MerchantId", model.MerchantId));
            cmd.Parameters.Add(new SqlParameter("@FilterId", model.FilterId));
            cmd.Parameters.Add(new SqlParameter("@FieldId", model.FieldId));
            cmd.Parameters.Add(new SqlParameter("@FieldName", model.FieldName));
            cmd.Parameters.Add(new SqlParameter("@Action", model.Action));
            cmd.Parameters.Add(new SqlParameter("@OldValue", model.OldValue));
            cmd.Parameters.Add(new SqlParameter("@NewValue", model.NewValue));
            cmd.Parameters.Add(new SqlParameter("@UserCreated", model.UserCreated));
            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public static DataTable GetProductRuleHistory(string merchantId, int filterId, int pageSize, int pageIndex, int sortDirection)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetProductRuleHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MerchantId", merchantId));
            cmd.Parameters.Add(new SqlParameter("@FilterId", filterId));
            cmd.Parameters.Add(new SqlParameter("@PageSize", pageSize));
            cmd.Parameters.Add(new SqlParameter("@PageIndex", pageIndex));
            cmd.Parameters.Add(new SqlParameter("@SortDirection", sortDirection));

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        public static List<KeyValuePair<string, string>> SelectProductRuleHistoryFilter(string merchantId)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectProductRuleHistoryFilter";
            cmd.CommandType = CommandType.StoredProcedure;

            List<KeyValuePair<string, string>> _list = new List<KeyValuePair<string, string>>();
            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild()))
            {
                while (rdr.Read())
                {
                    _list.Add(new KeyValuePair<string, string>(rdr.GetValue<string>("Id"), rdr.GetValue<string>("Name")));
                }
                rdr.Close();
            }
            return _list;
        }
        #endregion
    }
}
