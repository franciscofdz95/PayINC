using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Notify
{
    public class MerchantNotification : Notification
    {
        
        public MerchantNotification()
        {
            this._FromAddress = Constants.ADMIN_PAYMENTXP;
        }

    }
}
