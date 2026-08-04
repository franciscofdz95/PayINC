using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace PaymentXP.BusinessObjects.Compass
{
    /// <summary>
    /// inherits from SocketData. We'll use this class to store response data received from Compass
    /// </summary>
    internal class CompassSocketData : SocketData
    {
        public CompassSocketData(int bufferSize)
        {
            this.ReceiveBuffer = new byte[bufferSize];
            this.Data = new byte[0];
        }

        
    }
}
