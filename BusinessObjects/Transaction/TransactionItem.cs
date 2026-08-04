using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class TransactionItem
    {
        public TransactionItem()
        {
            this.m_TaxRate = 0;
            this.m_TaxAmount = 0;
            this.m_TotalAmount = 0;
            this.m_UnitOfMeasure = "";
            this.m_CommodityCode = "";
            this.m_Quantity = 0;
            this.m_UnitCost = 0;
            this.m_Description = "";
            this.m_ProductCode = "";
            this.m_Name = "";
            this.m_TransID = 0;
            this.m_ID = 0;
            this.m_UID = null;
        }

        private string m_UID;

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }

        private int m_ID;

        public int ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        private int m_TransID;

        public int TransID
        {
            get { return m_TransID; }
            set { m_TransID = value; }
        }

        private string m_Name;

        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        private string m_ProductCode;

        public string ProductCode
        {
            get { return m_ProductCode; }
            set { m_ProductCode = value; }
        }

        private string m_Description;

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        private decimal m_UnitCost;

        public decimal UnitCost
        {
            get { return m_UnitCost; }
            set { m_UnitCost = value; }
        }

        private int m_Quantity;

        public int Quantity
        {
            get { return m_Quantity; }
            set { m_Quantity = value; }
        }

        private string m_CommodityCode;

        public string CommodityCode
        {
            get { return m_CommodityCode; }
            set { m_CommodityCode = value; }
        }

        private string m_UnitOfMeasure;

        public string UnitOfMeasure
        {
            get { return m_UnitOfMeasure; }
            set { m_UnitOfMeasure = value; }
        }

        private decimal m_TotalAmount;

        public decimal TotalAmount
        {
            get { return m_TotalAmount; }
            set { m_TotalAmount = value; }
        }

        private decimal m_TaxAmount;

        public decimal TaxAmount
        {
            get { return m_TaxAmount; }
            set { m_TaxAmount = value; }
        }

        private decimal m_TaxRate;

        public decimal TaxRate
        {
            get { return m_TaxRate; }
            set { m_TaxRate = value; }
        }

        public bool IsEmpty()
        {
            if (m_TaxRate == 0
                && m_TaxAmount == 0
                && m_TotalAmount == 0
                && String.IsNullOrEmpty(m_UnitOfMeasure)
                && String.IsNullOrEmpty(m_CommodityCode)
                && m_Quantity == 0
                && m_UnitCost == 0
                && String.IsNullOrEmpty(m_Description)
                && String.IsNullOrEmpty(m_ProductCode)
                && String.IsNullOrEmpty(m_Name)
                && m_TransID == 0
                && m_ID == 0
                && m_UID == null
                )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
