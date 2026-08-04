using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    interface iCreditCard
    {
        CardType CardType { get; set; }
        TransTypeID TransTypeID { get; set;}
        string CardNumber { get; set; }
        string CardNumberMask { get; set; }
        string CardExpDateMMYY { get; set; }
        string CardAddress { get; set; }
        string CardZipcode { get; set; }
        string CardCVV2 { get; set; }
        string TerminalID { get; set; }
        string TerminalKey { get; set; }
        string TermNo { get; set; }
        string TrackData1 { get; set; }
        string TrackData2 { get; set; }
        int EntryMode { get; set; }
        ResponseCC TransactionResponse { get; set;}
        bool ParseCardInfo(string account);
        bool Process();
    }
}
