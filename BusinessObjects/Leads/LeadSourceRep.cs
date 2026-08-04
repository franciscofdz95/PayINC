using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class LeadSourceRep
    {
        private int _LeadSourceID = 0;
        private int _UserID = 0;
        private string _FirstName = "";
        private string _LastName = "";
        private string _UserName = "";
        private bool _Assigned = false;
        private string _ParentUID = "";

        public int LeadSourceID
        {
            get
            {
                return this._LeadSourceID;
            }
            set
            {
                this._LeadSourceID = value;
            }
        }

        public int UserID
        {
            get
            {
                return this._UserID;
            }
            set
            {
                this._UserID = value;
            }
        }

        public string FirstName
        {
            get
            {
                return this._FirstName;
            }
            set
            {
                this._FirstName = value;
            }
        }

        public string LastName
        {
            get
            {
                return this._LastName;
            }
            set
            {
                this._LastName = value;
            }
        }

        public string UserName
        {
            get
            {
                return this._UserName;
            }
            set
            {
                this._UserName = value;
            }
        }

        public bool Assigned
        {
            get
            {
                return this._Assigned;
            }
            set
            {
                this._Assigned = value;
            }
        }

        public string FullName
        {
            get
            {
                return string.Format("{0} {1}", this.FirstName, this.LastName);
            }
        }

        
        public string ParentUID
        {
            get
            {
                return this._ParentUID;
            }
            set
            {
                this._ParentUID = value;
            }
        }
    }
}
