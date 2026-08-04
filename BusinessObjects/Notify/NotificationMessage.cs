using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Notify
{
    public class NotificationMessage : INotificationMessage
    {
        private int _NotificationMessageID = 0;
        private string _Message = string.Empty;
        private string _Subject = string.Empty;

        public int NotificationMessageID
        {
            get 
            {   
                return this._NotificationMessageID;
            }
            set
            {
                this._NotificationMessageID = value;
            }
        }

        public string Message
        {
            get 
            {
                return this._Message;
            }
            set
            {
                this._Message = value;
            }
        }

        public string Subject
        {
            get
            {
                return this._Subject;
            }
            set
            {
                this._Subject = value;
            }
        }
    }
}
