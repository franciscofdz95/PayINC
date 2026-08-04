using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Reserve
{
    public class RDBUpload
    {
        private int _MD050Imported = 0;
        private string _ReportDates = "";

        public RDBUpload()
        {

        }

        public int UploadID { get; set; }

        public eRDBReserveUploadTypeID UploadTypeID { get; set; }

        public DateTime DateCreated { get; set; }

        public string Filename { get; set; }

        public int TotalImported { get; set; }

        public string UploadedBy { get; set; }

        public DateTime DateCompleted { get; set; }

        public DateTime LastUploadedInType { get; set; }

        /// <summary>
        /// this property is only applicable to ADR060 uploads and is defined as the number
        /// or MD050 records in the uploaded file
        /// </summary>
        public int MD050Imported
        {
            get
            {
                return this._MD050Imported;
            }
            set
            {
                this._MD050Imported = value;
            }
        }

        /// <summary>
        /// keeps track of all distinct report dates found in each uploaded RDB report
        /// (MD050, SD077, reserve, release, rejects)
        /// </summary>
        public string ReportDates
        {
            get
            {
                return this._ReportDates;
            }
            set
            {
                this._ReportDates = value;
            }
        }
    }
}
