using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Meritus.Owners
{
    public class Owner : IOwner
    {

        protected int _OwnerID;
        protected string _LastName;
        protected string _FirstName;
        protected string _MiddleName;
        protected OwnerTitle _Title = OwnerTitle.Unknown;
        protected decimal _PercentOwnership;
        protected string _HomePhone;
        protected DateTime _DOB;
        protected string _SSN;
        protected string _Address;
        protected string _Address2;
        protected string _City;
        protected string _State;
        protected string _Zip;
        protected int _Position;
        protected string _CreditScore;
        protected string _UserCreated;
        protected string _UserUpdated;
        protected DateTime _DateCreated;
        protected DateTime _DateUpdated;
        protected string _TradeStatus;
        protected int _NoofTrades;
        protected string _OldestTrade;
        protected int _SignatureID;
        protected byte[] _Signature;
        protected string _MerchantAppsUID;
        protected string _NameAddressSSNSummary = string.Empty;
        protected string _NameAddressPhoneSummary = string.Empty;
        protected string _MATCH = string.Empty;
        protected DateTime _CreditDate;
        protected string _Inquiry = string.Empty;
        protected string _DriversLicense = string.Empty;
        protected string _DriversLicenseState = string.Empty;
        protected DateTime _DriversLicenseExp;
        protected string _TTradeStatus;
        protected int _TNoofTrades;
        protected string _TOldestTrade;
        protected string _TCreditScore;
        protected DateTime _TCreditDate;


        /// <summary>
        /// Unique ID for the Merchant
        /// </summary>

        public string MerchantAppsUID
        {
            get { return _MerchantAppsUID; }
            set { _MerchantAppsUID = value; }
        }
                


        #region IOwner Members

        /// <summary>
        /// Last name of the application Owner
        /// </summary>
        public string LastName
        {
            get { return _LastName; }
            set { _LastName = value; }
        }


        /// <summary>
        /// first name of the application Owner
        /// </summary>
        public string FirstName
        {
            get { return _FirstName; }
            set { _FirstName = value; }
        }


        /// <summary>
        /// middle name of the application Owner
        /// </summary>
        public string MiddleName
        {
            get { return _MiddleName; }
            set { _MiddleName = value; }
        }


        /// <summary>
        /// SSN of the application Owner
        /// </summary>
        public string SSN
        {
            get { return _SSN; }
            set { _SSN = value; }
        }


        /// <summary>
        /// Date of Birth of the application Owner
        /// </summary>
        public DateTime DOB
        {
            get { return _DOB; }
            set { _DOB = value; }
        }


        /// <summary>
        /// Title of the application Owner
        /// </summary>
        public OwnerTitle Title
        {
            get { return _Title; }
            set { _Title = value; }
        }


        /// <summary>
        /// % of Business owned by the application Owner
        /// </summary>
        public decimal PercentOwnership
        {
            get { return _PercentOwnership; }
            set { _PercentOwnership = value; }
        }


        /// <summary>
        /// street address of the application Owner
        /// </summary>
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }


        /// <summary>
        /// Additional address of the application Owner
        /// </summary>
        public string Address2
        {
            get { return _Address2; }
            set { _Address2 = value; }
        }


        /// <summary>
        /// city of the application Owner
        /// </summary>
        public string City
        {
            get { return _City; }
            set { _City = value; }
        }


        /// <summary>
        /// state of the application Owner
        /// </summary>
        public string State
        {
            get { return _State; }
            set { _State = value; }
        }


        /// <summary>
        /// Zipcode of the application Owner
        /// </summary>
        public string Zip
        {
            get { return _Zip; }
            set { _Zip = value; }
        }


        /// <summary>
        /// home phone # of the application Owner
        /// </summary>
        public string HomePhone
        {
            get { return _HomePhone; }
            set { _HomePhone = value; }
        }


        /// <summary>
        /// this field helps to the owners of an application in which they were entered into system 
        /// </summary>
        public int Position
        {
            get { return _Position; }
            set { _Position = value; }
        }


        /// <summary>
        /// user who added the application Owner
        /// </summary>
        public string UserCreated
        {
            get { return _UserCreated; }
            set { _UserCreated = value; }
        }


        /// <summary>
        /// date when the application Owner was created
        /// </summary>
        public DateTime DateCreated
        {
            get { return _DateCreated; }
            set { _DateCreated = value; }
        }


        /// <summary>
        /// user who last updated the application Owner
        /// </summary>
        public string UserUpdated
        {
            get { return _UserUpdated; }
            set { _UserUpdated = value; }
        }
                
        public DateTime DateUpdated
        {
            get { return _DateUpdated; }
            set { _DateUpdated = value; }
        }

        public int OwnerID
        {
            get { return _OwnerID; }
            set { _OwnerID = value; }
        }

        public string TradeStatus
        {
            get { return _TradeStatus; }
            set { _TradeStatus = value; }
        }

        public int NoofTrades
        {
            get { return _NoofTrades; }
            set { _NoofTrades = value; }
        }

        public string OldestTrade
        {
            get { return _OldestTrade; }
            set { _OldestTrade = value; }
        }         

        public string MATCH
        {
            get
            {
                return _MATCH;
            }
            set
            {
                this._MATCH = value;
            }
        }

        public DateTime CreditDate
        {
            get
            {
                return _CreditDate;
            }
            set
            {
                _CreditDate = value;
            }
        }

        public string CreditScore
        {
            get
            {
                return _CreditScore;
            }
            set
            {
                _CreditScore = value;
            }
        }
        
        public string Inquiry
        {
            get
            {
                return _Inquiry;
            }
            set
            {
                _Inquiry = value;
            }
        }

        public string DriversLicense
        {
            get
            {
                return _DriversLicense;
            }
            set
            {
                _DriversLicense = value;
            }
        }

        public string DriversLicenseState
        {
            get
            {
                return _DriversLicenseState;
            }
            set
            {
                _DriversLicenseState = value;
            }
        }

        public DateTime DriversLicenseExp
        {
            get
            {
                return _DriversLicenseExp;
            }
            set
            {
                _CreditDate = value;
            }
        }

        public string NameAddressSSNSummary
        {
            get
            {
                return _NameAddressSSNSummary;
            }
            set
            {
                _NameAddressSSNSummary = value;
            }
        }

        public string NameAddressPhoneSummary
        {
            get
            {
                return _NameAddressPhoneSummary;
            }
            set
            {
                _NameAddressPhoneSummary = value;
            }
        }

        public DateTime TCreditDate
        {
            get
            {
                return _TCreditDate;
            }
            set
            {
                _CreditDate = value;
            }
        }

        public string TCreditScore
        {
            get
            {
                return _TCreditScore;
            }
            set
            {
                _TCreditScore = value;
            }
        }

        public string TTradeStatus
        {
            get
            {
                return _TTradeStatus;
            }
            set
            {
                _TTradeStatus = value;
            }
        }

        public int TNoofTrades
        {
            get
            {
                return _NoofTrades;
            }
            set
            {
                _NoofTrades = value;
            }
        }

        public string TOldestTrade
        {
            get
            {
                return _TOldestTrade;
            }
            set
            {
                _TOldestTrade = value;
            }
        }


        public void Validate()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
