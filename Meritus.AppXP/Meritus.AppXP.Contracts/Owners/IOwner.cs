using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Owner
{
    /// <summary>
    /// interface for Owner. all common Owner properties should be added here
    /// </summary>
    public interface IOwner
    {


        int ApplicationID
        {
            get;
        }

        string FullName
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

        string Title
        {
            get;
            set;
        }

        decimal PercentOwnership
        {
            get;
            set;
        }

        string Address1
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

        //string MATCH
        //{
        //    get;
        //    set;
        //}

        //string CreditScore
        //{
        //    get;
        //    set;
        //}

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

        int OwnerID
        {
            get;
            set;
        }

        //string TradeStatus
        //{
        //    get;
        //    set;
        //}

        //int NoofTrades
        //{
        //    get;
        //    set;
        //}

        //string OldestTrade
        //{
        //    get;
        //    set;
        //}

        int SignatureID
        {
            get;
            set;
        }

        byte[] Signature
        {
            get;
            set;
        }

    }
}
