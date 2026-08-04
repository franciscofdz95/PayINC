using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Data
{
    public class Zeus3DECaseAction: IZeus3DECaseAction
    {
        public Zeus3DECaseAction()
        {
            this.DateCreated = System.DateTime.Now;
            this.DateUpdated = System.DateTime.Now;            
        }

        [Key]
        [Column("3DECaseActionID")]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int CaseActionID
        {
            get;
            set;
        }
        [Column("ZID")]
        public int ZID
        {
            get;
            set;
        }

        [Column("StatusUID")]
        public Guid StatusUID
        {
            get;
            set;
        }


        [Column("ResponseStatusCode")]
        public int ResponseStatusCode
        {
            get;
            set;
        }

        [Column("IsManualOverride")]
        public Boolean IsManualOverride
        {
            get;
            set;
        }

        [Column("UserName")]
        public string UserName
        {
            get;
            set;
        }

        [Column("CaseActionTimeStamp")]
        public DateTime CaseActionTimeStamp        {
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
