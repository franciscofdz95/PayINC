using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class AchReturn:AchTransaction
    {
        long m_ReturnID = 0;
        long m_JournalID;
        string m_ReSubmitDate;
        string m_TransType;
        string m_ReasonCode;
        string m_ReasonDesc;

        string m_AddenCode;
        string m_AddenInfo;
        string m_OrigTrace;
        string m_OrigRDFI;
        string m_Trace;
        string m_SettleDate;
        string m_Comments;
        string m_Type;
        string m_Processdate;
        long m_Batchid;
        string m_Source;
        string m_Printed;
        string m_ReturnType;
        string m_ReturnStatus;
        string m_FeeApplied;
        string m_PaidOutID;
        string m_EncryptAccountNo;
        DateTime m_ReturnDate;

        string m_CorrectedAccountNumber = string.Empty;
        string m_MaskedCorrectedAccountNumber = string.Empty;
        string m_CorrectedRoutingNumber = string.Empty;
        string m_CorrectedTransType = string.Empty;

        public long ReturnID
        {
            get { return m_ReturnID; }
            set { m_ReturnID = value; }
        }
        public long JournalID
        {
            get { return m_JournalID; }
            set { m_JournalID = value; }
        }
   
        public string ReSubmitDate
        {
            get { return m_ReSubmitDate; }
            set { m_ReSubmitDate = value; }
        }

        public string TransType
        {
            get { return m_TransType; }
            set { m_TransType = value; }
        }
        public string ReasonCode
        {
            get { return m_ReasonCode; }
            set { m_ReasonCode = value; }
        }
        public string ReasonDesc
        {
            get { return m_ReasonDesc; }
            set { m_ReasonDesc = value; }
        }
        
        public string AddenCode
        {
            get { return m_AddenCode; }
            set { m_AddenCode = value; }
        }
        public string AddenInfo
        {
            get { return m_AddenInfo; }
            set { m_AddenInfo = value; }
        }
        public string OrigTrace
        {
            get { return m_OrigTrace; }
            set { m_OrigTrace = value; }
        }
        public string OrigRDFI
        {
            get { return m_OrigRDFI; }
            set { m_OrigRDFI = value; }
        }
        public string Trace
        {
            get { return m_Trace; }
            set { m_Trace = value; }
        }
        public string SettleDate
        {
            get { return m_SettleDate; }
            set { m_SettleDate = value; }
        }
 
        public string Comments
        {
            get { return m_Comments; }
            set { m_Comments = value; }
        }
        public string Type
        {
            get { return m_Type; }
            set { m_Type = value; }
        }
      
        public string Processdate
        {
            get { return m_Processdate; }
            set { m_Processdate = value; }
        }
        public long Batchid
        {
            get { return m_Batchid; }
            set { m_Batchid = value; }
        }
        public string Source
        {
            get { return m_Source; }
            set { m_Source = value; }
        }
        public string Printed
        {
            get { return m_Printed; }
            set { m_Printed = value; }
        }
        public string ReturnType
        {
            get { return m_ReturnType; }
            set { m_ReturnType = value; }
        }
        public string ReturnStatus
        {
            get { return m_ReturnStatus; }
            set { m_ReturnStatus = value; }
        }
        public string FeeApplied
        {
            get { return m_FeeApplied; }
            set { m_FeeApplied = value; }
        }
        public string PaidOutID
        {
            get { return m_PaidOutID; }
            set { m_PaidOutID = value; }
        }
        public string EncryptAccountNo
        {
            get { return m_EncryptAccountNo; }
            set { m_EncryptAccountNo = value; }
        }
        public DateTime ReturnDate
        {
            get { return m_ReturnDate; }
            set { m_ReturnDate = value; }
        }

        public string CorrectedAccountNumber
        {
            get { return m_CorrectedAccountNumber; }
            set { m_CorrectedAccountNumber = value; }
        }
        public string MaskedCorrectedAccountNumber
        {
            get { return m_MaskedCorrectedAccountNumber; }
            set { m_MaskedCorrectedAccountNumber = value; }
        }
        public string CorrectedRoutingNumber
        {
            get { return m_CorrectedRoutingNumber; }
            set { m_CorrectedRoutingNumber = value; }
        }

        public string CorrectedTransType
        {
            get { return m_CorrectedTransType; }
            set { m_CorrectedTransType = value; }
        }

        

        public override bool Validate()
        {
            bool perform = false;
            perform = this.ValidateRequiredFields();

            return perform;
        }

        public override bool ValidateRequiredFields()
        {
            string strError = string.Empty;

            if (this.MerchantID == string.Empty || this.MerchantID == null)
                strError += "Merchant ID is required. ";

            if (this.RoutingNumber == string.Empty || this.RoutingNumber == null)
                strError += "Route Number is required. ";

            if (this.AccountNumber == string.Empty || this.AccountNumber == null)
                strError += "Account Number is required. ";

            if (this.AccountNumber != string.Empty)
                if (this.AccountNumber.Length > 17)
                    strError += "Account No is too long. ";

            if (this.AccountNumber != string.Empty)
                if (!DataHandler.IsNumeric(this.AccountNumber))
                    strError += "Account No is a numeric field. ";

            if (this.RoutingNumber != string.Empty)
                if (this.RoutingNumber.Length > 9)
                    strError += "RoutingNumber is too long. ";

            if (this.RoutingNumber != string.Empty)
                if (!DataHandler.IsNumeric(this.RoutingNumber))
                    strError += "Routing Number is a numeric field. ";


            if (strError != string.Empty)
            {
                TransactionResponse.Success = 0;
                TransactionResponse.Message = strError;
                return false;
            }
                
            return true;
        }

    }
}
