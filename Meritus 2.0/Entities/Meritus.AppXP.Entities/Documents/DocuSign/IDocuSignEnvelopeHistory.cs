using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents.DocuSign
{
    /// <summary>
    /// implements DocuSign history/change logs for a DocuSign envelope associated to an application.
    /// </summary>
    public interface IDocuSignEnvelopeHistory
    {
        /// <summary>
        /// internal Meritus application ID
        /// </summary>
        int ApplicationID
        {
            get;
            set;
        }


        /// <summary>
        /// DocuSign assigned Envelope GUID
        /// </summary>
        Guid EnvelopeUID
        {
            get;
            set;
        }

        /// <summary>
        /// list of audit events for an Envelope
        /// </summary>
        List<AuditEvent> auditEvents
        {
            get;
            set;
        }
    }

    /// <summary>
    /// EventField has only one property that stores a list of event fields
    /// for each audit event. this class was created solely to deserialize
    /// the json string we'll receive from DocuSign 
    /// </summary>
    public class AuditEvent
    {
        public List<AuditEventField> eventFields
        {
            get;
            set;
        }
    }

    /// <summary>
    /// name/value pair for the audit event field. this class was created
    /// to deserialize the json string we'll receive from DocuSign
    /// </summary>
    public class AuditEventField
    {
        public string name
        {
            get;
            set;
        }

        public string value
        {
            get;
            set;
        }
    }
}
