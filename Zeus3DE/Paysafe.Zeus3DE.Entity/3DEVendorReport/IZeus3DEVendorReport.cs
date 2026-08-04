using System;

namespace Paysafe.Zeus3DE.Data
{
    public interface IZeus3DEVendorReport
    {
        int VendorReportID
        {
            get;
        }

        int ZID
        {
            get;
        }

        int VendorResponseID
        {
            get;
        }

        String ReportURL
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
