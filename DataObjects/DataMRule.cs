using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data.SqlClient;
using System.Data;

namespace PaymentXP.DataObjects
{
    public class DataMRule
    {
        public DataMRule()
        {

        }

        #region " MRule "

        /// <summary>
        /// update parent rule
        /// </summary>
        /// <param name="obj"></param>
        public static void UpdateMRuleParam(MRuleParam obj)
        {
            if (obj != null)
            {
                if (obj.MRuleParamID > 0 && obj.MRuleID > 0)
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "sp_UpdateMRuleParam";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@MRuleParamID", obj.MRuleParamID));
                        cmd.Parameters.Add(new SqlParameter("@MRuleID", obj.MRuleID));
                        cmd.Parameters.Add(new SqlParameter("@DefaultValue", obj.DefaultValue));

                        DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                    }
                }
                else
                {
                    throw new ArgumentNullException("MRuleParamID and MRuleID must both not be 0");
                }
            }
            else
            {
                throw new ArgumentNullException("MRuleParam object is null when it should not be");
            }
        }

        public static MRuleParam GetMRuleParam(int ruleparam_id, int rule_id)
        {
            MRuleParam objMRP = null;
            Hashtable prms = new Hashtable();

            if (rule_id > 0 && ruleparam_id > 0)
            {

                prms.Add("@MRuleParamID", ruleparam_id);
                prms.Add("@MRuleID", rule_id);

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetMRuleParam";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    objMRP = FillMRuleParam(dr);
                }
            }

            return objMRP;
        }

        public static Dictionary<int, MRule> SearchMRule(Hashtable prms)
        {
            Dictionary<int, MRule> di = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMRule";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                di = new Dictionary<int, MRule>();

                // fill MRule (Meritus Rule)
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MRule obj = DataMRule.FillMRule(dr);
                    di.Add(obj.MRuleID, obj);
                }

                if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        MRuleParam objMPR = DataMRule.FillMRuleParam(dr);

                        if (di != null && di.ContainsKey(objMPR.MRuleID))
                        {

                            if (di[objMPR.MRuleID].MRuleParamDict == null)
                            {
                                di[objMPR.MRuleID].MRuleParamDict = new Dictionary<int, MRuleParam>();
                            }

                            di[objMPR.MRuleID].MRuleParamDict.Add(objMPR.MRuleParamID, objMPR);
                        }
                    }
                }

            }

            return di;
        }

        /// <summary>
        /// dictionary of mruleparam's grouped by ruleid. these are the default paramters.
        /// </summary>
        /// <param name="RoleUID"></param>
        /// <returns></returns>
        public static Dictionary<int, List<MRuleParam>> SearchMRuleParam(string RoleUID)
        {
            Dictionary<int, List<MRuleParam>> di = null;

            Hashtable prms = new Hashtable();
            prms.Add("@RoleUID", RoleUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMRuleParam";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                di = new Dictionary<int, List<MRuleParam>>();

                // fill MRule (Meritus Rule)
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MRuleParam objMRP = FillMRuleParam(dr);

                    if (objMRP != null)
                    {
                        if (!di.ContainsKey(objMRP.MRuleID))
                        {
                            di.Add(objMRP.MRuleID, new List<MRuleParam>());
                        }

                        di[objMRP.MRuleID].Add(objMRP);
                    }
                }
            }

            return di;
        }

        public static void UpdateMRule(MRule obj)
        {
            if (obj != null)
            {
                if (obj.MRuleID > 0)
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "sp_UpdateMRule";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@MRuleID", obj.MRuleID));

                        cmd.Parameters.Add(new SqlParameter("@RuleName", obj.RuleName));
                        cmd.Parameters.Add(new SqlParameter("@IsEnabled", obj.GlobalEnabled));
                        cmd.Parameters.Add(new SqlParameter("@Description", obj.RuleDescription));
                        cmd.Parameters.Add(new SqlParameter("@RoleUID", obj.RoleUID));
                        cmd.Parameters.Add(new SqlParameter("@DefaultDaysAgoStart", obj.DefaultDaysAgoStart));
                        

                        DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                    }
                }
                else
                {
                    throw new ArgumentNullException("MRuleID must not be 0");
                }
            }
            else
            {
                throw new ArgumentNullException("MRule object is null when it should not be");
            }
        }

        private static MRule FillMRule(DataRow dr)
        {
            MRule obj = null;

            if (dr != null)
            {
                obj = new MRule();

                obj.MRuleID = CommonUtility.Util.if_i(dr["MRuleID"], 0);
                obj.ProcedureName = CommonUtility.Util.if_s(dr["ProcedureName"]);
                obj.DataSource = CommonUtility.Util.if_s(dr["DataSource"]);
                obj.RuleName = CommonUtility.Util.if_s(dr["RuleName"]);
                obj.GlobalEnabled = CommonUtility.Util.if_b(dr["GlobalEnabled"], false);

                obj.RuleDescription = CommonUtility.Util.if_s(dr["RuleDescription"]);

                if (dr.Table.Columns.Contains("RoleUID"))
                {
                    obj.RoleUID = CommonUtility.Util.if_s(dr["RoleUID"], null);
                }

                if (dr.Table.Columns.Contains("RoleName"))
                {
                    obj.RoleName = CommonUtility.Util.if_s(dr["RoleName"], null);
                }

                if (dr.Table.Columns.Contains("MerchantRuleEnabled"))
                {
                    obj.MerchantRuleEnabled = CommonUtility.Util.if_b(dr["MerchantRuleEnabled"], false);
                }

                if (dr.Table.Columns.Contains("MerchantID"))
                {
                    obj.MerchantID = CommonUtility.Util.if_i(dr["MerchantID"], 0);
                }

                if (dr.Table.Columns.Contains("BusinessDBAName"))
                {
                    obj.BusinessDBAName = CommonUtility.Util.if_s(dr["BusinessDBAName"], null);
                }

                if (dr.Table.Columns.Contains("BusinessLegalName"))
                {
                    obj.BusinessLegalName = CommonUtility.Util.if_s(dr["BusinessLegalName"], null);
                }

                if (dr.Table.Columns.Contains("FTRepUsername"))
                {
                    obj.FTRepUsername = CommonUtility.Util.if_s(dr["FTRepUsername"], null);
                }

                if (dr.Table.Columns.Contains("FTRepUserUID"))
                {
                    obj.FTRepUserUID = CommonUtility.Util.if_s(dr["FTRepUserUID"], null);
                }

                if (dr.Table.Columns.Contains("StartDate"))
                {
                    obj.StartDate = CommonUtility.Util.if_d(dr["StartDate"]);
                }

                if (dr.Table.Columns.Contains("EndDate"))
                {
                    obj.EndDate = CommonUtility.Util.if_d(dr["EndDate"]);
                }

                if (dr.Table.Columns.Contains("TotalRecordCount"))
                {
                    obj.TotalRecordCount = CommonUtility.Util.if_i(dr["TotalRecordCount"], 0);
                }

                if (dr.Table.Columns.Contains("BusinessDBAName"))
                {
                    obj.BusinessDBAName = CommonUtility.Util.if_s(dr["BusinessDBAName"]);
                }

                if (dr.Table.Columns.Contains("MerchantAppUID"))
                {
                    obj.MerchantAppUID = CommonUtility.Util.if_s(dr["MerchantAppUID"], null);
                }

                if (dr.Table.Columns.Contains("TicketType"))
                {
                    obj.TicketType = (eTicketType)CommonUtility.Util.if_i(dr["TicketType"], 0);
                }

                if (dr.Table.Columns.Contains("TicketCategoryID"))
                {
                    obj.TicketCategoryID = CommonUtility.Util.if_i(dr["TicketCategoryID"], 0);
                }

                if (dr.Table.Columns.Contains("TicketSubCategoryID"))
                {
                    obj.TicketSubCategoryID = CommonUtility.Util.if_i(dr["TicketSubCategoryID"], 0);
                }

                if (dr.Table.Columns.Contains("TicketDepartmentID"))
                {
                    obj.TicketDepartmentID = CommonUtility.Util.if_i(dr["TicketDepartmentID"], 0);
                }

                if (dr.Table.Columns.Contains("TicketProblemTemplate"))
                {
                    obj.TicketProblemTemplate = CommonUtility.Util.if_s(dr["TicketProblemTemplate"], null);
                }

                if (dr.Table.Columns.Contains("DaysUntilDue"))
                {
                    obj.DaysUntilDue = CommonUtility.Util.if_i(dr["DaysUntilDue"], 0);
                }

                if (dr.Table.Columns.Contains("RuleNameNice"))
                {
                    obj.RuleNameNice = CommonUtility.Util.if_s(dr["RuleNameNice"]);
                }

                if (dr.Table.Columns.Contains("DefaultDaysAgoStart"))
                {
                    obj.DefaultDaysAgoStart = CommonUtility.Util.if_i(dr["DefaultDaysAgoStart"], 0);
                }

                if (dr.Table.Columns.Contains("UseDefaultParams"))
                {
                    obj.UseDefaultParams = CommonUtility.Util.if_b(dr["UseDefaultParams"], false);
                }

            }

            return obj;
        }

        private static MRuleParam FillMRuleParam(DataRow dr)
        {
            MRuleParam obj = null;

            if (dr != null)
            {
                obj = new MRuleParam();

                obj.MRuleParamID = CommonUtility.Util.if_i(dr["MRuleParamID"], 0);
                obj.MRuleID = CommonUtility.Util.if_i(dr["MRuleID"], 0);
                obj.DefaultName = CommonUtility.Util.if_s(dr["DefaultName"], null);
                obj.DefaultValue = CommonUtility.Util.if_s(dr["DefaultValue"], null);

                if (dr.Table.Columns.Contains("ParamValue"))
                {
                    obj.ParamValue = CommonUtility.Util.if_s(dr["ParamValue"], null);
                }

                if (dr.Table.Columns.Contains("IsEnabled"))
                {
                    obj.IsEnabled = CommonUtility.Util.if_b(dr["IsEnabled"], false);
                }

                if (dr.Table.Columns.Contains("MerchantID"))
                {
                    obj.MerchantID = CommonUtility.Util.if_i(dr["MerchantID"], 0);
                }

                if (dr.Table.Columns.Contains("MerchantAppUID"))
                {
                    obj.MerchantAppUID = CommonUtility.Util.if_s(dr["MerchantAppUID"], null);
                }

                if (dr.Table.Columns.Contains("BusinessDBAName"))
                {
                    obj.BusinessDBAName = CommonUtility.Util.if_s(dr["BusinessDBAName"]);
                }

            }

            return obj;
        }

        #endregion

        #region " MRule Merchant "

        /// <summary>
        /// gets a single merchant rule
        /// </summary>
        /// <param name="merchantid"></param>
        /// <param name="ruleid"></param>
        /// <returns></returns>

        public static MRuleParam GetMRuleParamMerchant(int merchant_id, int mruleparam_id, int mrule_id)
        {
            MRuleParam objMRP = null;
            Hashtable prms = new Hashtable();

            if (merchant_id > 0 && mrule_id > 0 && mruleparam_id > 0)
            {
                prms.Add("@MerchantID", merchant_id);
                prms.Add("@MRuleParamID", mruleparam_id);
                prms.Add("@MRuleID", mrule_id);

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_GetMRuleParamMerchant";
                cmd.CommandType = CommandType.StoredProcedure;
                DataLayer.AppendParamters(cmd, prms);

                DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    objMRP = FillMRuleParam(dr);
                }
            }

            return objMRP;
        }

        public static List<MRule> SearchMRuleMerchantPaging(Hashtable prms, out int TotalRecordCount)
        {
            List<MRule> li = null;

            TotalRecordCount = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMRuleMerchant_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<MRule>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MRule obj = DataMRule.FillMRule(dr);
                    li.Add(obj);

                    if (dr != null)
                    {
                        TotalRecordCount = Convert.ToInt32(dr["TotalRecordCount"]);
                    }
                }

                if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        MRuleParam objMPR = DataMRule.FillMRuleParam(dr);

                        if (objMPR != null)
                        {
                            int index;

                            MRule mymr = FindMRule(li, objMPR.MRuleID, objMPR.MerchantID, out index);

                            if (mymr != null)
                            {
                                if (mymr.MRuleParamDict == null)
                                {
                                    mymr.MRuleParamDict = new Dictionary<int, MRuleParam>();
                                }

                                if (!mymr.MRuleParamDict.ContainsKey(objMPR.MRuleParamID))
                                {
                                    mymr.MRuleParamDict.Add(objMPR.MRuleParamID, objMPR);
                                    li[index] = mymr;
                                }
                            }
                        }
                    }
                }
            }

            return li;
        }


        public static MRule FindMRule(List<MRule> li, int MRuleID, int MerchantID, out int index)
        {
            MRule obj = null;

            index = 0;

            if (li != null && li.Count > 0)
            {
                foreach (MRule mr in li)
                {

                    if (mr.MRuleID == MRuleID && mr.MerchantID == MerchantID)
                    {
                        obj = mr;
                        break;
                    }

                    ++index;
                }
            }
            return obj;
        }

        public static MRule GetMRuleMerchant(int merchantid, int ruleid, string roleuid)
        {
            MRule objMR = null;
            Hashtable prms = new Hashtable();

            prms.Add("@MRuleID", ruleid);
            prms.Add("@MerchantID", merchantid);
            prms.Add("@RoleUID", roleuid);

            Dictionary<int, MRule> di = DataMRule.GetMRuleMerchant(prms);

            if (di != null && di.Count == 1 && di.ContainsKey(ruleid))
            {
                objMR = di[ruleid];

                // the way our tables are setup, if a merchant does not have a mrulemerchant record, then it will return null. we force it to have a merchant id.
                // double check this.
                if (objMR.MerchantID == 0 && merchantid > 0)
                {
                    objMR.MerchantID = merchantid;
                }
            }

            return objMR;
        }

        public static Dictionary<int, MRule> GetMRuleMerchant(Hashtable prms)
        {
            Dictionary<int, MRule> di = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMRuleMerchant";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                di = new Dictionary<int, MRule>();

                // fill MRule (Meritus Rule)
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MRule obj = DataMRule.FillMRule(dr);
                    di.Add(obj.MRuleID, obj);
                }

                if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        MRuleParam objMPR = DataMRule.FillMRuleParam(dr);

                        if (di != null && di.ContainsKey(objMPR.MRuleID))
                        {

                            if (di[objMPR.MRuleID].MRuleParamDict == null)
                            {
                                di[objMPR.MRuleID].MRuleParamDict = new Dictionary<int, MRuleParam>();
                            }

                            di[objMPR.MRuleID].MRuleParamDict.Add(objMPR.MRuleParamID, objMPR);
                        }
                    }
                }

            }

            return di;
        }

        public static void UpdateMRuleMerchant(MRule obj)
        {
            if (obj != null)
            {
                if (obj.MRuleID > 0 && obj.MerchantID > 0)
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "sp_UpdateMRuleMerchant";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@MRuleID", obj.MRuleID));
                        cmd.Parameters.Add(new SqlParameter("@MerchantID", obj.MerchantID));
                        cmd.Parameters.Add(new SqlParameter("@StartDate", obj.StartDate));
                        cmd.Parameters.Add(new SqlParameter("@EndDate", obj.EndDate));
                        cmd.Parameters.Add(new SqlParameter("@IsEnabled", obj.MerchantRuleEnabled));
                        cmd.Parameters.Add(new SqlParameter("@UseDefaultParams", obj.UseDefaultParams));
                        

                        DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                    }
                }
                else
                {
                    throw new ArgumentNullException(" MRuleID, MerchantID must not be 0");
                }
            }
            else
            {
                throw new ArgumentNullException("MRule object is null when it should not be");
            }
        }

        public static void UpdateMRuleParamMerchant(MRuleParam obj)
        {
            if (obj != null)
            {
                if (obj.MRuleParamID > 0 && obj.MRuleID > 0 && obj.MerchantID > 0)
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "sp_UpdateMRuleParamMerchant";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@MRuleParamID", obj.MRuleParamID));
                        cmd.Parameters.Add(new SqlParameter("@MRuleID", obj.MRuleID));
                        cmd.Parameters.Add(new SqlParameter("@MerchantID", obj.MerchantID));
                        cmd.Parameters.Add(new SqlParameter("@ParamValue", obj.ParamValue));

                        DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                    }
                }
                else
                {
                    throw new ArgumentNullException("MRuleParamID, MRuleID, MerchantID must not be 0");
                }
            }
            else
            {
                throw new ArgumentNullException("MRuleParam object is null when it should not be");
            }
        }


        #endregion

        #region misc



        public static List<MRuleParam> CloneMRuleParamList(List<MRuleParam> oldlist)
        {

            List<MRuleParam> newlist = null;

            if (oldlist != null)
            {
                newlist = new List<MRuleParam>();

                if (oldlist.Count > 0)
                {
                    foreach (MRuleParam oldmrp in oldlist)
                    {
                        MRuleParam newmrp = new MRuleParam();

                        newmrp.DefaultName = oldmrp.DefaultName;
                        newmrp.DefaultValue = oldmrp.DefaultValue;
                        newmrp.IsEnabled = oldmrp.IsEnabled;
                        newmrp.MerchantID = oldmrp.MerchantID;
                        newmrp.MRuleID = oldmrp.MRuleID;
                        newmrp.MRuleParamID = oldmrp.MRuleParamID;
                        newmrp.ParamValue = oldmrp.ParamValue;

                        newlist.Add(newmrp);
                    }
                }

            }



            return newlist;

        }


        #endregion





        public static void InsertMRuleRunLog(int mruleid, int merchantid, int ticketid)
        {


            if (mruleid > 0 && ticketid > 0 && merchantid > 0)
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "sp_InsertMRuleRunLog";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@MRuleID", mruleid));
                    cmd.Parameters.Add(new SqlParameter("@MerchantID", merchantid));
                    cmd.Parameters.Add(new SqlParameter("@TicketID", ticketid));

                    DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                }
            }
            else
            {
                //   throw new Exception();
            }

        }

        public static DataTable SearchMRuleRunLogPaging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMRuleRunLog_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables.Count > 0)
            {
                return ds.Tables[0];
            }
            else
            {
                return null;
            }


        }

        /// <summary>
        /// creates rows in MRuleMerchant and MRuleMerchantParam with default values if they don't alredy exists.
        /// </summary>
        /// <param name="role_uid"></param>
        /// <param name="merchant_id"></param>
        public static void CreateSnapshotIfNone(string role_uid, int merchant_id)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "sp_InsertMRuleSnapshot";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@RoleUID", role_uid));
                cmd.Parameters.Add(new SqlParameter("@MerchantID", merchant_id));
                
                DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
        }
    }
}
