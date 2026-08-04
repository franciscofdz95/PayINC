using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reporting
{
    public class ReportSetting
    {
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

        private string description = string.Empty;
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                description = value;
            }
        }

        private string _value = string.Empty;
        public string Value
        {
            get
            {
                return _value;
            }
            set
            {
                _value = value;
            }
        }
    }
}
