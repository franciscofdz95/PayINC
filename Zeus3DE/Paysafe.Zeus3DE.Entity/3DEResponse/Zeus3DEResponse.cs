using Paysafe.Zeus3DE.Util;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Data
{
    public class Zeus3DEResponse : IZeus3DEResponse
    {
        public Zeus3DEResponse()
        {
            this.DateCreated = System.DateTime.Now;
            this.DateUpdated = System.DateTime.Now;
            this.ResponseReceivedDate = System.DateTime.Now;
        }

        [Key]
        [Column("3DEResponseID")]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int ResponseID
        {
            get;
            set;
        }

        public int ZID
        {
            get;
            set;
        }

        [Column("3DERequestID")]
        public int RequestID
        {
            get;
            set;
        }

        public string JsonResponse
        {
            get;
            set;
        }

        [Column("3DEResponseStatusCode")]
        public int ResponseStatusCode
        {
            get;
            set;
        }

        [Column("3DEResponseMessage")]
        public string ResponseMessage
        {
            get;
            set;
        }

        public int RunID
        {
            get;
            set;
        }

        public DateTime ResponseReceivedDate
        {
            get;
            set;
        }

        public DateTime DateCreated
        {
            get;
            set;
        }

        public DateTime DateUpdated
        {
            get;
            set;
        }


        public string VolumeLevel
        {
            get;
            set;
        }

        public int PCILevel
        {
            get;
            set;
        }

        /*added by chandra for PXP-2716 - adding aggregated cc/ach monthly volumes and YTD volume of multilinks to the MOBS response */
        public decimal AggregatedCCVolume
        {
            get;
            set;
        }

        public decimal AggregatedACHVolume
        {
            get;
            set;
        }

        public decimal AggregatedYTDVolume
        {
            get;
            set;
        }
        /******** end of PXP-2716 **************/
    }
}
