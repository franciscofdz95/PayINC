using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using PaymentXP.BusinessObjects;
using System.Collections;

namespace PaymentXP.DataObjects
{
    public class DataDocuments
    {

        private static DataDocuments m_Instance;

        public static DataDocuments GetInstance()
        {
            if (m_Instance == null)
                m_Instance = new DataDocuments();

            return m_Instance;
        }
        
        public SqlDataReader GetWFUploadMerchants(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_MDocWFUploadMerchant";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }

        public SqlDataReader GetWFUploadDocuments(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_MDocWFUploadDocument";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
        }
        
        public bool InsertWFDocumentLog(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_MDocWFInsertLog";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region " DocImage "

        public bool InsertDocument(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertDocumentImages";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringImageDBBuild());

            if (intRows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public DataSet GetDocuments(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchDocumentImages";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringImageDBBuild());
        }

        #endregion

        #region " MDoc "

        public int InsertMDocument(MDoc doc)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMDocument";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@DocName", SqlDbType.VarChar, 128);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            prm = new SqlParameter("@DocID", SqlDbType.Int, 4);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            if (doc.MerchantID > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@MerchantID", doc.MerchantID));
            }

            if (!string.IsNullOrEmpty(doc.MerchantAppUID))
            {
                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", doc.MerchantAppUID));
            }

            cmd.Parameters.Add(new SqlParameter("@DocTypeID", doc.DocTypeID));
            cmd.Parameters.Add(new SqlParameter("@OrigName", doc.OrigName));
            cmd.Parameters.Add(new SqlParameter("@ContentSize", doc.ContentSize));
            cmd.Parameters.Add(new SqlParameter("@DocDate", doc.DocDate));
            cmd.Parameters.Add(new SqlParameter("@Source", doc.Source));
            cmd.Parameters.Add(new SqlParameter("@ConditionID", doc.ConditionID));
            cmd.Parameters.Add(new SqlParameter("@Description", doc.Description));

            if (!string.IsNullOrEmpty(doc.PrimaryKeyUID))
            {
                cmd.Parameters.Add(new SqlParameter("@PrimaryKeyUID", doc.PrimaryKeyUID));
            }

            if (doc.PrimaryKeyID > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@PrimaryKeyID", doc.PrimaryKeyID));
            }

            cmd.Parameters.Add(new SqlParameter("@MimeType", doc.MimeType));

            if (!string.IsNullOrEmpty(doc.AgentUID))
            {
                cmd.Parameters.Add(new SqlParameter("@AgentUID", doc.AgentUID));
            }

            if (doc.AgentID > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@AgentID", doc.AgentID));
            }

            if (doc.MDocSourceID > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@MDocSourceID", doc.MDocSourceID));
            }

            cmd.Parameters.Add(new SqlParameter("@UserCreated", doc.UserCreated));
            

            cmd.Parameters.Add(new SqlParameter("@FSPath", doc.FSPath));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            if (intRows > 0)
            {
                doc.DocName = cmd.Parameters["@DocName"].Value.ToString();
                doc.DocID = Convert.ToInt32(cmd.Parameters["@DocID"].Value);
                return doc.DocID;
            }
            else
            {
                return 0;
            }


        }

        public bool UpdateMDocument(MDoc doc)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMDocument";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@DocID", doc.DocID));
            if (doc.MerchantID > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@MerchantID", doc.MerchantID));
            }
            if (!string.IsNullOrEmpty(doc.MerchantAppUID))
            {
                cmd.Parameters.Add(new SqlParameter("@MerchantAppUID", doc.MerchantAppUID));
            }

            cmd.Parameters.Add(new SqlParameter("@DocTypeID", doc.DocTypeID));
            cmd.Parameters.Add(new SqlParameter("@DocName", doc.DocName));
            cmd.Parameters.Add(new SqlParameter("@OrigName", doc.OrigName));
            cmd.Parameters.Add(new SqlParameter("@ContentSize", doc.ContentSize));
            cmd.Parameters.Add(new SqlParameter("@DocDate", doc.DocDate));
            cmd.Parameters.Add(new SqlParameter("@Source", doc.Source));
            cmd.Parameters.Add(new SqlParameter("@ConditionID", doc.ConditionID));
            cmd.Parameters.Add(new SqlParameter("@Description", doc.Description));
            cmd.Parameters.Add(new SqlParameter("@UserUpdated", doc.UserCreated));  //PXP-7623 RThakur

            if (!string.IsNullOrEmpty(doc.PrimaryKeyUID))
            {
                cmd.Parameters.Add(new SqlParameter("@PrimaryKeyUID", doc.PrimaryKeyUID));
            }

            if (doc.PrimaryKeyID > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@PrimaryKeyID", doc.PrimaryKeyID));
            }

            cmd.Parameters.Add(new SqlParameter("@MimeType", doc.MimeType));

            if (!string.IsNullOrEmpty(doc.AgentUID))
            {
                cmd.Parameters.Add(new SqlParameter("@AgentUID", doc.AgentUID));
            }

            if (doc.AgentID > 0)
            {
                cmd.Parameters.Add(new SqlParameter("@AgentID", doc.AgentID));
            }

            cmd.Parameters.Add(new SqlParameter("@FSPath", doc.FSPath));

            cmd.Parameters.Add(new SqlParameter("@IsExisting", doc.IsExisting));
            cmd.Parameters.Add(new SqlParameter("@IsDeleted", doc.IsDeleted));

            cmd.Parameters.Add(new SqlParameter("@ApprovalStatusID", doc.ApprovalStatusID));
            cmd.Parameters.Add(new SqlParameter("@MessageZeus", doc.MessageZeus));
            cmd.Parameters.Add(new SqlParameter("@MessageAgent", doc.MessageAgent));

            if (doc.ApprovalEmailSent != DateTime.MinValue)
            {
                cmd.Parameters.Add(new SqlParameter("@ApprovalEmailSent", doc.ApprovalEmailSent));
            }

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return (intRows > 0) ? true : false;
        }

        public MDoc GetMDocument(int DocID)
        {
            MDoc obj = null;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            Hashtable prms = new Hashtable();
            prms.Add("@DocID", DocID);

            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count == 1)
            {
                obj = this.FillMDocument(ds.Tables[0].Rows[0]);
            }

            return obj;
        }

        public bool  DocUploadUpdateUserIDMdocument(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_DocUploadUpdateUserName";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlParameter prm = new SqlParameter("@RowCount", SqlDbType.Int, 4);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);

            DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            int RowCount =  Convert.ToInt32(cmd.Parameters["@RowCount"].Value);
            if (RowCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public List<MDoc> GetMDocumentsForApex(Hashtable prms)
        {
            List<MDoc> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMDocumentsForSourceAXP";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<MDoc>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MDoc obj = this.FillMDocument(dr);
                    li.Add(obj);
                }
            }

            return li;
        }
        
        public List<MDoc> GetMDocuments(Hashtable prms)
        {
            List<MDoc> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                li = new List<MDoc>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MDoc obj = this.FillMDocument(dr);
                    li.Add(obj);
                }
            }

            return li;
        }

        public  MDoc FillMDocument(DataRow dr, bool? opt = false)
        {
                MDoc obj = null;
                if (dr != null)
                {
                    obj = new MDoc();

                    obj.DocID = Convert.ToInt32(dr["DocID"]);
                    obj.MerchantID = CommonUtility.Util.if_i(dr["MerchantID"], 0);
                    obj.MerchantAppUID = CommonUtility.Util.if_s(dr["MerchantAppUID"]);
                    obj.DocTypeID = CommonUtility.Util.if_i(dr["DocTypeID"], 0);
                    obj.DocName = CommonUtility.Util.if_s(dr["DocName"]);
                    obj.OrigName = CommonUtility.Util.if_s(dr["OrigName"]);
                    obj.ContentSize = CommonUtility.Util.if_i(CommonUtility.Util.if_s(dr["ContentSize"], "0"), 0);
                    obj.DocDate = DateTime.Parse(dr["DocDate"].ToString());
                    obj.Source = CommonUtility.Util.if_s(dr["Source"]);
                    obj.ConditionID = CommonUtility.Util.if_i(dr["ConditionID"], 0);
                    obj.Description = CommonUtility.Util.if_s(dr["Description"]);
                    obj.PrimaryKeyUID = CommonUtility.Util.if_s(dr["PrimaryKeyUID"]);
                    obj.PrimaryKeyID = CommonUtility.Util.if_i(dr["PrimaryKeyID"], 0);
                    obj.MimeType = CommonUtility.Util.if_s(dr["MimeType"]);
                    obj.AgentID = CommonUtility.Util.if_i(dr["AgentID"], 0);
                    obj.AgentUID = CommonUtility.Util.if_s(dr["AgentUID"]);
                    obj.FSPath = CommonUtility.Util.if_s(dr["FSPath"]);
                    obj.Position = CommonUtility.Util.if_s(dr["Position"]);

                    if ((bool)opt)
                    {
                        obj.DocTypeName = CommonUtility.Util.if_s(dr["DocTypeName"]);
                        obj.DocTypeDescription = CommonUtility.Util.if_s(dr["DocTypeDescription"]);
                        obj.DocTypeGroupName = CommonUtility.Util.if_s(dr["DocTypeGroupName"]);
                        obj.DocTypeGroupDescription = CommonUtility.Util.if_s(dr["DocTypeGroupDescription"]);
                        obj.DocTypeGroupID = CommonUtility.Util.if_i(dr["DocTypeGroupID"], 0);
                        obj.ApprovalEmailSent = DateTime.Parse(dr["ApprovalEmailSent"].ToString());
                }
                    else
                    {
                        obj.DocTypeName = CommonUtility.Util.if_s(dr["MDocTypeName"]);
                        obj.DocTypeDescription = CommonUtility.Util.if_s(dr["MDocTypeDescription"]);
                        obj.DocTypeGroupName = CommonUtility.Util.if_s(dr["MDocTypeGroupName"]);
                        obj.DocTypeGroupDescription = CommonUtility.Util.if_s(dr["MDocTypeGroupDescription"]);
                        obj.DocTypeGroupID = CommonUtility.Util.if_i(dr["MDocTypeGroupID"], 0);
                        obj.ApprovalEmailSent = CommonUtility.Util.if_d(dr["ApprovalEmailSent"], DateTime.MinValue);
                }

                    obj.IsExisting = Convert.ToBoolean(dr["IsExisting"]);
                    obj.IsDeleted = Convert.ToBoolean(dr["IsDeleted"]);

                    obj.ApprovalStatusID = CommonUtility.Util.if_i(dr["ApprovalStatusID"], 0);
                    obj.MessageZeus = CommonUtility.Util.if_s(dr["MessageZeus"]);
                    obj.MessageAgent = CommonUtility.Util.if_s(dr["MessageAgent"]);

                    obj.MDocSourceID = CommonUtility.Util.if_i(dr["MDocSourceID"], 0);

                    if (dr.Table.Columns.Contains("TotalRecordCount"))
                    {
                        obj.TotalRecordCount = CommonUtility.Util.if_i(dr["TotalRecordCount"], 0);
                    }

                    if (dr.Table.Columns.Contains("UserCreated"))
                    {
                        obj.UserCreated = CommonUtility.Util.if_s(dr["UserCreated"]);
                    }

                    if (dr.Table.Columns.Contains("IsPrivate"))
                    {
                        obj.IsPrivate = CommonUtility.Util.if_b(dr["IsPrivate"], false);
                    }

                    if (dr.Table.Columns.Contains("IsAccessible"))
                    {
                        obj.IsAccessible = CommonUtility.Util.if_b(dr["IsAccessible"], false);
                    }
                    // Niranjan:- PXP-4852 Restrict SS group to delete documents when Applications moved back from CU queue to SS queue.
                    if (dr.Table.Columns.Contains("DeleteDocEnable"))
                    {
                        obj.DeleteDocEnable = CommonUtility.Util.if_b(dr["DeleteDocEnable"], false);
                    }
                }
                return obj;
        }

        public List<MDoc> GetDocuments_Paging(Hashtable prms, out int totalRecordCount)
        {
            totalRecordCount = 0;

            List<MDoc> li = null;
            
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMDocuments_Paging";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            DataSet ds = DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                totalRecordCount = (int)ds.Tables[0].Rows[0]["TotalRecordCount"];

                li = new List<MDoc>();

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    MDoc obj = this.FillMDocument(dr);
                    li.Add(obj);
                }
            }

            return li;
        }

        public int GetDocuments_PagingCount(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMDocuments_PagingCount";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            string rows = DataLayer.ExecuteScalar(cmd, DataLayer.ConnectStringBuild());
            return Convert.ToInt32(rows);
        }
                
        #endregion

        #region " MDocType "

        private MDocType FillMDocType(DataRow dr)
        {
            MDocType obj = null;

            if (dr != null)
            {
                obj = new MDocType();

                obj.DocTypeID = Convert.ToInt32(dr["DocTypeID"]);
                obj.Name = CommonUtility.Util.if_s(dr["Name"]);
                obj.Description = CommonUtility.Util.if_s(dr["Description"]);
                obj.Position = CommonUtility.Util.if_i(dr["Position"], 0);
                obj.DocTypeGroupID = CommonUtility.Util.if_i(dr["DocTypeGroupID"], 0);
                obj.MDocTypeGroupName = CommonUtility.Util.if_s(dr["MDocTypeGroupName"]);
                obj.MDocTypeGroupDescription = CommonUtility.Util.if_s(dr["MDocTypeGroupDescription"]);
            }

            return obj;
        }

        public List<MDocType> GetMDocType()
        {
            return GetMDocType(MDoc.eMDocTypeGroup.NotSet);
        }

        public List<MDocType> GetMDocType(MDoc.eMDocTypeGroup dtg)
        {
            List<MDocType> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMDocType";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            if (dtg != MDoc.eMDocTypeGroup.NotSet)
            {
                prms.Add("@DocTypeGroupID", (int)dtg);
            }

            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<MDocType>();
                foreach (DataRow dr in dt.Rows)
                {
                    MDocType obj = FillMDocType(dr);
                    li.Add(obj);
                }
            }

            return li;
        }
        
        /// <summary>
        /// Added for PXP-5823
        /// </summary>
        /// <param name="dtg"></param>
        /// <returns></returns>
        public List<MDocType> GetMDocTypeInAPPXP(MDoc.eMDocTypeGroup dtg)
        {
            List<MDocType> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMDocTypeInAPPXP";
            cmd.CommandType = CommandType.StoredProcedure;

            Hashtable prms = new Hashtable();

            if (dtg != MDoc.eMDocTypeGroup.NotSet)
            {
                prms.Add("@DocTypeGroupID", (int)dtg);
            }

            DataLayer.AppendParamters(cmd, prms);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<MDocType>();
                foreach (DataRow dr in dt.Rows)
                {
                   
                    MDocType obj = null;

                    if (dr != null)
                    {
                        obj = new MDocType();
                        obj.DocTypeID = Convert.ToInt32(dr["DocTypeID"]);
                        obj.Name = CommonUtility.Util.if_s(dr["Name"]);                      
                        obj.DocTypeGroupID = CommonUtility.Util.if_i(dr["DocTypeGroupID"], 0);
                        obj.MDocTypeGroupName = CommonUtility.Util.if_s(dr["MDocTypeGroupName"]);
                        obj.MDocTypeGroupDescription = CommonUtility.Util.if_s(dr["MDocTypeGroupDescription"]);
                    }
                    li.Add(obj);
                }
            }

            return li;
        }

        public List<MDocType> GetMDocTypeForEResponse(Hashtable htParam)
        {
            List<MDocType> li = null;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_GetMDocTypeForEResponse";
            cmd.CommandType = CommandType.StoredProcedure;

            DataLayer.AppendParamters(cmd, htParam);

            DataTable dt = DataLayer.GetDataTable(cmd, DataLayer.ConnectStringRawDataDBBuild());

            if (dt != null && dt.Rows.Count > 0)
            {
                li = new List<MDocType>();
                foreach (DataRow dr in dt.Rows)
                {
                    MDocType obj = FillMDocType(dr);
                    li.Add(obj);
                }
            }

            return li;
        }

        #endregion

        public bool UpdatePrivateMDoc(int DocID,bool IsPrivate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdatePrivateMDoc";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@DocID", DocID));
            cmd.Parameters.Add(new SqlParameter("@IsPrivate", IsPrivate));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            return (intRows > 0) ? true : false;
        }

        public bool UpdateAgentPrivateMDoc(int DocID,bool IsPrivate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateAgentPrivateMDoc";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@DocID", DocID));
            cmd.Parameters.Add(new SqlParameter("@IsPrivate", IsPrivate));

            int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            return (intRows > 0) ? true : false;
        }
                
    }
}
