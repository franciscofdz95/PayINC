using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Meritus.AccountUpdater.Service
{
    public class ServiceConfiguration
    {
        private string _MessageUploadDirectory = "";
        private string _BridgePayUploadDirectory = "";

        public string MessageUploadDirectory
        {
            get
            {
                return this._MessageUploadDirectory + ((this._MessageUploadDirectory.EndsWith(@"/")) ? "" : @"/");
            }
            set
            {
                this._MessageUploadDirectory = value;
            }
        }

        private string _MessageWayResponseDirectory = "";
        private string _BridgePayResponseDirectory = "";
        private string _BridgePayArchiveDirectory = "";

        public string MessageWayResponseDirectory
        {
            get
            {
                return this._MessageWayResponseDirectory + ((this._MessageWayResponseDirectory.EndsWith(@"/")) ? "" : @"/");
            }
            set
            {
                this._MessageWayResponseDirectory = value;
            }
        }

        public string BridgePayResponseDirectory
        {
            get
            {
                return this._BridgePayResponseDirectory + ((this._BridgePayResponseDirectory.EndsWith(@"/")) ? "" : @"/");
            }
            set
            {
                this._BridgePayResponseDirectory = value;
            }
        }

        public string BridgePayArchiveDirectory
        {
            get
            {
                return this._BridgePayArchiveDirectory + ((this._BridgePayArchiveDirectory.EndsWith(@"/")) ? "" : @"/");
            }
            set
            {
                this._BridgePayArchiveDirectory = value;
            }
        }

        private string _DownloadDirectory = "";
        
        public string DownloadDirectory
        {
            get
            {
                return this._DownloadDirectory + ((this._DownloadDirectory.EndsWith(@"\")) ? "" : @"\");
            }
            set
            {
                this._DownloadDirectory = value;
            }
        }
       
        private string _RequestDirectory = "";
        
        public string RequestDirectory
        {
            get
            {
                return this._RequestDirectory + ((this._RequestDirectory.EndsWith(@"\")) ? "" : @"\");
            }
            set
            {
                this._RequestDirectory = value;
            }
        }

        private string _ArchiveDirectory = "";

        public string ArchiveDirectory
        {
            get
            {
                return this._ArchiveDirectory + ((this._ArchiveDirectory.EndsWith(@"\")) ? "" : @"\");
            }
            set
            {
                this._ArchiveDirectory = value;
            }
        }

        private string _ErrorDirectory = "";

        public string ErrorDirectory
        {
            get
            {
                return this._ErrorDirectory + ((this._ErrorDirectory.EndsWith(@"\")) ? "" : @"\");
            }
            set
            {
                this._ErrorDirectory = value;
            }
        }

        public string BridgePayUploadDirectory
        {
            get
            {
                return this._BridgePayUploadDirectory + ((this._BridgePayUploadDirectory.EndsWith(@"/")) ? "" : @"/");
            }
            set
            {
                this._BridgePayUploadDirectory = value;
            }
        }

        public string MessageWayAddress;
        public int MessageWayPort;
        public string MessageLogin;
        public string MessagePassword;
        public string MessagePrivateKey;
        public int DownloadTime;
        public int FailedDownloadThreshold;
        
        public string RequestRunTime;
        public string DownloadRunTime;
        public string SMSFrom;
        public string SMSTo;

        public string MerchantName;
        public string MerchantNumber;
        public string ProcessorName;
        public string VisaAcquirerBin;
        public string MasterCardICA;
        public string DiscoverPID;

        public ServiceConfiguration()
        {
            this.SMSFrom = "admin@merituspayment.com";
            this.SMSTo = "gw_notifications@merituspayment.com";
        }

        public string BridgePayClientName;
        public string BridgePayClientID;
        public string BridgePayAddress;
        public int BridgePayPort;
        public string BridgePayLogin;
        public string BridgePayPassword;
        public string BridgePayPublicKey;
        public string BridgePayTestMode;

    }
}
