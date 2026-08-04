using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.TradeReferences
{
    public interface ITradeReference
    {
        string Address
        {
            get;
            set;
        }
        int TradeReferenceID
        {
            get;
            set;
        }
        string VendorName
        {
            get;
            set;
        }
        string AccountNumber
        {
            get;
            set;
        }
        string ContactName
        {
            get;
            set;
        }
        string PhoneNumber
        {
            get;
            set;
        }
        int Position
        {
            get;
            set;
        }
        DateTime DateCreated
        {
            get;
            set;
        }
        string UserCreated
        {
            get;
            set;
        }
        string UserUpdated
        {
            get;
            set;
        }
        DateTime DateUpdated
        {
            get;
            set;
        }
    }
}
