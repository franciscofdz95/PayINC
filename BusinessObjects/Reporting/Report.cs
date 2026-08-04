using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reporting
{
    public class Report
    {

        private IList<ReportSet> reportSets = null;
        public IList<ReportSet> ReportSets
        {
            get { return reportSets; }
            set { reportSets = value; }
        }

        private IList<ReportParameter> reportParameters = null;
        public IList<ReportParameter> ReportParameters
        {
            get { return reportParameters; }
            set { reportParameters = value; }
        }

        private IList<ReportSetting> reportSettings = null;
        public IList<ReportSetting> ReportSettings
        {
            get { return reportSettings; }
            set { reportSettings = value; }
        }

        private ReportError reportErrors = null;
        public ReportError ReportErrors
        {
            get { return reportErrors; }
            set { reportErrors = value; }
        }

        private int reportID = int.MinValue;
        public int ReportID
        {
            get
            {
                return reportID;
            }
            set
            {
                reportID = value;
            }
        }

        private string procedureName = string.Empty;
        public string ProcedureName
        {
            get
            {
                return procedureName;
            }
            set
            {
                procedureName = value;
            }
        }

        private string dataSource = string.Empty;
        public string DataSource
        {
            get
            {
                return dataSource;
            }
            set
            {
                dataSource = value;
            }
        }

        private string reportName = string.Empty;
        public string ReportName
        {
            get
            {
                return reportName;
            }
            set
            {
                reportName = value;
            }
        }

        private string key = string.Empty;
        public string Key
        {
            get
            {
                return key;
            }
            set
            {
                key = value;
            }
        }

        private string shortDescription = string.Empty;
        public string ShortDescription
        {
            get
            {
                return shortDescription;
            }
            set
            {
                shortDescription = value;
            }
        }

        private string fullDescription = string.Empty;
        public string FullDescription
        {
            get
            {
                return fullDescription;
            }
            set
            {
                fullDescription = value;
            }
        }

        private string helpLink = string.Empty;
        public string HelpLink
        {
            get
            {
                return helpLink;
            }
            set
            {
                helpLink = value;
            }
        }

        private bool isPublic = false;
        public bool IsPublic
        {
            get
            {
                return isPublic;
            }
            set
            {
                isPublic = value;
            }
        }

        private DateTime dateCreated = DateTime.MinValue;
        public DateTime DateCreated
        {
            get
            {
                return dateCreated;
            }
            set
            {
                dateCreated = value;
            }
        }
    }
}
