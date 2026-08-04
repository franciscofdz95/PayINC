using System;

namespace Paysafe.Zeus3DE.Data
{
    public interface IZeus3DEVendorResponse
    {
        int VendorResponseID
        {
            get;
        }
        int ZID
        {
            get;
        }
        int ResponseID
        {
            get;
        }
        int VendorID
        {
            get;
        }
        int VendorResponseStatusID
        {
            get;
        }
        String StatusDetail
        {
            get;
        }
        DateTime ResponseRecievedTime
        {
            get;
        }
        DateTime DateCreated
        {
            get;
        }
        DateTime DateUpdated
        {
            get;
        }
    }
}
