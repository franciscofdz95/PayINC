using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.Owners
{
    /// <summary>
    /// enum for owner titles to be used to identify owner
    /// </summary>
    public enum OwnerTitle
    {
        Unknown = 0,
        Owner = 1,
        President = 2,
        VicePresident = 3,
        Treasurer = 8,
        Partner = 9,
        Member = 11,
        Secretary = 20
    }

    /// <summary>
    /// interface for Owner. all common Owner properties should be added here
    /// </summary>
    public interface IOwner
    {

        int OwnerID
        {
            get;
            set;
        }

        string LastName
        {
            get;
            set;
        }

        string FirstName
        {
            get;
            set;
        }

        string MiddleName
        {
            get;
            set;
        }

        string SSN
        {
            get;
            set;
        }

        DateTime DOB
        {
            get;
            set;
        }

        OwnerTitle Title
        {
            get;
            set;
        }

        decimal PercentOwnership
        {
            get;
            set;
        }

        string Address
        {
            get;
            set;
        }

        string Address2
        {
            get;
            set;
        }

        string City
        {
            get;
            set;
        }

        string State
        {
            get;
            set;
        }

        string Zip
        {
            get;
            set;
        }

        string HomePhone
        {
            get;
            set;
        }

        int Position
        {
            get;
            set;
        }

        string MATCH
        {
            get;
            set;
        }

        string UserCreated
        {
            get;
            set;
        }

        DateTime DateCreated
        {
            get;
            set;
        }

        string UserUpdated
        {
            get;
            set;
        }

        DateTime DateUpdated
        {
            get;
            set;
        }

        DateTime CreditDate
        {
            get;
            set;
        }
        string CreditScore
        {
            get;
            set;
        }

        string TradeStatus
        {
            get;
            set;
        }

        int NoofTrades
        {
            get;
            set;
        }

        string OldestTrade
        {
            get;
            set;
        }

        string Inquiry
        {
            get;
            set;
        }

        string DriversLicense
        {
            get;
            set;
        }

        string DriversLicenseState
        {
            get;
            set;
        }

        DateTime DriversLicenseExp
        {
            get;
            set;
        }

        string NameAddressSSNSummary
        {
            get;
            set;
        }

        string NameAddressPhoneSummary
        {
            get;
            set;
        }


        DateTime TCreditDate
        {
            get;
            set;
        }

        string TCreditScore
        {
            get;
            set;
        }

        string TTradeStatus
        {
            get;
            set;
        }

        int TNoofTrades
        {
            get;
            set;
        }

        string TOldestTrade
        {
            get;
            set;
        }

        void Validate();

    }
}
