using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Data
{
    public class ZeusStatusHistory : IZeusStatusHistory
    {

        public Guid MerchantAppUID
        {
            get;
            set;
        }

        [Key]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public Guid UID
        {
            get;
            set;
        }
        public Guid StatusUID
        {
            get;
            set;
        }

        public DateTime StatusChangedDate
        {
            get;
            set;
        }
    }
}
