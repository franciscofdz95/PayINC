using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Terminals
    {
        //	members from table
        private SqlString m_strUID;
        private SqlString m_strMerchantUID;
        private SqlInt32 m_intDeviceID;
        private SqlInt32 m_intTerminalNumber;
        private SqlString m_strTypeUID;
        private SqlString m_strTerminalStatusUID;
        private SqlString m_strCheckReaderUID;
        private SqlString m_strPindpadUID;
        private SqlString m_strEncryptionUID;
        private SqlString m_strAuthPlatformUID;
        private SqlString m_strApplicationUID;
        private SqlString m_strProviderUID;
        private SqlString m_strDownloadContactUID;
        private SqlString m_strOwnerhsipUID;
        private SqlString m_strFrequencyUID;
        private SqlString m_strShippingUID;
        private SqlString m_strBatchMethodUID;
        private SqlByte m_bytAuthTerminalNumber;
        private SqlMoney m_decPaymentAmount;
        private SqlMoney m_decShippingCost;
        private SqlString m_strSerialNumber;
        private SqlInt32 m_intLastDownload;
        private SqlString m_strPosConditionCode;
        private SqlString m_strCheckReaderSerialNumber;
        private SqlString m_strPinpadSerialNumber;
        private SqlInt32 m_intDownloadNumber;
        private SqlInt32 m_intInventoryAssetNumber;
        private SqlString m_strMerchantClub;
        private SqlInt32 m_intPbxAccessCode;
        private SqlString m_strShippingTrackingNumber;
        private SqlString m_strSpecialInstructions;
        private SqlDateTime m_dteBatchTime;
        private SqlInt32 m_intLeaseTerm;
        private SqlMoney m_decAnnualTaxHandling;
        private SqlMoney m_decTotalMonthlyLeaseCharge;
        private SqlDateTime m_dteDateCreated;
        private SqlString m_strUserCreated;

        private bool m_bIsDirty;

        public Terminals()
        {
            this.m_bIsDirty = false;
        }

        public bool IsDirty
        {
            get
            {
                return this.m_bIsDirty;
            }
        }

        /// <summary>
        /// The UID field in the DB
        /// </summary>
        public string UID
        {
            get
            {
                return (string)m_strUID;
            }
            set
            {
                m_strUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The MerchantUID field in the DB
        /// </summary>
        public string MerchantUID
        {
            get
            {
                return (string)m_strMerchantUID;
            }
            set
            {
                m_strMerchantUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The DeviceID field in the DB
        /// </summary>
        public int DeviceID
        {
            get
            {
                return (int)m_intDeviceID;
            }
            set
            {
                m_intDeviceID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The TerminalNumber field in the DB
        /// </summary>
        public int TerminalNumber
        {
            get
            {
                return (int)m_intTerminalNumber;
            }
            set
            {
                m_intTerminalNumber = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The TypeUID field in the DB
        /// </summary>
        public string TypeUID
        {
            get
            {
                return (string)m_strTypeUID;
            }
            set
            {
                m_strTypeUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The TerminalStatusUID field in the DB
        /// </summary>
        public string TerminalStatusUID
        {
            get
            {
                return (string)m_strTerminalStatusUID;
            }
            set
            {
                m_strTerminalStatusUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The CheckReaderUID field in the DB
        /// </summary>
        public string CheckReaderUID
        {
            get
            {
                return (string)m_strCheckReaderUID;
            }
            set
            {
                m_strCheckReaderUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The PindpadUID field in the DB
        /// </summary>
        public string PindpadUID
        {
            get
            {
                return (string)m_strPindpadUID;
            }
            set
            {
                m_strPindpadUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The EncryptionUID field in the DB
        /// </summary>
        public string EncryptionUID
        {
            get
            {
                return (string)m_strEncryptionUID;
            }
            set
            {
                m_strEncryptionUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The AuthPlatformUID field in the DB
        /// </summary>
        public string AuthPlatformUID
        {
            get
            {
                return (string)m_strAuthPlatformUID;
            }
            set
            {
                m_strAuthPlatformUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The ApplicationUID field in the DB
        /// </summary>
        public string ApplicationUID
        {
            get
            {
                return (string)m_strApplicationUID;
            }
            set
            {
                m_strApplicationUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The ProviderUID field in the DB
        /// </summary>
        public string ProviderUID
        {
            get
            {
                return (string)m_strProviderUID;
            }
            set
            {
                m_strProviderUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The DownloadContactUID field in the DB
        /// </summary>
        public string DownloadContactUID
        {
            get
            {
                return (string)m_strDownloadContactUID;
            }
            set
            {
                m_strDownloadContactUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The OwnerhsipUID field in the DB
        /// </summary>
        public string OwnerhsipUID
        {
            get
            {
                return (string)m_strOwnerhsipUID;
            }
            set
            {
                m_strOwnerhsipUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The FrequencyUID field in the DB
        /// </summary>
        public string FrequencyUID
        {
            get
            {
                return (string)m_strFrequencyUID;
            }
            set
            {
                m_strFrequencyUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The ShippingUID field in the DB
        /// </summary>
        public string ShippingUID
        {
            get
            {
                return (string)m_strShippingUID;
            }
            set
            {
                m_strShippingUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The BatchMethodUID field in the DB
        /// </summary>
        public string BatchMethodUID
        {
            get
            {
                return (string)m_strBatchMethodUID;
            }
            set
            {
                m_strBatchMethodUID = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The AuthTerminalNumber field in the DB
        /// </summary>
        public byte AuthTerminalNumber
        {
            get
            {
                return (byte)m_bytAuthTerminalNumber;
            }
            set
            {
                m_bytAuthTerminalNumber = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The PaymentAmount field in the DB
        /// </summary>
        public decimal PaymentAmount
        {
            get
            {
                return (decimal)m_decPaymentAmount;
            }
            set
            {
                m_decPaymentAmount = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The ShippingCost field in the DB
        /// </summary>
        public decimal ShippingCost
        {
            get
            {
                return (decimal)m_decShippingCost;
            }
            set
            {
                m_decShippingCost = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The SerialNumber field in the DB
        /// </summary>
        public string SerialNumber
        {
            get
            {
                return (string)m_strSerialNumber;
            }
            set
            {
                m_strSerialNumber = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The LastDownload field in the DB
        /// </summary>
        public int LastDownload
        {
            get
            {
                return (int)m_intLastDownload;
            }
            set
            {
                m_intLastDownload = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The PosConditionCode field in the DB
        /// </summary>
        public string PosConditionCode
        {
            get
            {
                return (string)m_strPosConditionCode;
            }
            set
            {
                m_strPosConditionCode = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The CheckReaderSerialNumber field in the DB
        /// </summary>
        public string CheckReaderSerialNumber
        {
            get
            {
                return (string)m_strCheckReaderSerialNumber;
            }
            set
            {
                m_strCheckReaderSerialNumber = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The PinpadSerialNumber field in the DB
        /// </summary>
        public string PinpadSerialNumber
        {
            get
            {
                return (string)m_strPinpadSerialNumber;
            }
            set
            {
                m_strPinpadSerialNumber = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The DownloadNumber field in the DB
        /// </summary>
        public int DownloadNumber
        {
            get
            {
                return (int)m_intDownloadNumber;
            }
            set
            {
                m_intDownloadNumber = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The InventoryAssetNumber field in the DB
        /// </summary>
        public int InventoryAssetNumber
        {
            get
            {
                return (int)m_intInventoryAssetNumber;
            }
            set
            {
                m_intInventoryAssetNumber = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The MerchantClub field in the DB
        /// </summary>
        public string MerchantClub
        {
            get
            {
                return (string)m_strMerchantClub;
            }
            set
            {
                m_strMerchantClub = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The PbxAccessCode field in the DB
        /// </summary>
        public int PbxAccessCode
        {
            get
            {
                return (int)m_intPbxAccessCode;
            }
            set
            {
                m_intPbxAccessCode = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The ShippingTrackingNumber field in the DB
        /// </summary>
        public string ShippingTrackingNumber
        {
            get
            {
                return (string)m_strShippingTrackingNumber;
            }
            set
            {
                m_strShippingTrackingNumber = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The SpecialInstructions field in the DB
        /// </summary>
        public string SpecialInstructions
        {
            get
            {
                return (string)m_strSpecialInstructions;
            }
            set
            {
                m_strSpecialInstructions = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The BatchTime field in the DB
        /// </summary>
        public DateTime BatchTime
        {
            get
            {
                return (DateTime)m_dteBatchTime;
            }
            set
            {
                m_dteBatchTime = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The LeaseTerm field in the DB
        /// </summary>
        public int LeaseTerm
        {
            get
            {
                return (int)m_intLeaseTerm;
            }
            set
            {
                m_intLeaseTerm = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The AnnualTaxHandling field in the DB
        /// </summary>
        public decimal AnnualTaxHandling
        {
            get
            {
                return (decimal)m_decAnnualTaxHandling;
            }
            set
            {
                m_decAnnualTaxHandling = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The TotalMonthlyLeaseCharge field in the DB
        /// </summary>
        public decimal TotalMonthlyLeaseCharge
        {
            get
            {
                return (decimal)m_decTotalMonthlyLeaseCharge;
            }
            set
            {
                m_decTotalMonthlyLeaseCharge = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The DateCreated field in the DB
        /// </summary>
        public DateTime DateCreated
        {
            get
            {
                return (DateTime)m_dteDateCreated;
            }
            set
            {
                m_dteDateCreated = value;
                m_bIsDirty = true;
            }
        }

        /// <summary>
        /// The UserCreated field in the DB
        /// </summary>
        public string UserCreated
        {
            get
            {
                return (string)m_strUserCreated;
            }
            set
            {
                m_strUserCreated = value;
                m_bIsDirty = true;
            }
        }
    }
}
