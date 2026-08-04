using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Data


{
    public interface IZeusStatusHistory
    {
        Guid MerchantAppUID
        {
            get;
        }
        Guid UID
        {
            get;
        }
        Guid StatusUID
        {
            get;
        }
        DateTime StatusChangedDate
        {
            get;
        }
    }
}

