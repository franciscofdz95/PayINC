using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Data
{
    public class ZeusMerchantApp : IZeusMerchantApp
    {
        [Key]
        [Column("UID")]
        public Guid UID
        {
            get;
            set;
        }        
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int ID
        {
            get;
            set;
        }
        public Guid StatusUID
        {
            get;
            set;
        }
        //[NotMapped]
        public string UserUpdated
        {
            get;// { return "3DE"; }
            set;
        }


        public int PCILevel
        {
            get;
            set;
        }
    }
}
