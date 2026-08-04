using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{


    [Serializable]
    public class Token
    {

        public static int TokenExpireMinutes = 20;

        private int _TokenID;

        public int TokenID
        {
            get { return _TokenID; }
            set { _TokenID = value; }
        }

        private string _TokenUID;

        public string TokenUID
        {
            get { return _TokenUID; }
            set { _TokenUID = value; }
        }

        private int _MerchantID;

        public int MerchantID
        {
            get { return _MerchantID; }
            set { _MerchantID = value; }
        }

        private DateTime _DateCreated;

        public DateTime DateCreated
        {
            get { return _DateCreated; }
            set { _DateCreated = value; }
        }

        //private DateTime _DateExpire;

        //public DateTime DateExpire
        //{
        //    get { return _DateExpire; }
        //    set { _DateExpire = value; }
        //}

        private DateTime _DateUsed;

        public DateTime DateUsed
        {
            get { return _DateUsed; }
            set { _DateUsed = value; }
        }

        private decimal _Amount;

        public decimal Amount
        {
            get { return _Amount; }
            set { _Amount = value; }
        }

        private string _CardNumber;

        public string CardNumber
        {
            get { return _CardNumber; }
            set { _CardNumber = value; }
        }

        private string _CardNumberMask;

        public string CardNumberMask
        {
            get { return _CardNumberMask; }
            set { _CardNumberMask = value; }
        }

        private string _CardExpDate;

        public string CardExpDate
        {
            get { return _CardExpDate; }
            set { _CardExpDate = value; }
        }

        private string _CardCVV;

        public string CardCVV
        {
            get { return _CardCVV; }
            set { _CardCVV = value; }
        }

        private string _CustomerID;

        public string CustomerID
        {
            get { return _CustomerID; }
            set { _CustomerID = value; }
        }

        private string _AccountNumber;

        public string AccountNumber
        {
            get { return _AccountNumber; }
            set { _AccountNumber = value; }
        }

        private string _AccountNumberMask;

        public string AccountNumberMask
        {
            get { return _AccountNumberMask; }
            set { _AccountNumberMask = value; }
        }

        private string _RoutingNumber;

        public string RoutingNumber
        {
            get { return _RoutingNumber; }
            set { _RoutingNumber = value; }
        }

        private string _MerchantKey;

        public string MerchantKey
        {
            get { return _MerchantKey; }
            set { _MerchantKey = value; }
        }

        private string _StatusMessage;

        public string StatusMessage
        {
            get { return _StatusMessage; }
            set { _StatusMessage = value; }
        }

        private int _StatusID;

        public int StatusID
        {
            get { return _StatusID; }
            set { _StatusID = value; }
        }


        private string _TrackData;

        /// <summary>
        /// NOTE: This is never stored in the database. it's just pulled from memory.
        /// </summary>
        public string TrackData
        {
            get { return _TrackData; }
            set { _TrackData = value; }
        }


        private bool _IsValid;

      
        public bool IsValid
        {
            get
            {
                return this._DateCreated.AddMinutes(TokenExpireMinutes) > DateTime.Now;
            }
            set { _IsValid = value; }
        }

        private string _IPAddress;

        public string IPAddress
        {
            get { return _IPAddress; }
            set { _IPAddress = value; }
        }

        private bool _IsFromMemory = false;

        public bool IsFromMemory
        {
            get { return _IsFromMemory; }
            set { _IsFromMemory = value; }
        }

        public override string ToString()
        {
            Dictionary<string, string> diRet = new Dictionary<string, string>();

            diRet.Add("Token", (this._TokenUID ?? ""));
            diRet.Add("StatusID", this._StatusID.ToString());
            diRet.Add("Message", this._StatusMessage);

            return CommonUtility.Util.DictToUrl(diRet);
        }

    }
}
