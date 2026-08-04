using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;

using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace PaymentXP.DataObjects
{
    public class DataCBResponse
    {

        public static List<CBResponse> SelectCBResponse(string MerchantID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);

            return DataCBResponse.SelectCBResponse(prms);
        }

        public static CBResponse SelectCBResponse(int CBCaseID, string MerchantID)
        {
            CBResponse item = null;

            Hashtable prms = new Hashtable();
            prms.Add("@MerchantID", MerchantID);
            prms.Add("@CBCaseID", CBCaseID);

            List<CBResponse> li = DataCBResponse.SelectCBResponse(prms);

            if (li != null && li.Count == 1)
            {
                item = li[0];
            }

            return item;
        }

        public static List<CBResponse> SelectCBResponse(Hashtable prms)
        {
            List<CBResponse> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCBResponse";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables != null && ds.Tables.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    li = new List<CBResponse>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        CBResponse obj = new CBResponse();

                        obj.UID = dr["UID"].ToString();
                        obj.ID = Convert.ToInt32(dr["ID"]);
                        obj.CBCaseID = Convert.ToInt32(dr["CBCaseID"]);
                        obj.CBDeliveryStatusID = (CBCase.eCBDeliveryStatus)Convert.ToInt32(dr["CBDeliveryStatusID"]);
                        obj.IsFinal = Convert.ToBoolean(dr["IsFinal"]);
                        
                        obj.CreateDate = CommonUtility.Util.if_d(dr["CreateDate"]);
                        obj.DateResponseSent = CommonUtility.Util.if_d(dr["DateResponseSent"]);
                        
                        obj.FinalVersionDispute = dr["FinalVersionDispute"].ToString().Trim();
                        obj.FinalVersionCover = dr["FinalVersionCover"].ToString().Trim();

                        obj.DisputeBody = dr["DisputeBody"].ToString();
                        obj.AVSMessage = dr["AVSMessage"].ToString().Trim();
                        obj.CVVMessage = dr["CVVMessage"].ToString().Trim();
                        obj.PricePointMessage = dr["PricePointMessage"].ToString().Trim();

                        obj.PDFLocation = dr["PDFLocation"].ToString().Trim();
                        
                        li.Add(obj);
                    }
                }
            }

            return li;
        }

        public static int InsertCBResponse(CBResponse item)
        {
            int intRows = 0;

            if (item != null && item.CBCaseID > 0)
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_InsertCBResponse";
                cmd.CommandType = CommandType.StoredProcedure;

                Hashtable prms = new Hashtable();

                prms.Add("@CBCaseID", item.CBCaseID);
                prms.Add("@CBDeliveryStatusID", item.CBDeliveryStatusID);
                prms.Add("@IsFinal", item.IsFinal);
                prms.Add("@DisputeBody", item.DisputeBody);
                prms.Add("@FinalVersionCover", item.FinalVersionCover);
                prms.Add("@FinalVersionDispute", item.FinalVersionDispute);

                if (item.DateResponseSent != DateTime.MinValue)
                {
                    prms.Add("@DateResponseSent", item.DateResponseSent);
                }

                prms.Add("@AVSMessage", item.AVSMessage);
                prms.Add("@CVVMessage", item.CVVMessage);
                prms.Add("@PricePointMessage", item.PricePointMessage);

                prms.Add("@PDFLocation", item.PDFLocation);

                DataLayer.AppendParamters(cmd, prms);
                SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                prm = new SqlParameter("@ID", SqlDbType.BigInt);
                prm.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(prm);

                intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));

                if (intRows > 0)
                {
                    item.UID = cmd.Parameters["@UID"].Value.ToString();
                    item.ID = Convert.ToInt32(cmd.Parameters["@ID"].Value);
                }
                else
                {
                    item.UID = null;
                    item.ID = -1;
                }
            }

            return intRows;
        }

        public static int UpdateCBResponse(CBResponse item)
        {
            int rowcount = 0;

            if (!(string.IsNullOrEmpty(item.UID)))
            {

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCBResponse";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@ID", item.ID);
                prms.Add("@UID", item.UID);
                prms.Add("@CBDeliveryStatusID", item.CBDeliveryStatusID);
                prms.Add("@IsFinal", item.IsFinal);
                prms.Add("@DisputeBody", item.DisputeBody);
                prms.Add("@FinalVersionCover", item.FinalVersionCover);
                prms.Add("@FinalVersionDispute", item.FinalVersionDispute);

                prms.Add("@AVSMessage", item.AVSMessage);
                prms.Add("@CVVMessage", item.CVVMessage);
                prms.Add("@PricePointMessage", item.PricePointMessage);

                prms.Add("@PDFLocation", item.PDFLocation);

                if (item.DateResponseSent != DateTime.MinValue)
                {
                    prms.Add("@DateResponseSent", item.DateResponseSent);
                }

                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }

            return rowcount;

        }

    }
}
