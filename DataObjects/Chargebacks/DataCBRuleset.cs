using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataCBRuleset
    {

        public static Dictionary<Guid, CBRulesetBase> SelectCBRulesetEntire(string MerchantID)
        {
            // full master dictionary of rulesets, key is Guid (RulesetUID) of each ruleset. 
            Dictionary<Guid, CBRulesetBase> diRS = null;

            int expected_table_count = 4;

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MerchantID);


            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectCBRulesetEntire";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (ds != null && ds.Tables.Count == expected_table_count)
            {
                // rulesets

                diRS = new Dictionary<Guid, CBRulesetBase>();

                Dictionary<Guid, CBRulesetBase> diStandard = GetCBRulesetStandard(ds.Tables[0]);
                Dictionary<Guid, CBRulesetBase> diAVS = GetCBRulesetAVS(ds.Tables[1]);
                Dictionary<Guid, CBRulesetBase> diPP = GetCBRulesetPricePoint(ds.Tables[3]);

                if (diStandard != null)
                {
                    foreach (KeyValuePair<Guid, CBRulesetBase> kvp in diStandard)
                    {
                        diRS.Add(kvp.Key, kvp.Value);
                    }
                }

                if (diAVS != null)
                {
                    foreach (KeyValuePair<Guid, CBRulesetBase> kvp in diAVS)
                    {
                        diRS.Add(kvp.Key, kvp.Value);
                    }
                }

                if (diPP != null)
                {
                    foreach (KeyValuePair<Guid, CBRulesetBase> kvp in diPP)
                    {
                        diRS.Add(kvp.Key, kvp.Value);
                    }
                }

            }

            return diRS;
        }



        //public static List<CBRuleset> SearchCBRuleset(Hashtable prms)
        //{

        //    List<CBRuleset> retLi = null;

        //    if (prms.ContainsKey("@MerchantID") || prms.ContainsKey("@UID"))
        //    {
        //        retLi = new List<CBRuleset>();

        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "sp_SearchCBRuleset";
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        DataLayer.AppendParamters(cmd, prms);

        //        DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

        //        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //        {

        //            DataTable dt = ds.Tables[0];

        //            foreach (DataRow dr in dt.Rows)
        //            {
        //                CBRuleset objCBR = new CBRuleset();
        //                objCBR = GetCBRuleset(dr);
        //                retLi.Add(objCBR);
        //            }
        //        }
        //    }

        //    return retLi;
        //}




        //public static int InsertCBRuleSet(string MerchantID, CBRuleset item)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_InsertCBRuleSet";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    Hashtable prms = new Hashtable();

        //    prms.Add("@MerchantID", item.MerchantID);
        //    //prms.Add("@RulesetName", item.RulesetName);
        //    prms.Add("@RulesetName", "");
        //    prms.Add("@CardTypeID", item.CardTypeID);
        //    prms.Add("@CBReasonCodeID", item.CBReasonCodeID);
        //    prms.Add("@DisputeBody", item.DisputeBody);

        //    prms.Add("@DefaultPricePointMessage", item.DefaultPricePointMessage);
        //    prms.Add("@DefaultAVSMessage", item.DefaultAVSMessage);
        //    prms.Add("@DefaultCVVMessage", item.DefaultCVVMessage);
        //    prms.Add("@CBDisputeTemplateID", item.CBDisputeTemplateID);

        //    DataLayer.AppendParamters(cmd, prms);
        //    SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
        //    prm.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(prm);


        //    prm = new SqlParameter("@ID", SqlDbType.BigInt);
        //    prm.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(prm);

        //    int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));

        //    if (intRows > 0)
        //    {
        //        item.UID = cmd.Parameters["@UID"].Value.ToString();
        //        item.ID = Convert.ToInt32(cmd.Parameters["@ID"].Value);
        //    }
        //    else
        //    {
        //        item.UID = null;
        //        item.ID = -1;
        //    }

        //    return intRows;
        //}

        // because of the structure of out table, we dont manually call insert. this is done
        // all at once at search time. the exception is pricepoint.

        //public static int InsertCBRulesetAVS(string MerchantID, CBRulesetAVS obj)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_InsertCBRulesetAVS";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    Hashtable prms = new Hashtable();

        //    prms.Add("@MerchantID", MerchantID);
        //    prms.Add("@AVSMessage", obj.AVSMessage);
        //    prms.Add("@AVSResponseCode", obj.AVSResponseCode);

        //    DataLayer.AppendParamters(cmd, prms);
        //    SqlParameter prm = new SqlParameter("@RecordID", SqlDbType.Int);
        //    prm.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(prm);

        //    int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));

        //    if (intRows > 0)
        //    {
        //        obj.RecordID = Convert.ToInt32(cmd.Parameters["@RecordID"].Value);
        //    }
        //    else
        //    {
        //        switch (intRows)
        //        {
        //            case -1:
        //                // TODO:
        //                //throw new Exception("Could not insert because...");
        //                break;
        //        }

        //        obj.RecordID = -1;

        //    }

        //    return intRows;
        //}

        //public static int InsertCBRulesetCVV(string MerchantID, CBRulesetCVV obj)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_InsertCBRulesetCVV";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    Hashtable prms = new Hashtable();

        //    prms.Add("@MerchantID", MerchantID);
        //    prms.Add("@CVV2Message", obj.CVV2Message);
        //    prms.Add("@CVV2Code", obj.CVV2Code);

        //    DataLayer.AppendParamters(cmd, prms);

        //    SqlParameter prm = new SqlParameter("@RecordID", SqlDbType.Int);
        //    prm.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(prm);

        //    int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));

        //    if (intRows > 0)
        //    {

        //        obj.RecordID = Convert.ToInt32(cmd.Parameters["@RecordID"].Value);

        //    }
        //    else
        //    {
        //        switch (intRows)
        //        {
        //            case -1:
        //                // TODO:
        //                //throw new Exception("Could not insert because...");
        //                break;
        //        }


        //        obj.RecordID = -1;

        //    }

        //    return intRows;
        //}


        #region " INSERT "
                
        public static int InsertCBRulesetPricePoint(string MerchantID, CBRulesetPricePoint obj)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertCBRulesetPricePoint";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MerchantID);

            prms.Add("@PriceOperator", obj.PriceOperator);
            prms.Add("@PricePoint", obj.PricePoint);
            prms.Add("@PricePointMessage", obj.PricePointMessage);

            if (obj.SortOrder != 0)
            {
                prms.Add("@SortOrder", obj.SortOrder);
            }

            DataLayer.AppendParamters(cmd, prms);
            SqlParameter prm = new SqlParameter("@RecordID", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@RecordUID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));

            if (intRows > 0)
            {
                obj.RecordID = Convert.ToInt32(cmd.Parameters["@RecordID"].Value);
                obj.RecordUID = Convert.ToString(cmd.Parameters["@RecordUID"].Value);
            }
            else
            {
                switch (intRows)
                {
                    case -1:
                        // TODO:
                        //throw new Exception("Could not insert because...");
                        break;
                }

                obj.RecordID = -1;
                obj.RecordUID = "";

            }

            return intRows;
        }
        
        //public static int InsertCBRulesetStandard(string MerchantID, CBRulesetStandard obj)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_InsertCBRulesetStandard";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    Hashtable prms = new Hashtable();

        //    prms.Add("@MerchantID", MerchantID);

        //    prms.Add("@CardTypeID", obj.CardTypeID);
        //    prms.Add("@CBReasonCodeID", obj.CBReasonCodeID);
        //    prms.Add("@StandardMessage", obj.StandardMessage);

        //    DataLayer.AppendParamters(cmd, prms);
        //    SqlParameter prm = new SqlParameter("@RecordID", SqlDbType.Int);
        //    prm.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(prm);

        //    prm = new SqlParameter("@RecordID", SqlDbType.Int);
        //    prm.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(prm);

        //    int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));

        //    if (intRows > 0)
        //    {

        //        obj.RecordID = Convert.ToInt32(cmd.Parameters["@RecordID"].Value);
        //    }
        //    else
        //    {
        //        switch (intRows)
        //        {
        //            case -1:
        //                // TODO:
        //                //throw new Exception("Could not insert because...");
        //                break;
        //        }

        //        obj.RecordID = -1;

        //    }

        //    return intRows;
        //}



        //public static int InsertCBRulesetPricePointMerchant(string MerchantID, CBRulesetPricePoint obj)
        //{
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "sp_InsertCBRulesetPricePointMerchant";
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    Hashtable prms = new Hashtable();

        //    prms.Add("@MerchantID", MerchantID);

        //    prms.Add("@PriceOperator", obj.PriceOperator);
        //    prms.Add("@PricePoint", obj.PricePoint);
        //    prms.Add("@PricePointMessage", obj.PricePointMessage);

        //    if (obj.SortOrder != 0)
        //    {
        //        prms.Add("@SortOrder", obj.SortOrder);
        //    }

        //    DataLayer.AppendParamters(cmd, prms);
        //    SqlParameter prm = null;
            
        //    prm = new SqlParameter("@RecordID", SqlDbType.Int);
        //    prm.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(prm);

        //    prm = new SqlParameter("@RecordUID", SqlDbType.UniqueIdentifier);
        //    prm.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(prm);

        //    int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));

        //    if (intRows > 0)
        //    {
        //        obj.RecordID = Convert.ToInt32(cmd.Parameters["@RecordID"].Value);
        //        obj.RecordUID = Convert.ToString(cmd.Parameters["@RecordUID"].Value);
        //    }
        //    else
        //    {
        //        switch (intRows)
        //        {
        //            case -1:
        //                // TODO:
        //                //throw new Exception("Could not insert because...");
        //                break;
        //        }

        //        obj.RecordID = -1;
        //        obj.RecordUID = "";

        //    }

        //    return intRows;
        //}



        //private static CBRuleset GetCBRuleset(DataRow dr)
        //{
        //    // use this function in conjunction with SelectCBRulesetAll()

        //    CBRuleset obj = null;
        //    if (dr != null)
        //    {
        //        obj = new CBRuleset();
        //        obj.UID = dr["UID"].ToString().Trim();
        //        obj.ID = Convert.ToInt32(dr["ID"]);
        //        obj.CardTypeID = CommonUtility.Util.if_i(dr["CardTypeID"], 0);
        //        obj.CBReasonCodeID = dr["CBReasonCodeID"].ToString().Trim();
        //        obj.CreatedDate = CommonUtility.Util.if_d(dr["CreatedDate"]);
        //        obj.DefaultAVSMessage = dr["DefaultAVSMessage"].ToString().Trim();
        //        obj.DefaultCVVMessage = dr["DefaultCVVMessage"].ToString().Trim();
        //        obj.DefaultPricePointMessage = dr["DefaultPricePointMessage"].ToString().Trim();
        //        //obj.DiRuleset = dr["DiRuleset"].ToString();
        //        obj.DisputeBody = dr["DisputeBody"].ToString().Trim();
        //        obj.CBDisputeTemplateID = CommonUtility.Util.if_i(dr["CBDisputeTemplateID"], 0);
        //        obj.MerchantID = dr["MerchantID"].ToString().Trim();

        //        obj.RulesetName = dr["RulesetName"].ToString().Trim();

        //        obj.CardType = dr["CardType"].ToString().Trim();
        //        obj.CardName = dr["CardName"].ToString().Trim();
        //    }
        //    return obj;
        //}

        #endregion


        public static List<CBRulesetStandard> SelectCBRulesetStandard(string MerchantID)
        {
            List<CBRulesetStandard> li = null;
            CBRulesetStandard obj = null;

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBRulesetStandard";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<CBRulesetStandard>();

                foreach (DataRow dr in dt.Rows)
                {
                    obj = FillCBRulesetStandard(dr);
                    li.Add(obj);
                }
            }

            return li;
        }

        public static List<CBRulesetAVS> SelectCBRulesetAVS(string MerchantID)
        {
            List<CBRulesetAVS> li = null;
            CBRulesetAVS obj = null;

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBRulesetAVS";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<CBRulesetAVS>();

                foreach (DataRow dr in dt.Rows)
                {
                    obj = FillCBRulesetAVS(dr);
                    li.Add(obj);
                }
            }

            return li;
        }

        public static List<CBRulesetCVV> SelectCBRulesetCVV(string MerchantID)
        {
            List<CBRulesetCVV> li = null;
            CBRulesetCVV obj = null;

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBRulesetCVV";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<CBRulesetCVV>();

                foreach (DataRow dr in dt.Rows)
                {
                    obj = FillCBRulesetCVV(dr);
                    li.Add(obj);
                }
            }

            return li;
        }

        public static List<CBRulesetPricePoint> SelectCBRulesetPricePoint(string MerchantID)
        {
            List<CBRulesetPricePoint> li = null;
            CBRulesetPricePoint obj = null;

            Hashtable prms = new Hashtable();

            prms.Add("@MerchantID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBRulesetPricePoint";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<CBRulesetPricePoint>();

                foreach (DataRow dr in dt.Rows)
                {
                    obj = FillCBRulesetPricePoint(dr);
                    li.Add(obj);
                }
            }

            return li;
        }


       
        public static CBRulesetStandard SelectCBRulesetStandard(string MerchantID,  string RecordUID)
        {
            CBRulesetStandard obj = null;

            Hashtable prms = new Hashtable();

            prms.Add("@RecordUID", RecordUID);
       
            prms.Add("@MerchantID", MerchantID);
        

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBRulesetStandard";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count == 1)
            {
                obj = FillCBRulesetStandard(dt.Rows[0]);
            }

            return obj;
        }

        public static CBRulesetAVS SelectCBRulesetAVS(string MerchantID, string RecordUID)
        {
            CBRulesetAVS obj = null;

            Hashtable prms = new Hashtable();

            prms.Add("@RecordUID", RecordUID);
            prms.Add("@MerchantID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBRulesetAVS";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count == 1)
            {
                obj = FillCBRulesetAVS(dt.Rows[0]);
            }

            return obj;
        }

        public static CBRulesetCVV SelectCBRulesetCVV(string MerchantID, string RecordUID)
        {
            CBRulesetCVV obj = null;

            Hashtable prms = new Hashtable();

            prms.Add("@RecordUID", RecordUID);
            prms.Add("@MerchantID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBRulesetCVV";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count == 1)
            {
                obj = FillCBRulesetCVV(dt.Rows[0]);
            }

            return obj;
        }

        public static CBRulesetPricePoint SelectCBRulesetPricePoint(string MerchantID, string RecordUID)
        {
            CBRulesetPricePoint obj = null;

            Hashtable prms = new Hashtable();

            prms.Add("@RecordUID", RecordUID);
            prms.Add("@MerchantID", MerchantID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBRulesetPricePoint";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count == 1)
            {
                obj = FillCBRulesetPricePoint(dt.Rows[0]);
            }

            return obj;
        }



        private static CBRulesetStandard FillCBRulesetStandard(DataRow dr)
        {
            CBRulesetStandard obj = null;

            if (dr != null)
            {
                obj = new CBRulesetStandard();

                obj.RecordID = Convert.ToInt32(dr["RecordID"]);
                obj.RecordUID = dr["RecordUID"].ToString();

                obj.MerchantID = CommonUtility.Util.if_s(dr["MerchantID"]);
                obj.CreatedDate = CommonUtility.Util.if_d(dr["CreatedDate"]);

                obj.CardTypeID = Convert.ToInt32(dr["CardTypeID"]);
                obj.CBReasonCodeID = dr["CBReasonCodeID"].ToString().Trim();
                obj.StandardMessage = dr["StandardMessage"].ToString().Trim();
            }

            return obj;
        }

        private static CBRulesetAVS FillCBRulesetAVS(DataRow dr)
        {
            CBRulesetAVS obj = null;

            if (dr != null)
            {
                obj = new CBRulesetAVS();

                obj.RecordID = Convert.ToInt32(dr["RecordID"]);
                obj.RecordUID = dr["RecordUID"].ToString();

                obj.MerchantID = CommonUtility.Util.if_s(dr["MerchantID"]);
                obj.CreatedDate = CommonUtility.Util.if_d(dr["CreatedDate"]);

                obj.AVSMessage = dr["AVSMessage"].ToString().Trim();
                obj.AVSResponseCode = dr["AVSResponseCode"].ToString().Trim();
            }

            return obj;
        }

        private static CBRulesetCVV FillCBRulesetCVV(DataRow dr)
        {
            CBRulesetCVV obj = null;

            if (dr != null)
            {
                obj = new CBRulesetCVV();

                obj.RecordID = Convert.ToInt32(dr["RecordID"]);
                obj.RecordUID = dr["RecordUID"].ToString();

                obj.MerchantID = CommonUtility.Util.if_s(dr["MerchantID"]);
                obj.CreatedDate = CommonUtility.Util.if_d(dr["CreatedDate"]);

                obj.CVV2Message = dr["CVV2Message"].ToString().Trim();
                obj.CVV2Code = dr["CVV2Code"].ToString().Trim();
            }

            return obj;
        }

        private static CBRulesetPricePoint FillCBRulesetPricePoint(DataRow dr)
        {
            CBRulesetPricePoint obj = null;

            if (dr != null)
            {
                obj = new CBRulesetPricePoint();

                obj.RecordID = Convert.ToInt32(dr["RecordID"]);
                obj.RecordUID = dr["RecordUID"].ToString();

                obj.MerchantID = CommonUtility.Util.if_s(dr["MerchantID"]);
                obj.CreatedDate = CommonUtility.Util.if_d(dr["CreatedDate"]);

                obj.PricePoint = Convert.ToDecimal(dr["PricePoint"]);
                obj.PricePointMessage = dr["PricePointMessage"].ToString().Trim();
                obj.PriceOperator = (CBRulesetPricePoint.ePriceOperator)(Convert.ToInt32((dr["PriceOperator"])));
                obj.SortOrder = Convert.ToInt32(dr["SortOrder"]);

            }

            return obj;
        }


        private static Dictionary<Guid, CBRulesetBase> GetCBRulesetAVS(DataTable dt)
        {
            // use this function in conjunction with SelectCBRulesetEntire()

            Dictionary<Guid, CBRulesetBase> di = null;
            if (dt != null && dt.Rows.Count > 0)
            {
                di = new Dictionary<Guid, CBRulesetBase>();
                foreach (DataRow dr in dt.Rows)
                {
                    CBRulesetAVS obj = new CBRulesetAVS();

                    Guid myGuid = new Guid(dr["RecordUID"].ToString().ToUpper().Trim());

                    obj = FillCBRulesetAVS(dr);

                    if (!di.ContainsKey(myGuid))
                    {
                        di.Add(myGuid, obj);
                    }
                }
            }
            return di;
        }

        private static Dictionary<Guid, CBRulesetBase> GetCBRulesetCVV(DataTable dt)
        {
            Dictionary<Guid, CBRulesetBase> di = null;
            if (dt != null && dt.Rows.Count > 0)
            {
                di = new Dictionary<Guid, CBRulesetBase>();
                foreach (DataRow dr in dt.Rows)
                {
                    CBRulesetCVV obj = new CBRulesetCVV();

                    Guid myRecordUID = new Guid(dr["RecordUID"].ToString().ToUpper().Trim());

                    obj = FillCBRulesetCVV(dr);

                    if (!di.ContainsKey(myRecordUID))
                    {
                        di.Add(myRecordUID, obj);
                    }
                }
            }
            return di;
        }

        private static Dictionary<Guid, CBRulesetBase> GetCBRulesetPricePoint(DataTable dt)
        {
            Dictionary<Guid, CBRulesetBase> di = null;
            if (dt != null && dt.Rows.Count > 0)
            {
                di = new Dictionary<Guid, CBRulesetBase>();
                foreach (DataRow dr in dt.Rows)
                {
                    CBRulesetPricePoint obj = new CBRulesetPricePoint();

                    Guid myRecordUID = new Guid(dr["RecordUID"].ToString().ToUpper().Trim());

                    obj = FillCBRulesetPricePoint(dr);

                    if (!di.ContainsKey(myRecordUID))
                    {
                        di.Add(myRecordUID, obj);
                    }
                }
            }
            return di;
        }

        private static Dictionary<Guid, CBRulesetBase> GetCBRulesetStandard(DataTable dt)
        {
            Dictionary<Guid, CBRulesetBase> di = null;
            if (dt != null && dt.Rows.Count > 0)
            {
                di = new Dictionary<Guid, CBRulesetBase>();
                foreach (DataRow dr in dt.Rows)
                {
                    CBRulesetStandard obj = new CBRulesetStandard();

                    Guid myRecordUID = new Guid(dr["RecordUID"].ToString().ToUpper().Trim());

                    obj = FillCBRulesetStandard(dr);

                    if (!di.ContainsKey(myRecordUID))
                    {
                        di.Add(myRecordUID, obj);
                    }
                }
            }
            return di;
        }

        //// to be deleted
        //public static int UpdateCBRuleset(CBRuleset item)
        //{
        //    int rowcount = 0;

        //    if (!string.IsNullOrEmpty(item.MerchantID) && (item.ID > 0))
        //    {

        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "sp_UpdateCBRuleset";
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        Hashtable prms = new Hashtable();

        //        prms.Add("@ID", item.ID);
        //        prms.Add("@RulesetName", (item.RulesetName ?? "").Trim());
        //        prms.Add("@MerchantID", (item.MerchantID ?? "").Trim());
        //        prms.Add("@CardTypeID", item.CardTypeID);
        //        prms.Add("@CBReasonCodeID", (item.CBReasonCodeID ?? "").Trim());
        //        prms.Add("@DisputeBody", (item.DisputeBody ?? "").Trim());
        //        prms.Add("@DefaultPricePointMessage", (item.DefaultPricePointMessage ?? "").Trim());
        //        prms.Add("@DefaultAVSMessage", (item.DefaultAVSMessage ?? "").Trim());
        //        prms.Add("@DefaultCVVMessage", (item.DefaultCVVMessage ?? "").Trim());
        //        prms.Add("@CBDisputeTemplateID", item.CBDisputeTemplateID);

        //        DataLayer.AppendParamters(cmd, prms);
        //        rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
        //    }

        //    return rowcount;
        //}

        public static int UpdateCBRulesetCVV(string MerchantID, CBRulesetCVV item)
        {
            int rowcount = 0;

            if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCBRulesetCVV";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@RecordID", item.RecordID);
                prms.Add("@MerchantID", MerchantID);
                //prms.Add("@CVV2Code", item.CVV2Code.Trim());
                prms.Add("@CVV2Message", item.CVV2Message.Trim());


                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }

            return rowcount;
        }

        public static int UpdateCBRulesetAVS(string MerchantID, CBRulesetAVS item)
        {
            int rowcount = 0;
            if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCBRulesetAVS";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@RecordID", item.RecordID);
                prms.Add("@MerchantID", MerchantID);
                //prms.Add("@AVSResponseCode", item.AVSResponseCode.Trim());
                prms.Add("@AVSMessage", item.AVSMessage.Trim());


                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }
            return rowcount;
        }

        public static int UpdateCBRulesetPricePoint(string MerchantID, CBRulesetPricePoint item)
        {
            int rowcount = 0;
            if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCBRulesetPricePoint";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@RecordID", item.RecordID);
                prms.Add("@MerchantID", MerchantID);
                prms.Add("@PricePoint", item.PricePoint);
                prms.Add("@PriceOperator", Convert.ToInt32(item.PriceOperator));
                prms.Add("@PricePointMessage", item.PricePointMessage.Trim());

                prms.Add("@SortOrder", item.SortOrder);

                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }
            return rowcount;
        }

        public static int UpdateCBRulesetStandard(string MerchantID, CBRulesetStandard item)
        {
            int rowcount = 0;
            if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_UpdateCBRulesetStandard";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@RecordID", item.RecordID);
                prms.Add("@MerchantID", MerchantID);
                //prms.Add("@CardTypeID", item.CardTypeID);
                //prms.Add("@CBReasonCodeID", item.CBReasonCodeID);
                prms.Add("@StandardMessage", item.StandardMessage);

                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }
            return rowcount;
        }




        //public static int UpdateCBRulesetPricePointMerchant(string MerchantID, CBRulesetPricePoint item)
        //{
        //    int rowcount = 0;
        //    if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "sp_UpdateCBRulesetPricePointMerchant";
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        Hashtable prms = new Hashtable();

        //        prms.Add("@RecordID", item.RecordID);
        //        prms.Add("@MerchantID", MerchantID);
        //        prms.Add("@PricePoint", item.PricePoint);
        //        prms.Add("@PriceOperator", Convert.ToInt32(item.PriceOperator));
        //        prms.Add("@PricePointMessage", item.PricePointMessage.Trim());

        //        prms.Add("@SortOrder", item.SortOrder);

        //        DataLayer.AppendParamters(cmd, prms);
        //        rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
        //    }
        //    return rowcount;
        //}

        //public static int UpdateCBRulesetStandardMerchant(string MerchantID, CBRulesetStandard item)
        //{
        //    int rowcount = 0;
        //    if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "sp_UpdateCBRulesetStandardMerchant";
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        Hashtable prms = new Hashtable();

        //        prms.Add("@RecordID", item.RecordID);
        //        prms.Add("@MerchantID", MerchantID);
        //        //prms.Add("@CardTypeID", item.CardTypeID);
        //        //prms.Add("@CBReasonCodeID", item.CBReasonCodeID);
        //        prms.Add("@StandardMessage", item.StandardMessage);

        //        DataLayer.AppendParamters(cmd, prms);
        //        rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
        //    }
        //    return rowcount;
        //}


        public static int DeleteCBRulesetAVS(string MerchantID, CBRulesetAVS item)
        {
            int rowcount = 0;
            if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DeleteCBRulesetAVS";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@RecordID", item.RecordID);

                prms.Add("@MerchantID", MerchantID);

                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }
            return rowcount;
        }

        public static int DeleteCBRulesetCVV(string MerchantID, CBRulesetCVV item)
        {
            int rowcount = 0;
            if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DeleteCBRulesetCVV";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@RecordID", item.RecordID);

                prms.Add("@MerchantID", MerchantID);

                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }
            return rowcount;
        }

        public static int DeleteCBRulesetPricePoint(string MerchantID, CBRulesetPricePoint item)
        {
            int rowcount = 0;
            if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DeleteCBRulesetPricePoint";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@RecordID", item.RecordID);
                prms.Add("@MerchantID", MerchantID);

                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }
            return rowcount;
        }

        public static int DeleteCBRulesetStandard(string MerchantID, CBRulesetStandard item)
        {
            int rowcount = 0;
            if (!String.IsNullOrEmpty(MerchantID) && item.RecordID > 0)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DeleteCBRulesetStandard";
                cmd.CommandType = CommandType.StoredProcedure;
                Hashtable prms = new Hashtable();

                prms.Add("@RecordID", item.RecordID);
                prms.Add("@MerchantID", MerchantID);

                DataLayer.AppendParamters(cmd, prms);
                rowcount = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));
            }
            return rowcount;
        }

    }
}
