using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1081.Records
{
    public enum LocalTaxIncludedFlag
    {
        SalesTaxNotProvided = 0,
        LocalorSalesTaxAmount = 1,
        TaxExempt = 2,
    }

    public enum PurchaseIdentifierFormat : byte
    {
        NotUsed = 90, 
        Reserved1 = 48,
        DirectMarketing = 49,
        Reserved2 = 50,
        AutoRental = 51,
        Hotel = 52,
    }

    public enum SettlementTransactionCode
    {
        /// <summary>
        /// 54 Purchase (Online or Offline)
        /// </summary>
        Purchase = 1,

        /// <summary>
        /// 55 Cash Advance
        /// </summary>
        CashAdvance = 2,

        /// <summary>
        /// 56 Purchase/Card Not Present (Online or Offline)
        /// </summary>
        PurchaseCNP = 3,

        /// <summary>
        /// 57 Quasi-Cash
        /// </summary>
        QuasiCash = 4,

        /// <summary>
        /// 5B Bill Payment Transaction
        /// </summary>
        BillPayment = 5,

        /// <summary>
        /// 5G Account Funding Purchase (Online or Offline)
        /// </summary>
        AccountFundingPurchase = 6,

        /// <summary>
        /// 5H Account Funding Purchase/Card Not Present (Online or Offline)
        /// </summary>
        AccountFundingPurchaseCNP = 7,

        /// <summary>
        /// CR Credit/Return (Offline)
        /// </summary>
        CreditReturn = 8,
    }

//    SPACE Not a Mail/Telephone Order Transaction
//1 One Time Occurrence of a Mail/Telephone Order
//Transaction
//2 Recurring Mail/Telephone Order Transaction
//3 Installment Payment of a Mail/Telephone Order
//Transaction
//4 Unknown Classification
//5 Secure Electronic Commerce Transaction (3-D Secure) and
//Electronic Commerce Transaction (MasterCard Online
//Checkout Service)
    
    public enum EciIndicatorFormat : byte
    {
        NotMOTO = 90,
        OneTimeMOTO = 48,
        RecurringMOTO = 49,
        InstallmentMOTO = 50,
        Unknown = 51,
        SecureECommerce = 52,
    }

}
