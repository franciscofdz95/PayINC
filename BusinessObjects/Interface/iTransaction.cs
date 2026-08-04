using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    interface iTransaction
    {
        string UID { get; set;}
        string MerchantUID { get; set;}
        string MerchantID { get; set;}
        string MerchantKey { get; set;}
        string MerchantName { get; set;}
        MerchantApp Merchant { get; set;}
        long TransID { get; set;}
        int StatusID { get; set;}
        TransTypeID TransTypeID { get; set;}
        decimal Amount { get; set;}
        string ReferenceNumber { get; set;}
        string Description { get; set;}
        string CompanyName { get; set;}
        DateTime PostedDate { get; set;}
        

        //Search fields
        DateTime SearchBeginDate { get; set;}
        DateTime SearchEndDate { get; set;}

        string CustomerID { get; set;}
        string CustomerName { get; set;}

        //Billing Info
        string BillingFirstName { get; set;}
        string BillingLastName { get; set;}
        string BillingAddress { get; set;}
        string BillingCity { get; set;}
        string BillingState { get; set;}
        string BillingZip { get; set;}
        string BillingCountry { get; set;}
        string BillingPhone { get; set;}
        string BillingFax { get; set;}
        string BillingEmail { get; set;}

        //Shipping Info
        bool SameAsBilling { get; set;}
        string ShippingFirstName { get; set;}
        string ShippingLastName { get; set;}
        string ShippingAddress { get; set;}
        string ShippingCity { get; set;}
        string ShippingState { get; set;}
        string ShippingZip { get; set;}
        string ShippingCountry { get; set;}
        string SequenceNo { get; set;}
        Schedule Schedule { get; set;}

        //Methods
        bool Validate();
        bool ValidateRequiredFields();

    }
}
