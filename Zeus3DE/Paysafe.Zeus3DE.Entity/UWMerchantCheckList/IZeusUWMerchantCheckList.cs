using System;

namespace Paysafe.Zeus3DE.Data
{
    public interface IZeusUWMerchantCheckList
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
        Guid CheckListUID
        { 
            get; 
        }
    }
}
