using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public interface IPaymentToken
    {
        long PaymentTokenID
        {
            get;
        }

        int BinListID
        {
            get;
        }

        string CardNumber
        {
            get;
        }

        string CardNumberMask
        {
            get;
        }

        CardType CardType
        {
            get;
        }

        DateTime DateCreated
        {
            get;
        }

        /// <summary>
        /// return true if merchant has access to payment token
        /// </summary>
        /// <param name="merchantID">Merchant ID</param>
        /// <returns>bool</returns>
        bool IsAccessible(int merchantID);
    }
}
