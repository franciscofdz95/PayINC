using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Paysafe.Zeus3DE.Data
{
    public class Zeus3DEVendorResponse : IZeus3DEVendorResponse
    {
        public Zeus3DEVendorResponse()
        {
            this.DateCreated = System.DateTime.Now;
            this.DateUpdated = System.DateTime.Now;
            this.ResponseRecievedTime = System.DateTime.Now;
        }

        [Key]
        [Column("3DEVendorResponseID")]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int VendorResponseID
        {
            get;
            set;
        }

        public int ZID
        {
            get;
            set;
        }

        [Column("3DEResponseID")]
        public int ResponseID
        {
            get;
            set;
        }

        [Column("3DEVendorID")]
        public int VendorID
        {
            get;
            set;
        }

        [Column("3DEVendorResponseStatusID")]
        public int VendorResponseStatusID
        {
            get;
            set;
        }

        public string StatusDetail
        {
            get;
            set;
        }

        public DateTime ResponseRecievedTime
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