using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PaymentXP.BusinessObjects;

namespace PaymentXP.BusinessObjects
{
    public class MerchantCardFee : iMerchantCardFee
    {
        //Please watch while you change the name of the proerty in this file. 
        //These names are tightly coupled to the webutilMerchantProcessingfee and MerchantProcessingfee classes.
        //If you are adding or renaming these properties please ensure you change at all the places,
        //starting from databse column to the control on the front end.

        public int CardTypeID { get; set; }
        public int ZID { get; set; }
        public int AccountTypeID { get; set; }

        //Inherited from Interface
        public BatchType BatchTypeID { get; set; }
        public PricingType PricingTypeID { get; set; }
        public decimal DiscountQual { get; set; }
        public decimal DiscountMidQual { get; set; }
        public decimal DiscountNonQual { get; set; }
        //public decimal BlendedDiscount { get; set; }
        //public decimal InterchangePlusDiscount { get; set; }
        //public decimal ERRDiscountQ { get; set; }
        //public decimal ERRDiscountN { get; set; }
        public decimal AuthApproved { get; set; }
        public decimal AuthReversal { get; set; }
        public decimal FailedRequests { get; set; }
        public decimal TDSEnrollments { get; set; }
        public decimal SettlementCompletedQual { get; set; }
        public decimal SettlementCompletedMidQual { get; set; }
        public decimal SettlementCompletedNonQual { get; set; }
        public decimal SettlementCancelled { get; set; }
        public decimal CreditCompleted { get; set; }
        public decimal CreditCancelled { get; set; }
        public decimal PaymentCompleted { get; set; }
        public decimal PaymentCancelled { get; set; }
        public decimal PaymentDeclined { get; set; }
        public decimal Chargebacks { get; set; }
        public decimal Reversal { get; set; }
        public decimal Retrieval { get; set; }
        public decimal UncollectedInsurance { get; set; }
        public decimal MisUseAuth { get; set; }
        //PXP-4983 Abarua
        public decimal SettlementFee { get; set; }
        //DM-5078
        public decimal FraudDisputeFee { get; set; }
    }
}
