using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{
    public class RDBSummary
    {
        public string MerchantID { get; set; }
        public int ZID { get; set; }
        public string DBAName { get; set; }
        public decimal Divert_Deposit { get; set; }
        public decimal Divert_Release { get; set; }
        public decimal Divert_ToReserve { get; set; }
        public decimal Divert_Net { get; set; }
        public decimal Reserve_Deposit { get; set; }
        public decimal Reserve_Release { get; set; }
        public decimal Reserve_FromDivert { get; set; }
        public decimal Reserve_Net { get; set; }
        public decimal Balance { get; set; }
        public int RowNum { get; set; }
        public int TotalRecordCount { get; set; }
        public bool HasPending { get; set; }

        public RDBSummary()
        {
            MerchantID = string.Empty;
            ZID = 0;
            DBAName = "";
            Divert_Deposit = 0m;
            Divert_Release = 0m;
            Divert_ToReserve = 0m;
            Divert_Net = 0m;
            Reserve_Deposit = 0m;
            Reserve_Release = 0m;
            Reserve_FromDivert = 0m;
            Reserve_Net = 0m;
            Balance = 0m;
            RowNum = 0;
            TotalRecordCount = 0;
            HasPending = false;
        }
    }
}
