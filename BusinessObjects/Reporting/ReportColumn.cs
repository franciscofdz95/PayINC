using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reporting
{
    public class ReportColumn
    {
        private string internalName = string.Empty;
        public string InternalName
        {
            get
            {
                return internalName;
            }
            set
            {
                internalName = value;
            }
        }

        private string externalName = string.Empty;
        public string ExternalName
        {
            get
            {
                return externalName;
            }
            set
            {
                externalName = value;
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
    }
}
