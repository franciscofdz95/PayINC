using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.MerchantUWNotes
{
    public class ZeusMerchantUWNotes : IZeusMerchantUWNotes
    {
        [Key]
        [Column("UID")]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public Guid UID
        {
            get;
            set;

        }

        public Guid MerchantAppUID
        {
            get;
            set;
        }

        public string Notes
        {
            get;
            set;
        }
    }
}
