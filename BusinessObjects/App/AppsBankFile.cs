using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum AppsBankFileType
    {
        Unknown = 0,
        WellsMeritus = 1,
        ACHOnly = 2,
        Woodforest = 3,
        WoodforestExpress = 4,
        WoodforestPropertyMgmt = 5,
        WellsCapo = 6,
        BMO_Harris = 7,
        BBVA = 8,
    }

    public enum AppsBank
    {
        Unknown = 0,
        ACHOnly = 1021,
        Wells = 1022,
        Woodforest = 1028,
        BMO_Harris = 1113,
        BBVA = 1120,
    }

    public class AppsBankFile
    {
        int fileid;
        public int FileID
        {
            get { return fileid; }
            set { fileid = value; }
        }

        int bankid;
        public int BankID
        {
            get { return bankid; }
            set { bankid = value; }
        }

        string filename;
        public string FileName
        {
            get { return filename; }
            set { filename = value; }
        }

        string physicalfilename;
        public string PhysicalFileName
        {
            get { return physicalfilename; }
            set { physicalfilename = value; }
        }

        public string PGFileName
        {
            get;
            set;
        }

        bool isdefault;
        public bool IsDefault
        {
            get { return isdefault; }
            set { isdefault = value; }
        }

        DateTime datecreated;
        public DateTime DateCreated
        {
            get { return datecreated; }
            set { datecreated = value; }
        }

    }
}
