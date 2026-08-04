using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;

namespace Tsys.Sierra1080.Response
{
    public interface ITASG3Response
    {
        //G3V07 Response
        CVV2ResponseCode CVV2ResponseCode
        {
            get;
        }

        //G3V22 Response - Additional Amounts
        string SettledAmount
        {
            get;
        }

        //G3V34 Response - 
        string CardProductCode
        {
            get;
        }
    }
}
