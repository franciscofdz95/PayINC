using Paysafe.Zeus3DE.Merchants;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.ZeusMerchants
{
   public class ZeusMerchant : IZeusMerchant
    {
        [Key]
        [Column("UID")]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int MerchantAppUID
        {
            get;
            set;
        }

        public int ID
        {
            get;
            set;
        }
    }
}
