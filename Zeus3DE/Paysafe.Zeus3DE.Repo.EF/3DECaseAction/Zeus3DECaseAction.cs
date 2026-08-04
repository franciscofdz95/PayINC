using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Paysafe.Zeus3DE.Zeus3DECaseActions
{
    public class Zeus3DECaseAction: IZeus3DECaseAction
    {
        public Zeus3DECaseAction()
        {
            this.DateCreated = System.DateTime.Now;
            this.DateUpdated = System.DateTime.Now;
            this.ResponseRecievedTime = System.DateTime.Now;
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

        [Column("3DEResponseID")]
        public int ResponseID
        {
            get;
            set;
        }

        [Column("CaseAction")]
        public string CaseAction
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
