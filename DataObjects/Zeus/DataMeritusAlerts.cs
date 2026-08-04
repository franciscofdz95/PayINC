using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data.SqlClient;
using System.Data;

namespace PaymentXP.DataObjects
{
    public class DataMeritusAlerts
    {
        private static DataMeritusAlerts m_Instance;

        public static DataMeritusAlerts GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataMeritusAlerts();

            return m_Instance;
        }

        public DataMeritusAlerts()
        {
        }

        private MeritusAlert FillMeritusAlerts(DataRow dr)
        {
            MeritusAlert item = null;

            if (dr != null)
            {
                item = new MeritusAlert();

                item.UID = dr["UID"].ToString();
                item.AlertID = Convert.ToInt32(dr["AlertID"]);
                item.Subject = dr["Subject"].ToString();
                item.URL = dr["URL"].ToString();
                item.HTMLContent = dr["HTMLContent"].ToString();
                item.AlertDate = DataLayer.Field2Date(dr["AlertDate"]);
                item.DisabledDate = DataLayer.Field2Date(dr["DisabledDate"]);
                item.PortalUID = dr["PortalUID"].ToString();
                item.ExcludePrivateLabels = DataLayer.Field2Bool(dr["ExcludePrivateLabels"]);

                if (dr.Table.Columns.Contains("DisplaySplashScreen"))
                {
                    item.DisplaySplashScreen = CommonUtility.Util.if_b(dr["DisplaySplashScreen"], false);
                }

                item.PortalName = (dr.Table.Columns.Contains("PortalName")) ? dr["PortalName"].ToString() : "";
            }

            return item;
        }

        public IList<MeritusAlert> GetMeritusAlerts(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMeritusAlerts";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            IList<MeritusAlert> list = new List<MeritusAlert>();

            if (dt != null && dt.Rows.Count > 0)
            {
                MeritusAlert item = null;

                foreach (DataRow dr in dt.Rows)
                {
                    item = FillMeritusAlerts(dr);
                    list.Add(item);
                }
            }

            return list;
        }

        public IList<MeritusAlert> GetMeritusAlerts_Paging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMeritusAlerts_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            IList<MeritusAlert> list = new List<MeritusAlert>();

            if (dt != null && dt.Rows.Count > 0)
            {
                MeritusAlert item = null;

                foreach (DataRow dr in dt.Rows)
                {
                    item = FillMeritusAlerts(dr);
                    list.Add(item);
                }
            }

            return list;
        }

        public int GetMeritusAlerts_PagingCount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMeritusAlerts_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int count = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            return count;
        }

        public int InsertMeritusAlerts(MeritusAlert objMA)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMeritusAlerts";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@Subject", objMA.Subject);
            prms.Add("@URL", objMA.URL);
            prms.Add("@HTMLContent", objMA.HTMLContent);
            prms.Add("@PortalUID", objMA.PortalUID);
            prms.Add("@DisplaySplashScreen", objMA.DisplaySplashScreen);
            prms.Add("@ExcludePrivateLabels", objMA.ExcludePrivateLabels);

            if (!(objMA.DisabledDate == DateTime.MinValue || objMA.DisabledDate == DateTime.MaxValue))
            {
                prms.Add("@DisabledDate", objMA.DisabledDate);
            }

            if (!(objMA.AlertDate == DateTime.MinValue || objMA.AlertDate == DateTime.MaxValue))
            {
                prms.Add("AlertDate", objMA.AlertDate);
            }

            DataLayer.AppendParamters(cmd, prms);

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@AlertID", SqlDbType.BigInt);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            if (intRows > 0)
            {
                objMA.UID = cmd.Parameters["@UID"].Value.ToString();
                objMA.AlertID = Convert.ToInt32(cmd.Parameters["@AlertID"].Value);
            }
            else
            {
                objMA.UID = null;
                objMA.AlertID = -1;
            }

            return intRows;
        }

        public int UpdateMeritusAlerts(MeritusAlert objMA)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMeritusAlerts";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@AlertID", objMA.AlertID);
            prms.Add("@Subject", objMA.Subject);
            prms.Add("@URL", objMA.URL);
            prms.Add("@HTMLContent", objMA.HTMLContent);
            prms.Add("@PortalUID", objMA.PortalUID);
            prms.Add("@ExcludePrivateLabels", objMA.ExcludePrivateLabels);

            if (!(objMA.DisabledDate == DateTime.MinValue || objMA.DisabledDate == DateTime.MaxValue))
            {
                prms.Add("@DisabledDate", objMA.DisabledDate.ToShortDateString());
            }

            if (!(objMA.AlertDate == DateTime.MinValue || objMA.AlertDate == DateTime.MaxValue))
            {
                prms.Add("AlertDate", objMA.AlertDate.ToShortDateString());
            }

            prms.Add("@DisplaySplashScreen", objMA.DisplaySplashScreen);

            DataLayer.AppendParamters(cmd, prms);
            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
            return intRows;
        }


        public void UpdateLanguageSelection(int ID, int LanguageID, int UserType)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateLanguageOptions";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ID", ID);
            cmd.Parameters.AddWithValue("@LanguageID", LanguageID);
            cmd.Parameters.AddWithValue("@UserType", UserType);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
        }

        public List<LanguageType> GetLanguageSelection(int ID, int UserType)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectLanguageOptions";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@ID", ID);
            prms.Add("@UserType", UserType);
            DataLayer.AppendParamters(cmd, prms);
            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            List<LanguageType> Languages = new List<LanguageType>();

            foreach (DataRow dr in dt.Rows)
            {
                Languages.Add((LanguageType)dr["LanguageID"]);
            }

            return Languages;
        }
    }
}
