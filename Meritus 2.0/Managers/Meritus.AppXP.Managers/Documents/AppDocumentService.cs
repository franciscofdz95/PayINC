using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Documents
{
    /// <summary>
    /// Implements methods to save, retrieve and delete App Documents
    /// </summary>
    public class AppDocumentService
    {
        protected IAppDocumentRepository _Repository = null;
        protected ILogging _Log = new Log();

        public AppDocumentService(IAppDocumentRepository repository)
        {
            this._Repository = repository;
        }

        public AppDocumentService(IAppDocumentRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        /// <summary>
        /// saves the app document to the database as a record and then stores
        /// </summary>
        /// <param name="document">the app document object to be saved</param>
        /// <param name="fileDocument">the actual file that needs to be stored on a physical drive</param>
        /// <param name="fileExtension">the actual file that needs to be stored on a physical drive</param>
        /// <param name="dir">the root directory for app documents to be stored</param>
        public void SaveAppDocument(AppDocument document, byte[] fileDocument, DirectoryInfo directory)
        {
            if (document == null)
            {
                throw new ArgumentNullException("AppDocument parameter cannot be null");
            }

            if (fileDocument == null)
            {
                throw new ArgumentNullException("FileDocument parameter cannot be null");
            }

            if (directory == null)
            {
                throw new ArgumentNullException("directory parameter cannot be null");
            }

            try
            {
                //validate app document first
                document.Validate();

                string appDir = string.Format(@"{0}\{1}\", directory.FullName, document.ApplicationID);

                if (!Directory.Exists(appDir))
                {
                    Directory.CreateDirectory(appDir);
                }

                //attempt to write the file to a directory. we'll save the full file name as:
                //[root directory]\[application id]\[timestamp].[file extension]
                //this should guarantee uniqueness
                string fullPath = string.Format(@"{0}{1}\{2}{3}", directory.FullName, document.ApplicationID, DateTime.Now.ToString("yyyyMMddHHmmss"), document.FileExtension);

                this._Log.InfoFormat("Writing '{0}' for Application [ID={1}] to '{2}'......", document.DocumentName, document.ApplicationID, fullPath);

                //assign the full path to AppDocument so we can save it to the database and log it to the log
                //file if an exception is thrown while writing to file
                document.FilePath = fullPath;

                //write to file
                File.WriteAllBytes(fullPath, fileDocument);

                this._Log.InfoFormat("App Document '{0}' for Application [ID={1}] written to file.", document.DocumentName, document.ApplicationID);

                //mark the file state as saved
                document.FileState = AppFileState.FileSaved;

                //save the app document record to the database
                this._Repository.SaveAppDocument(document);
            }
            catch (DirectoryNotFoundException ex)
            {
                this._Log.ErrorFormat("Application ID: {0}", document.ApplicationID);
                this._Log.ErrorFormat("Document Name: {0}", document.DocumentName);
                this._Log.ErrorFormat("File Path: {0}", document.FilePath);
                this._Log.ErrorFormat("A DirectoryNotFoundException was thrown when attempting to save App Document to file: {0}", ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to write App Document '{0}' [AppID={1}] to file, directory does not exist for path '{2}'.", document.DocumentName, document.ApplicationID, document.FilePath), 12004);
            }
            catch (UnauthorizedAccessException ex)
            {
                this._Log.ErrorFormat("Application ID: {0}", document.ApplicationID);
                this._Log.ErrorFormat("Document Name: {0}", document.DocumentName);
                this._Log.ErrorFormat("File Path: {0}", document.FilePath);
                this._Log.ErrorFormat("A UnauthorizedAccessException was thrown when attempting to save App Document to file: {0}", ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to write App Document '{0}' [AppID={1}] to file, process does not have authorized write access to '{2}'.", document.DocumentName, document.ApplicationID, document.FilePath), 12005);
            }
            catch (AppDocumentException ex)
            {
                throw ex;
            }
            catch(Exception ex)
            {
                this._Log.ErrorFormat("Application ID: {0}", document.ApplicationID);
                this._Log.ErrorFormat("Document Name: {0}", document.DocumentName);
                this._Log.ErrorFormat("File Path: {0}", document.FilePath);
                this._Log.ErrorFormat("A {0} was thrown when attempting to save App Document: {1}", ex.GetType().Name, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppDocumentException(string.Format("Failed to save App Document '{0}' [AppID={1}].", document.DocumentName, document.ApplicationID), 12006);
            }
        }

        /// <summary>
        /// retrieves an application document by Document ID
        /// </summary>
        /// <param name="documentID">document ID used to retrieve app document</param>
        /// <returns>AppDocument object</returns>
        public AppDocument GetAppDocument(int documentID)
        {
            return this._Repository.GetAppDocument(documentID);
        }

        /// <summary>
        /// retrieves a list of App Documents assigned to an application
        /// </summary>
        /// <param name="appID">application ID app documents are assigned to</param>
        /// <returns>list of App Documents</returns>
        public List<AppDocument> GetAppDocuments(int appID)
        {
            return this._Repository.GetAppDocuments(appID);
        }

        /// <summary>
        /// deletes the app document from the database and from the file path
        /// </summary>
        /// <param name="document"></param>
        public void DeleteAppDocument(AppDocument document)
        {
            try
            {
                //try to delete app document file from the physical drive
                if (document.FileState == AppFileState.FileSaved)
                {
                    try
                    {
                        File.Delete(document.FilePath);
                    }
                    catch (Exception ex)
                    {
                        //swallow the exception becus we want to delete the record from the
                        //database no matter if file deletion fail. but we'll still log the
                        //failure for auditting purposes
                        this._Log.ErrorFormat("Application ID: {0}", document.ApplicationID);
                        this._Log.ErrorFormat("Document Name: {0}", document.DocumentName);
                        this._Log.ErrorFormat("File Path: {0}", document.FilePath);
                        this._Log.ErrorFormat("A {0} was thrown while attempting to delete App Document file: {1}", ex.GetType().Name, ex.Message);
                        this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                    }
                }

                //delete app document in the database (we're just marking a bit flag to indicate
                //the app document is deleted)
                this._Repository.DeleteAppDocument(document.DocumentID);
            }
            catch (AppDocumentException ex)
            {
                //we're in here because the repository threw the exception, we'll just catch it
                //so that we don;t fall down to the Exception catch and then we'll bubble the
                //exception on up
                throw ex;
            }
        }
    }
}
