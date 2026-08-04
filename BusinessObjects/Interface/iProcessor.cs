using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public interface iProcessor
    {
        ResponseCC Order();
        ResponseCC AuthOnly();
        ResponseCC AuthTicket();
        ResponseCC AuthOrder();
        ResponseCC Void();
        ResponseCC Credit();
        ResponseCC Settle();
        ResponseCC Rebill();
        ResponseCC BlindCredit();
        ResponseCC GatewayCheck();
        ResponseCC TimeOutReversal();
		ResponseCC AuthReversal();

        ResponseCC Debit_AuthOnly();
        ResponseCC Debit_AuthTicket();
        ResponseCC Debit_Void();
        ResponseCC Debit_Settle();
        ResponseCC Debit_Return();

        bool IsSettleCheck();
        ResponseCC VoidCreditCheck();

        ResponseCC GetInfo();
        ResponseCC Finalize();

        ResponseCC Credit_Auth(TransTypeID transTypeID);
        ResponseCC Credit_Reversal();

    }
}
