using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace PaymentXP.DataObjects
{
    public class DataSalesForce
    {

        public static void InsertMerchantSalesForceID(int zid, int sales_force_id)
        {
            // default: payment_type_id = 1 for CC
            InsertMerchantSalesForceID(zid, sales_force_id, 1, null);

        }

        public static void InsertMerchantSalesForceID(int zid, int sales_force_id, int payment_type_id)
        {
            InsertMerchantSalesForceID(zid, sales_force_id, payment_type_id, null);
        }

        /// <summary>
        /// insert into MerchantSalesForce table
        /// </summary>
        /// <param name="zid"></param>
        /// <param name="sales_force_id"></param>
        /// <param name="CC_OR_ACH">1 = CC, 2 = ACH</param>
        public static void InsertMerchantSalesForceID(int zid, int sales_force_id, int payment_type_id, string user_created)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SF_InsertMerchantSalesForce";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@ZID", zid);
            prms.Add("@SalesForceID", sales_force_id);
            prms.Add("@PaymentTypeID", payment_type_id);

            if (!string.IsNullOrWhiteSpace(user_created))
            {
                prms.Add("@UserCreated", user_created);
            }

            DataLayer.AppendParamters(cmd, prms);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }

        public static void InsertPartnerSalesForceID(int partner_id, int sales_force_id)
        {
            InsertPartnerSalesForceID(partner_id, sales_force_id, null);
        }

        public static void InsertPartnerSalesForceID(int partner_id, int sales_force_id, string user_created)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SF_InsertPartnerSalesForce";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();
            prms.Add("@PartnerID", partner_id);
            prms.Add("@SalesForceID", sales_force_id);

            if (!string.IsNullOrWhiteSpace(user_created))
            {
                prms.Add("@UserCreated", user_created);
            }

            DataLayer.AppendParamters(cmd, prms);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

        }
    }
}
