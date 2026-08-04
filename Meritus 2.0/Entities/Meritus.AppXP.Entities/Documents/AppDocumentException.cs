using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Documents;

namespace Meritus.AppXP.Documents
{
    public class AppDocumentException : DocumentException
    {
        //Error code descriptions
        //12000 = unknown file type not supported
        //12001 = document name required
        //12002 = app document must be assigned to application
        //12003 = app document cannot exceed 25MB
        //12004 = failed to save app doc to server, directory does not exist
        //12005 = failed to save app to server, write permission denied
        //12006 = failed to save app document file to phsysical drive
        //12007 = SQL Exception thrown when performing CRUD on app document
        //12008 = failed to retrieve app document
        //12009 = failed to retrieve collection of app documents for application
        //12010 = failed to delete app document from database
        //12011 = failed to save app document to database

        public AppDocumentException()
        {
        }

        public AppDocumentException(string message)
            : base(message)
        {
        }


        public AppDocumentException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public AppDocumentException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
