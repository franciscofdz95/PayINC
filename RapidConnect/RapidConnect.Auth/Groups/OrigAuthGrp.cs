using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;

namespace Paysafe.RapidConnect.Auth
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    public partial class OrigAuthGrp
    {
        public OrigAuthGrp()
        {
 
        }

        public OrigAuthGrp(IUMFMerchant Merchant, IUMFTransaction Transaction)
        {
            switch (Transaction.TransTypeID)
            {
                case TransactionType.Void:
                    this.origAuthIDField = Transaction.AuthCode;
                    this.origLocalDateTimeField = Transaction.OriginalLocalDate.ToString("yyyyMMddHHmmss");

                    // Display the GMT time.
                    DateTimeOffset local_offset = new DateTimeOffset(Transaction.OriginalLocalDate); 
                    DateTimeOffset utc_offset = local_offset.ToUniversalTime();

                    this.origTranDateTimeField = utc_offset.DateTime.ToString("yyyyMMddHHmmss");                  
                    this.origRespCodeField = Transaction.RespCode;
                    this.origSTANField = Transaction.OrigSTAN;
                    break;
            }
        }

        private string origAuthIDField;

        private string origResponseDateField;

        private string origLocalDateTimeField;

        private string origTranDateTimeField;

        private string origSTANField;

        private string origRespCodeField;

        private string origAthNtwkIDField;

        private string origDebitTraceNumField;

        /// <remarks/>
        public string OrigAuthID
        {
            get
            {
                return this.origAuthIDField;
            }
            set
            {
                this.origAuthIDField = value;
            }
        }

        /// <remarks/>
        public string OrigResponseDate
        {
            get
            {
                return this.origResponseDateField;
            }
            set
            {
                this.origResponseDateField = value;
            }
        }

        /// <remarks/>
        public string OrigLocalDateTime
        {
            get
            {
                return this.origLocalDateTimeField;
            }
            set
            {
                this.origLocalDateTimeField = value;
            }
        }

        /// <remarks/>
        public string OrigTranDateTime
        {
            get
            {
                return this.origTranDateTimeField;
            }
            set
            {
                this.origTranDateTimeField = value;
            }
        }

        /// <remarks/>
        public string OrigSTAN
        {
            get
            {
                return this.origSTANField;
            }
            set
            {
                this.origSTANField = value;
            }
        }

        /// <remarks/>
        public string OrigRespCode
        {
            get
            {
                return this.origRespCodeField;
            }
            set
            {
                this.origRespCodeField = value;
            }
        }

        /// <remarks/>
        public string OrigAthNtwkID
        {
            get
            {
                return this.origAthNtwkIDField;
            }
            set
            {
                this.origAthNtwkIDField = value;
            }
        }

        /// <remarks/>
        public string OrigDebitTraceNum
        {
            get
            {
                return this.origDebitTraceNumField;
            }
            set
            {
                this.origDebitTraceNumField = value;
            }
        }
    }
}
