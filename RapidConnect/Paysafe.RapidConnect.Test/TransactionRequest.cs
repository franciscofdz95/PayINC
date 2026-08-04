using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Paysafe.RapidConnect.Auth.Merchant;
using Paysafe.RapidConnect.Auth.Transaction;

namespace Paysafe.RapidConnect.Test
{
    public class TransactionRequest
    {
        public UMFTransaction transaction { get; set; }
        public UMFMerchant merchant { get; set; }
    }
}