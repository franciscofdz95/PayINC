using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class HostedPaymentToken
    {

        private int _zid;

        public int ZID
        {
            get { return _zid; }
            set { _zid = value; }
        }

        private string _merchantKey;

        public string MerchantKey
        {
            get { return _merchantKey; }
            set { _merchantKey = value; }
        }

        private string _encryptKey;

        public string EncryptKey
        {
            get { return _encryptKey; }
            set { _encryptKey = value; }
        }

        private Boolean _useToken;

        public Boolean UseToken
        {
            get { return _useToken; }
            set { _useToken = value; }
        }

        private string _token;

        public string Token
        {
            get { return _token; }
            set { _token = value; }
        }

        private Boolean _isActive;

        public Boolean IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        private Boolean _isMobileActive;

        public Boolean IsMobileActive
        {
            get { return _isMobileActive; }
            set { _isMobileActive = value; }
        }

        private string _userCreated;

        public string UserCreated
        {
            get { return _userCreated; }
            set { _userCreated = value; }
        }

        private string _userUpdated;

        public string UserUpdated
        {
            get { return _userUpdated; }
            set { _userUpdated = value; }
        }

        private DateTime _dateCreated;

        public DateTime DateCreated
        {
            get { return _dateCreated; }
            set { _dateCreated = value; }
        }

        private DateTime _dateUpdated;

        public DateTime DateUpdated
        {
            get { return _dateUpdated; }
            set { _dateUpdated = value; }
        }
    }
}
