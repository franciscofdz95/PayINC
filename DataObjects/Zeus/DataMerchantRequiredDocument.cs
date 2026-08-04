using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Collections;
using System.Data.SqlClient;
using System.Data;

using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;

namespace PaymentXP.DataObjects
{
    public class DataMerchantRequiredDocument
    {
        public DataSet GetMerchantRequiredDocuments(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantRequiredDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

        }

        public DataSet GetMerchantRequiredDocumentsHistory(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantRequiredDocumentsHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

        }

        public DataSet GetMerchantRequiredDocumentsPending(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantRequiredDocumentsPending";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

        }

        public MerchantRequiredDocument GetMerchantRequiredDocument(string ImageUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@ImageUID", ImageUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantRequiredDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            MerchantRequiredDocument doc = null;

            if (dr.Read()){

                doc = new MerchantRequiredDocument();
                doc.DocumentType = dr["DocumentType"].ToString();
                doc.MerchantUID = dr["MerchantUID"].ToString();
                doc.DocumentUID = dr["DocumentUID"].ToString();
                doc.StatusUID = dr["StatusUID"].ToString();
                doc.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);
                doc.ImageUID = dr["ImageUID"].ToString();

            }

            doc.Images  = this.GetDocImages(doc.ImageUID);

            dr.Close();

            return doc;
        }

        public IList<DocImage> GetDocImages(string ImageUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@ImageUID", ImageUID);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantRequiredDocumentImage";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);
            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());
            IList<DocImage> list = new List<DocImage>();
            DocImage doc = null;

            while (dr.Read())
            {

                doc = new DocImage();
                doc.UID = dr["UID"].ToString();
                doc.ImageUID = dr["ImageUID"].ToString();
                doc.Image = (byte[]) dr["Image"];

                list.Add(doc);
            }

            dr.Close();

            return list;
        }

        public IList<MerchantRequiredDocument> GetMerchantRequiredDocuments(string MerchantAppUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantUID", MerchantAppUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantRequiredDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<MerchantRequiredDocument> list = new List<MerchantRequiredDocument>();
            MerchantRequiredDocument doc = null;

            while (dr.Read())
            {

                doc = new MerchantRequiredDocument();
                doc.DocumentType = dr["DocumentType"].ToString();
                doc.MerchantUID = dr["MerchantUID"].ToString();
                doc.DocumentUID = dr["DocumentUID"].ToString();
                doc.StatusUID = dr["StatusUID"].ToString();
                doc.DateCreated = DataLayer.Field2Date( dr["DateCreated"]);

                list.Add(doc);
            }

            dr.Close();

            return list;
        }

        public IList<MerchantRequiredDocument> GetRequiredDocuments(string RiskCategoryUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@RiskCategoryUID", RiskCategoryUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchRequiredDocuments";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<MerchantRequiredDocument> list = new List<MerchantRequiredDocument>();
            MerchantRequiredDocument doc = null;

            while (dr.Read())
            {

                doc = new MerchantRequiredDocument();
                doc.DocumentType = dr["DocumentName"].ToString();

                list.Add(doc);
            }

            dr.Close();

            return list;
        }

        public DataSet GetMerchantRequiredDocumentImage(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SelectMerchantRequiredDocumentImage";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());

        }

        #region " Underwriting  "

        public DataSet GetVerificationsMerchantRequiredDocuments(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            //cmd.CommandText = "sp_SearchVerificationsMerchantRequiredDocuments";
            cmd.CommandText = "sp_SearchMerchantRequiredDocumentsVerification";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public DataSet GetVerificationsMerchantRequiredDocumentsReport(Hashtable prms)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantRequiredDocumentsVerificationsReport";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public int InsertVerificationsMerchantRequiredDocuments(string MerchantUID, string VerificationUID)
        {
            int intRows = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantRequiredDocumentsVerifications";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantUID));

            if ( VerificationUID != null && VerificationUID.Length > 0)
                cmd.Parameters.Add(new SqlParameter("@VerificationUID", VerificationUID));                        

            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception ex)
            {
                return -1;
            }

            return intRows;
        }

        public int UpdateMerchantRequiredDocuments_Underwriting(MerchantRequiredDocument obj)
        {
            int rowsAffected = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantRequiredDocumentsUnderwriting";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantUID", obj.MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@DocumentUID", obj.DocumentUID));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", obj.StatusUID));            
            cmd.Parameters.Add(new SqlParameter("@Notes", obj.Notes));
            cmd.Parameters.Add(new SqlParameter("@Reason", obj.Reason));
            cmd.Parameters.Add(new SqlParameter("UserModified", obj.UserModified));

            try
            {
                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
            }
            catch (Exception ex)
            {
                rowsAffected = -1;
            }

            return rowsAffected;
        }

        public int UpdateMerchantRequiredDocuments_Scanned(MerchantRequiredDocument obj)
        {
            int rowsAffected = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_UpdateMerchantRequiredDocumentsScanned";
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter prm = new SqlParameter("@ImageUID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@MerchantUID", obj.MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@DocumentUID", obj.DocumentUID));            
            cmd.Parameters.Add(new SqlParameter("UserModified", obj.UserModified));

            try{

                rowsAffected = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());
                obj.ImageUID = cmd.Parameters["@ImageUID"].Value.ToString();

                if (obj.ImageUID != string.Empty){
                    obj.DateCreated = DateTime.Now;
                    foreach (DocImage doc in obj.Images){
                        SqlCommand cmd2 = new SqlCommand();
                        cmd2.CommandText = "sp_InsertDocsImages";
                        cmd2.CommandType = CommandType.StoredProcedure;
                        SqlParameter prm2 = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
                        prm2.Direction = ParameterDirection.Output;
                        cmd2.Parameters.Add(prm2);
                        cmd2.Parameters.Add(new SqlParameter("@ImageUID", obj.ImageUID));
                        cmd2.Parameters.Add(new SqlParameter("@Image", doc.Image));
                        cmd2.Parameters.Add(new SqlParameter("@UserCreated", obj.UserModified));
                        cmd2.Parameters.Add(new SqlParameter("@DateCreated", obj.DateCreated));
                        rowsAffected = DataLayer.ExecuteSQL(cmd2, DataLayer.ConnectStringBuild());
                        doc.UID = cmd2.Parameters["@UID"].Value.ToString();
                    }
                 }
            }catch (Exception ex) {
                 rowsAffected = -1;
            }
            return rowsAffected;
        }

        public IList<MerchantRequiredDocument> GetVerificationsMerchantRequiredDocumentsReport(string merchantUID)
        {
            Hashtable prms = new Hashtable();
            prms.Add("@MerchantUID", merchantUID);

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchVerificationsMerchantRequiredDocumentsReport2";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<MerchantRequiredDocument> list = new List<MerchantRequiredDocument>();
            MerchantRequiredDocument doc = null;

            while (dr.Read())
            {

                doc = new MerchantRequiredDocument();
                doc.DocumentType = dr["DocumentType"].ToString();
                doc.MerchantUID = dr["MerchantUID"].ToString();
                doc.DocumentUID = dr["DocumentUID"].ToString();
                doc.StatusUID = dr["StatusUID"].ToString();
                doc.DateCreated = DataLayer.Field2Date(dr["DateCreated"]);

                list.Add(doc);
            }

            dr.Close();

            return list;
        }

        #endregion

        public bool InsertMerchantRequiredDocuments(MerchantRequiredDocument obj)
        {
            int intRows = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantRequiredDocuments";
            cmd.CommandType = CommandType.StoredProcedure;


            SqlParameter prm = new SqlParameter("@ImageUID", SqlDbType.UniqueIdentifier);
            prm.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(prm);
            cmd.Parameters.Add(new SqlParameter("@MerchantUID", obj.MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@DocumentUID", obj.DocumentUID));
            cmd.Parameters.Add(new SqlParameter("@StatusUID", obj.StatusUID));
            if (obj.Images == null)
                cmd.Parameters.Add(new SqlParameter("@HasImage", 0));
            else
                cmd.Parameters.Add(new SqlParameter("@HasImage", 1));
         
            try {
                  intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

                  obj.ImageUID = cmd.Parameters["@ImageUID"].Value.ToString();

                  if (obj.ImageUID != string.Empty)
                  {
                      foreach (DocImage doc in obj.Images)
                      {

                          SqlCommand cmd2 = new SqlCommand();
                          cmd2.CommandText = "sp_InsertDocsImages";
                          cmd2.CommandType = CommandType.StoredProcedure;
                          SqlParameter prm2 = new SqlParameter("@UID", SqlDbType.UniqueIdentifier);
                          prm2.Direction = ParameterDirection.Output;
                          cmd2.Parameters.Add(prm2);
                          cmd2.Parameters.Add(new SqlParameter("@ImageUID", obj.ImageUID));
                          cmd2.Parameters.Add(new SqlParameter("@Image", doc.Image));
                          intRows = DataLayer.ExecuteSQL(cmd2, DataLayer.ConnectStringBuild());
                          doc.UID = cmd2.Parameters["@UID"].Value.ToString();
                      }
                  
                  }
                
            }catch(Exception ex){
               // string error =  ex.ToString();
                throw ex;

               //to do: writye to log file
               //return false;
            }
            return true;           
        }

        public DataSet GetMerchantRequiredDocuments(string MerchantUID, string RiskCategoryUID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchMerchantRequiredDocumentsRiskCategory";            
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@RiskCategoryUID", RiskCategoryUID));

            return DataLayer.GetDataSet(cmd, DataLayer.ConnectStringBuild());
        }

        public bool InsertMerchantRequiredDocuments(string MerchantUID, string RiskCategoryUID)
        {
            int intRows = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_InsertMerchantRequiredDocumentsRiskCategory";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MerchantUID", MerchantUID));
            cmd.Parameters.Add(new SqlParameter("@RiskCategoryUID", RiskCategoryUID));

            try
            {
                intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

           }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        public int UpdateMerchantRequiredDocuments(MerchantRequiredDocument obj)
        {
            //SqlCommand cmd = new SqlCommand();
            //cmd.CommandText = "sp_UpdateVerificationsMerchantApp";
            //cmd.CommandType = CommandType.StoredProcedure;

            //cmd.Parameters.Add(new SqlParameter("@VerificationsUID", vmapps.VerificationUID));
            //cmd.Parameters.Add(new SqlParameter("@MerchantUID", vmapps.MerchantUID));
            //cmd.Parameters.Add(new SqlParameter("@verified", vmapps.Verified));
            //cmd.Parameters.Add(new SqlParameter("@adequate", vmapps.Adequate));
            //cmd.Parameters.Add(new SqlParameter("@waived", vmapps.Waived));

            //if (vmapps.Notes == null || vmapps.Notes.Length == 0)
            //    cmd.Parameters.Add(new SqlParameter("@notes", DBNull.Value));
            //else
            //    cmd.Parameters.Add(new SqlParameter("@notes", vmapps.Notes));

            //int intRows = DataLayer.ExecuteSQL(cmd, DataLayer.ConnectStringBuild());

            //return intRows;
            return 0;
        }

        public IList<GenericListItem> GetDocumentTypes(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchDocumentTypes";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();
            
            return list;
        }

        public IList<GenericListItem> GetDocumentTypes2(Hashtable prms)
        {

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchDocumentTypes2";
            cmd.CommandType = CommandType.StoredProcedure;
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["DocumentName"].ToString();
                item.ItemValue = dr["ConditionID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

        public IList<GenericListItem> GetDocumentStatus()
        {
            Hashtable prms = new Hashtable();
            prms.Add("@StatusTypeUID", "BE2F0271-F9D8-4EF2-A28A-B011D5F0B6E5");
            prms.Add("@UserName", "emmanuel");

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "sp_SearchStatus";
            cmd.CommandType = CommandType.StoredProcedure;            
            DataLayer.AppendParamters(cmd, prms);

            SqlDataReader dr = DataLayer.GetDataReader(cmd, DataLayer.ConnectStringBuild());

            IList<GenericListItem> list = new List<GenericListItem>();
            GenericListItem item = null;

            while (dr.Read())
            {
                item = new GenericListItem();
                item.ItemText = dr["Name"].ToString();
                item.ItemValue = dr["UID"].ToString();
                list.Add(item);
            }

            dr.Close();

            return list;
        }

       
    }
}

