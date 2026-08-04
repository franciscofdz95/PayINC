using System;
using System.Collections.Generic;
using System.Text;
using PaymentXP.BusinessObjects;
using System.Data.SqlClient;
using System.Collections;
using System.Data;

//namespace PaymentXP.DataObjects
//{
//    public class DataCBDocument
//    {
//        public static int InsertCBDocument(CBDocument item)
//        {
//            SqlCommand cmd = new SqlCommand();
//            cmd.CommandText = "sp_InsertCBDocument";
//            cmd.CommandType = CommandType.StoredProcedure;

//            Hashtable prms = new Hashtable();

//            prms.Add("@CBCaseID", item.CBCaseID);
//            prms.Add("@Filename", item.Filename);
//            prms.Add("@FSLocation", item.FSLocation);
//            prms.Add("@CBDocumentTypeID", item.CBDocumentTypeID);
//            prms.Add("@MimeType", item.MimeType);
//            prms.Add("@UploadedByUserUID", item.UploadedByUserUID);
//            prms.Add("@CBResponseID", item.CBResponseID);
//            prms.Add("@DocumentNotes", item.DocumentNotes);

//            DataLayer.AppendParamters(cmd, prms);
//            SqlParameter prm = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
//            prm.Direction = ParameterDirection.Output;
//            cmd.Parameters.Add(prm);

//            prm = new SqlParameter("@ID", SqlDbType.BigInt);
//            prm.Direction = ParameterDirection.Output;
//            cmd.Parameters.Add(prm);

//            int intRows = Convert.ToInt32(DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild()));

//            if (intRows > 0)
//            {
//                item.UID = cmd.Parameters["@UID"].Value.ToString();
//                item.ID = Convert.ToInt32(cmd.Parameters["@ID"].Value);
//            }
//            else
//            {
//                item.UID = null;
//                item.ID = CBCase.UNINITIALIZED_INT;
//            }

//            return intRows;

//        }

//        public static Dictionary<int, CBDocumentType> GetCBDocumentType()
//        {
//            return GetCBDocumentType(0);
//        }

//        public static Dictionary<int, CBDocumentType> GetCBDocumentType(int id)
//        {
//            Dictionary<int, CBDocumentType> di = null;

//            SqlCommand cmd = new SqlCommand();
//            cmd.CommandText = "sp_SelectCBDocumentType";
//            cmd.CommandType = CommandType.StoredProcedure;

//            Hashtable prms = new Hashtable();

//            if (id > 0)
//            {
//                prms.Add("@ID", id);
//            }

//            DataLayer.AppendParamters(cmd, prms);

//            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

//            if (ds != null && ds.Tables != null && ds.Tables.Count > 0)
//            {
//                DataTable dt = ds.Tables[0];

//                if (dt.Rows.Count > 0)
//                {
//                    di = new Dictionary<int, CBDocumentType>();
//                    foreach (DataRow dr in dt.Rows)
//                    {
//                        CBDocumentType obj = new CBDocumentType();

//                        obj.ID = Convert.ToInt32(dr["ID"]);
//                        obj.UID = dr["UID"].ToString();
//                        obj.CBDocumentTypeName = CommonUtility.Util.if_s(dr["CBDocumentTypeName"]);
//                        obj.CBDocumentTypeDescription = CommonUtility.Util.if_s(dr["CBDocumentTypeDescription"]);
//                        obj.CreatedDate = CommonUtility.Util.if_d(dr["CreatedDate"]);

//                        di.Add(obj.ID, obj);
//                    }
//                }
//            }

//            return di;

//        }

//        private static CBDocument FillCBDocument(DataRow dr)
//        {
//            CBDocument item = new CBDocument();

//            item.ID = Convert.ToInt32(dr["ID"]);
//            item.UID = dr["UID"].ToString();
//            item.CBCaseID = Convert.ToInt32(dr["CBCaseID"]);
//            item.CBCaseUID = dr["CBCaseUID"].ToString();
//            item.Filename = dr["Filename"].ToString();
//            item.FSLocation = dr["FSLocation"].ToString();
//            item.CBDocumentTypeID = Convert.ToInt32(dr["CBDocumentTypeID"]);
//            item.MimeType = dr["MimeType"].ToString();
//            item.CreatedDate = CommonUtility.Util.if_d(dr["CreatedDate"]);
//            item.UploadedByUserUID = dr["UploadedByUserUID"].ToString();
//            item.CBResponseID = CommonUtility.Util.if_i(dr["CBResponseID"], -1);
//            item.DocumentNotes = dr["DocumentNotes"].ToString();
//            item.CBDocumentTypeName = dr["CBDocumentTypeName"].ToString();
//            item.CBDocumentTypeDescription = dr["CBDocumentTypeDescription"].ToString();

//            return item;
//        }

//        public static List<CBDocument> GetCBDocument_Paging(Hashtable prms, int PageSize, int CurrentPage)
//        {
//            SqlCommand cmd = new SqlCommand();
//            cmd.CommandText = "sp_SearchCBDocument_Paging";
//            cmd.CommandType = CommandType.StoredProcedure;
//            DataLayer.AppendParamters(cmd, prms);
//            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

//            List<CBDocument> li = new List<CBDocument>();

//            if (ds != null && ds.Tables != null && ds.Tables.Count == 1)
//            {
//                DataTable dt = ds.Tables[0];

//                foreach (DataRow dr in dt.Rows)
//                {
//                    CBDocument myDoc = DataCBDocument.FillCBDocument(dr);
//                    li.Add(myDoc);
//                }
//            }

//            return li;
//        }

//        public static int GetCBDocument_PagingCount(Hashtable prms, int PageSize, int CurrentPage)
//        {
//            SqlCommand cmd = new SqlCommand();
//            cmd.CommandText = "sp_SearchCBDocument_PagingCount";
//            cmd.CommandType = CommandType.StoredProcedure;
//            DataLayer.AppendParamters(cmd, prms);
//            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringRawDataDBBuild());
//            return Convert.ToInt32(rows);
//        }

//        public static CBDocument GetCBDocument(int CBDocumentID)
//        {
//            Hashtable ht = new Hashtable();
//            ht.Add("CBDocumentID", CBDocumentID);
            
//            return GetCBDocument(ht);
//        }

//        public static CBDocument GetCBDocument(string CBDocumentUID)
//        {
//            Hashtable ht = new Hashtable();
//            ht.Add("CBDocumentUID", CBDocumentUID);
           
//            return GetCBDocument(ht);
//        }

//        public static CBDocument GetCBDocument(Hashtable prms)
//        {
//            CBDocument myDoc = null;

//            SqlCommand cmd = new SqlCommand();
//            cmd.CommandText = "sp_SelectCBDocument";
//            cmd.CommandType = CommandType.StoredProcedure;
//            DataLayer.AppendParamters(cmd, prms);
//            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringRawDataDBBuild());

//            if (ds != null && ds.Tables != null && ds.Tables.Count == 1)
//            {
//                DataTable dt = ds.Tables[0];
                
//                if (dt.Rows.Count == 1)
//                {
//                    DataRow dr = dt.Rows[0];
//                    myDoc = DataCBDocument.FillCBDocument(dr);
//                }
//            }

//            return myDoc;
//        }
//    }
//}
