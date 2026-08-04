using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace PaymentXP.BusinessObjects
{

    public class AchTransaction : Transaction, iAch
    {
        AchTransaction AchTransactionClone = null;

        int m_AchID;
        string m_AccountNumber = string.Empty;
        string m_MaskedAccountNumber = string.Empty;
        string m_RoutingNumber = string.Empty;
        string m_AccountName = string.Empty;
        BankAccountType m_BankAccountType;
        TransactionType m_TransactionType;
        string m_Secc = string.Empty;
        string m_NextProcessDate = string.Empty;
        string m_CheckNumber = string.Empty;
        string m_ClientID = string.Empty;
        CheckType m_CheckType;
        int m_OriginID = 19;
        string m_Origin = string.Empty;
        string m_DateProcessed = string.Empty;

        private string m_TransactionStatus = "";
        private string m_ResponseMsg = "";
        string m_SSLProtocol = string.Empty;
        string m_SSLCipher = string.Empty;
        string m_AkamaiSessionID = string.Empty;

        ResponseACH m_TransactionResponse = new ResponseACH();

        public AchTransaction()
        {

        }


        public AchTransaction(string merchantID, string merchantkey, string referencenumber,
            Decimal amount, string routingnumber, string accountnumber, string accountname,
            BankAccountType bankaccounttype, TransactionType transtype, string nextprocessdate,
            CheckType checktype, string description, string checknumber)
        {
            this.MerchantID = merchantID;
            this.MerchantKey = merchantkey;
            this.ReferenceNumber = referencenumber;
            this.TransactionResponse.ReferenceNumber = referencenumber;
            this.TransactionResponse.Amount = amount;
            this.Amount = amount;
            this.RoutingNumber = routingnumber;
            this.AccountNumber = accountnumber;
            this.AccountName = accountname;
            this.BankAccountType = bankaccounttype;
            this.Description = description;
            this.CheckNumber = checknumber;
            this.CheckType = checktype;
            this.TransactionType = transtype;
            this.NextProcessDate = DataHandler.ParseMMDDYYDate(nextprocessdate);

        }
        public AchTransaction(string merchantID, string merchantkey, string referencenumber,
            Decimal amount, string routingnumber, string accountnumber, string accountname,
            BankAccountType bankaccounttype, TransactionType transtype, string nextprocessdate,
            CheckType checktype, string description, string checknumber, string customerid)
        {
            this.MerchantID = merchantID;
            this.MerchantKey = merchantkey;
            this.ReferenceNumber = referencenumber;
            this.TransactionResponse.ReferenceNumber = referencenumber;
            this.TransactionResponse.Amount = amount;
            this.Amount = amount;
            this.RoutingNumber = routingnumber;
            this.AccountNumber = accountnumber;
            this.AccountName = accountname;
            this.BankAccountType = bankaccounttype;
            this.Description = description;
            this.CheckNumber = checknumber;
            this.CheckType = checktype;
            this.TransactionType = transtype;
            this.NextProcessDate = DataHandler.ParseMMDDYYDate(nextprocessdate);
            this.CustomerID = customerid;
        }
        public AchTransaction(string merchantID, string merchantkey, string referencenumber,
            Decimal amount, string routingnumber, string accountnumber, string accountname,
            BankAccountType bankaccounttype, TransactionType transtype, string nextprocessdate,
            CheckType checktype, string description, string checknumber, string customerid, string dateprocessed)
        {
            this.MerchantID = merchantID;
            this.MerchantKey = merchantkey;
            this.ReferenceNumber = referencenumber;
            this.TransactionResponse.ReferenceNumber = referencenumber;
            this.TransactionResponse.Amount = amount;
            this.Amount = amount;
            this.RoutingNumber = routingnumber;
            this.AccountNumber = accountnumber;
            this.AccountName = accountname;
            this.BankAccountType = bankaccounttype;
            this.Description = description;
            this.CheckNumber = checknumber;
            this.CheckType = checktype;
            this.TransactionType = transtype;
            this.NextProcessDate = DataHandler.ParseMMDDYYDate(nextprocessdate);
            this.DateProcessed = DataHandler.ParseMMDDYYDate(dateprocessed);
            this.CustomerID = customerid;

        }

        public int AchID
        {
            get { return m_AchID; }
            set { m_AchID = value; }
        }


        public string Origin { get { return m_Origin; } set { m_Origin = value; } }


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

        public BankAccountType BankAccountType
        {
            get { return m_BankAccountType; }
            set { m_BankAccountType = value; }
        }

        public TransactionType TransactionType
        {
            get { return m_TransactionType; }
            set { m_TransactionType = value; }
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

        public override TransTypeID TransTypeID
        {
            get
            {
                if (m_BankAccountType == BankAccountType.None && m_TransactionType == TransactionType.None)
                    m_TransTypeID = TransTypeID.ACHCheckingDebit;
                else
                {
                    string transcode = "";

                    if (m_BankAccountType == BankAccountType.Checking)
                        transcode += "2";
                    else
                        transcode += "3";

                    if (m_TransactionType == TransactionType.Refund)
                        transcode += "2";
                    else
                        transcode += "7";

                    m_TransTypeID = (TransTypeID)Convert.ToInt32(transcode);
                }

                return m_TransTypeID;

            }
            set
            {
                m_TransTypeID = value;

                if (m_TransTypeID != TransTypeID.None)
                {
                    if (Convert.ToInt32(m_TransTypeID).ToString().Substring(1, 1) == "7")
                        m_TransactionType = TransactionType.Sale;
                    else
                        m_TransactionType = TransactionType.Refund;

                    if (Convert.ToInt32(m_TransTypeID).ToString().Substring(0, 1) == "2")
                        m_BankAccountType = BankAccountType.Checking;
                    else
                        m_BankAccountType = BankAccountType.Saving;

                }
            }

        }


        public CheckType CheckType
        {
            get
            {
                return m_CheckType;
            }
            set
            {
                m_CheckType = value;
            }

        }


        public int OriginID
        {
            get { return m_OriginID; }
            set { m_OriginID = value; }
        }

        public ResponseACH TransactionResponse
        {
            get { return m_TransactionResponse; }
            set { m_TransactionResponse = value; }
        }

        public string DateProcessed
        {
            get
            {
                return m_DateProcessed;
            }
            set
            {
                m_DateProcessed = value;
            }
        }

        /// <summary>
        /// this status is used primarily for ACH Guard for displaying the ACH Transaction Status
        /// </summary>
        public string TransactionStatus
        {
            get
            {
                switch (this.StatusID)
                {
                    case 0:
                        return "APPROVED";
                    case 19:
                        return "DECLINED";
                    case 33:
                        return "REVIEW";
                    default:
                        return "";
                }
            }
        }

        public string ResponseMsg
        {
            get
            {
                return this.m_ResponseMsg;
            }
            set
            {
                this.m_ResponseMsg = value;
            }
        }

        public string SSLProtocol
        {
            get { return this.m_SSLProtocol; }
            set { this.m_SSLProtocol = value; }
        }

        public string SSLCipher
        {
            get { return this.m_SSLCipher; }
            set { this.m_SSLCipher = value; }
        }

        public string AkamaiSessionID
        {
            get { return this.m_AkamaiSessionID; }
            set { this.m_AkamaiSessionID = value; }
        }

        public override bool Validate()
        {
            bool perform = false;
            string error = "";

            perform = this.ValidateRequiredFields();

            if (perform)
            {


                try
                {
                    if (this.Schedule != null)
                    {
                        if (!string.IsNullOrEmpty(this.Schedule.StartDate)
                            && CommonUtility.Util.IsValidDateTime(this.Schedule.StartDate)
                            && !string.IsNullOrEmpty(this.Schedule.EndDate)
                            && CommonUtility.Util.IsValidDateTime(this.Schedule.EndDate)
                            )
                        {
                            if (DateTime.Parse(this.Schedule.StartDate) > DateTime.Parse(this.Schedule.EndDate))
                            {
                                error = "StartDate cannot be after EndDate";
                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                }

                if (error != string.Empty)
                {
                    if (this.TransactionResponse != null)
                    {
                        this.TransactionResponse.Success = 0;
                        this.TransactionResponse.Message = error;
                    }
                    perform = false;
                }
            }


            return perform;
        }

        public override bool ValidateRequiredFields()
        {
            string error = string.Empty;


            if (this.MerchantID == string.Empty || this.MerchantID == null)
                error += "Merchant ID is required. ";

            if (this.MerchantKey == string.Empty || this.MerchantKey == null)
                error += "Merchant Key is required. ";

            if (this.RoutingNumber == string.Empty || this.RoutingNumber == null)
                error += "Route Number is required. ";

            if (this.AccountNumber == string.Empty || this.AccountNumber == null)
                error += "Account Number is required. ";

            if (this.Secc == "RCK" && (this.CheckNumber == string.Empty || this.CheckNumber == null))
                error += "Check Number is required for a Re-Presentment transaction. ";

            if (this.NextProcessDate != string.Empty)
                if (!DataHandler.IsDate(this.NextProcessDate))
                    error += "Invalid Process Date. ";

            if (this.AccountNumber != string.Empty)
                if (this.AccountNumber.Length > 17)
                    error += "Account No is too long. ";

            if (this.AccountNumber != string.Empty && this.AccountNumber.Substring(0, 1) != "*")
                if (!DataHandler.IsNumeric(this.AccountNumber))
                    error += "Account No is a numeric field. ";

            if (this.RoutingNumber != string.Empty)
            {
                if (this.RoutingNumber.Length != 9)
                    error += "RoutingNumber has to be 9 characters. ";
                else
                {
                    if (!DataHandler.IsNumeric(this.RoutingNumber))
                        error += "Routing Number is a numeric field. ";
                    else
                    {
                        if (!AchTransaction.ValidateCheckDigit(this.RoutingNumber))
                            error += "Invalid Routing Number (Check Digit Error).";
                    }

                }

            }

            if (this.Amount <= 0)
            {
                error += "Amount must be greater than $0.00. ";
            }


            if (this.CheckNumber != string.Empty)
                if (!DataHandler.IsNumeric(this.CheckNumber))
                    error += "Check Number is a numeric field. ";

            if (this.Merchant.RequiredIP && this.CustomerIP.Trim().Length == 0)
                error += "CUSTOMERIP, ";

            if (this.Merchant.RequiredReferenceNo && this.ReferenceNumber.Trim().Length == 0)
                error += "REFERENCENUMBER, ";

            if (this.Merchant.RequiredOrderDesc && this.ProductDesc.Trim().Length == 0)
                error += "PRODUCTDESC, ";

            if (this.Merchant.RequiredPurchaseNo && this.PurchaseCode.Trim().Length == 0)
                error += "PURCHASECODE, ";

            if (this.Merchant.RequiredShippingAmt && this.FreightAmount.Trim().Length == 0)
                error += "FREIGHTAMOUNT, ";

            if (this.Merchant.RequiredTaxAmt && this.TaxAmount.Trim().Length == 0)
                error += "TAXAMOUNT, ";

            if (this.Merchant.RequiredMDF1 && this.CustomInfo1.Trim().Length == 0)
                error += "CUSTOMINFO1, ";
            if (this.Merchant.RequiredMDF2 && this.CustomInfo2.Trim().Length == 0)
                error += "CUSTOMINFO2, ";
            if (this.Merchant.RequiredMDF3 && this.CustomInfo3.Trim().Length == 0)
                error += "CUSTOMINFO3, ";
            if (this.Merchant.RequiredMDF4 && this.CustomInfo4.Trim().Length == 0)
                error += "CUSTOMINFO4, ";
            if (this.Merchant.RequiredMDF5 && this.CustomInfo5.Trim().Length == 0)
                error += "CUSTOMINFO5, ";
            if (this.Merchant.RequiredMDF6 && this.CustomInfo6.Trim().Length == 0)
                error += "CUSTOMINFO6, ";
            if (this.Merchant.RequiredMDF7 && this.CustomInfo7.Trim().Length == 0)
                error += "CUSTOMINFO7, ";
            if (this.Merchant.RequiredMDF8 && this.CustomInfo8.Trim().Length == 0)
                error += "CUSTOMINFO8, ";
            if (this.Merchant.RequiredMDF9 && this.CustomInfo9.Trim().Length == 0)
                error += "CUSTOMINFO9, ";
            if (this.Merchant.RequiredMDF10 && this.CustomInfo10.Trim().Length == 0)
                error += "CUSTOMINFO10, ";
            if (this.Merchant.RequiredMDF11 && this.CustomInfo11.Trim().Length == 0)
                error += "CUSTOMINFO11, ";
            if (this.Merchant.RequiredMDF12 && this.CustomInfo12.Trim().Length == 0)
                error += "CUSTOMINFO12, ";
            if (this.Merchant.RequiredMDF13 && this.CustomInfo13.Trim().Length == 0)
                error += "CUSTOMINFO13, ";
            if (this.Merchant.RequiredMDF14 && this.CustomInfo14.Trim().Length == 0)
                error += "CUSTOMINFO14, ";
            if (this.Merchant.RequiredMDF15 && this.CustomInfo15.Trim().Length == 0)
                error += "CUSTOMINFO15, ";
            if (this.Merchant.RequiredMDF16 && this.CustomInfo16.Trim().Length == 0)
                error += "CUSTOMINFO16, ";
            if (this.Merchant.RequiredMDF17 && this.CustomInfo17.Trim().Length == 0)
                error += "CUSTOMINFO17, ";
            if (this.Merchant.RequiredMDF18 && this.CustomInfo18.Trim().Length == 0)
                error += "CUSTOMINFO18, ";
            if (this.Merchant.RequiredMDF19 && this.CustomInfo19.Trim().Length == 0)
                error += "CUSTOMINFO19, ";
            if (this.Merchant.RequiredMDF20 && this.CustomInfo20.Trim().Length == 0)
                error += "CUSTOMINFO20, ";
            //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions start
            if (this.Merchant.RequiredShippingAddress && this.ShippingAddress.Trim().Length == 0)
                error += "ShippingAddress, ";
            if (this.Merchant.RequiredShippingCity && this.ShippingCity.Trim().Length == 0)
                error += "ShippingCity, ";
            if (this.Merchant.RequiredShippingState && this.ShippingState.Trim().Length == 0)
                error += "ShippingState, ";
            if (this.Merchant.RequiredShippingZip && this.ShippingZip.Trim().Length == 0)
                error += "ShippingZip, ";
            if (this.Merchant.RequiredShippingCountry && this.ShippingCountry.Trim().Length == 0)
                error += "ShippingCountry, ";
            //added by koshlendra for PXP-4759 to make shipping address configurable on PXP-gatewayOptions end

            if (error != string.Empty)
            {
                TransactionResponse.Success = 0;
                TransactionResponse.Message = error;
                return false;
            }

            return true;

        }

        private static bool IsNumeric(string value)
        {
            try
            {
                long x = long.Parse(value);
            }
            catch
            {
                return false;
            }

            return true;
        }

        public static bool ValidateCheckDigit(string RoutingNumber)
        {
            string Weight = "37137137";
            int intSum = 0;
            int intMod = 0;

            if (IsNumeric(RoutingNumber) && RoutingNumber.Length == 9)
            {
                for (int i = 0; i < RoutingNumber.Length - 1; i++)
                {
                    intSum += Convert.ToInt32(RoutingNumber.Substring(i, 1)) * Convert.ToInt32(Weight.Substring(i, 1));
                }

                intMod = intSum % 10;

                if (intMod != 0)
                {
                    intMod = 10 - intMod;
                }

                if (RoutingNumber.Substring(8, 1) == Convert.ToString(intMod))
                    return true;
            }
            return false;
        }

        public void SetClone(AchTransaction myclone)
        {
            this.AchTransactionClone = (AchTransaction)myclone.MemberwiseClone();
        }

        public void CloneTransaction()
        {
            this.AchTransactionClone = (AchTransaction)this.MemberwiseClone();
        }

        public string GetChangedValues()
        {
            if (this.AchTransactionClone == null)
                return null;


            StringBuilder sb = new StringBuilder();


            sb.Append(this.LogIfDifferent("CustomerID", this.AchTransactionClone.CustomerID, this.CustomerID));

            sb.Append(this.LogIfDifferent("TransTypeID", Convert.ToInt32(this.AchTransactionClone.TransTypeID).ToString(), Convert.ToInt32(this.TransTypeID).ToString()));

            //sb.Append(this.LogIfDifferent("AccountNumber", this.AchTransactionClone.AccountNumber, this.AccountNumber));

            if (!string.IsNullOrEmpty(this.LogIfDifferent("AccountNumber", this.AchTransactionClone.AccountNumber, this.AccountNumber)))
            {
                sb.Append(CommonUtility.Formatting.GetLogItemFormatted("AccountNumber", this.AchTransactionClone.MaskedAccountNumber, this.MaskedAccountNumber));
            }


            sb.Append(this.LogIfDifferent("RoutingNumber", this.AchTransactionClone.RoutingNumber, this.RoutingNumber));
            sb.Append(this.LogIfDifferent("Description", this.AchTransactionClone.Description, this.Description));


            sb.Append(this.LogIfDifferent("Amount", CommonUtility.Formatting.FormatCurrency(this.AchTransactionClone.Amount), CommonUtility.Formatting.FormatCurrency(this.Amount)));

            sb.Append(this.LogIfDifferent("ReferenceNumber", this.AchTransactionClone.ReferenceNumber, this.ReferenceNumber));
            sb.Append(this.LogIfDifferent("ReferenceNumber", this.AchTransactionClone.ReferenceNumber, this.ReferenceNumber));
            sb.Append(this.LogIfDifferent("ProductDesc", this.AchTransactionClone.ProductDesc, this.ProductDesc));
            sb.Append(this.LogIfDifferent("PurchaseCode", this.AchTransactionClone.PurchaseCode, this.PurchaseCode));
            sb.Append(this.LogIfDifferent("FreightAmount", CommonUtility.Formatting.FormatCurrency(this.AchTransactionClone.FreightAmount), CommonUtility.Formatting.FormatCurrency(this.FreightAmount)));
            sb.Append(this.LogIfDifferent("TaxAmount", CommonUtility.Formatting.FormatCurrency(this.AchTransactionClone.TaxAmount), CommonUtility.Formatting.FormatCurrency(this.TaxAmount)));

            sb.Append(this.LogIfDifferent("BillingFirstName", this.AchTransactionClone.BillingFirstName, this.BillingFirstName));
            sb.Append(this.LogIfDifferent("BillingLastName", this.AchTransactionClone.BillingLastName, this.BillingLastName));
            sb.Append(this.LogIfDifferent("BillingAddress", this.AchTransactionClone.BillingAddress, this.BillingAddress));
            sb.Append(this.LogIfDifferent("BillingCity", this.AchTransactionClone.BillingCity, this.BillingCity));
            sb.Append(this.LogIfDifferent("BillingZip", this.AchTransactionClone.BillingZip, this.BillingZip));
            sb.Append(this.LogIfDifferent("BillingCountry", this.AchTransactionClone.BillingCountry, this.BillingCountry));
            sb.Append(this.LogIfDifferent("BillingPhone", this.AchTransactionClone.BillingPhone, this.BillingPhone));
            sb.Append(this.LogIfDifferent("BillingFax", this.AchTransactionClone.BillingFax, this.BillingFax));
            sb.Append(this.LogIfDifferent("BillingEmail", this.AchTransactionClone.BillingEmail, this.BillingEmail));
            sb.Append(this.LogIfDifferent("ShippingFirstName", this.AchTransactionClone.ShippingFirstName, this.ShippingFirstName));
            sb.Append(this.LogIfDifferent("ShippingLastName", this.AchTransactionClone.ShippingLastName, this.ShippingLastName));
            sb.Append(this.LogIfDifferent("ShippingAddress", this.AchTransactionClone.ShippingAddress, this.ShippingAddress));
            sb.Append(this.LogIfDifferent("ShippingCity", this.AchTransactionClone.ShippingCity, this.ShippingCity));
            sb.Append(this.LogIfDifferent("ShippingState", this.AchTransactionClone.ShippingState, this.ShippingState));
            sb.Append(this.LogIfDifferent("ShippingZip", this.AchTransactionClone.ShippingZip, this.ShippingZip));
            sb.Append(this.LogIfDifferent("ShippingCountry", this.AchTransactionClone.ShippingCountry, this.ShippingCountry));

            //schedule
            sb.Append(this.LogIfDifferent("OccurenceOption", this.AchTransactionClone.Schedule.OccurenceOption.ToString(), this.Schedule.OccurenceOption.ToString()));
            sb.Append(this.LogIfDifferent("MontlyOption", this.AchTransactionClone.Schedule.MontlyOption.ToString(), this.Schedule.MontlyOption.ToString()));
            sb.Append(this.LogIfDifferent("DayOfMonthOption", this.AchTransactionClone.Schedule.DayOfMonthOption.ToString(), this.Schedule.DayOfMonthOption.ToString()));
            sb.Append(this.LogIfDifferent("MonthOfYearOption", this.AchTransactionClone.Schedule.MonthOfYearOption.ToString(), this.Schedule.MonthOfYearOption.ToString()));
            sb.Append(this.LogIfDifferent("WeekdayOption", this.AchTransactionClone.Schedule.WeekdayOption.ToString(), this.Schedule.WeekdayOption.ToString()));
            sb.Append(this.LogIfDifferent("WeekOption", this.AchTransactionClone.Schedule.WeekOption.ToString(), this.Schedule.WeekOption.ToString()));
            sb.Append(this.LogIfDifferent("StartDate", CommonUtility.Formatting.FormatDate(this.AchTransactionClone.Schedule.StartDate), CommonUtility.Formatting.FormatDate(this.Schedule.StartDate)));
            sb.Append(this.LogIfDifferent("EndDate", CommonUtility.Formatting.FormatDate(this.AchTransactionClone.Schedule.EndDate), CommonUtility.Formatting.FormatDate(this.Schedule.EndDate)));
            sb.Append(this.LogIfDifferent("IsEndDate", this.AchTransactionClone.Schedule.IsEndDate.ToString(), this.Schedule.IsEndDate.ToString()));
            sb.Append(this.LogIfDifferent("ScheduleDate", CommonUtility.Formatting.FormatDate(this.AchTransactionClone.Schedule.ScheduleDate), CommonUtility.Formatting.FormatDate(this.Schedule.ScheduleDate)));
            sb.Append(this.LogIfDifferent("IsEnabled", this.AchTransactionClone.Schedule.IsEnabled.ToString(), this.Schedule.IsEnabled.ToString()));
            sb.Append(this.LogIfDifferent("ScheduleDescription", this.AchTransactionClone.Schedule.ScheduleDescription, this.Schedule.ScheduleDescription));

            sb.Append(this.LogIfDifferent("ScheduleDescription", this.AchTransactionClone.Schedule.ScheduleDescription, this.Schedule.ScheduleDescription));

            sb.Append(this.LogIfDifferent("CustomInfo1", this.AchTransactionClone.CustomInfo1, this.CustomInfo1));
            sb.Append(this.LogIfDifferent("CustomInfo2", this.AchTransactionClone.CustomInfo2, this.CustomInfo2));
            sb.Append(this.LogIfDifferent("CustomInfo3", this.AchTransactionClone.CustomInfo3, this.CustomInfo3));
            sb.Append(this.LogIfDifferent("CustomInfo4", this.AchTransactionClone.CustomInfo4, this.CustomInfo4));
            sb.Append(this.LogIfDifferent("CustomInfo5", this.AchTransactionClone.CustomInfo5, this.CustomInfo5));
            sb.Append(this.LogIfDifferent("CustomInfo6", this.AchTransactionClone.CustomInfo6, this.CustomInfo6));
            sb.Append(this.LogIfDifferent("CustomInfo7", this.AchTransactionClone.CustomInfo7, this.CustomInfo7));
            sb.Append(this.LogIfDifferent("CustomInfo8", this.AchTransactionClone.CustomInfo8, this.CustomInfo8));
            sb.Append(this.LogIfDifferent("CustomInfo9", this.AchTransactionClone.CustomInfo9, this.CustomInfo9));
            sb.Append(this.LogIfDifferent("CustomInfo10", this.AchTransactionClone.CustomInfo10, this.CustomInfo10));
            sb.Append(this.LogIfDifferent("CustomInfo11", this.AchTransactionClone.CustomInfo11, this.CustomInfo11));
            sb.Append(this.LogIfDifferent("CustomInfo12", this.AchTransactionClone.CustomInfo12, this.CustomInfo12));
            sb.Append(this.LogIfDifferent("CustomInfo13", this.AchTransactionClone.CustomInfo13, this.CustomInfo13));
            sb.Append(this.LogIfDifferent("CustomInfo14", this.AchTransactionClone.CustomInfo14, this.CustomInfo14));
            sb.Append(this.LogIfDifferent("CustomInfo15", this.AchTransactionClone.CustomInfo15, this.CustomInfo15));
            sb.Append(this.LogIfDifferent("CustomInfo16", this.AchTransactionClone.CustomInfo16, this.CustomInfo16));
            sb.Append(this.LogIfDifferent("CustomInfo17", this.AchTransactionClone.CustomInfo17, this.CustomInfo17));
            sb.Append(this.LogIfDifferent("CustomInfo18", this.AchTransactionClone.CustomInfo18, this.CustomInfo18));
            sb.Append(this.LogIfDifferent("CustomInfo19", this.AchTransactionClone.CustomInfo19, this.CustomInfo19));
            sb.Append(this.LogIfDifferent("CustomInfo20", this.AchTransactionClone.CustomInfo20, this.CustomInfo20));





            return sb.ToString();
        }

        public bool ValidateMerchantStatus()
        {
            string error = string.Empty;

            //if (this.Merchant.StatusUID.ToUpper() == Constants.QUEUESTATUS_MS_PENDING_CANCELLATION)
            //    error = " MERCHANT IS NOT ACTIVE;";

            if (error != string.Empty)
            {
                TransactionResponse.Success = 0;
                TransactionResponse.Message = error;
                return false;
            }

            return true;

        }
        
    }
}
