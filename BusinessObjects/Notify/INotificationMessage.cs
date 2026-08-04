using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Notify
{
    public interface INotificationMessage
    {
        int NotificationMessageID
        {
            get;
        }

        string Message
        {
            get;
        }

        string Subject
        {
            get;
        }
    }
}
