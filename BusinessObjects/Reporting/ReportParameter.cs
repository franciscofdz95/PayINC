using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reporting
{
    public enum ParameterTypes
    {
        INT = 1,
        BIGINT = 2,
        CHAR = 3,
        VARCHAR = 4,
        NVARCHAR = 5,
        DATETIME = 6,
        BIT = 7,
        MONEY = 8,
        Undefined
    }

    public class ReportParameter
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

        private ParameterTypes parameterType = ParameterTypes.Undefined;
        public ParameterTypes ParameterType
        {
            get
            {
                return parameterType;
            }
            set
            {
                parameterType = value;
            }
        }

        private bool isRequired = false;
        public bool IsRequired
        {
            get
            {
                return isRequired;
            }
            set
            {
                isRequired = value;
            }
        }

        private bool isListParameter = false;
        public bool IsListParameter
        {
            get
            {
                return isListParameter;
            }
            set
            {
                isListParameter = value;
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
