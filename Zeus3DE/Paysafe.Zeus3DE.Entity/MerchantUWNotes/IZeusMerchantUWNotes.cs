using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Zeus3DE.Data
{
  public  interface IZeusMerchantUWNotes
    {
        Guid UID
        {
            get;
        }
        Guid MerchantAppUID
        {
            get;
        }

        string Notes
        {
            get;
            set;
        }
    }
}
