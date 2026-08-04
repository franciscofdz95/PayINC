using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reporting
{
    public class ReportSet
    {
        private IList<ReportColumn> reportColumns = null;
        public IList<ReportColumn> ReportColumns
        {
            get { return reportColumns; }
            set { reportColumns = value; }
        }

        private int reportSetID = int.MinValue;
        public int ReportSetID
        {
            get
            {
                return reportSetID;
            }
            set
            {
                reportSetID = value;
            }
        }

        private string name = string.Empty;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }

        private int sequenceID = int.MinValue;
        public int SequenceID
        {
            get
            {
                return sequenceID;
            }
            set
            {
                sequenceID = value;
            }
        }
    }
}
