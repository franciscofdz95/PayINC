
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class InvoiceDetails
    {

        string m_Description = string.Empty;
        string m_InvoiceDetailUID = string.Empty;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;

        int m_InvoiceID;
        int m_ItemID;
        int m_Quantity = 0;
        int m_InvoiceDetailID;

        decimal m_UnitCost = 0.0M;
        //decimal m_Tax = 0.0M;
        decimal m_LineTotal = 0.0M;
        decimal m_ShippingCost = 0.0M;

        DateTime m_DateCreated;
        DateTime m_DateUpdated;
        DateTime m_DeletedDate;

        //Properties

        public string InvoiceDetailUID
        {
            get { return m_InvoiceDetailUID; }
            set { m_InvoiceDetailUID = value; }
        }

        public string Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }

        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }

        public int InvoiceID
        {
            get { return m_InvoiceID; }
            set { m_InvoiceID = value; }
        }

        public int InvoiceDetailID
        {
            get { return m_InvoiceDetailID; }
            set { m_InvoiceDetailID = value; }
        }

        public int ItemID
        {
            get { return m_ItemID; }
            set { m_ItemID = value; }
        }

        public int Quantity
        {
            get { return m_Quantity; }
            set { m_Quantity = value; }
        }

        public decimal UnitCost
        {
            get { return m_UnitCost; }
            set { m_UnitCost = value; }
        }

        public decimal ShippingCost
        {
            get { return m_ShippingCost; }
            set { m_ShippingCost = value; }
        }

        public decimal LineTotal
        {
            get { return m_LineTotal; }
            set { m_LineTotal = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }

        public DateTime DeletedDate
        {
            get { return m_DeletedDate; }
            set { m_DeletedDate = value; }
        }
    }
}
