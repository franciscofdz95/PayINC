using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class StandardEntryClassCode
    {
        private int seccID = int.MinValue;
        public int SeccID
        {
            get
            {
                return seccID;
            }
            set
            {
                seccID = value;
            }
        }

        private string code = string.Empty;
        public string Code
        {
            get
            {
                return code;
            }
            set
            {
                code = value;
            }
        }

        private bool isDefault = false;
        public bool IsDefault
        {
            get
            {
                return isDefault;
            }
            set
            {
                isDefault = value;  
            }
        }
    }
}
