using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Common;
using Meritus.Documents;
using Meritus.Logging;

namespace Meritus.AppXP.Documents
{
    public class AppDocumentRepository : IAppDocumentRepository
    {
        private ILogging _Log = new Log();

        public AppDocumentRepository()
        {

        }

        public AppDocumentRepository(ILogging log)
        {
            this._Log = log;
        }

        public AppDocument GetAppDocument(int documentID)
        {
            AppDocument document = null;

            try
            {
                this._Log.InfoFormat("Retrieving Application Document [DocumentID={0}] from the database......", documentID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SelectAppDocument", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppDocumentID", documentID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            this._Log.InfoFormat("Loading Application Document [DocumentID={0}]......", documentID);

                            document = this.LoadAppDocument(rdr);

                            this._Log.InfoFormat("Application Document [DocumentID={0}] retrieved.", documentID);
                        }
                        else
                        {
                            this._Log.WarnFormat("Application Document [DocumentID={0}] does not exist.", documentID);
                        }

                        rdr.Close();
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppDocumentRepository.GetAppDocument while retrieving Application Document {0}: {1}", documentID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to retrieve Application Document [DocumentID={0}] from database.", documentID), 12007);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppDocumentRepository.GetAppDocument while retrieving Application Document {0}: {1}", documentID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to retrieve Application Document [DocumentID={0}].", documentID), 12008);
            }

            return document;
        }

        public List<AppDocument> GetAppDocuments(int appID)
        {
            List<AppDocument> documents = new List<AppDocument>();

            try
            {
                this._Log.InfoFormat("Retrieving Application Documents [AppID={0}] from the database......", appID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchAppDocument", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", appID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            AppDocument document = this.LoadAppDocument(rdr);

                            documents.Add(document);
                        }
                        
                        rdr.Close();
                    }

                    this._Log.InfoFormat("{0} App Documents retrieved for Application [ID={0}].", documents.Count, appID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppDocumentRepository.GetAppDocuments while retrieving Application Documents [AppID={0}]: {1}", appID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to retrieve Application Documents [AppID={0}] from database.", appID), 12007);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppDocumentRepository.GetAppDocuments while retrieving Application Documents [AppID={0}]: {1}", appID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to retrieve Application Documents [AppID={0}].", appID), 12009);
            }

            return documents;
        }

        public void DeleteAppDocument(int documentID)
        {
            try
            {
                this._Log.InfoFormat("Deleting App Document [DocumentID={0}]......", documentID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_InsertAppDocument", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppDocumentID", documentID);
                    cmd.Parameters.AddWithValue("@IsDeleted", true);

                    //execute update
                    cmd.ExecuteNonQuery();

                    connection.Close();
                }

                this._Log.InfoFormat("App Document [DocumentID={0}] deleted.", documentID);
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppDocumentRepository.DeleteAppDocument while deleting App Document {0}: {1}", documentID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to delete App Document [ID={0}].", documentID), 12007);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppDocumentRepository.DeleteAppDocument while deleting App Document {0}: {1}", documentID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to delete App Document [ID={0}].", documentID), 12010);
            }
        }

        public void SaveAppDocument(AppDocument app)
        {
            try
            {
                this._Log.InfoFormat("Saving App Document '{0}'......", app.DocumentName);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_InsertAppDocument", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppDocumentID", app.DocumentID);
                    cmd.Parameters.AddWithValue("@AppID", app.ApplicationID);
                    cmd.Parameters.AddWithValue("@DocumentName", app.DocumentName);
                    cmd.Parameters.AddWithValue("@ContentSize", app.ContentSize);
                    cmd.Parameters.AddWithValue("@DocTypeID", app.DocumentType.GetHashCode());
                    cmd.Parameters.AddWithValue("@VirtualPath", app.VirtualPath);
                    cmd.Parameters.AddWithValue("@FilePath", app.FilePath);
                    cmd.Parameters.AddWithValue("@FileTypeID", app.FileType.GetHashCode());
                    

                    if (app.DocumentID == 0)
                    {
                        // only added on insert (for now)
                        cmd.Parameters.AddWithValue("@FileDescription", app.FileDescription);

                        //insert app document
                        this._Log.InfoFormat("Inserting App Document '{0}'......", app.DocumentName);

                        cmd.Parameters.AddWithValue("@AppDocumentUID", app.DocumentUID);

                        //execute insert and assign app document id
                        app.DocumentID = int.Parse(cmd.ExecuteScalar().ToString());

                        this._Log.InfoFormat("App Document '{0}' added and assigned [ID={1}].", app.DocumentName, app.DocumentID);
                    }
                    else
                    {
                        //update fee template
                        this._Log.InfoFormat("Updating App Document '{0}' [ID={1}]......", app.DocumentName, app.DocumentID);

                        //execute update
                        cmd.ExecuteNonQuery();

                        this._Log.InfoFormat("App Document '{0}' [ID={1}] updated.", app.DocumentName, app.DocumentID);
                    }

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in AppDocumentRepository.SaveAppDocument while saving App Document {0}: {1}", app.DocumentID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to save App Document '{0}' [ID={1}].", app.DocumentName, app.DocumentID), 12007);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppDocumentRepository.SaveAppDocument while saving App Document {0}: {1}", app.DocumentID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to save App Document '{0}' [ID={1}].", app.DocumentName, app.DocumentID), 12011);
            }
        }

        protected virtual AppDocument LoadAppDocument(SqlDataReader rdr)
        {
            AppDocument document = new AppDocument()
            {
                ApplicationID = int.Parse(rdr["AppID"].ToString()),
                ContentSize = int.Parse(rdr["ContentSize"].ToString()),
                Deleted = bool.Parse(rdr["IsDeleted"].ToString()),
                DocumentID = int.Parse(rdr["AppDocumentID"].ToString()),
                DocumentName = rdr["DocumentName"].ToString(),
                DocumentType = (AppDocumentType)int.Parse(rdr["DocTypeID"].ToString()),
                DocumentUID = Guid.Parse(rdr["AppDocumentUID"].ToString()),
                FilePath = rdr["FilePath"].ToString(),
                VirtualPath = rdr["VirtualPath"].ToString(),
                FileType = (FileType)int.Parse(rdr["FileTypeID"].ToString()),
                FileDescription = rdr["FileDescription"].ToString()
            };

            return document;
        }
    }
}
