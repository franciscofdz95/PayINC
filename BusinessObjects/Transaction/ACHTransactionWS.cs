using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

using PaymentXP.BusinessObjects.FDR;

namespace PaymentXP.BusinessObjects
{
    public class ACHTransactionWS 
    {
        string m_UID;
        string m_MerchantID;
        string m_MerchantKey;
        string m_MerchantName;
        string m_Action = string.Empty;

        long m_TransID;
        int m_StatusID = 0; //Default status open
        string m_StatusName = string.Empty;

        string m_TransTypeID = string.Empty;


        decimal m_Amount;
        string m_ReferenceNumber;
        string m_Description = string.Empty;
        string m_CompanyName = string.Empty;
        DateTime m_PostedDate;

        string m_Email = string.Empty;

        string m_CustomerID = string.Empty;
        string m_CustomerName = string.Empty;
        

        //ACH
        int m_AchID;
        string m_AccountNumber = string.Empty;
        string m_MaskedAccountNumber = string.Empty;
        string m_RoutingNumber = string.Empty;
        string m_AccountName = string.Empty;
        string m_Secc = string.Empty;
        string m_NextProcessDate = string.Empty;
        string m_CheckNumber = string.Empty;
        string m_ClientID = string.Empty;
        CheckType m_CheckType;

        int m_ReturnID;
        DateTime m_ReturnDate;
        string m_ReturnReasonCode = string.Empty;
        string m_ReturnReasonDesc = string.Empty;
        

        DateTime m_DateCreated;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;


        public ACHTransactionWS()
        { }


        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }        
        public string MerchantID
        {
            get { return m_MerchantID; }
            set { m_MerchantID = value; }
        }
        public int AchID
        {
            get { return m_AchID; }
            set { m_AchID = value; }
        }
        public string MerchantKey
        {
            get { return m_MerchantKey; }
            set { m_MerchantKey = value; }
        }
        public string MerchantName
        {
            get { return m_MerchantName; }
            set { m_MerchantName = value; }
        }

     
        public string Action
        {
            get { return m_Action; }

            set { m_Action = value; }
        }

        public long TransID
        {
            get
            {
                return m_TransID;
            }
            set
            {
                m_TransID = value;
            }
        }

        public int StatusID
        {
            get
            {
                return m_StatusID;
            }
            set
            {
                m_StatusID = value;
            }
        }

        public string StatusName
        {
            get { return m_StatusName; }

            set { m_StatusName = value; }
        }

       
        public decimal Amount
        {
            get
            {
                return m_Amount;
            }
            set
            {
                m_Amount = value;
            }
        }

        public string ReferenceNumber
        {
            get
            {
                return m_ReferenceNumber;
            }
            set
            {
                m_ReferenceNumber = value;
            }
        }

        public string Description
        {
            get
            {
                return m_Description;
            }
            set
            {
                m_Description = value;
            }
        }

        public string CompanyName
        {
            get
            {
                return m_CompanyName;
            }
            set
            {
                m_CompanyName = value;
            }
        }


        public DateTime PostedDate
        {
            get { return m_PostedDate; }
            set { m_PostedDate = value; }
        }

        public string AccountNumber
        {
            get
            {
                return m_AccountNumber;
            }
            set
            {
                m_AccountNumber = value;
            }
        }

        public string MaskedAccountNumber
        {
            get
            {
                return m_MaskedAccountNumber;
            }
            set
            {
                m_MaskedAccountNumber = value;
            }
        }

        public string RoutingNumber
        {
            get
            {
                return m_RoutingNumber;
            }
            set
            {
                m_RoutingNumber = value;
            }
        }

        public string AccountName
        {
            get
            {
                return m_AccountName;
            }
            set
            {
                m_AccountName = value;
            }
        }

        public string TransTypeID
        {
            get
            {
                return m_TransTypeID;
            }
            set { m_TransTypeID = value; }

        }


        public int ReturnID
        {
            get
            {
                return m_ReturnID;
            }
            set { m_ReturnID = value; }

        }
        public DateTime ReturnDate
        {
            get
            {
                return m_ReturnDate;
            }
            set { m_ReturnDate = value; }

        }
        public string ReturnReasonCode
        {
            get
            {
                return m_ReturnReasonCode;
            }
            set { m_ReturnReasonCode = value; }

        }
        public string ReturnReasonDesc
        {
            get
            {
                return m_ReturnReasonDesc;
            }
            set { m_ReturnReasonDesc = value; }

        }


        public string Secc
        {
            get
            {
                if (m_Secc == string.Empty)
                {
                    switch (m_CheckType)
                    {
                        case CheckType.Business:
                            m_Secc = "CCD";
                            break;
                        case CheckType.Personal:
                            m_Secc = "PPD";
                            break;
                        default:
                            m_Secc = "PPD";
                            break;
                    }
                }
                return m_Secc;
            }
            set
            {
                m_Secc = value;
            }
        }

        public string NextProcessDate
        {
            get
            {
                return m_NextProcessDate;
            }
            set
            {
                m_NextProcessDate = value;
            }
        }

        
        public string Email
        {
            get { return m_Email; }
            set { m_Email = value; }
        }
       
        public string CustomerID
        {
            get
            {
                return m_CustomerID;
            }
            set
            {
                m_CustomerID = value;
            }
        }

        public string CustomerName
        {
            get { return m_CustomerName; }
            set { m_CustomerName = value; }
        }

        public string CheckNumber
        {
            get
            {
                return m_CheckNumber;
            }
            set
            {
                m_CheckNumber = value;
            }
        }

        public string ClientID
        {
            get
            {
                return m_ClientID;
            }
            set
            {
                m_ClientID = value;
            }
        }
               
        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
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

        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }



    }
}
