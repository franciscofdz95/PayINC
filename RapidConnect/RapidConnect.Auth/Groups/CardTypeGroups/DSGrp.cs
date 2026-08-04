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
    public partial class DSGrp
    {
        public DSGrp()
        {
 
        }

        public DSGrp(IUMFMerchant Merchant, IUMFTransaction Trans)
        {          
            switch (Trans.TransTypeID)
            {
                case TransactionType.Void:
                    this.discNRIDField = Trans.DiscNRID;
                    this.discPOSDataField = Trans.POSData;
                    this.DiscProcCode = Trans.DiscProcCode;
                    this.DiscPOSEntry = Trans.DiscPOSEntry;
                    this.DiscRespCode = Trans.DiscRespCode;
                    this.DiscTransQualifier = Trans.DiscTransQualifier;
                break;
            }
        }

        private string discProcCodeField;

        private string discPOSEntryField;

        private string discRespCodeField;

        private string discPOSDataField;

        private string discTransQualifierField;

        private string discNRIDField;

        private MOTOIndType mOTOIndField;

        private bool mOTOIndFieldSpecified;

        private RegUserIndType regUserIndField;

        private bool regUserIndFieldSpecified;

        private string regUserDateField;

        private DiscAuthIndType discAuthIndField;

        private bool discAuthIndFieldSpecified;

        private PartShipIndType partShipIndField;

        private bool partShipIndFieldSpecified;

        /// <remarks/>
        public string DiscProcCode
        {
            get
            {
                return this.discProcCodeField;
            }
            set
            {
                this.discProcCodeField = value;
            }
        }

        /// <remarks/>
        public string DiscPOSEntry
        {
            get
            {
                return this.discPOSEntryField;
            }
            set
            {
                this.discPOSEntryField = value;
            }
        }

        /// <remarks/>
        public string DiscRespCode
        {
            get
            {
                return this.discRespCodeField;
            }
            set
            {
                this.discRespCodeField = value;
            }
        }

        /// <remarks/>
        public string DiscPOSData
        {
            get
            {
                return this.discPOSDataField;
            }
            set
            {
                this.discPOSDataField = value;
            }
        }

        /// <remarks/>
        public string DiscTransQualifier
        {
            get
            {
                return this.discTransQualifierField;
            }
            set
            {
                this.discTransQualifierField = value;
            }
        }

        /// <remarks/>
        public string DiscNRID
        {
            get
            {
                return this.discNRIDField;
            }
            set
            {
                this.discNRIDField = value;
            }
        }

        /// <remarks/>
        public MOTOIndType MOTOInd
        {
            get
            {
                return this.mOTOIndField;
            }
            set
            {
                this.mOTOIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool MOTOIndSpecified
        {
            get
            {
                return this.mOTOIndFieldSpecified;
            }
            set
            {
                this.mOTOIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public RegUserIndType RegUserInd
        {
            get
            {
                return this.regUserIndField;
            }
            set
            {
                this.regUserIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool RegUserIndSpecified
        {
            get
            {
                return this.regUserIndFieldSpecified;
            }
            set
            {
                this.regUserIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string RegUserDate
        {
            get
            {
                return this.regUserDateField;
            }
            set
            {
                this.regUserDateField = value;
            }
        }

        /// <remarks/>
        public DiscAuthIndType DiscAuthInd
        {
            get
            {
                return this.discAuthIndField;
            }
            set
            {
                this.discAuthIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool DiscAuthIndSpecified
        {
            get
            {
                return this.discAuthIndFieldSpecified;
            }
            set
            {
                this.discAuthIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public PartShipIndType PartShipInd
        {
            get
            {
                return this.partShipIndField;
            }
            set
            {
                this.partShipIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool PartShipIndSpecified
        {
            get
            {
                return this.partShipIndFieldSpecified;
            }
            set
            {
                this.partShipIndFieldSpecified = value;
            }
        }
    }
}
