using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Data
{
    public class ZeusRoleDocument : IZeusRoleDocument
    {
        [Key]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int RoleDocumentID
        {
            get;
            set;
        }

        public Guid RoleUID
        {
            get;
            set;
        }

        public int DocID
        {
            get;
            set;
        }
    }
}
