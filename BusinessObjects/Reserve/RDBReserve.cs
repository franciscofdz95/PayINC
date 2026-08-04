using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{
    [Serializable]  // keep this serializable. necessary!
    public class RDBReserve : RDBBase
    {
        public int ReserveID { get; set; }

        public int JournalIDReserve { get; set; }

        public decimal Reserve { get; set; }

        public decimal Divert { get; set; }

        public decimal ReservePct { get; set; }

        public eRDBBank BankID { get; set; }

        public decimal BatchAmount { get; set; }

        public int JournalIDDivert { get; set; }

        public decimal BatchNetAmount { get; set; }

        public decimal CalcReserve { get; set; }

        public decimal CalcReservePct { get; set; }

        public string Bank
        {
            get
            {
                return this.BankID.ToString();
            }

        }

        public string BusinessDBAName { get; set; }

        public string SettlePlatformMID { get; set; }

        public eRDBReserveSourceID ReserveSourceID { get; set; }

        public eRDBTransactionMethod MethodID { get; set; }

        public string ReserveSource
        {
            get
            {
                return this.ReserveSourceID.ToString();
            }
        }

        public string Notes { get; set; }

        public string DiversionIDs { get; set; }

        public string Diversions
        {
            get
            {
                StringBuilder sb = new StringBuilder();

                if (!string.IsNullOrWhiteSpace(this.DiversionIDs))
                {
                    string[] arrdiver = this.DiversionIDs.Trim().Split(new char[] { ',' });

                    if (arrdiver != null && arrdiver.Length > 0)
                    {

                        foreach (string item in arrdiver)
                        {
                            string[] arr = item.Trim().Split(new char[] { ':' });

                            if (arr.Length == 3)
                            {
                                string reserve_id = arr[0].Trim();
                                decimal percent = Convert.ToDecimal(arr[1].Trim());
                                string daterange = arr[2].Trim();

                                sb.AppendFormat("{0:P2}, {1}\n", percent, daterange);
                            }
                        }
                    }
                }

                return sb.ToString();
            }
        }

        public string MerchantAppUID { get; set; }

        public int Rnk { get; set; }

        public eRDBReserveType ReserveTypeID { get; set; }
    }
}
