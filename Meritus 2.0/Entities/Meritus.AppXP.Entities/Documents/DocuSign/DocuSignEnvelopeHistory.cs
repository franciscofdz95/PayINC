using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Documents.DocuSign
{
    public class DocuSignEnvelopeHistory : IDocuSignEnvelopeHistory
    {
        private int _ApplicationID = 0;
        private Guid _EnvelopeUID = Guid.NewGuid();
        private List<AuditEvent> _AuditEvents = new List<AuditEvent>();

        public DocuSignEnvelopeHistory()
        {

        }

        public int ApplicationID
        {
            get
            {
                return this._ApplicationID;
            }
            set
            {
                this._ApplicationID = value;
            }
        }

        public Guid EnvelopeUID
        {
            get
            {
                return this._EnvelopeUID;
            }
            set
            {
                this._EnvelopeUID = value;
            }
        }

        public List<AuditEvent> auditEvents
        {
            get
            {
                return this._AuditEvents;
            }
            set
            {
                this._AuditEvents = value;
            }
        }


    }
}
