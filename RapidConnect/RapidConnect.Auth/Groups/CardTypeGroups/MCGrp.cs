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
    public partial class MCGrp
    {
        public MCGrp()
        {
                
        }

        public MCGrp(IUMFMerchant Merchant, IUMFTransaction Trans)
        {
            switch(Trans.TransTypeID)
            {
                case TransactionType.Void:
                    this.banknetDataField = Trans.BankNetData;
                break;
            }

            if (Trans.IsRecurring || Trans.IsInstallment)
            {
                this.mCMSDIField = MCMSDIType.BillPayment;
            }
            else
            {
            this.mCMSDIField = MCMSDIType.EcomAgg;
            }           

            this.mCMSDIFieldSpecified = true;

            this.finAuthIndField = FinAuthIndType.Item1;
            this.finAuthIndFieldSpecified = true;
            //this.mCACIField = MCACIType.;
            //this.mCACIFieldSpecified = true;
        }

        private string banknetDataField;

        private MCMSDIType mCMSDIField;

        private bool mCMSDIFieldSpecified;

        private CCVErrorCodeType cCVErrorCodeField;

        private bool cCVErrorCodeFieldSpecified;

        private POSEntryModeChgType pOSEntryModeChgField;

        private bool pOSEntryModeChgFieldSpecified;

        private string tranEditErrCodeField;

        private string mCPOSDataField;

        private string devTypeIndField;

        private MCACIType mCACIField;

        private bool mCACIFieldSpecified;

        private string mCAddDataField;

        private FinAuthIndType finAuthIndField;

        private bool finAuthIndFieldSpecified;

        private TranIntgClassType tranIntgClassField;

        private bool tranIntgClassFieldSpecified;

        /// <remarks/>
        public string BanknetData
        {
            get
            {
                return this.banknetDataField;
            }
            set
            {
                this.banknetDataField = value;
            }
        }

        /// <remarks/>
        public MCMSDIType MCMSDI
        {
            get
            {
                return this.mCMSDIField;
            }
            set
            {
                this.mCMSDIField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool MCMSDISpecified
        {
            get
            {
                return this.mCMSDIFieldSpecified;
            }
            set
            {
                this.mCMSDIFieldSpecified = value;
            }
        }

        /// <remarks/>
        public CCVErrorCodeType CCVErrorCode
        {
            get
            {
                return this.cCVErrorCodeField;
            }
            set
            {
                this.cCVErrorCodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CCVErrorCodeSpecified
        {
            get
            {
                return this.cCVErrorCodeFieldSpecified;
            }
            set
            {
                this.cCVErrorCodeFieldSpecified = value;
            }
        }

        /// <remarks/>
        public POSEntryModeChgType POSEntryModeChg
        {
            get
            {
                return this.pOSEntryModeChgField;
            }
            set
            {
                this.pOSEntryModeChgField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool POSEntryModeChgSpecified
        {
            get
            {
                return this.pOSEntryModeChgFieldSpecified;
            }
            set
            {
                this.pOSEntryModeChgFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string TranEditErrCode
        {
            get
            {
                return this.tranEditErrCodeField;
            }
            set
            {
                this.tranEditErrCodeField = value;
            }
        }

        /// <remarks/>
        public string MCPOSData
        {
            get
            {
                return this.mCPOSDataField;
            }
            set
            {
                this.mCPOSDataField = value;
            }
        }

        /// <remarks/>
        public string DevTypeInd
        {
            get
            {
                return this.devTypeIndField;
            }
            set
            {
                this.devTypeIndField = value;
            }
        }

        /// <remarks/>
        public MCACIType MCACI
        {
            get
            {
                return this.mCACIField;
            }
            set
            {
                this.mCACIField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool MCACISpecified
        {
            get
            {
                return this.mCACIFieldSpecified;
            }
            set
            {
                this.mCACIFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string MCAddData
        {
            get
            {
                return this.mCAddDataField;
            }
            set
            {
                this.mCAddDataField = value;
            }
        }

        /// <remarks/>
        public FinAuthIndType FinAuthInd
        {
            get
            {
                return this.finAuthIndField;
            }
            set
            {
                this.finAuthIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool FinAuthIndSpecified
        {
            get
            {
                return this.finAuthIndFieldSpecified;
            }
            set
            {
                this.finAuthIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public TranIntgClassType TranIntgClass
        {
            get
            {
                return this.tranIntgClassField;
            }
            set
            {
                this.tranIntgClassField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool TranIntgClassSpecified
        {
            get
            {
                return this.tranIntgClassFieldSpecified;
            }
            set
            {
                this.tranIntgClassFieldSpecified = value;
            }
        }
    }
}
