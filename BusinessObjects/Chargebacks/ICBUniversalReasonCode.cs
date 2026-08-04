using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Chargebacks
{
    /// <summary>
    /// Universal Chargeback Reason Types. Values correspond to the primary
    /// key of Universal chargeback Reasons in the ref_CBUniversalCodes table
    /// under the rawdata database
    /// </summary>
    public enum UniversalCBReasonType
    {
        AccountNotOnFile = 1,
        AccountNotOnWarningFile = 2,
        AccountOnWarningFile = 3,
        AirlineTransDispute = 4,
        ATMCashValueNotRecvd = 5,
        AuthSuspicious = 6,
        CancelledRecurringTrans = 7,
        CancelledReservation = 8,
        CardActivatePhoneTrans = 9,
        CardNotValidorExpired = 10,
        CashAdvanceDispute = 11,
        ChipLiabilityShift = 12,
        CNPTransAVSCIDFail = 13,
        CorrectDataProvided = 14,
        CreditNotProcessed = 15,
        CreditPreviouslyIssued = 16,
        DeclinedAuthorization = 17,
        DefectNotasDescribed = 18,
        DocsIllegibleMissData = 19,
        DocumentationRecvd = 20,
        DoesNotRecognize = 21,
        DuplicateChargeback = 22,
        DuplicateProcessing = 23,
        FirstPresentment = 24,
        Fraud = 25,
        FraudNoTicketResponse = 26,
        FraudProcessingError = 27,
        FraudProcessingofTrans = 28,
        Invalid2ndCBDocsRecvd = 29,
        Invalid2ndCBNoDocs = 30,
        InvalidAmountAccountNumber = 31,
        InvalidCBDocsRecvd = 32,
        InvalidCBNoDocs = 33,
        InvalidChargeback = 34,
        InvalidCurrencyCode = 35,
        InvalidMessageText = 36,
        IssuerAuthorizedTrans = 37,
        KeyTransCopyReq = 38,
        LatePresentment = 39,
        MagStripePOSFraud = 40,
        MerchantFraudProgram = 41,
        NoAuthorization = 42,
        NoDocumentationRecvd = 43,
        NoFundsDispensed = 44,
        NoShowOrATMDispute = 45,
        NoTicketResponse = 46,
        NotElsewhereClassified = 47,
        PaidByOtherMeans = 48,
        PartialFundsDispensed = 49,
        PastResponseTime = 50,
        QuestionableActivity = 51,
        ScanningError = 52,
        SeeSupportingDocs = 53,
        ServiceCodeViolation = 54,
        ServicesGoodsNotRecvd = 55,
        StoredValueDispute = 56,
        SwipeTransCopyRequired = 57,
        TransExceedsLimitedAmt = 58,
        TransNotRecognized = 59,
        TransPostedIncorrectly = 60,
        ViolationOpsRegulations = 61
    }

    public enum ChargebackType
    {
        Unknown = 0,
        FirstChargeback = 1,
        SecondPresentment = 2,
        ArbritationChargeback = 3
    }

    public interface ICBUniversalReasonCode
    {
        int ReasonID
        {
            get;
        }

        UniversalCBReasonType ReasonType
        {
            get;
        }

        string Name
        {
            get;
        }

        string Description
        {
            get;
        }

        ChargebackType Type
        {
            get;
        }
    }
}
