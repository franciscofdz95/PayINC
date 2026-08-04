using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public enum CBPlusPlatform
    {
        Ethoca = 1,
        Verifi = 2,
    }

    public class DataCBDef
    {
        public static Dictionary<CBPlusPlatform, string> GetPlatformMemberIds(int merchantId)
        {
            Dictionary<CBPlusPlatform, string> memberIds = new Dictionary<CBPlusPlatform, string>();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCBMSMemberId";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MerchantId", merchantId);

            using (SqlDataReader rdr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringTransDB()))
            {
                while (rdr.Read())
                {
                    CBPlusPlatform platform = (CBPlusPlatform)int.Parse(rdr["CBDefSourceID"].ToString());

                    if (memberIds.ContainsKey(platform))
                    {
                        memberIds[platform] = rdr["PlatformMerchantID"].ToString();
                    }
                    else
                    {
                        memberIds.Add(platform, rdr["PlatformMerchantID"].ToString());
                    }
                }

                rdr.Close();
            }

            return memberIds;
        }

        public static int UpdatePlatformMemberId(int merchantId, CBPlusPlatform platform, string memberId)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateCBMSMemberId";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MerchantId", merchantId);
            cmd.Parameters.AddWithValue("@MemberId", memberId);
            cmd.Parameters.AddWithValue("@PlatformId", platform.GetHashCode());

            int rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringTransDB());

            return rowsAffected;
        }


        public static DataTable SearchCBDefCase(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBDefCase";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringTransDB());

            return dt;
        }
    }
}
