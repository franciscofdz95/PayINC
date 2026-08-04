using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Platform
    {
        private string _PlatformUID = string.Empty;
        private int _PlatformPostID = 0;
        private string _PostAddress = string.Empty;

        public Platform()
        {

        }

        public string PlatformUID
        {
            get
            {
                return this._PlatformUID;
            }
            set
            {
                this._PlatformUID = value;
            }
        }

        public int PlatformPostID
        {
            get
            {
                return this._PlatformPostID;
            }
            set
            {
                this._PlatformPostID = value;
            }
        }

        public string PostAddress
        {
            get
            {
                return this._PostAddress;
            }
            set
            {
                this._PostAddress = value;
            }
        }
    }
}
