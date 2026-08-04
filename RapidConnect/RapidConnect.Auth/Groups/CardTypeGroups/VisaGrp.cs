using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;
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
    public partial class VisaGrp
    {
        public VisaGrp()
        {
 
        }

        public VisaGrp(IUMFMerchant Merchant, IUMFTransaction Trans)
        {
            this.aCIFieldSpecified = true;
            this.mrktSpecificDataIndFieldSpecified = true;

            if (Trans.IsRecurring || Trans.IsInstallment || Trans.PaymentType == PymtTypeType.PLDebit)
            {
                this.mrktSpecificDataIndField = MrktSpecificDataIndType.BillPayment;
            }
            else
            {
            this.mrktSpecificDataIndField = MrktSpecificDataIndType.EcomAgg;
            }
            
            switch (Trans.TransTypeID)
            {
                case TransactionType.Void:
                    this.transIDField = Trans.CardTransID;
                    SetACIType(Trans.ACIType);
                    break;
                default:
                    this.visaAUARField = new string[] { "000000000000" };
                    this.aCIField = ACIType.Y;
                    break;
            }

        }

        private void SetACIType(string ACI)
        {
            switch(ACI.ToUpper())
            {
                case "Y":
                    this.aCIField = ACIType.Y;
                    break;
                case "P":
                    this.aCIField = ACIType.P;
                    break;
                case "I":
                    this.aCIField = ACIType.I;
                    break;
                case "R":
                    this.aCIField = ACIType.R;
                    break;
                case "A":
                    this.aCIField = ACIType.A;
                    break;
                case "B":
                    this.aCIField = ACIType.B;
                    break;
                case "C":
                    this.aCIField = ACIType.C;
                    break;
                case "E":
                    this.aCIField = ACIType.E;
                    break;
                case "F":
                    this.aCIField = ACIType.F;
                    break;
                case "J":
                    this.aCIField = ACIType.J;
                    break;
                case "K":
                    this.aCIField = ACIType.K;
                    break;
                case "N":
                    this.aCIField = ACIType.N;
                    break;
                case "S":
                    this.aCIField = ACIType.S;
                    break;
                case "T":
                    this.aCIField = ACIType.T;
                    break;
                case "U":
                    this.aCIField = ACIType.U;
                    break;
                case "V":
                    this.aCIField = ACIType.V;
                    break;
                case "W":
                    this.aCIField = ACIType.W;
                    break;
            }
        }

        private ACIType aCIField;

        private bool aCIFieldSpecified;

        private MrktSpecificDataIndType mrktSpecificDataIndField;

        private bool mrktSpecificDataIndFieldSpecified;

        private ExistingDebtIndType existingDebtIndField;

        private bool existingDebtIndFieldSpecified;

        private string cardLevelResultField;

        private string sourceReasonCodeField;

        private string transIDField;

        private string[] visaBIDField;

        private string[] visaAUARField;

        private TaxAmtCapabltType taxAmtCapabltField;

        private bool taxAmtCapabltFieldSpecified;

        private string spendQIndField;

        private CheckoutIndType checkoutIndField;

        private bool checkoutIndFieldSpecified;

        private QCIType qCIField;

        private bool qCIFieldSpecified;

        private VisaAuthIndType visaAuthIndField;

        private bool visaAuthIndFieldSpecified;

        private StoredCredIndType storedCredIndField;

        private bool storedCredIndFieldSpecified;

        private CofSchedIndType cofSchedIndField;

        private bool cofSchedIndFieldSpecified;

        /// <remarks/>
        public ACIType ACI
        {
            get
            {
                return this.aCIField;
            }
            set
            {
                this.aCIField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool ACISpecified
        {
            get
            {
                return this.aCIFieldSpecified;
            }
            set
            {
                this.aCIFieldSpecified = value;
            }
        }

        /// <remarks/>
        public MrktSpecificDataIndType MrktSpecificDataInd
        {
            get
            {
                return this.mrktSpecificDataIndField;
            }
            set
            {
                this.mrktSpecificDataIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool MrktSpecificDataIndSpecified
        {
            get
            {
                return this.mrktSpecificDataIndFieldSpecified;
            }
            set
            {
                this.mrktSpecificDataIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public ExistingDebtIndType ExistingDebtInd
        {
            get
            {
                return this.existingDebtIndField;
            }
            set
            {
                this.existingDebtIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool ExistingDebtIndSpecified
        {
            get
            {
                return this.existingDebtIndFieldSpecified;
            }
            set
            {
                this.existingDebtIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string CardLevelResult
        {
            get
            {
                return this.cardLevelResultField;
            }
            set
            {
                this.cardLevelResultField = value;
            }
        }

        /// <remarks/>
        public string SourceReasonCode
        {
            get
            {
                return this.sourceReasonCodeField;
            }
            set
            {
                this.sourceReasonCodeField = value;
            }
        }

        /// <remarks/>
        public string TransID
        {
            get
            {
                return this.transIDField;
            }
            set
            {
                this.transIDField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("VisaBID")]
        public string[] VisaBID
        {
            get
            {
                return this.visaBIDField;
            }
            set
            {
                this.visaBIDField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("VisaAUAR")]
        public string[] VisaAUAR
        {
            get
            {
                return this.visaAUARField;
            }
            set
            {
                this.visaAUARField = value;
            }
        }

        /// <remarks/>
        public TaxAmtCapabltType TaxAmtCapablt
        {
            get
            {
                return this.taxAmtCapabltField;
            }
            set
            {
                this.taxAmtCapabltField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool TaxAmtCapabltSpecified
        {
            get
            {
                return this.taxAmtCapabltFieldSpecified;
            }
            set
            {
                this.taxAmtCapabltFieldSpecified = value;
            }
        }

        /// <remarks/>
        public string SpendQInd
        {
            get
            {
                return this.spendQIndField;
            }
            set
            {
                this.spendQIndField = value;
            }
        }

        /// <remarks/>
        public CheckoutIndType CheckoutInd
        {
            get
            {
                return this.checkoutIndField;
            }
            set
            {
                this.checkoutIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CheckoutIndSpecified
        {
            get
            {
                return this.checkoutIndFieldSpecified;
            }
            set
            {
                this.checkoutIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public QCIType QCI
        {
            get
            {
                return this.qCIField;
            }
            set
            {
                this.qCIField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool QCISpecified
        {
            get
            {
                return this.qCIFieldSpecified;
            }
            set
            {
                this.qCIFieldSpecified = value;
            }
        }

        /// <remarks/>
        public VisaAuthIndType VisaAuthInd
        {
            get
            {
                return this.visaAuthIndField;
            }
            set
            {
                this.visaAuthIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool VisaAuthIndSpecified
        {
            get
            {
                return this.visaAuthIndFieldSpecified;
            }
            set
            {
                this.visaAuthIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public StoredCredIndType StoredCredInd
        {
            get
            {
                return this.storedCredIndField;
            }
            set
            {
                this.storedCredIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool StoredCredIndSpecified
        {
            get
            {
                return this.storedCredIndFieldSpecified;
            }
            set
            {
                this.storedCredIndFieldSpecified = value;
            }
        }

        /// <remarks/>
        public CofSchedIndType CofSchedInd
        {
            get
            {
                return this.cofSchedIndField;
            }
            set
            {
                this.cofSchedIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool CofSchedIndSpecified
        {
            get
            {
                return this.cofSchedIndFieldSpecified;
            }
            set
            {
                this.cofSchedIndFieldSpecified = value;
            }
        }
    }
}
