using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Collections;
using System.Data.SqlClient;
using System.Data;

namespace PaymentXP.DataObjects
{
    public class DataMeritusNews
    {
        private static DataMeritusNews m_Instance;

        public static DataMeritusNews GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataMeritusNews();

            return m_Instance;
        }

        public DataMeritusNews()
        {
        }

        public MeritusNews FillMeritusNews(DataRow dr)
        {
            MeritusNews item = null;

            if (dr != null)
            {
                item = new MeritusNews();

                item.UID = dr["UID"].ToString();
                item.NewsID = Convert.ToInt32(dr["NewsID"]);
                item.Subject = dr["Subject"].ToString();
                item.URL = dr["URL"].ToString();
                item.HTMLContent = dr["HTMLContent"].ToString();
                item.NewsDate = DataLayer.Field2Date(dr["NewsDate"]);
                item.DisabledDate = DataLayer.Field2Date(dr["DisabledDate"]);
                item.PortalUID = dr["PortalUID"].ToString();
                item.PortalName = (dr.Table.Columns.Contains("PortalName")) ? dr["PortalName"].ToString() : "";
                item.ExcludePrivateLabels = DataLayer.Field2Bool(dr["ExcludePrivateLabels"]);
            }

            return item;
        }

        public IList<MeritusNews> GetMeritusNews(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMeritusNews";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            IList<MeritusNews> list = new List<MeritusNews>();

            if (dt != null && dt.Rows.Count > 0)
            {
                
                MeritusNews item = null;

                foreach (DataRow dr in dt.Rows)
                {
                    item = FillMeritusNews(dr);
                    list.Add(item);
                }
            }

            return list;
        }

        public IList<MeritusNews> GetMeritusNews_Paging(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMeritusNews_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            IList<MeritusNews> list = new List<MeritusNews>();

            if (dt != null && dt.Rows.Count > 0)
            {
                
                MeritusNews item = null;

                foreach (DataRow dr in dt.Rows)
                {
                    item = FillMeritusNews(dr);
                    list.Add(item);
                }
            }

            return list;
        }

        public int GetMeritusNews_PagingCount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMeritusNews_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int count = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            return count;
        }

        public int InsertMeritusNews(MeritusNews objMN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMeritusNews";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@Subject", objMN.Subject);
            prms.Add("@URL", objMN.URL);
            prms.Add("@HTMLContent", objMN.HTMLContent);
            prms.Add("@PortalUID", objMN.PortalUID);

            prms.Add("@ExcludePrivateLabels", objMN.ExcludePrivateLabels);

            if (!(objMN.DisabledDate == DateTime.MinValue || objMN.DisabledDate == DateTime.MaxValue))
            {
                prms.Add("@DisabledDate", objMN.DisabledDate);
            }

            if (!(objMN.NewsDate == DateTime.MinValue || objMN.NewsDate == DateTime.MaxValue))
            {
                prms.Add("NewsDate", objMN.NewsDate);
            }

            DataLayer.AppendParamters(cmd, prms);

            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@NewsID", SqlDbType.BigInt);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));

            if (intRows > 0)
            {
                objMN.UID = cmd.Parameters["@UID"].Value.ToString();
                objMN.NewsID = Convert.ToInt32(cmd.Parameters["@NewsID"].Value);
            }
            else
            {
                objMN.UID = null;
                objMN.NewsID = -1;
            }

            return intRows;
        }

        public int UpdateMeritusNews(MeritusNews objMN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMeritusNews";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();

            prms.Add("@NewsID", objMN.NewsID);
            prms.Add("@Subject", objMN.Subject);
            prms.Add("@URL", objMN.URL);
            prms.Add("@HTMLContent", objMN.HTMLContent);
            prms.Add("@PortalUID", objMN.PortalUID);
            prms.Add("@ExcludePrivateLabels", objMN.ExcludePrivateLabels);

            if (!(objMN.DisabledDate == DateTime.MinValue || objMN.DisabledDate == DateTime.MaxValue))
            {
                prms.Add("@DisabledDate", objMN.DisabledDate.ToShortDateString());
            }

            if (!(objMN.NewsDate == DateTime.MinValue || objMN.NewsDate == DateTime.MaxValue))
            {
                prms.Add("NewsDate", objMN.NewsDate.ToShortDateString());
            }


            DataLayer.AppendParamters(cmd, prms);
            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild()));
            return intRows;
        }

    }
}
