using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CBDisputeTemplate
    {

        private string _UID;

        public string UID
        {
            get { return _UID; }
            set { _UID = value; }
        }

        private int _ID;

        public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }


        private string _DisputeTemplateName;

        public string DisputeTemplateName
        {
            get { return _DisputeTemplateName; }
            set { _DisputeTemplateName = value; }
        }

        private string _DisputeTemplate;

        public string DisputeTemplate
        {
            get { return _DisputeTemplate; }
            set { _DisputeTemplate = value; }
        }

        private DateTime _CreatedDate;

        public DateTime CreatedDate
        {
            get { return _CreatedDate; }
            set { _CreatedDate = value; }
        }

        public CBDisputeTemplate()
        {
            this.initialize();
        }

        private void initialize() 
        {
            this._UID = null;
            this._ID = -1;
            this._DisputeTemplate = "";
            this._DisputeTemplateName = "";
            this._CreatedDate = DateTime.MinValue;
        }
    }
}
