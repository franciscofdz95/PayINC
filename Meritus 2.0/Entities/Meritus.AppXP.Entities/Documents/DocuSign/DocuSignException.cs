using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Documents;

namespace Meritus.AppXP.Documents.DocuSign
{
    /// <summary>
    /// inherits from DocumentException, is a specialized exception for DocuSign errors
    /// we'll throw this exception with a corresponding error code to define the reason 
    /// of failure for any errors we encounter related to DocuSign
    /// </summary>
    public class DocuSignException : DocumentException
    {
        //Error code description
        //13000 = SQL Exception thrown when performing CRUD on docusign app
        //13001 = Failed to retrieve field tab mappings from database
        //13002 = Failed to create and save envelope to database
        //13003 = failed to create DocuSign envelope in  
        //13004 = failed to load envelope audit events for application
        //13005 = No DocuSign credentials were provided
        //13006 = Log on to DocuSign failed
        //13007 = Failed to logon to DocuSign
        //13008 = Failed to create envelope request
        //13009 = Failed to retrieve Envelope audit events
        //13010 = Invalid DocuSign signer's email address
        //13011 = Cannot add duplicate DocuSign signer's email address
        //13012 = DocuSign document must be a PDF file
        //13013 = Docusign Document must have at least one signer email address
        //13014 = Failed to create DocuSign recipient views
        //13015 = SQL Exception thrown when performing CRUD on docusign view
        //13016 = Failed to save DocuSign views in the database

        public DocuSignException()
        {
        }

        public DocuSignException(string message)
            : base(message)
        {
        }


        public DocuSignException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public DocuSignException(string message, int errorCode)
            : base(message)
        {
            this._ErrorCode = errorCode;
        }
    }
}
