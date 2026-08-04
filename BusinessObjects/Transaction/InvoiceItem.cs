using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class InvoiceItem
    {
        string mItemUID = string.Empty;
        string mDescription = string.Empty;
        string mName = string.Empty;
        string mUserCreated = string.Empty;
        string mUserUpdated = string.Empty;

        int mMerchantID;
        int mItemID;
        int mQuantity;

        decimal mUnitCost = 0.0M;
        decimal mTax = 0.0M;
        decimal mShippingCost = 0.0M;

        bool mActive = true;
        bool mDeleted = false;

        DateTime mDateCreated;
        DateTime mDateUpdated;

        public string ItemUID
        {
            get { return mItemUID; }
            set { mItemUID = value; }
        }

        public string Description
        {
            get { return mDescription; }
            set { mDescription = value; }
        }

        public string Name
        {
            get { return mName; }
            set { mName = value; }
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

        public int MerchantID
        {
            get { return mMerchantID; }
            set { mMerchantID = value; }
        }

        public int ItemID
        {
            get { return mItemID; }
            set { mItemID = value; }
        }

        public int Quantity
        {
            get { return mQuantity; }
            set { mQuantity = value; }
        }

        public decimal UnitCost
        {
            get { return mUnitCost; }
            set { mUnitCost = value; }
        }

        //public decimal Tax
        //{
        //    get { return mTax; }
        //    set { mTax = value; }
        //}

        public decimal ShippingCost
        {
            get { return mShippingCost; }
            set { mShippingCost = value; }
        }

        public bool Active
        {
            get { return mActive; }
            set { mActive = value; }
        }

        public bool Deleted
        {
            get { return mDeleted; }
            set { mDeleted = value; }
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
    }
}
