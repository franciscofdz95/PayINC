using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data.SqlClient;
using System.Data;


namespace PaymentXP.DataObjects
{
    public class DataRules
    {
        private static DataRules m_Instance;

        public static DataRules GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataRules();

            return m_Instance;
        }

        public DataRules()
        { }

        string ConnectionString = "Data Source=mpsBronze;Initial Catalog=TransDB;Integrated Security=True;";
        public XPRule GetRule(Hashtable prms)
        {
            DataRules DTN = DataAccess.DataRulesDao;
            IList<XPRule> list = this.GetRules(prms);
            prms.Clear();

            if (list.Count > 0)
            {
                prms.Add("@RuleID", list[0].RuleID);                
                list[0].RuleConditions = GetConditions(prms);                
                return list[0];
            }
            else
                return null;
        }

        public IList<XPRule> GetRules(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_SelectMerchantRules";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, ConnectionString);

            IList<XPRule> list = new List<XPRule>();
            XPRule item = null;

            while (dr.Read())
            {
                item = new XPRule();
                item.RuleID = Convert.ToInt32(dr["RuleID"].ToString());
                item.RuleName = dr["RuleName"].ToString();
                item.RuleDescription = dr["RuleDescription"].ToString();
                item.ResponseMessage = dr["ResponseMessage"].ToString();
                item.RuleAction = Convert.ToInt32(dr["RuleAction"].ToString());
                item.UserCreated = dr["UserCreated"].ToString();
                item.DateCreated = Convert.ToDateTime(dr["DateCreated"].ToString());
                if (!dr["DateDeleted"].ToString().Equals(string.Empty))
                    item.DateDeleted = Convert.ToDateTime(dr["DateDeleted"].ToString());
                if (!dr["DateDisabled"].ToString().Equals(string.Empty))
                    item.DateDisabled = Convert.ToDateTime(dr["DateDisabled"].ToString());
                item.UserDeleted = dr["UserDeleted"].ToString();
                item.UserDisabled = dr["UserDisabled"].ToString();
                item.MerchantID = Convert.ToInt32(dr["MerchantID"].ToString());
                item.Priority = Convert.ToInt32(dr["Priority"].ToString());
                item.ActionType = dr["ActionType"].ToString();
                item.Active = Convert.ToBoolean(dr["Active"].ToString());

                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<XPCondition> GetConditions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_SelectRuleConditions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, ConnectionString);

            IList<XPCondition> list = new List<XPCondition>();
            XPCondition item = null;

            while (dr.Read())
            {
                item = new XPCondition();
                item.ConditionID = Convert.ToInt32(dr["ConditionID"].ToString());
                item.RuleID = Convert.ToInt32(dr["RuleID"].ToString());
                item.FieldName = dr["FieldName"].ToString();
                item.FieldValue = dr["FieldValue"].ToString();
                item.FieldComparison = Convert.ToInt32(dr["RuleOperator"].ToString());
                item.OperatorName = dr["OperatorName"].ToString();
                item.Active = Convert.ToBoolean(dr["Active"]);
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetFieldNames(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_SelectFieldNames";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, ConnectionString);

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemValue = dr["FieldID"].ToString();
                item.ItemText = dr["FieldName"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public DataTable GetFieldName(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_SelectFieldNames";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, ConnectionString);
        
            return dt;
        }

        public IList<GenericListItem> GetRuleActions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_SelectRuleActions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, ConnectionString);

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemValue = dr["RuleActionID"].ToString();
                item.ItemText = dr["ActionType"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public IList<GenericListItem> GetRuleOperators(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_SelectRuleOperators";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, ConnectionString);

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemValue = dr["RuleOperatorID"].ToString();
                item.ItemText = dr["OperatorDescription"].ToString();
                list.Add(item);
            }

            dr.Close();
            return list;
        }

        public DataSet GetRuleConditions(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_SelectRuleConditions";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, ConnectionString);
            return ds;
        }

        public DataSet GetMerchantRules(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_SelectMerchantRules";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, ConnectionString);
            return ds;
        }

        public void InsertRule(XPRule rule)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_InsertMerchantRules";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", rule.MerchantID);
            prms.Add("@RuleName", rule.RuleName);
            prms.Add("@RuleDescription", rule.RuleDescription);
            prms.Add("@ResponseMessage", rule.ResponseMessage);
            prms.Add("@RuleAction", rule.RuleAction);
            prms.Add("@Active", rule.Active);
            prms.Add("@Priority", rule.Priority);
            prms.Add("@UserCreated", rule.UserCreated);
            prms.Add("@DateCreated", DateTime.Now);

            if (!rule.DateDeleted.Year.Equals(0001))
                prms.Add("@DateDeleted", rule.DateDeleted);
            else
                prms.Add("@DateDeleted", DBNull.Value);

            if (!rule.DateDisabled.Year.Equals(0001))
                prms.Add("@DateDisabled", rule.DateDisabled);
            else
                prms.Add("@DateDisabled", DBNull.Value);


            DataLayer.AppendParamters(cmd, prms);
            SqlParameter prm = new SqlParameter("@RuleID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);


            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, ConnectionString));

            if (intRows > 0)
            {
                rule.RuleID = Convert.ToInt32(cmd.Parameters["@RuleID"].Value.ToString());
            }
            else
            {
                rule.RuleID = -1;
            }
        }

        public int UpdateRule(XPRule rule)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_UpdateMerchantRules";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", rule.MerchantID);
            prms.Add("@RuleID", rule.RuleID);
            prms.Add("@RuleName", rule.RuleName);
            prms.Add("@RuleDescription", rule.RuleDescription);
            prms.Add("@ResponseMessage", rule.ResponseMessage);
            prms.Add("@RuleAction", rule.RuleAction);
            prms.Add("@Active", rule.Active);
            prms.Add("@Priority", rule.Priority);

            if (!rule.DateDeleted.Year.Equals(0001))
                prms.Add("@DateDeleted", rule.DateDeleted);
            else
                prms.Add("@DateDeleted", DBNull.Value);

            if (!rule.DateDisabled.Year.Equals(0001))
                prms.Add("@DateDisabled", rule.DateDisabled);
            else
                prms.Add("@DateDisabled", DBNull.Value);


            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, ConnectionString);
            return intRows;
        }

        public void InsertRuleCondition(XPCondition ruleCondition)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_InsertRuleConditions";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@RuleID", ruleCondition.RuleID);
            prms.Add("@FieldName", ruleCondition.FieldName);
            prms.Add("@FieldValue", ruleCondition.FieldValue);
            prms.Add("@RuleOperator", ruleCondition.FieldComparison);

            DataLayer.AppendParamters(cmd, prms);
            SqlParameter prm = new SqlParameter("@ConditionID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);


            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, ConnectionString));

            if (intRows > 0)
            {
                ruleCondition.ConditionID = Convert.ToInt32(cmd.Parameters["@ConditionID"].Value.ToString());
            }
            else
            {
                ruleCondition.ConditionID = -1;
            }
        }

        public int UpdateRuleCondition(XPCondition ruleCondition)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_UpdateRuleConditions";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ConditionID", ruleCondition.ConditionID);
            prms.Add("@RuleID", ruleCondition.RuleID);
            prms.Add("@FieldName", ruleCondition.FieldName);
            prms.Add("@FieldValue", ruleCondition.FieldValue);
            prms.Add("@RuleOperator", ruleCondition.FieldComparison);
            prms.Add("@Active", ruleCondition.Active);

            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, ConnectionString);
            return intRows;
        }

        public void UpdateRulePriority(XPRule rule)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_FraudXP_UpdateRulePriority";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@RuleID", rule.RuleID);
            prms.Add("@Priority", rule.Priority);

            DataLayer.AppendParamters(cmd, prms);
            int intRows = DataLayer.ExecuteSQL(cmd, ConnectionString);
        }
    }
}
