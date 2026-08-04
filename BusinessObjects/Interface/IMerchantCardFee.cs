using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
     public enum BatchType : int
    {
        [Description("NA")]
        NA = 1,
        [Description("Post To FMA")]
        PostToFMA = 2,
        [Description("Do Not Post")]
        DoNotPost = 3,
        [Description("Post And Blackout")]
        PostAndBlackout = 4,
        [Description("Post Fee Only")]
        PostFeeOnly = 5,
    }

    //This Type is based on the table REF_PricingType
     public enum PricingType : int
    {
        [Description("Tiered")]
        Tiered = 0,
        [Description("Interchange Plus")]
        InterchangePlus = 1,
        [Description("ERR")]
        ERR = 3,
        [Description("Blend")]
        Blend = 4,
        [Description("Markup Over Interchange ")]
        MarkupOverInterchange = 5,
        [Description("Actual")]
        Actual = 6,
        [Description("FlatRate")]
        FlatRate = 7,
    }
    interface iMerchantCardFee
    {

         BatchType BatchTypeID { get; set; }
         PricingType PricingTypeID { get; set; }
         decimal DiscountQual { get; set; }
         decimal DiscountMidQual { get; set; }
         decimal DiscountNonQual { get; set; }
        // decimal BlendedDiscount { get; set; }
        // decimal InterchangePlusDiscount { get; set; }
        // decimal ERRDiscountQ { get; set; }
        // decimal ERRDiscountN { get; set; }
         decimal AuthApproved { get; set; }
         decimal AuthReversal { get; set; }
         decimal FailedRequests { get; set; }
         decimal TDSEnrollments { get; set; }
         decimal SettlementCompletedQual { get; set; }
         decimal SettlementCompletedMidQual { get; set; }
         decimal SettlementCompletedNonQual { get; set; }
         decimal SettlementCancelled { get; set; }
         decimal CreditCompleted { get; set; }
         decimal CreditCancelled { get; set; }
         decimal PaymentCompleted { get; set; }
         decimal PaymentCancelled { get; set; }
         decimal PaymentDeclined { get; set; }
         decimal Chargebacks { get; set; }
         decimal Reversal { get; set; }
         decimal Retrieval { get; set; }
         decimal UncollectedInsurance { get; set; }
         decimal MisUseAuth { get; set; }
         //DM-5078
         decimal FraudDisputeFee { get; set; }
    }
}
