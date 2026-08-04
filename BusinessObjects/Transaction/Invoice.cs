using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Invoice
    {
        string mInvoiceUID = string.Empty;
        string mCustomerID = string.Empty;
        string mCustomerName = string.Empty;
        string mDescription = string.Empty;
        string mPONumber = string.Empty;
        string mCustomInfo1 = string.Empty;
        string mCustomInfo2 = string.Empty;
        string mCustomInfo3 = string.Empty;
        string mUserCreated = string.Empty;
        string mUserUpdated = string.Empty;
        string mCustomerEmail = string.Empty;
        string mMerchantKey = string.Empty;
        string mShippingAddress1 = string.Empty;
        string mShippingAddress2 = string.Empty;
        string mShippingCity = string.Empty;
        string mShippingState = string.Empty;
        string mShippingZip = string.Empty;
        string mShippingCountry = string.Empty;

        decimal mInvoiceTotal;
        decimal mTaxTotal;
        decimal mPaidtoDate;
        decimal mSubTotal;
        decimal mTaxPercent;
        decimal mShippingTotal;
        decimal mDiscountPercent;
        decimal mDiscountAmount;

        int mStatusID = (int)InvoiceStatus.DRAFT;
        int mMerchantID;
        int mInvoiceID;

        DateTime mInvoiceDate;
        DateTime mSentDate;
        DateTime mPaidDate;
        DateTime mArchivedDate;
        DateTime mDeletedDate;
        DateTime mDateCreated;
        DateTime mDateUpdated;
        DateTime mDueDate;

        IList<InvoiceDetails> mInvoiceDetails;

        public enum InvoiceStatus
        {
            DRAFT = 0,
            PARTIALLY_PAID = 1,
            UNPAID = 2,
            VOIDED = 3,
            PAID = 4
        }

        public string MerchantKey
        {
            get { return mMerchantKey; }
            set { mMerchantKey = value; }
        }

        public string InvoiceUID
        {
            get { return mInvoiceUID; }
            set { mInvoiceUID = value; }
        }

        public string CustomerID
        {
            get { return mCustomerID; }
            set { mCustomerID = value; }
        }

        public string CustomerName
        {
            get { return mCustomerName; }
            set { mCustomerName = value; }
        }

        public string Address
        {
            get { return mDescription; }
            set { mDescription = value; }
        }

        public string PONumber
        {
            get { return mPONumber; }
            set { mPONumber = value; }
        }

        public string CustomInfo1
        {
            get { return mCustomInfo1; }
            set { mCustomInfo1 = value; }
        }

        public string CustomInfo2
        {
            get { return mCustomInfo2; }
            set { mCustomInfo2 = value; }
        }

        public string CustomInfo3
        {
            get { return mCustomInfo3; }
            set { mCustomInfo3 = value; }
        }

        public string UserCreated
        {
            get { return mUserCreated; }
            set { mUserCreated = value; }
        }

        public string UserUpdated
        {
            get { return mUserUpdated; }
            set { mUserUpdated = value; }
        }

        public decimal InvoiceTotal
        {
            get { return mInvoiceTotal; }
            set { mInvoiceTotal = value; }
        }

        public decimal TaxTotal
        {
            get { return mTaxTotal; }
            set { mTaxTotal = value; }
        }

        public decimal PaidtoDate
        {
            get { return mPaidtoDate; }
            set { mPaidtoDate = value; }
        }

        public int StatusID
        {
            get { return mStatusID; }
            set { mStatusID = value; }
        }

        public int MerchantID
        {
            get { return mMerchantID; }
            set { mMerchantID = value; }
        }

        public int InvoiceID
        {
            get { return mInvoiceID; }
            set { mInvoiceID = value; }
        }

        public DateTime InvoiceDate
        {
            get { return mInvoiceDate; }
            set { mInvoiceDate = value; }
        }

        public DateTime SentDate
        {
            get { return mSentDate; }
            set { mSentDate = value; }
        }

        public DateTime PaidDate
        {
            get { return mPaidDate; }
            set { mPaidDate = value; }
        }

        public DateTime ArchivedDate
        {
            get { return mArchivedDate; }
            set { mArchivedDate = value; }
        }

        public DateTime DeletedDate
        {
            get { return mDeletedDate; }
            set { mDeletedDate = value; }
        }

        public DateTime DueDate
        {
            get { return mDueDate; }
            set { mDueDate = value; }
        }

        public IList<InvoiceDetails> InvoiceDetails
        {
            get { return mInvoiceDetails; }
            set { mInvoiceDetails = value; }
        }

        public Decimal SubTotal
        {
            get { return mSubTotal; }
            set { mSubTotal = value; }
        }

        public DateTime DateCreated
        {
            get { return mDateCreated; }
            set { mDateCreated = value; }
        }

        public DateTime DateUpdated
        {
            get { return mDateUpdated; }
            set { mDateUpdated = value; }
        }

        public string CustomerEmail
        {
            get { return mCustomerEmail; }
            set { mCustomerEmail = value; }
        }

        public string ShippingAddress1
        {
            get { return mShippingAddress1; }
            set { mShippingAddress1 = value; }
        }

        public string ShippingAddress2
        {
            get { return mShippingAddress2; }
            set { mShippingAddress2 = value; }
        }

        public string ShippingCity
        {
            get { return mShippingCity; }
            set { mShippingCity = value; }
        }

        public string ShippingState
        {
            get { return mShippingState; }
            set { mShippingState = value; }
        }

        public string ShippingZip
        {
            get { return mShippingZip; }
            set { mShippingZip = value; }
        }

        public string ShippingCountry
        {
            get { return mShippingCountry; }
            set { mShippingCountry = value; }
        }

        public decimal TaxPercent
        {
            get { return mTaxPercent; }
            set { mTaxPercent = value; }
        }

        public decimal ShippingTotal
        {
            get { return mShippingTotal; }
            set { mShippingTotal = value; }
        }

        public decimal DiscountPercent
        {
            get { return mDiscountPercent; }
            set { mDiscountPercent = value; }
        }

        public decimal DiscountAmount
        {
            get { return mDiscountAmount; }
            set { mDiscountAmount = value; }
        }

    }
}
