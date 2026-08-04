using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Zeus3DECaseNotes
{
    public class Zeus3DECaseNote : IZeus3DECaseNote
    {
        public Zeus3DECaseNote()
        {
            this.DateCreated = System.DateTime.Now;
            this.DateUpdated = System.DateTime.Now;
        }

        [Key]
        [Column("3DECaseNoteID")]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int CaseNoteID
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

        public string Category
        {
            get;
            set;
        }
       
        [Column("CaseNote")]
        public string CaseNote
        {
            get;
            set;
        }

        public string UserName
        {
            get;
            set;
        }


        public DateTime CaseNoteTimeStamp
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
