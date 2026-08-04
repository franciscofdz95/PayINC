using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Logging;

namespace Tsys.Sierra1081.Merchants
{
    public class TASMerchant : ITASMerchant
    {
        private ILogging _Log = new TASLogging();
        private string _AcquirerBin;
        private string _AgentBank;
        private string _AgentChain;
        private string _MerchantNumber;
        private string _StoreNumber;
        private string _TerminalNumber;
        private string _TID;
        private string _BusinessDBAName;
        private string _BusinessDBAPhone;
        private string _BusinessCity;
        private string _BusinessState;
        private string _BusinessZip;
        private string _CountryCode;
        private string _SicCode;
        private MerchantClassification _Classification;
        private string _MerchantLocationNumber;
        private string _MerchantKey;
        private int _ZID;
        private string _MerchantName;
        private string _BusinessPostalCode;
        private string _CustomerServicePhone;
        
        public TASMerchant()
        {

        }

        public TASMerchant(ILogging log)
        {
            this._Log = log;
        }

        public string AcquirerBin
        {
            get
            {
                return this._AcquirerBin;
            }
            set
            {
                this._AcquirerBin = value;
            }
        }

        public string AgentBank
        {
            get
            {
                return this._AgentBank;
            }
            set
            {
                this._AgentBank = value;
            }
        }

        public string AgentChain
        {
            get
            {
                return this._AgentChain;
            }
            set
            {
                this._AgentChain = value;
            }
        }

        public string MerchantNumber
        {
            get
            {
                return this._MerchantNumber;
            }
            set
            {
                this._MerchantNumber = value;
            }
        }

        public string StoreNumber
        {
            get
            {
                return this._StoreNumber;
            }
            set
            {
                this._StoreNumber = value;
            }
        }

        public string TerminalNumber
        {
            get
            {
                return this._TerminalNumber;
            }
            set
            {
                this._TerminalNumber = value;
            }
        }

        public string TID
        {
            get
            {
                return this._TID;
            }
            set
            {
                this._TID = value;
            }
        }

        public string BusinessDBAName
        {
            get
            {
                return this._BusinessDBAName;
            }
            set
            {
                this._BusinessDBAName = value;
            }
        }

        public string BusinessDBAPhone
        {
            get
            {
                return this._BusinessDBAPhone;
            }
            set
            {
                this._BusinessDBAPhone = value;
            }
        }

        public string BusinessCity
        {
            get
            {
                return this._BusinessCity;
            }
            set
            {
                this._BusinessCity = value;
            }
        }

        public string BusinessState
        {
            get
            {
                return this._BusinessState;
            }
            set
            {
                this._BusinessState = value;
            }
        }

        public string BusinessZip
        {
            get
            {
                return this._BusinessZip;
            }
            set
            {
                this._BusinessZip = value;
            }
        }

        public string CountryCode
        {
            get
            {
                return this._CountryCode;
            }
            set
            {
                this._CountryCode = value;
            }
        }

        public string SicCode
        {
            get
            {
                return this._SicCode;
            }
            set
            {
                this._SicCode = value;
            }
        }
        public string CustomerServicePhone   
        {
            get
            {
                return this._CustomerServicePhone;
            }
            set
            {
                this._CustomerServicePhone = value;
            }
        }

        public MerchantClassification Classification
        {
            get
            {
                return this._Classification;
            }
            set
            {
                this._Classification = value;
            }
        }

        public string MerchantLocationNumber
        {
            get
            {
                return this._MerchantLocationNumber;
            }
            set
            {
                this._MerchantLocationNumber = value;
            }
        }
                
        public string MerchantKey
        {
            get
            {
                return this._MerchantKey;
            }
            set
            {
                this._MerchantKey = value;
            }
        }

        public int ZID
        {
            get { return _ZID; }
            set { _ZID = value; }
        }

        public string MerchantName
        {
            get { return _MerchantName; }
            set { _MerchantName = value; }
        }

        public string BusinessPostalCode
        {
            get { return _BusinessPostalCode; }
            set { _BusinessPostalCode = value; }
        }
    }
}
