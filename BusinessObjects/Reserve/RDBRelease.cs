using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{
    
    public class RDBRelease : RDBBase
    {
        
        
        public int ReleaseID { get; set; }

        
        public int JournalID { get; set; }

        
        public string BankNotes { get; set; }

        
        public string InternalNotes { get; set; }

        
        public eRDBBank BankID { get; set; }

        
        public string Bank { get; set; }

        
        public eRDBTransactionType TransTypeID { get; set; }

        public string TransType { get; set; }

        
        public eRDBReserveType ReserveTypeID { get; set; }

        public string ReserveType { get; set; }

        
        public string BusinessDBAName { get; set; }

        
        public string SettlePlatformMID { get; set; }

        
        public eRDBTransactionMethod MethodID { get; set; }

        public string Method { get; set; }

        
        public string ApprovalNeededBy { get; set; }

        
        public int CreatedUserID { get; set; }

        
        public int ApprovedUserID { get; set; }

        
        public DateTime DateApproved { get; set; }

        /// <summary>
        /// username of the user who initiated the release
        /// </summary>
        
        public string UserName { get; set; }

        
        public int VoidReleaseID { get; set; }

        
        public bool CanApprove { get; set; }

        
        public string ApprovedBy { get; set; }

        public int ReleaseBatchID { get; set; }

        public DateTime ReleaseBatchDateCreated { get; set; }

        public int ReleaseBatchCreatedUserID { get; set; }

        public string ReleaseBatchCreatedUsername { get; set; }

    

        public bool AllowVoid()
        {
            if (this.JournalID > 0 && this.VoidReleaseID == 0
                && this.TransTypeID != eRDBTransactionType.Void
                && this.TransTypeID != eRDBTransactionType.VoidMeritusOps
                && this.TransTypeID != eRDBTransactionType.VoidGovernment
                && this.TransTypeID != eRDBTransactionType.VoidReceiver
                && this.TransTypeID != eRDBTransactionType.VoidCollectReserve
                )
                return true;
            else
                return false;
        }

        public bool AllowEdit()
        {
            if (this.JournalID == 0 && this.DateApproved.Equals(DateTime.MinValue))
                return true;
            else
                return false;
        }

 
       
    }
}
