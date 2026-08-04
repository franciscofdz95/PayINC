using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.TradeReferences;

namespace Meritus.AppXP.Owners
{
    public class AppTradeReference : ITradeReference
    {
        protected int _ApplicationID = 0;
        protected int _TradeReferenceID = 0;
        protected string _VendorName = string.Empty;
        protected string _AccountNumber = string.Empty;
        protected string _ContactName = string.Empty;
        protected string _PhoneNumber = string.Empty;
        protected string _Address = string.Empty;
        protected int _Position;
        protected DateTime _DateCreated;
        protected string _UserCreated = string.Empty;
        protected string _UserUpdated = string.Empty;
        protected DateTime _DateUpdated;

        public int ApplicationID
        {
            get
            {
                return _ApplicationID;
            }
            set
            {
                _ApplicationID = value;
            }
        }

        #region ITradeReference Members

        public int TradeReferenceID
        {
            get { return _TradeReferenceID; }
            set { _TradeReferenceID = value; }
        }

        public string VendorName
        {
            get { return _VendorName; }
            set { _VendorName = value; }
        }

        public string AccountNumber
        {
            get { return _AccountNumber; }
            set { _AccountNumber = value; }
        }

        public string ContactName
        {
            get { return _ContactName; }
            set { _ContactName = value; }
        }

        public string PhoneNumber
        {
            get { return _PhoneNumber; }
            set { _PhoneNumber = value; }
        }

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

        public int Position
        {
            get { return _Position; }
            set { _Position = value; }
        }

        public DateTime DateCreated
        {
            get { return _DateCreated; }
            set { _DateCreated = value; }
        }

        public string UserCreated
        {
            get { return _UserCreated; }
            set { _UserCreated = value; }
        }

        public string UserUpdated
        {
            get { return _UserUpdated; }
            set { _UserUpdated = value; }
        }

        public DateTime DateUpdated
        {
            get { return _DateUpdated; }
            set { _DateUpdated = value; }
        }

        #endregion
    }
}
