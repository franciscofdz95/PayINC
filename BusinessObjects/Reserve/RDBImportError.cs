using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{
    public class RDBImportError
    {
        private DateTime _ReportDate = DateTime.MinValue;
        private List<string> _ErrorMessages = new List<string>();

        public RDBImportError()
        {

        }

        public DateTime ReportDate
        {
            get
            {
                return this._ReportDate;
            }
            set
            {
                this._ReportDate = value;
            }
        }

        public List<string> ErrorMessages
        {
            get
            {
                return this._ErrorMessages;
            }
            set
            {
                this._ErrorMessages = value;
            }
        }

    }
}
