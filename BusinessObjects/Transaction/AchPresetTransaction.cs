using System;
using System.Data;
using System.Configuration;

/// <summary>
/// Summary description for RecurringAchTransaction
/// </summary>
namespace PaymentXP.BusinessObjects
{
    public class AchPresetTransaction : AchTransaction
    {

        private bool m_IsEnabled;
        private decimal m_LastTransactionAmount = 0;
        private DateTime m_LastTransactionDate;
        private string m_LastTransactionDesc = string.Empty;
        //private int m_PresetID = 0;

        public AchPresetTransaction()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public AchPresetTransaction(string merchantID, string merchantkey, string referencenumber,
            Decimal amount, string routingnumber, string accountnumber, string accountname,
            BankAccountType bankaccounttype, TransactionType transtype,string nextprocessdate,
            CheckType checktype, string description,string customerid,string customername)
            : base(merchantID, merchantkey, referencenumber,
            amount, routingnumber, accountnumber,
            accountname, bankaccounttype, transtype, nextprocessdate,
            checktype, description, string.Empty)
        {
            this.CustomerID = customerid;
            this.CustomerName = customername;
        }


        


          

        public bool IsEnabled
        {
            get { return m_IsEnabled; }
            set { m_IsEnabled = value; }
        }

        public decimal LastTransactionAmount
        {
            get { return m_LastTransactionAmount; }
            set { m_LastTransactionAmount = value; }
        }

        public DateTime LastTransactionDate
        {
            get { return m_LastTransactionDate; }
            set { m_LastTransactionDate = value; }
        }

        public string LastTransactionDesc
        {
            get { return m_LastTransactionDesc; }
            set { m_LastTransactionDesc = value; }
        }
        //public int PresetID
        //{
        //    get { return m_PresetID; }
        //    set { m_PresetID = value; }
        //}
        
        public override bool Validate()
        {
            bool perform = false;

            perform = this.ValidateRequiredFields();


            return perform;

        }

        
    }
}