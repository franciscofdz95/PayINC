using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace PaymentXP.DataObjects
{
    public class DataCBReasonCodes
    {

        public static Dictionary<string, CBReasonCodes> GetCBResponseCodes()
        {
            Dictionary<string, CBReasonCodes> di = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCBReasonCodes";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    di = new Dictionary<string, CBReasonCodes>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        CBReasonCodes obj = FillCBReasonCodes(dr);

                        di.Add(obj.id.Trim(), obj);
                    }
                }
            }

            return di;

        }

        public static Dictionary<string, CBReasonCodes> GetRRResponseCodes()
        {
            Dictionary<string, CBReasonCodes> di = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectRRReasonCodes";
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    di = new Dictionary<string, CBReasonCodes>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        CBReasonCodes obj = FillCBReasonCodes(dr);
                        obj.IsRetrieval = true;

                        if (!string.IsNullOrEmpty(obj.bankType))
                        {
                            di.Add(obj.name.Trim(), obj);
                        }
                    }
                }
            }

            return di;

        }

        private static CBReasonCodes FillCBReasonCodes(DataRow dr)
        {
            CBReasonCodes obj = null;

            if (dr != null)
            {
                obj = new CBReasonCodes();

                obj.bankType = dr["bankType"].ToString().Trim();
                obj.description = dr["description"].ToString().Trim();
                obj.id = dr["id"].ToString().Trim();
                obj.name = dr["name"].ToString().Trim();
                obj.DaysToRespond = CommonUtility.Util.if_i(dr["DaysToRespond"], -1);
                obj.ChargebackDetails = CommonUtility.Util.if_s(dr["ChargebackDetails"]);
                obj.ChargebackInstructions = CommonUtility.Util.if_s(dr["ChargebackInstructions"]);
                obj.IsWinnable = CommonUtility.Util.if_b(dr["IsWinnable"], false);
                obj.UniversalDescription = CommonUtility.Util.if_s(dr["UniversalDescription"]);
            }

            return obj;
        }

        public static List<CBReasonCodes> SelectCBResponseCodes(int CardTypeID)
        {
            List<CBReasonCodes> li = null;

            Hashtable prms = new Hashtable();
            switch (CardTypeID)
            {
                case 1:
                    prms.Add("@BankType", "VISA");
                    break;

                case 2:
                    prms.Add("@BankType", "MC");
                    break;

                case 4:
                    prms.Add("@BankType", "DIS");
                    break;
            }

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCBReasonCodes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    li = new List<CBReasonCodes>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        CBReasonCodes obj = FillCBReasonCodes(dr);
                            
                        li.Add(obj);
                    }
                }
            }

            return li;
        }


        //PXP-4448 for Find Allocation type reason code by koshlendra for PXP-4448 on 26/03/2018 start

        public static CBReasonCodes GetVisaCBReasonCode(Hashtable prms)
        {
            CBReasonCodes objReasonCode = new CBReasonCodes();
                         
                DataTable dtReasonCode = null;
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SelectCBReasonCodes";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);
                dtReasonCode = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

                if (dtReasonCode != null && dtReasonCode.Rows.Count > 0)
                {

                    objReasonCode = FillCBReasonCodes(dtReasonCode.Rows[0]);

                }

                return objReasonCode;           
            
        }
        //PXP-4448 for Find Allocation type reason code by koshlendra for PXP-4448 on 26/03/2018 end
    }
}
