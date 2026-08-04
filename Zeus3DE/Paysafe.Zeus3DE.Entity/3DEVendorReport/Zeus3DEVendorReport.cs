using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Data
{
    public class Zeus3DEVendorReport : IZeus3DEVendorReport
    {
        public Zeus3DEVendorReport()
        {
            this.DateCreated = DateTime.Now;
            this.DateUpdated = DateTime.Now;
        }

        [Key]
        [Column("3DEVendorReportID")]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int VendorReportID
        {
            get;
            set;
        }

        public int ZID
        {
            get;
            set;
        }

        [Column("3DEVendorResponseID")]
        public int VendorResponseID
        {
            get;
            set;
        }

        public string ReportURL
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
    }
}
