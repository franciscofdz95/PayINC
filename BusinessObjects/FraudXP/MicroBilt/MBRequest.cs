using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum eMBRequestType : int
    {
        //rVd = 9999,
        //rVdPlus = 9998

        rVd = 101,
        rVdPlus = 102
    }

    public class MBRequest
    {

        public int MicroBiltRequestID { get; set; }
        public int ZID { get; private set; }
        public long TransID { get; private set; }
        public PaymentXP.BusinessObjects.FraudXPPaymentType paymentType { get; private set; }
        public string RoutingNumber { get; set; }
        public string AccountNumber { get; set; }
        public PaymentXP.BusinessObjects.BankAccountType accountType { get; set; }
        public decimal Amount { get; set; }
        public string LicenseNumber { get; set; }
        public string LicenseState { get; set; }
        public DateTime DateCreated { get; private set; }
        public eMBRequestType RequestType { get; set; }
        public string ContactFirstName { get; set; }
        public string ContactLastName { get; set; }
        public string ContactAddress { get; set; }
        public string ContactCity { get; set; }
        public string ContactState { get; set; }
        public string ContactCountry { get; set; }
        public string ContactPhoneNumber { get; set; }
        public string ContactPhoneType { get; set; }
        public string RequestXML { get; set; }

        public MBRequest(int ZID, long TransID, FraudXPPaymentType paymentType)
        {
            this.ZID = ZID;
            this.TransID = TransID;
            this.paymentType = paymentType;
        }


        /// <summary>
        /// Tier 1 = Basic
        /// Tier 2 = rVD
        /// Tier 3 = rVD+
        /// </summary>
        public eFraudXPCost FraudXPCostID { get; set; }

        public int CheckNumber { get; set; }

        public string ContactZip { get; set; }
    }
}
