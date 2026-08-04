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
    public partial class SAGrp
    {

        private string sATranSeqField;

        private string sACondCodeField;

        private string sAEntryModeField;

        private string sASysTraceField;

        private string sARRNField;

        private SAACIType sAACIField;

        private bool sAACIFieldSpecified;

        private SAMrktSpecificDataIndType sAMrktSpecificDataIndField;

        private bool sAMrktSpecificDataIndFieldSpecified;

        /// <remarks/>
        public string SATranSeq
        {
            get
            {
                return this.sATranSeqField;
            }
            set
            {
                this.sATranSeqField = value;
            }
        }

        /// <remarks/>
        public string SACondCode
        {
            get
            {
                return this.sACondCodeField;
            }
            set
            {
                this.sACondCodeField = value;
            }
        }

        /// <remarks/>
        public string SAEntryMode
        {
            get
            {
                return this.sAEntryModeField;
            }
            set
            {
                this.sAEntryModeField = value;
            }
        }

        /// <remarks/>
        public string SASysTrace
        {
            get
            {
                return this.sASysTraceField;
            }
            set
            {
                this.sASysTraceField = value;
            }
        }

        /// <remarks/>
        public string SARRN
        {
            get
            {
                return this.sARRNField;
            }
            set
            {
                this.sARRNField = value;
            }
        }

        /// <remarks/>
        public SAACIType SAACI
        {
            get
            {
                return this.sAACIField;
            }
            set
            {
                this.sAACIField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool SAACISpecified
        {
            get
            {
                return this.sAACIFieldSpecified;
            }
            set
            {
                this.sAACIFieldSpecified = value;
            }
        }

        /// <remarks/>
        public SAMrktSpecificDataIndType SAMrktSpecificDataInd
        {
            get
            {
                return this.sAMrktSpecificDataIndField;
            }
            set
            {
                this.sAMrktSpecificDataIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool SAMrktSpecificDataIndSpecified
        {
            get
            {
                return this.sAMrktSpecificDataIndFieldSpecified;
            }
            set
            {
                this.sAMrktSpecificDataIndFieldSpecified = value;
            }
        }
    }
}
