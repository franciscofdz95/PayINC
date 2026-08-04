
using System;
namespace Paysafe.Zeus3DE.Data
{
    public interface IZeus3DEResponse
    {
        int ResponseID
        {
            get;
        }
        int ZID
        {
            get;
        }
        int RequestID
        {
            get;
        }
        String JsonResponse
        {
            get;
        }
        int ResponseStatusCode
        {
            get;
        }
        String ResponseMessage
        {
            get;
        }
        int RunID
        {
            get;
        }
        DateTime ResponseReceivedDate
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
        String VolumeLevel
        {
            get;
        }
        int PCILevel
        {
            get;
        }

        /*added by chandra for PXP-2716 - adding aggregated cc/ach monthly volumes and YTD volume of multilinks to the MOBS response */
        decimal AggregatedCCVolume
        {
            get;
        }
        decimal AggregatedACHVolume
        {
            get;
        }
        decimal AggregatedYTDVolume
        {
            get;
        }
        /******** end of PXP-2716 **************/
    }
}
