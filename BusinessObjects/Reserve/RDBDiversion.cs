using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class RDBDiversion : ICloneable
    {

   
        private int _DiversionID;

        public int DiversionID
        {
            get { return _DiversionID; }
            set { _DiversionID = value; }
        }

        private string _DivertedBy;

        public string DivertedBy
        {
            get { return _DivertedBy; }
            set { _DivertedBy = value; }
        }

        private int _ZID;

        public int ZID
        {
            get { return _ZID; }
            set { _ZID = value; }
        }

        private string _Bank;

        public string Bank
        {
            get { return _Bank; }
            set { _Bank = value; }
        }

        private decimal _ReserveRate;

        // for 100%, set as 1.00. for 25%, keep this at .2500. the database stores it as 1.00000 <-- 100%
        public decimal ReserveRate
        {
            get { return _ReserveRate; }
            set { _ReserveRate = value; }
        }

        private DateTime _DateDiverted;

        public DateTime DateDiverted
        {
            get { return _DateDiverted; }
            set { _DateDiverted = value; }
        }

        private DateTime _DateUndiverted;

        public DateTime DateUndiverted
        {
            get { return _DateUndiverted; }
            set { _DateUndiverted = value; }
        }

        private string _DivertedReason;

        public string DivertedReason
        {
            get { return _DivertedReason; }
            set { _DivertedReason = value; }
        }

        private string _Resolution;

        public string Resolution
        {
            get { return _Resolution; }
            set { _Resolution = value; }
        }

        private int _DiversionTypeID;

        public int DiversionTypeID
        {
            get { return _DiversionTypeID; }
            set { _DiversionTypeID = value; }
        }

        private int _DiversionReasonID;

        public int DiversionReasonID
        {
            get { return _DiversionReasonID; }
            set { _DiversionReasonID = value; }
        }

        private int _DiversionResolutionID;

        public int DiversionResolutionID
        {
            get { return _DiversionResolutionID; }
            set { _DiversionResolutionID = value; }
        }

        private string _DiversionReasonName;

        public string DiversionReasonName
        {
            get { return _DiversionReasonName; }
            set { _DiversionReasonName = value; }
        }

        private string _DiversionType;

        public string DiversionType
        {
            get { return _DiversionType; }
            set { _DiversionType = value; }
        }





        #region ICloneable Members

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public RDBDiversion Clone()
        {
            this.RDBDiversionClone = (RDBDiversion)this.MemberwiseClone();
            return this.RDBDiversionClone;
        }

        public RDBDiversion RDBDiversionClone = null;


        #endregion

        public string GetDifferences()
        {

            if (this.RDBDiversionClone == null)
            {
                // quit if not cloned.
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();

            sb.Append(this.LogIfDifferent("DiversionID", this.RDBDiversionClone.DiversionID, this.DiversionID));
            sb.Append(this.LogIfDifferent("DivertedBy", this.RDBDiversionClone.DivertedBy, this.DivertedBy));
            sb.Append(this.LogIfDifferent("ZID", this.RDBDiversionClone.ZID, this.ZID));
            sb.Append(this.LogIfDifferent("Bank", this.RDBDiversionClone.Bank, this.Bank));
            sb.Append(this.LogIfDifferent("ReserveRate", this.RDBDiversionClone.ReserveRate, this.ReserveRate));
            sb.Append(this.LogIfDifferent("DateDiverted", this.RDBDiversionClone.DateDiverted, this.DateDiverted));
            sb.Append(this.LogIfDifferent("DateUndiverted", this.RDBDiversionClone.DateUndiverted, this.DateUndiverted));
            sb.Append(this.LogIfDifferent("DivertedReason", this.RDBDiversionClone.DivertedReason, this.DivertedReason));
            sb.Append(this.LogIfDifferent("Resolution", this.RDBDiversionClone.Resolution, this.Resolution));
            sb.Append(this.LogIfDifferent("DiversionTypeID", this.RDBDiversionClone.DiversionTypeID, this.DiversionTypeID));
            sb.Append(this.LogIfDifferent("DiversionReasonID", this.RDBDiversionClone.DiversionReasonID, this.DiversionReasonID));
            sb.Append(this.LogIfDifferent("DiversionResolutionID", this.RDBDiversionClone.DiversionResolutionID, this.DiversionResolutionID));
            sb.Append(this.LogIfDifferent("DiversionReasonName", this.RDBDiversionClone.DiversionReasonName, this.DiversionReasonName));
            sb.Append(this.LogIfDifferent("DiversionType", this.RDBDiversionClone.DiversionType, this.DiversionType));


            return sb.ToString();
        }

        private string LogIfDifferent<T>(string PropertyName, T CloneValue, T OriginalValue)
        {
            string myClone = Convert.ToString(CloneValue).Trim();
            string myOrig = Convert.ToString(OriginalValue).Trim();

            if (CloneValue is decimal)
            {
                myClone = string.Format("{0:C}", CloneValue);
                myOrig = string.Format("{0:C}", OriginalValue);
            }

            if (!myClone.Equals(myOrig))
            {
                return (CommonUtility.Formatting.GetLogItemFormatted(PropertyName, myClone, myOrig));
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
