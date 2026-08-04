using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class AchMerchant : ICloneable
    {
        int m_AchID;
        int m_MerchantID;
        int m_GroupID;
        int m_BankID;
        int m_MerchantStatusID;
        string m_MerchantStatusUID;
        string m_MerchantStatusName;
        string m_NechaID;
        string m_AchCoName;
        string m_AchDescrp;
        string m_AchDiscrtn;
        string m_Secc;
        bool m_AllowBlindCredits;
        string m_Test;
        decimal m_Reservepct;
        int m_ReservePeriod;
        int m_HoldPeriod;
        decimal m_ItemFee;
        decimal m_FileLoadFee;
        decimal m_StatementFee;
        decimal m_MonthlyMin;
        decimal m_ReturnFee;
        decimal m_OverDraftFee;
        decimal m_InquiryFee;
        decimal m_AdditionalFiles;
        decimal m_NoStatementLimit;
        int m_ISOCommID;
        int m_RepCommID;
        int m_FileFormatID;
        decimal m_DailyLimitAmount;
        decimal m_OverDailyAmtLimitTransFee;
        decimal m_ItemLimitAmount;
        decimal m_OverItemAmtLimitPCTFee;
        decimal m_OverDailyAmountPct;
        decimal m_Balance;
        bool m_MonthlyBase;
        decimal m_ProcessFee;
        decimal m_ProcessFeeDollars;
        decimal m_DeclineFee;
        decimal m_LateReturnFee;
        bool m_ProduceRspFile;
        bool m_ProduceRtnFile;
        bool m_OkToProcessPayment;
        string m_TransRoute;
        string m_AccountNo;
        string m_AccountType;
        string m_AccountNoMask;
        string m_dfiAcctName;
        string m_WithdrawTR;
        string m_WithdrawAcctNo;
        int m_WithdrawFees_AchID;
        int m_WithdrawFunds_AchID;
        bool m_Active;
        bool m_TxReserve;
        bool m_SumBatch;
        decimal m_PermRsrvPct;
        int m_NoOfDays4Susp;
        bool m_StopEFTFrom;
        bool m_CreateHold;
        string m_AutoRepresent;
        string m_CreateMultiBatch;
        string m_SettleBatchRightAway;
        string m_MerchantTypeCode;
        int m_PaidMultipleParty;
        string m_PaidMethod;
        decimal m_MonthlyMax;
        decimal m_ReleaseLimit;
        decimal m_MonthlyTotal;
        decimal m_ItemFeeForPri;
        decimal m_ItemFeeForBroker;
        decimal m_DiscountFeeForPri;
        decimal m_DiscountFeeForBroker;
        decimal m_ReturnFeeForPri;
        decimal m_ReturnFeeForBroker;
        string m_Memo1;
        string m_Memo2;
        bool m_Risk_WatchMerchant_Ind;
        bool m_Risk_SameDDANumber_Ind;
        int m_Risk_SameDDANumber_Times;
        bool m_Risk_NextReviewDate_Ind;
        DateTime m_Risk_NextReviewDate_Date;
        bool m_Risk_NewMerchantDays_Ind;
        int m_Risk_NewMerchantDays_Times;
        bool m_Risk_ItemLimitTicket_Ind;
        decimal m_Risk_ItemLimitTicket_Amount;
        int m_Risk_ItemLimitTicket_Times;
        bool m_Risk_BatchNetCreditAmount_Ind;
        decimal m_Risk_BatchNetCreditAmount_Amount;
        int m_Risk_BatchNetCreditAmount_Times;
        bool m_Risk_MonthlyLimit_Ind;
        decimal m_Risk_MonthlyLimit_Amount;
        int m_Risk_MonthlyLimit_Times;
        bool m_Risk_MonthlyTransactionLimit_Ind;
        int m_Risk_MonthlyTransactionLimit_Count;
        int m_Risk_MonthlyTransactionLimit_Times;
        bool m_Risk_BatchNetDollarWeekly_Ind;
        decimal m_Risk_BatchNetDollarWeekly_Amount;
        int m_Risk_BatchNetDollarWeekly_Times;
        string m_Risk_BatchNetDollar_Ind;
        decimal m_Risk_BatchNetDollar_Amount;
        int m_Risk_BatchNetDollar_Times;
        bool m_Risk_BatchTotalTicket_Ind;
        int m_Risk_BatchTotalTicket_Count;
        int m_Risk_BatchTotalTicket_Times;
        bool m_Risk_NegativeBatch_Ind;
        decimal m_Risk_NegativeBatch_Amount;
        int m_Risk_NegativeBatch_Times;
        bool m_Risk_SeasonalMonths_Ind;
        bool m_Risk_SpecialHandling_Ind;
        string m_Email;
        string m_AddedBy;
        string m_UpdatedBy;
        DateTime m_DateAdded;
        DateTime m_DateUpdated;
        decimal m_MonthlyVolume;
        decimal m_AverageTicket;
        string m_DSCFeeTransRoute = string.Empty;
        string m_DSCFeeAccountNo = string.Empty;
        bool m_OverrideSECC = false;
        bool m_CheckDuplicateTrans = false;
        bool m_SuppressScrubReturnFee = false;
        string m_NAICS = string.Empty;
        string m_LocationID = string.Empty;

        //Optimal Fees
        decimal m_DiscountFeeCompletedPresentment;
        decimal m_DiscountFeeCompletedCredit;
        decimal m_DiscountFeeDeclinedPresentment;
        decimal m_ReseveCompletedPresentment;
        decimal m_CompletedVerify;
        decimal m_CompletedPresentment;
        decimal m_CompletedCredit;
        decimal m_CompletedMandate;
        decimal m_DeclinedVerify;
        decimal m_DeclinedPresentment;
        decimal m_DeclinedCredit;
        decimal m_DeclinedMandate;
        decimal m_ReturnedVerify;
        decimal m_ReturnedPresentment;
        decimal m_ReturnedCredit;
        decimal m_ReturnedMandate;
        decimal m_Chargeback;
        decimal m_CompletedRepresentment;
        decimal m_BacsFileSubmissionFee;

        bool m_fromACHPage = false;
        //PXP-4990 Additional Fee for Woodforest and Iirvine Office start
        //Code updated by amit for PXP-6006
        long m_EstimatedMonthlyVolume=0;
        long m_EstimatedMonthlyReturns = 0;
        long m_EstimatedMonthlyCredits = 0;
        //end Code updated by amit for PXP-6006
		
		decimal m_TinfoWrittenContractPercent=0;
		decimal m_TinfoInternetInitiatedPercent=0;
        string m_PaymentPageURL;
        decimal m_TinfoTelephoneInitiatedPercent = 0;		
		
		decimal m_TinfoConsumerPercent=0;
		decimal m_TinfoBusinessPercent=0;
        ////PXP-4990 Additional Fee for Woodforest and Iirvine Office end

        public AchMerchant()
        {

        }

        #region Implementing ICloneable

        // now we can clone the Ach Merchant object

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public AchMerchant Clone()
        {
            return (AchMerchant)this.MemberwiseClone();
        }

        public AchMerchant AchMerchantClone = null;

        public void CloneAchMerchant()
        {
            this.AchMerchantClone = (AchMerchant)this.MemberwiseClone();
        }

        #endregion
        public bool FromACH
        {
            get { return this.m_fromACHPage; }
            set { this.m_fromACHPage = value; }
        }
        public int AchID
        {
            get { return this.m_AchID; }
            set { this.m_AchID = value; }
        }

        public int MerchantID
        {
            get { return this.m_MerchantID; }
            set { this.m_MerchantID = value; }
        }

        public int GroupID
        {
            get { return this.m_GroupID; }
            set { this.m_GroupID = value; }
        }

        public int BankID
        {
            get { return this.m_BankID; }
            set { this.m_BankID = value; }
        }

        public int MerchantStatusID
        {
            get { return m_MerchantStatusID; }
            set { m_MerchantStatusID = value; }
        }

        public string MerchantStatusUID
        {
            get { return m_MerchantStatusUID; }
            set { m_MerchantStatusUID = value; }
        }

        public string MerchantStatusName
        {
            get { return m_MerchantStatusName; }
            set { m_MerchantStatusName = value; }
        }

        public string NechaID
        {
            get { return this.m_NechaID; }
            set { this.m_NechaID = value; }
        }

        public string AchCoName
        {
            get { return this.m_AchCoName; }
            set { this.m_AchCoName = value; }
        }

        public string AchDescrp
        {
            get { return this.m_AchDescrp; }
            set { this.m_AchDescrp = value; }
        }

        public string AchDiscrtn
        {
            get { return this.m_AchDiscrtn; }
            set { this.m_AchDiscrtn = value; }
        }

        public string Secc
        {
            get { return this.m_Secc; }
            set { this.m_Secc = value; }
        }

        public bool AllowBlindCredits
        {
            get { return this.m_AllowBlindCredits; }
            set { this.m_AllowBlindCredits = value; }
        }

        public string Test
        {
            get { return this.m_Test; }
            set { this.m_Test = value; }
        }

        public decimal Reservepct
        {
            get { return this.m_Reservepct; }
            set { this.m_Reservepct = value; }
        }

        public int ReservePeriod
        {
            get { return this.m_ReservePeriod; }
            set { this.m_ReservePeriod = value; }
        }

        public int HoldPeriod
        {
            get { return this.m_HoldPeriod; }
            set { this.m_HoldPeriod = value; }
        }

        public decimal ItemFee
        {
            get { return this.m_ItemFee; }
            set { this.m_ItemFee = value; }
        }

        public decimal FileLoadFee
        {
            get { return this.m_FileLoadFee; }
            set { this.m_FileLoadFee = value; }
        }

        public decimal StatementFee
        {
            get { return this.m_StatementFee; }
            set { this.m_StatementFee = value; }
        }

        public decimal MonthlyMin
        {
            get { return this.m_MonthlyMin; }
            set { this.m_MonthlyMin = value; }
        }

        public decimal ReturnFee
        {
            get { return this.m_ReturnFee; }
            set { this.m_ReturnFee = value; }
        }

        public decimal OverDraftFee
        {
            get { return this.m_OverDraftFee; }
            set { this.m_OverDraftFee = value; }
        }

        public decimal InquiryFee
        {
            get { return this.m_InquiryFee; }
            set { this.m_InquiryFee = value; }
        }

        public decimal AdditionalFiles
        {
            get { return this.m_AdditionalFiles; }
            set { this.m_AdditionalFiles = value; }
        }

        public decimal NoStatementLimit
        {
            get { return this.m_NoStatementLimit; }
            set { this.m_NoStatementLimit = value; }
        }

        public int ISOCommID
        {
            get { return this.m_ISOCommID; }
            set { this.m_ISOCommID = value; }
        }

        public int RepCommID
        {
            get { return this.m_RepCommID; }
            set { this.m_RepCommID = value; }
        }

        public int FileFormatID
        {
            get { return this.m_FileFormatID; }
            set { this.m_FileFormatID = value; }
        }

        public decimal DailyLimitAmount
        {
            get { return this.m_DailyLimitAmount; }
            set { this.m_DailyLimitAmount = value; }
        }

        public decimal OverDailyAmtLimitTransFee
        {
            get { return this.m_OverDailyAmtLimitTransFee; }
            set { this.m_OverDailyAmtLimitTransFee = value; }
        }

        public decimal HighTicket
        {
            get { return this.m_ItemLimitAmount; }
            set { this.m_ItemLimitAmount = value; }
        }

        public decimal OverItemAmtLimitPCTFee
        {
            get { return this.m_OverItemAmtLimitPCTFee; }
            set { this.m_OverItemAmtLimitPCTFee = value; }
        }

        public decimal OverDailyAmountPct
        {
            get { return this.m_OverDailyAmountPct; }
            set { this.m_OverDailyAmountPct = value; }
        }

        public decimal Balance
        {
            get { return this.m_Balance; }
            set { this.m_Balance = value; }
        }

        public bool MonthlyBase
        {
            get { return this.m_MonthlyBase; }
            set { this.m_MonthlyBase = value; }
        }

        public decimal ProcessFee
        {
            get { return this.m_ProcessFee; }
            set { this.m_ProcessFee = value; }
        }

        //PXP-3865 Rohit Thakur DiscountFeeDollars new field
        public decimal ProcessFeeDollars
        {
            get { return this.m_ProcessFeeDollars; }
            set { this.m_ProcessFeeDollars = value; }
        }


        public decimal DeclineFee
        {
            get { return this.m_DeclineFee; }
            set { this.m_DeclineFee = value; }
        }

        public decimal LateReturnFee
        {
            get { return this.m_LateReturnFee; }
            set { this.m_LateReturnFee = value; }
        }

        public bool ProduceRspFile
        {
            get { return this.m_ProduceRspFile; }
            set { this.m_ProduceRspFile = value; }
        }

        public bool ProduceRtnFile
        {
            get { return this.m_ProduceRtnFile; }
            set { this.m_ProduceRtnFile = value; }
        }

        public bool OkToProcessPayment
        {
            get { return this.m_OkToProcessPayment; }
            set { this.m_OkToProcessPayment = value; }
        }

        public string TransRoute
        {
            get { return this.m_TransRoute; }
            set { this.m_TransRoute = value; }
        }

        public string AccountNo
        {
            get { return this.m_AccountNo; }
            set { this.m_AccountNo = value; }
        }
        public string AccountType
        {
            get { return this.m_AccountType; }
            set { this.m_AccountType = value; }
        }
        public string AccountNoMask
        {
            get { return m_AccountNoMask; }
            set { m_AccountNoMask = value; }
        }

        public string dfiAcctName
        {
            get { return this.m_dfiAcctName; }
            set { this.m_dfiAcctName = value; }
        }

        public string WithdrawTR
        {
            get { return this.m_WithdrawTR; }
            set { this.m_WithdrawTR = value; }
        }

        public string WithdrawAcctNo
        {
            get { return this.m_WithdrawAcctNo; }
            set { this.m_WithdrawAcctNo = value; }
        }

        public int WithdrawFees_AchID
        {
            get { return this.m_WithdrawFees_AchID; }
            set { this.m_WithdrawFees_AchID = value; }
        }

        public int WithdrawFunds_AchID
        {
            get { return this.m_WithdrawFunds_AchID; }
            set { this.m_WithdrawFunds_AchID = value; }
        }

        public bool Active
        {
            get { return this.m_Active; }
            set { this.m_Active = value; }
        }

        public bool TxReserve
        {
            get { return this.m_TxReserve; }
            set { this.m_TxReserve = value; }
        }

        public bool SumBatch
        {
            get { return this.m_SumBatch; }
            set { this.m_SumBatch = value; }
        }

        public decimal PermRsrvPct
        {
            get { return this.m_PermRsrvPct; }
            set { this.m_PermRsrvPct = value; }
        }

        public int NoOfDays4Susp
        {
            get { return this.m_NoOfDays4Susp; }
            set { this.m_NoOfDays4Susp = value; }
        }

        public bool StopEFTFrom
        {
            get { return this.m_StopEFTFrom; }
            set { this.m_StopEFTFrom = value; }
        }

        public bool CreateHold
        {
            get { return this.m_CreateHold; }
            set { this.m_CreateHold = value; }
        }

        public string AutoRepresent
        {
            get { return this.m_AutoRepresent; }
            set { this.m_AutoRepresent = value; }
        }

        public string CreateMultiBatch
        {
            get { return this.m_CreateMultiBatch; }
            set { this.m_CreateMultiBatch = value; }
        }

        public string SettleBatchRightAway
        {
            get { return this.m_SettleBatchRightAway; }
            set { this.m_SettleBatchRightAway = value; }
        }

        public string MerchantTypeCode
        {
            get { return this.m_MerchantTypeCode; }
            set { this.m_MerchantTypeCode = value; }
        }

        public int PaidMultipleParty
        {
            get { return this.m_PaidMultipleParty; }
            set { this.m_PaidMultipleParty = value; }
        }

        public string PaidMethod
        {
            get { return this.m_PaidMethod; }
            set { this.m_PaidMethod = value; }
        }

        public decimal MonthlyMax
        {
            get { return this.m_MonthlyMax; }
            set { this.m_MonthlyMax = value; }
        }

        public decimal ReleaseLimit
        {
            get { return this.m_ReleaseLimit; }
            set { this.m_ReleaseLimit = value; }
        }

        public decimal MonthlyTotal
        {
            get { return this.m_MonthlyTotal; }
            set { this.m_MonthlyTotal = value; }
        }

        public decimal ItemFeeForPri
        {
            get { return this.m_ItemFeeForPri; }
            set { this.m_ItemFeeForPri = value; }
        }

        public decimal ItemFeeForBroker
        {
            get { return this.m_ItemFeeForBroker; }
            set { this.m_ItemFeeForBroker = value; }
        }

        public decimal DiscountFeeForPri
        {
            get { return this.m_DiscountFeeForPri; }
            set { this.m_DiscountFeeForPri = value; }
        }

        public decimal DiscountFeeForBroker
        {
            get { return this.m_DiscountFeeForBroker; }
            set { this.m_DiscountFeeForBroker = value; }
        }

        public decimal ReturnFeeForPri
        {
            get { return this.m_ReturnFeeForPri; }
            set { this.m_ReturnFeeForPri = value; }
        }

        public decimal ReturnFeeForBroker
        {
            get { return this.m_ReturnFeeForBroker; }
            set { this.m_ReturnFeeForBroker = value; }
        }

        public string Memo1
        {
            get { return this.m_Memo1; }
            set { this.m_Memo1 = value; }
        }

        public string Memo2
        {
            get { return this.m_Memo2; }
            set { this.m_Memo2 = value; }
        }

        public bool Risk_WatchMerchant_Ind
        {
            get { return this.m_Risk_WatchMerchant_Ind; }
            set { this.m_Risk_WatchMerchant_Ind = value; }
        }

        public bool Risk_SameDDANumber_Ind
        {
            get { return this.m_Risk_SameDDANumber_Ind; }
            set { this.m_Risk_SameDDANumber_Ind = value; }
        }

        public int Risk_SameDDANumber_Times
        {
            get { return this.m_Risk_SameDDANumber_Times; }
            set { this.m_Risk_SameDDANumber_Times = value; }
        }

        public bool Risk_NextReviewDate_Ind
        {
            get { return this.m_Risk_NextReviewDate_Ind; }
            set { this.m_Risk_NextReviewDate_Ind = value; }
        }

        public DateTime Risk_NextReviewDate_Date
        {
            get { return this.m_Risk_NextReviewDate_Date; }
            set { this.m_Risk_NextReviewDate_Date = value; }
        }

        public bool Risk_NewMerchantDays_Ind
        {
            get { return this.m_Risk_NewMerchantDays_Ind; }
            set { this.m_Risk_NewMerchantDays_Ind = value; }
        }

        public int Risk_NewMerchantDays_Times
        {
            get { return this.m_Risk_NewMerchantDays_Times; }
            set { this.m_Risk_NewMerchantDays_Times = value; }
        }

        public bool Risk_ItemLimitTicket_Ind
        {
            get { return this.m_Risk_ItemLimitTicket_Ind; }
            set { this.m_Risk_ItemLimitTicket_Ind = value; }
        }

        public decimal Risk_ItemLimitTicket_Amount
        {
            get { return this.m_Risk_ItemLimitTicket_Amount; }
            set { this.m_Risk_ItemLimitTicket_Amount = value; }
        }

        public int Risk_ItemLimitTicket_Times
        {
            get { return this.m_Risk_ItemLimitTicket_Times; }
            set { this.m_Risk_ItemLimitTicket_Times = value; }
        }

        public bool Risk_BatchNetCreditAmount_Ind
        {
            get { return this.m_Risk_BatchNetCreditAmount_Ind; }
            set { this.m_Risk_BatchNetCreditAmount_Ind = value; }
        }

        public decimal Risk_BatchNetCreditAmount_Amount
        {
            get { return this.m_Risk_BatchNetCreditAmount_Amount; }
            set { this.m_Risk_BatchNetCreditAmount_Amount = value; }
        }

        public int Risk_BatchNetCreditAmount_Times
        {
            get { return this.m_Risk_BatchNetCreditAmount_Times; }
            set { this.m_Risk_BatchNetCreditAmount_Times = value; }
        }

        public bool Risk_MonthlyLimit_Ind
        {
            get { return this.m_Risk_MonthlyLimit_Ind; }
            set { this.m_Risk_MonthlyLimit_Ind = value; }
        }

        public decimal Risk_MonthlyLimit_Amount
        {
            get { return this.m_Risk_MonthlyLimit_Amount; }
            set { this.m_Risk_MonthlyLimit_Amount = value; }
        }

        public int Risk_MonthlyLimit_Times
        {
            get { return this.m_Risk_MonthlyLimit_Times; }
            set { this.m_Risk_MonthlyLimit_Times = value; }
        }

        public bool Risk_MonthlyTransactionLimit_Ind
        {
            get { return this.m_Risk_MonthlyTransactionLimit_Ind; }
            set { this.m_Risk_MonthlyTransactionLimit_Ind = value; }
        }

        public int Risk_MonthlyTransactionLimit_Count
        {
            get { return this.m_Risk_MonthlyTransactionLimit_Count; }
            set { this.m_Risk_MonthlyTransactionLimit_Count = value; }
        }

        public int Risk_MonthlyTransactionLimit_Times
        {
            get { return this.m_Risk_MonthlyTransactionLimit_Times; }
            set { this.m_Risk_MonthlyTransactionLimit_Times = value; }
        }

        public bool Risk_BatchNetDollarWeekly_Ind
        {
            get { return this.m_Risk_BatchNetDollarWeekly_Ind; }
            set { this.m_Risk_BatchNetDollarWeekly_Ind = value; }
        }

        public decimal Risk_BatchNetDollarWeekly_Amount
        {
            get { return this.m_Risk_BatchNetDollarWeekly_Amount; }
            set { this.m_Risk_BatchNetDollarWeekly_Amount = value; }
        }

        public int Risk_BatchNetDollarWeekly_Times
        {
            get { return this.m_Risk_BatchNetDollarWeekly_Times; }
            set { this.m_Risk_BatchNetDollarWeekly_Times = value; }
        }

        public string Risk_BatchNetDollar_Ind
        {
            get { return this.m_Risk_BatchNetDollar_Ind; }
            set { this.m_Risk_BatchNetDollar_Ind = value; }
        }

        public decimal Risk_BatchNetDollar_Amount
        {
            get { return this.m_Risk_BatchNetDollar_Amount; }
            set { this.m_Risk_BatchNetDollar_Amount = value; }
        }

        public int Risk_BatchNetDollar_Times
        {
            get { return this.m_Risk_BatchNetDollar_Times; }
            set { this.m_Risk_BatchNetDollar_Times = value; }
        }

        public bool Risk_BatchTotalTicket_Ind
        {
            get { return this.m_Risk_BatchTotalTicket_Ind; }
            set { this.m_Risk_BatchTotalTicket_Ind = value; }
        }

        public int Risk_BatchTotalTicket_Count
        {
            get { return this.m_Risk_BatchTotalTicket_Count; }
            set { this.m_Risk_BatchTotalTicket_Count = value; }
        }

        public int Risk_BatchTotalTicket_Times
        {
            get { return this.m_Risk_BatchTotalTicket_Times; }
            set { this.m_Risk_BatchTotalTicket_Times = value; }
        }

        public bool Risk_NegativeBatch_Ind
        {
            get { return this.m_Risk_NegativeBatch_Ind; }
            set { this.m_Risk_NegativeBatch_Ind = value; }
        }

        public decimal Risk_NegativeBatch_Amount
        {
            get { return this.m_Risk_NegativeBatch_Amount; }
            set { this.m_Risk_NegativeBatch_Amount = value; }
        }

        public int Risk_NegativeBatch_Times
        {
            get { return this.m_Risk_NegativeBatch_Times; }
            set { this.m_Risk_NegativeBatch_Times = value; }
        }

        public bool Risk_SeasonalMonths_Ind
        {
            get { return this.m_Risk_SeasonalMonths_Ind; }
            set { this.m_Risk_SeasonalMonths_Ind = value; }
        }

        public bool Risk_SpecialHandling_Ind
        {
            get { return this.m_Risk_SpecialHandling_Ind; }
            set { this.m_Risk_SpecialHandling_Ind = value; }
        }

        public string Email
        {
            get { return this.m_Email; }
            set { this.m_Email = value; }
        }

        public decimal MonthlyVolume
        {
            get { return m_MonthlyVolume; }
            set { m_MonthlyVolume = value; }
        }

        public decimal AverageTicket
        {
            get { return m_AverageTicket; }
            set { m_AverageTicket = value; }
        }

        public string DSCFeeTransRoute
        {
            get { return m_DSCFeeTransRoute; }
            set { m_DSCFeeTransRoute = value; }
        }

        public string DSCFeeAccountNo
        {
            get { return m_DSCFeeAccountNo; }
            set { m_DSCFeeAccountNo = value; }
        }

        public bool OverrideSECC
        {
            get { return m_OverrideSECC; }
            set { m_OverrideSECC = value; }
        }

        public bool CheckDuplicateTrans
        {
            get { return m_CheckDuplicateTrans; }
            set { m_CheckDuplicateTrans = value; }
        }

        public bool SuppressScrubReturnFee
        {
            get { return m_SuppressScrubReturnFee; }
            set { m_SuppressScrubReturnFee = value; }
        }

        public string AddedBy
        {
            get { return this.m_AddedBy; }
            set { this.m_AddedBy = value; }
        }

        public string UpdatedBy
        {
            get { return this.m_UpdatedBy; }
            set { this.m_UpdatedBy = value; }
        }

        public DateTime DateAdded
        {
            get { return this.m_DateAdded; }
            set { this.m_DateAdded = value; }
        }

        public DateTime DateUpdated
        {
            get { return this.m_DateUpdated; }
            set { this.m_DateUpdated = value; }
        }

        public string NAICS
        {
            get { return m_NAICS; }
            set { m_NAICS = value; }
        }

        public string LocationID
        {
            get { return m_LocationID; }
            set { m_LocationID = value; }
        }

        public int SalesForceID { get; set; }



        public decimal DiscountFeeCompletedPresentment { get { return m_DiscountFeeCompletedPresentment; } set { m_DiscountFeeCompletedPresentment = value; } }
        public decimal DiscountFeeCompletedCredit { get { return m_DiscountFeeCompletedCredit; } set { m_DiscountFeeCompletedCredit = value; } }
        public decimal DiscountFeeDeclinedPresentment { get { return m_DiscountFeeDeclinedPresentment; } set { m_DiscountFeeDeclinedPresentment = value; } }
        public decimal ReseveCompletedPresentment { get { return m_ReseveCompletedPresentment; } set { m_ReseveCompletedPresentment = value; } }
        public decimal CompletedVerify { get { return m_CompletedVerify; } set { m_CompletedVerify = value; } }
        public decimal CompletedPresentment { get { return m_CompletedPresentment; } set { m_CompletedPresentment = value; } }
        public decimal CompletedCredit { get { return m_CompletedCredit; } set { m_CompletedCredit = value; } }
        public decimal CompletedMandate { get { return m_CompletedMandate; } set { m_CompletedMandate = value; } }
        public decimal DeclinedVerify { get { return m_DeclinedVerify; } set { m_DeclinedVerify = value; } }
        public decimal DeclinedPresentment { get { return m_DeclinedPresentment; } set { m_DeclinedPresentment = value; } }
        public decimal DeclinedCredit { get { return m_DeclinedCredit; } set { m_DeclinedCredit = value; } }
        public decimal DeclinedMandate { get { return m_DeclinedMandate; } set { m_DeclinedMandate = value; } }
        public decimal ReturnedVerify { get { return m_ReturnedVerify; } set { m_ReturnedVerify = value; } }
        public decimal ReturnedPresentment { get { return m_ReturnedPresentment; } set { m_ReturnedPresentment = value; } }
        public decimal ReturnedCredit { get { return m_ReturnedCredit; } set { m_ReturnedCredit = value; } }
        public decimal ReturnedMandate { get { return m_ReturnedMandate; } set { m_ReturnedMandate = value; } }
        public decimal Chargeback { get { return m_Chargeback; } set { m_Chargeback = value; } }
        public decimal CompletedRepresentment { get { return m_CompletedRepresentment; } set { m_CompletedRepresentment = value; } }
        public decimal BacsFileSubmissionFee { get { return m_BacsFileSubmissionFee; } set { m_BacsFileSubmissionFee = value; } }

        //PXP-4990 Additional Fee for Woodforest and Iirvine Office start
        public long EstimatedMonthlyVolume { get { return m_EstimatedMonthlyVolume; } set { m_EstimatedMonthlyVolume = value; } } //Code modified by Amit for PXP-6006
        public long EstimatedMonthlyReturns { get { return m_EstimatedMonthlyReturns; } set { m_EstimatedMonthlyReturns = value; } } //Code modified by Amit for PXP-6006
        public long EstimatedMonthlyCredits { get { return m_EstimatedMonthlyCredits; } set { m_EstimatedMonthlyCredits = value; } } //Code modified by Amit for PXP-6006
        public decimal TinfoWrittenContractPercent { get { return m_TinfoWrittenContractPercent; } set { m_TinfoWrittenContractPercent = value; } }
        public decimal TinfoInternetInitiatedPercent { get { return m_TinfoInternetInitiatedPercent; } set { m_TinfoInternetInitiatedPercent = value; } }
        public string TinfoPaymentPageURL { get { return m_PaymentPageURL; } set { m_PaymentPageURL = value; } }
        public decimal TinfoTelephoneInitiatedPercent { get { return m_TinfoTelephoneInitiatedPercent; } set { m_TinfoTelephoneInitiatedPercent = value; } }
        public decimal TinfoConsumerPercent { get { return m_TinfoConsumerPercent; } set { m_TinfoConsumerPercent = value; } }
        public decimal TinfoBusinessPercent { get { return m_TinfoBusinessPercent; } set { m_TinfoBusinessPercent = value; } }
       
        ////PXP-4990 Additional Fee for Woodforest and Iirvine Office end

    }
}
