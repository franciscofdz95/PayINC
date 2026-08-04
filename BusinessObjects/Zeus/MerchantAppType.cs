using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class MerchantAppType
    {

        private string _UID;

        public string UID
        {
            get { return _UID; }
            set { _UID = value; }
        }

        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        private string _Description;

        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        private int _BankID;

        public int BankID
        {
            get { return _BankID; }
            set { _BankID = value; }
        }

        private string _AppFileName;

        public string AppFileName
        {
            get { return _AppFileName; }
            set { _AppFileName = value; }
        }

        private bool _EnableOnlineApp;

        public bool EnableOnlineApp
        {
            get { return _EnableOnlineApp; }
            set { _EnableOnlineApp = value; }
        }

        private string _ReserveFileName;

        public string ReserveFileName
        {
            get { return _ReserveFileName; }
            set { _ReserveFileName = value; }
        }

        private string _ProgramGuide;

        public string ProgramGuide
        {
            get { return _ProgramGuide; }
            set { _ProgramGuide = value; }
        }

        public MerchantAppType()
        {
            this.UID = null;
            this.Name = string.Empty;
            this.Description = string.Empty;
            this.BankID = 0;
            this.AppFileName = string.Empty;
            this.EnableOnlineApp = false;
            this.ReserveFileName = string.Empty;
            this.ProgramGuide = string.Empty;

        }
    }
}
