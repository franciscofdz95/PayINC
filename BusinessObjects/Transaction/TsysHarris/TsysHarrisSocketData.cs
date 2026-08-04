using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.TsysHarris
{
    internal class TsysHarrisSocketData:SocketData
    {
        public TsysHarrisSocketData(int bufferSize)
        {
            this.ReceiveBuffer = new byte[bufferSize];
            this.Data = new byte[0];
        }
    }
}
