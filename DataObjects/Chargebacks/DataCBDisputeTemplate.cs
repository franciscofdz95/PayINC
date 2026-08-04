using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;

namespace PaymentXP.DataObjects
{
    public class DataCBDisputeTemplate
    {
        public static List<CBDisputeTemplate> GetCBDisputeTemplate()
        {
            return GetCBDisputeTemplate(string.Empty, -1);
        }

        public static List<CBDisputeTemplate> GetCBDisputeTemplate(int CBDisputeTemplateID)
        {
            return GetCBDisputeTemplate(string.Empty, CBDisputeTemplateID);
        }

        public static List<CBDisputeTemplate> GetCBDisputeTemplate(string CBDisputeTemplateUID)
        {
            return GetCBDisputeTemplate(CBDisputeTemplateUID, -1);
        }

        public static List<CBDisputeTemplate> GetCBDisputeTemplate(string CBDisputeTemplateUID, int CBDisputeTemplateID)
        {
            List<CBDisputeTemplate> li = null;

            CBDisputeTemplate item = null;

            Hashtable prms = new Hashtable();

            if (CBDisputeTemplateUID != string.Empty)
            {
                prms.Add("@UID", CBDisputeTemplateUID);
            }

            if (CBDisputeTemplateID > 0)
            {
                prms.Add("@ID", CBDisputeTemplateID);
            }

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchCBDisputeTemplate";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());
            

            if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<CBDisputeTemplate>();
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    item = DataCBDisputeTemplate.FillCBDisputeTemplate(dr);
                    li.Add(item);
                }
                
            }

            return li;
        }

        public static CBDisputeTemplate FillCBDisputeTemplate(DataRow dr)
        {
            CBDisputeTemplate obj = null;

            if (dr != null)
            {
                obj = new CBDisputeTemplate();
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);
                obj.DisputeTemplate = dr["DisputeTemplate"].ToString();
                obj.DisputeTemplateName = dr["DisputeTemplateName"].ToString();
                obj.UID = dr["UID"].ToString();
                obj.ID = Convert.ToInt32(dr["ID"]);
            }

            return obj;
        }

    }
}
