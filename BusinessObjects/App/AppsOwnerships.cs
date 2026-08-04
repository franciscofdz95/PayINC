using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
	public class AppsOwnerships
	{
		private string uid;
		public string UID
		{
			get { return uid; }
			set { uid = value; }
		}
		private string appsuid;
		public string AppsUID
		{
			get { return appsuid; }
			set { appsuid = value; }
		}
		private bool? changeofownership;
		public bool? ChangeOfOwnership
		{
			get { return changeofownership; }
			set { changeofownership = value; }
		}
		private string fullname;
		public string FullName
		{
			get { return fullname; }
			set { fullname = value; }
		}
		private string lastname;
		public string LastName
		{
			get { return lastname; }
			set { lastname = value; }
		}
		private string firstname;
		public string FirstName
		{
			get { return firstname; }
			set { firstname = value; }
		}
		private string middlename;
		public string MiddleName
		{
			get { return middlename; }
			set { middlename = value; }
		}
		private string ssn;
		public string SSN
		{
			get { return ssn; }
			set { ssn = value; }
		}
		private DateTime? dob;
		public DateTime? DOB
		{
			get { return dob; }
			set { dob = value; }
		}
		private string title;
		public string Title
		{
			get { return title; }
			set { title = value; }
		}
		private decimal? percentownership;
		public decimal? PercentOwnership
		{
			get { return percentownership; }
			set { percentownership = value; }
		}
		private string driverslicense;
		public string DriversLicense
		{
			get { return driverslicense; }
			set { driverslicense = value; }
		}
		private string driverslicensestate;
		public string DriversLicenseState
		{
			get { return driverslicensestate; }
			set { driverslicensestate = value; }
		}
		private string driverslicenseexp;
		public string DriversLicenseExp
		{
			get { return driverslicenseexp; }
			set { driverslicenseexp = value; }
		}
		private bool? ownproperty;
		public bool? OwnProperty
		{
			get { return ownproperty; }
			set { ownproperty = value; }
		}
		private bool? rentproperty;
		public bool? RentProperty
		{
			get { return rentproperty; }
			set { rentproperty = value; }
		}
		private byte? howlongyrs;
		public byte? HowLongYrs
		{
			get { return howlongyrs; }
			set { howlongyrs = value; }
		}
		private byte? howlongmths;
		public byte? HowLongMths
		{
			get { return howlongmths; }
			set { howlongmths = value; }
		}
		private string address1;
		public string Address1
		{
			get { return address1; }
			set { address1 = value; }
		}
		private string address2;
		public string Address2
		{
			get { return address2; }
			set { address2 = value; }
		}
		private string city;
		public string City
		{
			get { return city; }
			set { city = value; }
		}
		private string county;
		public string County
		{
			get { return county; }
			set { county = value; }
		}
		private string state;
		public string State
		{
			get { return state; }
			set { state = value; }
		}
		private string zip;
		public string Zip
		{
			get { return zip; }
			set { zip = value; }
		}
		private string homephone;
		public string HomePhone
		{
			get { return homephone; }
			set { homephone = value; }
		}
		private string busphone;
		public string BusPhone
		{
			get { return busphone; }
			set { busphone = value; }
		}
		private string busphoneext;
		public string BusPhoneExt
		{
			get { return busphoneext; }
			set { busphoneext = value; }
		}
		private string cellphone;
		public string CellPhone
		{
			get { return cellphone; }
			set { cellphone = value; }
		}
		private string fax;
		public string Fax
		{
			get { return fax; }
			set { fax = value; }
		}
		private string email;
		public string Email
		{
			get { return email; }
			set { email = value; }
		}
		private int? position;
		public int? Position
		{
			get { return position; }
			set { position = value; }
		}
		private string nameaddressssnsummary;
		public string NameAddressSSNSummary
		{
			get { return nameaddressssnsummary; }
			set { nameaddressssnsummary = value; }
		}
		private string nameaddressphonesummary;
		public string NameAddressPhoneSummary
		{
			get { return nameaddressphonesummary; }
			set { nameaddressphonesummary = value; }
		}
		private string match;
		public string MATCH
		{
			get { return match; }
			set { match = value; }
		}
		private string creditscore;
		public string CreditScore
		{
			get { return creditscore; }
			set { creditscore = value; }
		}
		private string usercreated;
		public string UserCreated
		{
			get { return usercreated; }
			set { usercreated = value; }
		}
		private DateTime? datecreated;
		public DateTime? DateCreated
		{
			get { return datecreated; }
			set { datecreated = value; }
		}
		private string userupdated;
		public string UserUpdated
		{
			get { return userupdated; }
			set { userupdated = value; }
		}
		private DateTime? dateupdated;
		public DateTime? DateUpdated
		{
			get { return dateupdated; }
			set { dateupdated = value; }
		}
		private int? ownerid;
		public int? OwnerID
		{
			get { return ownerid; }
			set { ownerid = value; }
		}
		private string tradestatus;
		public string TradeStatus
		{
			get { return tradestatus; }
			set { tradestatus = value; }
		}
		private int? nooftrades;
		public int? NoofTrades
		{
			get { return nooftrades; }
			set { nooftrades = value; }
		}
		private string oldesttrade;
		public string OldestTrade
		{
			get { return oldesttrade; }
			set { oldesttrade = value; }
		}
        private string govtid;
        public string GovtID
        {
            get { return govtid; }
            set { govtid = value; }
        }

        private int signatureid;
        [ParameterIgnore()]
        public int SignatureID
        {
            get { return signatureid; }
            set { signatureid = value; }
        }

        private byte[] signature;
        [ParameterIgnore()]
        public byte[] Signature
        {
            get { return signature; }
            set { signature = value; }
        }

        public bool AgreeTerms { get; set; }

        public bool AgreeFCRATerms { get; set; }

		public bool OptForNotifications { get; set; }

        public string TaxID { get; set; }

        public int OwnerCategoryID { get; set; }

        //For pxp-5281 - Added by chandra
        public bool Equity { get; set; }

        public bool Controller { get; set; }
	}
}