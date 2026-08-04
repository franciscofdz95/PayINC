using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    public partial class RespGrp
    {

        private string respCodeField;

        private string authIDField;

        private string responseDateField;

        private string addtlRespDataField;

        private string sttlmDateField;

        private string athNtwkIDField;

        private string athNtwkNmField;

        private string rtIndField;

        private string sigIndField;

        private string errorDataField;

        private string debitTraceNumField;

        private string athNtwkTrcIDField;

        private string settlementTxnTypeField;

        /// <remarks/>
        public string RespCode
        {
            get
            {
                return this.respCodeField;
            }
            set
            {
                this.respCodeField = value;
            }
        }

        /// <remarks/>
        public string AuthID
        {
            get
            {
                return this.authIDField;
            }
            set
            {
                this.authIDField = value;
            }
        }

        /// <remarks/>
        public string ResponseDate
        {
            get
            {
                return this.responseDateField;
            }
            set
            {
                this.responseDateField = value;
            }
        }

        /// <remarks/>
        public string AddtlRespData
        {
            get
            {
                return this.addtlRespDataField;
            }
            set
            {
                this.addtlRespDataField = value;
            }
        }

        /// <remarks/>
        public string SttlmDate
        {
            get
            {
                return this.sttlmDateField;
            }
            set
            {
                this.sttlmDateField = value;
            }
        }

        /// <remarks/>
        public string AthNtwkID
        {
            get
            {
                return this.athNtwkIDField;
            }
            set
            {
                this.athNtwkIDField = value;
            }
        }

        /// <remarks/>
        public string AthNtwkNm
        {
            get
            {
                return this.athNtwkNmField;
            }
            set
            {
                this.athNtwkNmField = value;
            }
        }

        /// <remarks/>
        public string RtInd
        {
            get
            {
                return this.rtIndField;
            }
            set
            {
                this.rtIndField = value;
            }
        }

        /// <remarks/>
        public string SigInd
        {
            get
            {
                return this.sigIndField;
            }
            set
            {
                this.sigIndField = value;
            }
        }

        /// <remarks/>
        public string ErrorData
        {
            get
            {
                return this.errorDataField;
            }
            set
            {
                this.errorDataField = value;
            }
        }

        /// <remarks/>
        public string DebitTraceNum
        {
            get
            {
                return this.debitTraceNumField;
            }
            set
            {
                this.debitTraceNumField = value;
            }
        }

        /// <remarks/>
        public string AthNtwkTrcID
        {
            get
            {
                return this.athNtwkTrcIDField;
            }
            set
            {
                this.athNtwkTrcIDField = value;
            }
        }

        /// <remarks/>
        public string SettlementTxnType
        {
            get
            {
                return this.settlementTxnTypeField;
            }
            set
            {
                this.settlementTxnTypeField = value;
            }
        }
    }
    
}
