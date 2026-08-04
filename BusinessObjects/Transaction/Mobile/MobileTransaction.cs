using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
    public class MobileTransaction : CreditCardTransaction
    {
        private Customer _customer;
        public Customer CustomerInfo { get { return (_customer == null) ? new Customer() : _customer; } set { _customer = value; } }
        private string _merchantKey;
        public string MerchantKey { get { return (_merchantKey == null) ? "" : _merchantKey; } set { _merchantKey = value; } }

        public MobileTransaction() { }
        public MobileTransaction(Customer customer, string merchantkey) { _customer = customer; _merchantKey = merchantkey; }
    }
}
