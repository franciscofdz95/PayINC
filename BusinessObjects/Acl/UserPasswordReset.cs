using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class UserPasswordReset
    {

        private string _UID;

        public string UID
        {
            get { return _UID; }
            set { _UID = value; }
        }

        private string _UserUID;

        public string UserUID
        {
            get { return _UserUID; }
            set { _UserUID = value; }
        }

        private DateTime _DateCreated;

        public DateTime DateCreated
        {
            get { return _DateCreated; }
            set { _DateCreated = value; }
        }

        private string _Email;

        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }

        private DateTime _DateChanged;

        public DateTime DateChanged
        {
            get { return _DateChanged; }
            set { _DateChanged = value; }
        }

        private string _Username;

        public string Username
        {
            get { return _Username; }
            set { _Username = value; }
        } 

        public UserPasswordReset()
        {

        }

    }
}
