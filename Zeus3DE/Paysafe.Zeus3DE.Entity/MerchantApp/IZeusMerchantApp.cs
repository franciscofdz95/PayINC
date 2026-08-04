using System;

namespace Paysafe.Zeus3DE.Data
{
   public interface IZeusMerchantApp
    {
        Guid UID
        {
            get;
        }
        //int ID
        //{
        //    get;
        //}
        Guid StatusUID
        {
            get;
        }
        int PCILevel
        {
            get;
        }
    }
}
