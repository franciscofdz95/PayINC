using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Merchants;
using Tsys.Sierra1081.Records;

namespace Tsys.Sierra1081.Transactions
{
    public interface ITASTransaction
    {
        TransactionCode TransCode
        {
            get;
            set;
        }

        long TransID
        {
            get;
            set;
        }

        CardType CardType
        {
            get;
            set;
        }

        ITASMerchant Merchant
        {
            get;
        }

        string CardNumber
        {
            get;
            set;
        }

        decimal SettlementAmt
        {
            get;
            set;
        }

        decimal AuthorizedAmt
        {
            get;
            set;
        }

        string AuthCode
        {
            get;
            set;
        }

        char AVSResultCode
        {
            get;
            set;
        }


        /// <summary>
        /// get/set: can this be hardcoded???
        /// </summary>
        string ResponseCode
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: this should be the Table 14 response we receive back from auth
        /// </summary>
        string TransactionIdentifier
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: validation code received from auth
        /// </summary>
        string ValidationCode
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: can this be hard coded?
        /// </summary>
        char RequestedACI
        {
            get;
            set;
        }

        /// <summary>
        /// get/set ACI indicator returned from auth
        /// </summary>
        char ReturnedACI
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: auth source code from auth request
        /// </summary>
        char AuthorizationSourceCode
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: contains data for local trans date and time and auth source code
        /// </summary>
        string MerchantData
        {
            get;
            set;
        }


        /// <summary>
        /// get/set: can this be hard coded??
        /// </summary>
        char AccountDataSourceCode
        {
            get;
            set;
        }


        /// <summary>
        /// get/set: can this be hard coded???
        /// </summary>
        char CardholderIdCode
        {
            get;
            set;
        }


        //string LocalTransTime
        //{
        //    get;
        //    set;
        //}

        //string LocalTransDate
        //{
        //    get;
        //    set;
        //}

        IEnumerable<Level3LineItem> Level3LineItems
        {
            get;
        }

        bool IsRecurring
        {
            get;
        }

        bool IsLevel2
        {
            get;
        }

        bool IsLevel3
        {
            get;
        }


        //Level 2 Fields
        LocalTaxIncludedFlag LocalTaxFlag
        {
            get;
            set;
        }

        decimal LocalTaxAmount
        {
            get;
            set;
        }


        //Level 3 Fields

        string DestinationZipCode
        {
            get;
            set;
        }

        string ShipFromZipCode
        {
            get;
            set;
        }

        string ReferenceNumber
        {
            get;
            set;
        }

        DateTime OrderDate
        {
            get;
        }

        decimal DiscountAmount
        {
            get;
            set;
        }

        decimal DutyAmount
        {
            get;
            set;
        }

        decimal FrieghtAmount
        {
            get;
            set;
        }

        decimal TaxAmount
        {
            get;
            set;
        }

        decimal TaxRate
        {
            get;
            set;
        }

        string CardProductCode
        {
            get;
            set;
        }

        bool IsInstallment
        {
            get;
            set;
        }

        int MultipleClearingSequenceNumber
        {
            get;
            set;
        }

        int MultipleClearingSequenceCount
        {
            get;
            set;
        }

        /// <summary>
        /// adds a level 3 line item to the transaction
        /// </summary>
        /// <param name="lineItem"></param>
        void AddL3LineItem(Level3LineItem lineItem);

        int BatchID { get; set; }

        bool L2L3Qualified { get; set; }

        string AlternateTaxID { get; set; }

        int AlternateTaxAmt { get; set; }

        DateTime ResponseDate { get; set; }

        string DestinationCountryCode { get; set; }

        long RecurID { get; set; }

        int EntryMode { get; set; }

        TransactionType TransType { get; set; }

        long OriginalTransID { get; set; }

        TransTypeID TransTypeID { get; set; }


        long SettleTransID { get; set; }
    }
}
