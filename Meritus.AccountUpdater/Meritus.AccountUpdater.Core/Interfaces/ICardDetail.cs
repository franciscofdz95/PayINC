using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AccountUpdater.Records
{
    public enum CardType
    {
        Unknown = 0,
        Visa = 1,
        MasterCard = 2,
        Discover = 3,
    }

    /// <summary>
    /// these are responses from FDR's response file
    /// </summary>
    public enum eResponseStatus
    {
        NotInitialized = 0,

        /// <summary>
        /// EXPIRY	Expired Card
        /// </summary>
        EXPIRY = 1,

        /// <summary>
        /// UPDATE	Update data provided
        /// </summary>
        UPDATE = 2,

        /// <summary>
        /// CONTAC	Account Closed or Contact Card Holder
        /// </summary>
        CONTAC = 3,

        /// <summary>
        /// **04NS	Invalid account number length
        /// </summary>
        AA04NS = 4,

        /// <summary>
        /// **05NS	Bad card type code
        /// </summary>
        AA05NS = 5,

        /// <summary>
        /// **06NS	Bad check digit value
        /// </summary>
        AA06NS = 6,

        /// <summary>
        /// **11NS	Non-numeric account number
        /// </summary>
        AA11NS = 7,

        /// <summary>
        /// **12NS	Invalid expiration date
        /// </summary>
        AA12NS = 8,

        /// <summary>
        /// **19NS	Merchant not registered
        /// </summary>
        AA19NS = 9,

        /// <summary>
        /// **30NS	TransArmor unable to translate token
        /// </summary>
        AA30NS = 10
    }

    /// <summary>
    /// these are responses from BridgePay response file
    /// </summary>
    public enum eBridgePayResponseStatus
    {
        NotInitialized = 0,

        /// <summary>
        /// NEW	New account number provided
        /// </summary>
        NEW = 11,

        /// <summary>
        /// CLOSED	Account closed
        /// </summary>
        CLOSED = 12,

        /// <summary>
        /// EXPUPDATE New expiration date provided
        /// </summary>
        EXPUPDATE = 13,

        /// <summary>
        /// NOCHANGE Valid match with no change
        /// </summary>
        NOCHANGE = 14,

        /// <summary>
        /// NOMATCH	No match made for a participating BIN
        /// </summary>
        NOMATCH = 15,

        /// <summary>
        /// NOTPART	No match made for a NON participating BIN
        /// </summary>
        NOTPART = 16,

        /// <summary>
        /// UNK-MATCH	Valid match with unknown results
        /// </summary>
        UNKMATCH = 17,

        /// <summary>
        /// UNK-PART	No match made for a participating BIN with unknown results
        /// </summary>
        UNKPART = 18,

        /// <summary>
        /// UNK-NOMATCH	No match made for a NON participating BIN with unknown results
        /// </summary>
        UNKNOMATCH = 19,

        /// <summary>
        /// ERR-101	Error response for non numeric account number  (MasterCard Only)
        /// </summary>
        ERR101 = 20,

        /// <summary>
        /// ERR-103	Error response for invalid expiration date (MasterCard Only)
        /// </summary>
        ERR103 = 21,

        /// <summary>
        /// ERR-104	Error response for mechant not registered (MasterCard Only)
        /// </summary>
        ERR104 = 22,

        /// <summary>
        /// ERR-122	Error response for unregistered sub-merchant (MasterCard Only)
        /// </summary>
        ERR122 = 23,

        /// <summary>
        /// CONTACT	Contact cardholder recommendation
        /// </summary>
        CONTACT = 24,

        /// <summary>
        /// NOTSENT	Card type is not valid to be sent to associations
        /// </summary>
        NOTSENT = 25,
    }



    public interface ICardDetail : IRecord
    {
        CardType Card
        {
            get;
        }

        string CardNumber
        {
            get;
        }

        string CardExp
        {
            get;
        }

        string UpdatedCardNumber
        {
            get;
        }

        string UpdatedCardExp
        {
            get;
        }

        long BatchRecordID
        {
            get;
        }

        string ResponseCode
        {
            get;
        }

        bool ClosedAccount
        {
            get;
        }

    }
}
