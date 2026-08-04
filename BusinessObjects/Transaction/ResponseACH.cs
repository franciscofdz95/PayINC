using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for TransactionResponse
/// </summary>

namespace PaymentXP.BusinessObjects
{
    public class ResponseACH
    {
        private string m_TransID = string.Empty;
        private string m_RecurID = string.Empty;
        private string m_ScheduleDescription = string.Empty;
        private string m_ReferenceNumber = string.Empty;
        private Decimal m_Amount;
        private DateTime m_PostedDate = DateTime.Now;
        private string m_Message = string.Empty;
        private int m_Success = 3;
        private string m_Status = "CANCEL";
        private string m_Action = "";

        private string m_RoutingNumber = string.Empty;
        private string m_AccountNumber = string.Empty;
        private string m_CustomerName = string.Empty;
        private string m_CustomerID = string.Empty;
        private string m_BillingFirstName = string.Empty;
        private string m_BillingLastName = string.Empty;
        private string m_BillingAddress = string.Empty;
        private string m_BillingCity = string.Empty;
        private string m_BillingState = string.Empty;
        private string m_BillingZip = string.Empty;
        private string m_BillingCountry = string.Empty;
        private string m_BillingPhone = string.Empty;
        private string m_BillingFax = string.Empty;
        private string m_BillingEmail = string.Empty;


        private string m_CustomInfo1 = string.Empty;
        private string m_CustomInfo2 = string.Empty;
        private string m_CustomInfo3 = string.Empty;
        private string m_CustomInfo4 = string.Empty;
        private string m_CustomInfo5 = string.Empty;
        private string m_CustomInfo6 = string.Empty;
        private string m_CustomInfo7 = string.Empty;
        private string m_CustomInfo8 = string.Empty;
        private string m_CustomInfo9 = string.Empty;
        private string m_CustomInfo10 = string.Empty;
        private string m_CustomInfo11 = string.Empty;
        private string m_CustomInfo12 = string.Empty;
        private string m_CustomInfo13 = string.Empty;
        private string m_CustomInfo14 = string.Empty;
        private string m_CustomInfo15 = string.Empty;
        private string m_CustomInfo16 = string.Empty;
        private string m_CustomInfo17 = string.Empty;
        private string m_CustomInfo18 = string.Empty;
        private string m_CustomInfo19 = string.Empty;
        private string m_CustomInfo20 = string.Empty;

        private int m_TransStatusID;
        private string m_TransStatus = string.Empty;
        private TransactionType m_TransType;
        //private DateTime m_SettleDate;
        private string m_VoidDate;
        //private DateTime m_RefundDate;

        private Dictionary<string, string> m_diCustom = null;



        public string TransID
        {
            get { return m_TransID; }
            set { m_TransID = value; }
        }

        public string RoutingNumber
        {
            get { return m_RoutingNumber; }
            set { m_RoutingNumber = value; }
        }

        public string AccountNumber
        {
            get { return m_AccountNumber; }
            set { m_AccountNumber = value; }
        }

        public string Action
        {
            get { return m_Action; }
            set { m_Action = value; }
        }

        public string RecurID
        {
            get { return m_RecurID; }
            set { m_RecurID = value; }
        }

        public string ReferenceNumber
        {
            get { return m_ReferenceNumber; }
            set { m_ReferenceNumber = value; }
        }

        public DateTime PostedDate
        {
            get { return m_PostedDate; }
            set { m_PostedDate = value; }
        }

        public string Message
        {
            get { return m_Message; }
            set { m_Message = value; }
        }

        public Decimal Amount
        {
            get { return m_Amount; }
            set { m_Amount = value; }
        }

        public string ScheduleDescription
        {
            get { return m_ScheduleDescription; }
            set { m_ScheduleDescription = value; }
        }

        public int Success
        {
            get { return m_Success; }
            set
            {
                m_Success = value;

                switch (m_Success)
                {
                    case 0:
                        m_Status = "DENIED";
                        break;
                    case 1:
                        m_Status = "APPROVED";
                        break;
                    case 2:
                        m_Status = "TIMEOUT";
                        break;
                    case 3:
                        m_Status = "CANCEL";
                        break;
                    case 19:
                        m_Status = "DECLINED";
                        break;
                    case 33:
                        m_Status = "REVIEW";
                        break;
                    default:
                        m_Status = "TIMEOUT";
                        break;
                }

            }
        }

        public string Status
        {
            get { return m_Status; }
            set { m_Status = value; }
        }

        public string CustomerName
        {
            get { return m_CustomerName; }
            set { m_CustomerName = value; }
        }

        public string CustomerID
        {
            get { return m_CustomerID; }
            set { m_CustomerID = value; }
        }

        public string BillingFirstName
        {
            get
            {
                return m_BillingFirstName;
            }
            set
            {
                m_BillingFirstName = value;
            }
        }

        public string BillingLastName
        {
            get
            {
                return m_BillingLastName;
            }
            set
            {
                m_BillingLastName = value;
            }
        }

        public string BillingAddress
        {
            get
            {
                return m_BillingAddress;
            }
            set
            {

                m_BillingAddress = value;
            }
        }

        public string BillingCity
        {
            get
            {
                return m_BillingCity;
            }
            set
            {
                m_BillingCity = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingState
        {
            get
            {
                return m_BillingState;
            }
            set
            {
                m_BillingState = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingZip
        {
            get
            {
                return m_BillingZip;
            }
            set
            {
                //m_BillingZip = m_FDRutil.MakeIntoNumeric(value);
                m_BillingZip = value;
            }
        }

        public string BillingCountry
        {
            get
            {
                return m_BillingCountry;
            }
            set
            {
                m_BillingCountry = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingPhone
        {
            get
            {
                return m_BillingPhone;
            }
            set
            {
                m_BillingPhone = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string BillingFax
        {
            get
            {
                return m_BillingFax;
            }
            set
            {
                m_BillingFax = value;
            }
        }

        public string BillingEmail
        {
            get
            {
                return m_BillingEmail;
            }
            set
            {
                m_BillingEmail = string.IsNullOrEmpty(value) ? string.Empty : value;
            }
        }

        public string CustomInfo1
        {
            get { return m_CustomInfo1; }
            set { m_CustomInfo1 = value; }
        }

        public string CustomInfo2
        {
            get { return m_CustomInfo2; }
            set { m_CustomInfo2 = value; }
        }

        public string CustomInfo3
        {
            get { return m_CustomInfo3; }
            set { m_CustomInfo3 = value; }
        }

        public string CustomInfo4
        {
            get { return m_CustomInfo4; }
            set { m_CustomInfo4 = value; }
        }

        public string CustomInfo5
        {
            get { return m_CustomInfo5; }
            set { m_CustomInfo5 = value; }
        }

        public string CustomInfo6
        {
            get { return m_CustomInfo6; }
            set { m_CustomInfo6 = value; }
        }

        public string CustomInfo7
        {
            get { return m_CustomInfo7; }
            set { m_CustomInfo7 = value; }
        }

        public string CustomInfo8
        {
            get { return m_CustomInfo8; }
            set { m_CustomInfo8 = value; }
        }

        public string CustomInfo9
        {
            get { return m_CustomInfo9; }
            set { m_CustomInfo9 = value; }
        }

        public string CustomInfo10
        {
            get { return m_CustomInfo10; }
            set { m_CustomInfo10 = value; }
        }

        public string CustomInfo11
        {
            get { return m_CustomInfo11; }
            set { m_CustomInfo11 = value; }
        }

        public string CustomInfo12
        {
            get { return m_CustomInfo12; }
            set { m_CustomInfo12 = value; }
        }

        public string CustomInfo13
        {
            get { return m_CustomInfo13; }
            set { m_CustomInfo13 = value; }
        }

        public string CustomInfo14
        {
            get { return m_CustomInfo14; }
            set { m_CustomInfo14 = value; }
        }

        public string CustomInfo15
        {
            get { return m_CustomInfo15; }
            set { m_CustomInfo15 = value; }
        }

        public string CustomInfo16
        {
            get { return m_CustomInfo16; }
            set { m_CustomInfo16 = value; }
        }

        public string CustomInfo17
        {
            get { return m_CustomInfo17; }
            set { m_CustomInfo17 = value; }
        }

        public string CustomInfo18
        {
            get { return m_CustomInfo18; }
            set { m_CustomInfo18 = value; }
        }

        public string CustomInfo19
        {
            get { return m_CustomInfo19; }
            set { m_CustomInfo19 = value; }
        }

        public string CustomInfo20
        {
            get { return m_CustomInfo20; }
            set { m_CustomInfo20 = value; }
        }

        public int TransStatusID
        {
            set { m_TransStatusID = value; }
            get { return m_TransStatusID; }
        }

        public string TransStatus
        {
            get { return m_TransStatus; }
            set { m_TransStatus = value; }
        }

        private TransTypeID m_TransTypeID = TransTypeID.None;

        public TransTypeID TransTypeID
        {
            get { return m_TransTypeID; }
            set { m_TransTypeID = value; }
        }

        public TransactionType TransType
        {
            get { return m_TransType; }
            set { m_TransType = value; }
        }

        public string VoidDate
        {
            get { return m_VoidDate; }
            set { m_VoidDate = value; }
        }

        //public DateTime SettleDate
        //{
        //    get { return m_SettleDate; }
        //    set { m_SettleDate = value; }
        //}

        //public DateTime RefundDate
        //{
        //    get { return m_RefundDate; }
        //    set { m_RefundDate = value; }
        //}

        public string GetTransactionResponse()
        {

            return this.ToString() +
                    "TransTypeID =" + Convert.ToInt32(this.m_TransTypeID).ToString() + "&" +
                    "VoidDate=" + this.m_VoidDate + "&" +
                    "TransactionStatusID=" + this.m_TransStatusID + "&";
        }

        public string GetTransactionResponseRecurring()
        {
            return this.ToString() + "RecurID=" + this.m_RecurID;
        }

        public override string ToString()
        {
            return "PostedDate=" + this.m_PostedDate + "&" +
                    "StatusID=" + this.m_Success + "&" +
                    "TransactionID=" + this.m_TransID + "&" +
                    "ReferenceNumber=" + this.m_ReferenceNumber + "&" +
                    "TransactionAmount=" + this.m_Amount.ToString("#0.00") + "&" +
                    "Message=" + System.Web.HttpUtility.UrlEncode(this.m_Message) + "&" +
                    "Status=" + this.m_Status + "&" +
                    "CustomerName=" + this.m_CustomerName + "&" +
                    "BillingNameFirst=" + this.m_BillingFirstName + "&" +
                    "BillingNameLast=" + this.m_BillingLastName + "&" +
                    "BillingAddress=" + this.m_BillingAddress + "&" +
                    "BillingCity=" + this.m_BillingCity + "&" +
                    "BillingState=" + this.m_BillingState + "&" +
                    "BillingZip=" + this.m_BillingZip + "&" +
                    "BillingCountry=" + this.m_BillingCountry + "&" +
                    "BillingPhone=" + this.m_BillingPhone + "&" +
                    "BillingFax=" + this.m_BillingFax + "&" +
                    "BillingEmail=" + this.m_BillingEmail + "&" +
                    "CustomerID=" + this.m_CustomerID + "&" +
                    "RoutingNumber=" + this.m_RoutingNumber + "&" +
                    "AccountNumber=" + this.m_AccountNumber + "&" +
                    "Action=" + this.m_Action + "&" +
                    "CustomInfo1=" + this.m_CustomInfo1 + "&" +
                    "CustomInfo2=" + this.m_CustomInfo2 + "&" +
                    "CustomInfo3=" + this.m_CustomInfo3 + "&" +
                    "CustomInfo4=" + this.m_CustomInfo4 + "&" +
                    "CustomInfo5=" + this.m_CustomInfo5 + "&" +
                    "CustomInfo6=" + this.m_CustomInfo6 + "&" +
                    "CustomInfo7=" + this.m_CustomInfo7 + "&" +
                    "CustomInfo8=" + this.m_CustomInfo8 + "&" +
                    "CustomInfo9=" + this.m_CustomInfo9 + "&" +
                    "CustomInfo10=" + this.m_CustomInfo10 + "&" +
                    "CustomInfo11=" + this.m_CustomInfo11 + "&" +
                    "CustomInfo12=" + this.m_CustomInfo12 + "&" +
                    "CustomInfo13=" + this.m_CustomInfo13 + "&" +
                    "CustomInfo14=" + this.m_CustomInfo14 + "&" +
                    "CustomInfo15=" + this.m_CustomInfo15 + "&" +
                    "CustomInfo16=" + this.m_CustomInfo16 + "&" +
                    "CustomInfo17=" + this.m_CustomInfo17 + "&" +
                    "CustomInfo18=" + this.m_CustomInfo18 + "&" +
                    "CustomInfo19=" + this.m_CustomInfo19 + "&" +
                    "CustomInfo20=" + this.m_CustomInfo20 + "&";


        }


        //private int m_Success;
        //private string m_Status = string.Empty;


        //public int Success
        //{
        //    get { return m_Success; }
        //    set
        //    {
        //        m_Success = value;

        //        switch (m_Success)
        //        {
        //            case 0:
        //                m_Status = "DENIED";
        //                break;
        //            case 1:
        //                m_Status = "APPROVED";
        //                break;
        //            case 2:
        //                m_Status = "TIMEOUT";
        //                break;
        //            case 3:
        //                m_Status = "CANCEL";
        //                break;
        //            default:
        //                m_Status = "TIMEOUT";
        //                break;
        //        }

        //    }
        //}


        //public string Status
        //{
        //    get { return m_Status; }
        //}






    }
}