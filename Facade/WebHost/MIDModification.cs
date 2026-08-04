using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.Facade
{
    public class MIDModification
    {
        private string _OriginalZID = string.Empty;
        private string _ModifiedZID = string.Empty;
        private string _OriginalMerchantKey = string.Empty;
        private string _ModifiedMerchantKey = string.Empty;
        private string _OriginalMID = string.Empty;
        private string _ModifiedMID = string.Empty;
        private string _OldAchID = string.Empty;
        private string _NewAchID = string.Empty;

        public string OriginalZID
        {
            get { return this._OriginalZID; }
            set { this._OriginalZID = value; }
        }

        public string ModifiedZID
        {
            get { return this._ModifiedZID; }
            set { this._ModifiedZID = value; }
        }

        public string OriginalMerchantKey
        {
            get { return this._OriginalMerchantKey; }
            set { this._OriginalMerchantKey = value; }
        }

        public string ModifiedMerchantKey
        {
            get { return this._ModifiedMerchantKey; }
            set { this._ModifiedMerchantKey = value; }
        }

        public string OriginalMID
        {
            get { return this._OriginalMID; }
            set { this._OriginalMID = value; }
        }

        public string ModifiedMID
        {
            get { return this._ModifiedMID; }
            set { this._ModifiedMID = value; }
        }
        public string OldAchID
        {
            get { return this._OldAchID; }
            set { this._OldAchID = value; }
        }

        public string NewAchID
        {
            get { return this._NewAchID; }
            set { this._NewAchID = value; }
        }
    }
}
