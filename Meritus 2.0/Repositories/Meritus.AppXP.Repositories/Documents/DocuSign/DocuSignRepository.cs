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

namespace Meritus.AppXP.Documents.DocuSign
{
    public class DocuSignRepository : AppDocumentRepository, IDocuSignRepository
    {
        private ILogging _Log = new Log();

        public DocuSignRepository()
        {

        }

        public DocuSignRepository(ILogging log)
        {
            this._Log = log;
        }

        public DocuSignDocument GetDocuSignDocument(int appID)
        {
            throw new NotImplementedException();
        }

        public void SaveDocument(DocuSignDocument document)
        {
            try
            {
                //save the app document first
                this.SaveAppDocument(document);

                this._Log.InfoFormat("Saving DocuSign Views '{0}' [ID={1}]......", document.DocumentName, document.DocumentID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_InsertAppDocuSignView", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    //save the recipient views
                    foreach (IDocuSignView view in document.RecipientViews)
                    {
                        cmd.Parameters.AddWithValue("@AppDocuSignViewID", view.DocuSignViewID);
                        cmd.Parameters.AddWithValue("@AppDocumentID", document.DocumentID);
                        cmd.Parameters.AddWithValue("@ClientUserID", view.ClientUserID);
                        cmd.Parameters.AddWithValue("@Email", view.Email);
                        cmd.Parameters.AddWithValue("@RoleName", view.RoleName);
                        cmd.Parameters.AddWithValue("@Signed", view.Signed);
                        cmd.Parameters.AddWithValue("@UserName", view.UserName);
                        cmd.Parameters.AddWithValue("@ViewUrl", view.ViewUrl);

                        if (view.DocuSignViewID > 0)
                        {
                            this._Log.InfoFormat("Update DocuSign View [ID={0}]......", view.DocuSignViewID);

                            //update
                            cmd.ExecuteNonQuery();

                            this._Log.InfoFormat("DocuSign View [ID={0}] updated.", view.DocuSignViewID);
                        }
                        else
                        {
                            this._Log.InfoFormat("Inserting DocuSign View for '{0}' [DocumentID={1}]......", view.Email, document.DocumentID);

                            //insert
                            view.DocuSignViewID = int.Parse(cmd.ExecuteScalar().ToString());

                            this._Log.InfoFormat("DocuSign View for '{0}' [DocuSignViewID={1}]......", view.Email, view.DocuSignViewID);
                        }

                        cmd.Parameters.Clear();
                    }
                }

                this._Log.InfoFormat("DocuSign Views '{0}' [ID={1}] saved.", document.DocumentName, document.DocumentID);
            }
            catch (AppDocumentException ex)
            {
                throw ex;
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in DocuSignRepository.SaveDocument while saving DocuSign Document {0}: {1}", document.DocumentID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to save DocuSign Document '{0}' [ID={1}].", document.DocumentName, document.DocumentID), 13015);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in DocuSignRepository.SaveDocument while saving DocuSign Document {0}: {1}", document.DocumentID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to save DocuSign Document '{0}' [ID={1}].", document.DocumentName, document.DocumentID), 13016);
            }
        }

        public void SaveDocumentFields(DocuSignDocument document)
        {

        }

        public void SaveDocumentHistory(DocuSignDocument document)
        {

        }

        public List<IDocuSignField> GetDocumentFields(int appID)
        {
            List<IDocuSignField> fields = new List<IDocuSignField>();

            try
            {
                this._Log.InfoFormat("Retrieving DocuSign Application Fields [AppID={0}] from the database......", appID);

                using (SqlConnection connection = new SqlConnection(DataLayer.PrimusConnection))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("sp_AXP_SearchDocuSignAppTab", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppID", appID);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            DocuSignField field = new DocuSignField()
                            {
                                tabLabel = rdr["DocuSignTabName"].ToString(),
                                Type = (DocuSignTabType)int.Parse(rdr["DocuSignTabTypeID"].ToString()),
                                value = rdr["FieldValue"].ToString()
                            };

                            fields.Add(field);
                        }

                        rdr.Close();
                    }

                    this._Log.InfoFormat("{0} DocuSign Application Fields retrieved for Application [ID={0}].", fields.Count, appID);

                    connection.Close();
                }
            }
            catch (SqlException ex)
            {
                //log the sql exception and then throw it
                this._Log.ErrorFormat("A SqlException was thrown in DocuSignRepository.GetDocumentFields while retrieving DocuSign Application Fields [AppID={0}]: {1}", appID, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to retrieve DocuSign Application Fields [AppID={0}] from database.", appID), 13000);
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in DocuSignRepository.GetDocumentFields while retrieving DocuSign Application Fields [AppID={0}]: {1}", appID, ex.Message, ex.GetType().Name);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to retrieve DocuSign Application Fields [AppID={0}] from database.", appID), 13001);
            }

            return fields;
        }

    }
}
