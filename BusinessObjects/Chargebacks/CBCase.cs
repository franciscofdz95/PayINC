using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class CBCase
    {
        public static int UNINITIALIZED_INT = -1;

        /// <summary>
        /// NOTE also hardcoded in the InsertCBCase Stored Procedure.
        /// </summary>
        public static int DEFAULT_DAYS_TO_RESPOND_CB = 21;

        /// <summary>
        /// NOTE also hardcoded in the InsertCBCase Stored Procedure.
        /// </summary>
        public static int DEFAULT_DAYS_TO_RESPOND_RR = 6;

        /// <summary>
        /// days back for new items to be in the "new" queue.
        /// </summary>
        public static int MINIMUM_DAYS_AGO_FOR_NEW = -60;

        public enum eRulesetType : int
        {
            NOTSET = 0,
            Standard = 1,
            AVS = 2,
            PricePoint = 3,
            CVV = 4
        }

        public enum eCBCaseStatus : int
        {
            UNKNOWN = 0,
            PENDING = 1,
            WON = 2,
            LOST = 3,
            ACCEPTED = 4,
            INPROCESS = 5,
            SENTTOBANK = 6,
            NEW = 7,
            CHARGEBACKISSUED = 9,
            RETRIEVALRESOLVED = 10,

            /// <summary>
            /// typically used for type 2,3 chargebacks or retrievals you can't fight.
            /// </summary>
            HIDDEN = 11,
            PENDINGACCEPTED = 12,
            PENDINGSENTTOBANK = 13,
            ERROR = 14
        }

        public enum eCardType : int
        {
            UNKNOWN = 0,
            Visa = 1,
            MC = 2,
            Discover = 4
        }

        public enum eCBTypes : int
        {
            UNKNOWN = 0,
            FIRST_CB = 1,
            SECOND_PRESENTMENT = 2,
            ARBITRATION_CB = 3,
            RETRIEVALS = 10
        }

        public enum eCBDeliveryStatus : int
        {
            NoAttempt = 1,
            AttemptedFailed = 2,
            Success = 3,
            PendingAttempt = 4
        }

        public enum eCBDisputeTemplate : int
        {
            StandardFDRTemplateCover = 1,
            StandardFDRTemplateDispute = 2,
            RetrievalTemplateCover = 3,
            RetrievalTemplateDispute = 4
        }

        /// <summary>
        /// Contains either ChargebackUID or RetrievalUID
        /// </summary>
        public string UID { get; set; }

        /// <summary>
        /// aka, settleplatformid
        /// </summary>
        public string MerchantID { get; set; }

        /// <summary>
        /// report date from Chargeback or Retrieval Table
        /// </summary>
        public DateTime ReportDate { get; set; }

        /// <summary>
        /// masked card number
        /// </summary>
        public string CardNumber { get; set; }


        public eCardType CardTypeID { get; set; }

        public string CardNumberEnc { get; set; }
        public string CBReasonCode { get; set; }
        public string CBReasonDesc { get; set; }


        public string CBReferenceNumber { get; set; }
        public string CBXReferenceNumber { get; set; }
        public string CaseNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime TransDate { get; set; }
        public int CBTransType { get; set; }

        public eCBTypes CBType { get; set; }
        public decimal CBAmount { get; set; }
        public decimal TransAmount { get; set; }
        public string MerchantCategoryCode { get; set; }
        public string AuthSource { get; set; }
        public string AuthCode { get; set; }
        public decimal FeeAmount { get; set; }
        public int DataSourceID { get; set; }
        public string SourceReportName { get; set; }
        public DateTime DateCreated { get; set; }
        public int ChargebackID { get; set; }

        /// <summary>
        /// text description of the card type. ie: Visa, MC
        /// </summary>
        public string CardType { get; set; }


        public string CBReasonCodeName { get; set; }
        public string CBTransTypeCode { get; set; }
        public string CBTransTypeName { get; set; }
        public string CBTypeDescription { get; set; }

        public int CBCaseID { get; set; }
        public string CBCaseUID { get; set; }
        public eCBCaseStatus CBCaseStatusID { get; set; }
        public string BatchDataUID { get; set; }
        public string AVSResult { get; set; }
        public string CVVResult { get; set; }
        public int DaysToRespond { get; set; }

        /// <summary>
        /// calculated on insertion time. pulled from cbcase table.
        /// </summary>
        public DateTime RespondByDate { get; set; }

        public string CBReasonCodeDesc { get; set; }

        public bool CanFight { get; set; }

        /// <summary>
        /// if chargeback has a parent (ie, if i am a type2 or 3) then this is the original sequence number
        /// </summary>
        public string OrigCaseNumber { get; set; }


        /// <summary>
        /// C for Chargeback. R for Retrieval
        /// </summary>
        public string RecordType { get; set; }

        /// <summary>
        /// date chargeback case (CBCase) was created.
        /// </summary>
        public DateTime CaseDate { get; set; }

        /// <summary>
        /// ie, ACCEPTED, SENTTOBANK, etc...
        /// </summary>
        public string CBCaseStatusName { get; set; }

        public string CBCaseStatusNameNice { get; set; }

        public int RowNum { get; set; }

        public int TotalRecordCount { get; set; }

        public string ChargebackUID { get; set; }

        public string RetrievalUID { get; set; }

        public MerchantApp objMA { get; set; }

        public CBResponse objResponse { get; set; }

        // future: status history list
        // future: document list
        // future: credit card history list


        /// NOTES: cardno is a duplicate. 
        /// NOTES: CaseNumber and CBSequenceNumber are the same?!!
        /// NOTES: CBRreasonCOdeName should not be used. replace with CBReasonCodeDesc
        /// NOTES: Removed REspondbydate2, and cbamount2

        public long TransID { get; set; }

        public string BatchAuthCode { get; set; }
        public string BatchAvs { get; set; }
        public DateTime BatchReportDate { get; set; }
        public decimal BatchTransAmount { get; set; }
        public DateTime BatchTransDateTime { get; set; }

        /// <summary>
        /// CaseMerchantID stores the MID the CBCase is assigned to. We created this field for the Wells to WF migration
        /// and since CBs need be assigned to the correct MID, we can't use the MerchantID property in this class because
        /// it will store the current MID of the merchant when the migration to WF is complete when the Case needs to 
        /// reference the MID from Wells.
        /// </summary>
        public string CaseMerchantID { get; set; }

        public CBCase()
        {
            this.LoadDefaults();
        }

        private void LoadDefaults()
        {
            this.UID = null;
            this.MerchantID = "";
            this.ReportDate = DateTime.MinValue;
            this.CardNumber = "";
            this.CardTypeID = eCardType.UNKNOWN;
            this.CardNumberEnc = "";
            this.CBReasonCode = "";
            this.CBReasonDesc = "";
            this.CBReferenceNumber = "";
            this.CBXReferenceNumber = "";
            this.CaseNumber = "";
            this.ReferenceNumber = "";
            this.TransDate = DateTime.MinValue;
            this.CBTransType = 0;
            this.CBType = eCBTypes.UNKNOWN;
            this.CBAmount = 0m;
            this.TransAmount = 0m;
            this.MerchantCategoryCode = "";
            this.AuthSource = "";
            this.AuthCode = "";
            this.FeeAmount = 0m;
            this.DataSourceID = 0;
            this.SourceReportName = "";
            this.DateCreated = DateTime.MinValue;
            this.ChargebackID = 0;
            this.CardType = "";
            this.CBReasonCodeName = "";
            this.CBTransTypeCode = "";
            this.CBTransTypeName = "";
            this.CBTypeDescription = "";
            this.CBCaseID = 0;
            this.CBCaseUID = null;
            this.CBCaseStatusID = eCBCaseStatus.UNKNOWN;
            this.BatchDataUID = null;
            this.AVSResult = "";
            this.CVVResult = "";
            this.DaysToRespond = 0;
            this.RespondByDate = DateTime.MinValue;
            this.CBReasonCodeDesc = "";
            this.CanFight = false;
            this.OrigCaseNumber = "";
            this.RecordType = "";
            this.CaseDate = DateTime.MinValue;
            this.CBCaseStatusName = "";
            this.CBCaseStatusNameNice = "";
            this.RowNum = 0;
            this.TotalRecordCount = 0;
            this.ChargebackUID = "";
            this.RetrievalUID = "";
            
            this.TransID = 0;
            this.BatchAuthCode = "";
            this.BatchAvs = "";
            this.BatchReportDate = DateTime.MinValue;
            this.BatchTransAmount = 0m;
            this.BatchTransDateTime = DateTime.MinValue;

            this.objMA = null;

            this.CaseMerchantID = "";

            this.objResponse = null;

        }

        public bool IsRetrievalRequest()
        {
            bool ret = false;

            if (!String.IsNullOrEmpty(this.RetrievalUID) && string.IsNullOrEmpty(this.ChargebackUID))
            {
                ret = true;
            }

            return ret;
        }

    }
}
