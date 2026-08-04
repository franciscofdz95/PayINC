using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.AppXP.Owner;

namespace Meritus.AppXP.Owners
{
    public class Owner : IOwner
    {

        protected int _ApplicationID;
        protected string _FullName;
        protected string _LastName;
        protected string _FirstName;
        protected string _MiddleName;
        protected string _Title;
        protected decimal _PercentOwnership;
        protected string _HomePhone;
        protected DateTime _DOB;
        protected string _SSN;
        protected string _Address1;
        protected string _Address2;
        protected string _City;
        protected string _State;
        protected string _Zip;
        protected int _Position;
        //protected string _CreditScore;
        protected string _UserCreated;
        protected string _UserUpdated;
        protected DateTime _DateCreated;
        protected DateTime _DateUpdated;
        protected int _OwnerID;
        //protected string _TradeStatus;
        //protected int _NoofTrades;
        //protected string _OldestTrade;
        protected int _SignatureID;
        protected byte[] _Signature;

        /// <summary>
        /// Unique ID for the application
        /// </summary>
        public int ApplicationID
        {
            get { return _ApplicationID; }
        }
        
        /// <summary>
        /// full name of the application Owner
        /// </summary>
        public string FullName
        {
            get { return _FullName; }
            set { _FullName = value; }
        }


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
        public string Title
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
        public string Address1
        {
            get { return _Address1; }
            set { _Address1 = value; }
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

        //public string TradeStatus
        //{
        //    get { return _TradeStatus; }
        //    set { _TradeStatus = value; }
        //}

        //public int NoofTrades
        //{
        //    get { return _NoofTrades; }
        //    set { _NoofTrades = value; }
        //}

        //public string OldestTrade
        //{
        //    get { return _OldestTrade; }
        //    set { _OldestTrade = value; }
        //}

        public int SignatureID
        {
            get { return _SignatureID; }
            set { _SignatureID = value; }
        }

        public byte[] Signature
        {
            get { return _Signature; }
            set { _Signature = value; }
        }

    }
}
