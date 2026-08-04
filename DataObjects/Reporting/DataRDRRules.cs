using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Linq;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects.Reporting
{
    public class DataRDRRules
    {
        private static DataTable GetRDRRules(Hashtable prms)
        {
            DataTable dt = null;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "[dbo].[sp_RDR_VerifyEmail]";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            return dt;
        }

        public static List<RDRRules> GetRDRRules(string Id, int ProductID, ePortals Portal)
        {
            List<RDRRules> rulelist = new List<RDRRules>();
            try
            {
                Hashtable prms = new Hashtable();
                prms.Add("@Id", Id);
                prms.Add("@ProductId", ProductID.ToString());
                prms.Add("@PortalId", (int)Portal);
                DataTable ds = GetRDRRules(prms);

                if (ds != null && ds.Rows.Count > 0)
                {
                    rulelist = ds.AsEnumerable()
                        .Select(dataRow => new RDRRules
                        {
                            RuleId = dataRow.Field<int>("RuleId"),
                            RuleName = dataRow.Field<string>("RuleName"),
                            ProductRuleStatus = dataRow.Field<bool>("ProductRuleStatus"),
                            OrderId = dataRow.Field<int>("OrderId"),

                            RuleDetailId = dataRow.Field<int>("RuleDetailId"),
                            RuleDetailStatus = dataRow.Field<bool>("RuleDetailStatus"),

                            AttributeId = dataRow.Field<int>("AttributeId"),
                            AttributeName = dataRow.Field<string>("AttributeName"),

                            OperatorId = dataRow.Field<int>("OperatorId"),
                            OperatorName = dataRow.Field<string>("OperatorName"),

                            ValueId = dataRow.Field<int?>("ValueId"),
                            Value = dataRow.Field<string>("Value"),
                            IsDropDown = dataRow.Field<bool>("IsDropDown")
                        }).ToList();
                }
            }
            catch (Exception)
            {
                rulelist = new List<RDRRules>();
            }

            return rulelist;
        }
    }
}
