using System;
using System.Collections.Generic;
using System.Text;


namespace PaymentXP.BusinessObjects
{
    interface iAch
    {
        string AccountNumber { get; set; }
        string MaskedAccountNumber { get; set; }
        string RoutingNumber { get; set; }
        string AccountName { get; set; }
        BankAccountType BankAccountType { get; set; }
        TransactionType TransactionType { get; set;}
        ResponseACH TransactionResponse { get; set;}
    }
}
