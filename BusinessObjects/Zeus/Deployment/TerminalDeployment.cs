using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class TerminalDeployment
    {
        //	members from table
        private SqlString m_strUID;
        private SqlString m_strTerminalsUID;
        private SqlBoolean m_bolFunctionsNeededVerified;
        private SqlBoolean m_bolFileBuildTypeVerified;
        private SqlBoolean m_bolSpecialPromptsVerified;
        private SqlBoolean m_bolFileBuiltVerified;
        private SqlBoolean m_bolImprinterPlateVerified;
        private SqlByte m_bytNumberOfPlates;
        private SqlBoolean m_bolWelcomeKitSentVerified;
        private SqlString m_strTerminalShippingsUID;
        private SqlBoolean m_bolTestTransactionVerified;
        private SqlBoolean m_bolTestTransactionPromptsVerified;
        private SqlBoolean m_bolSetupInfoSentToRepVerified;
        private SqlBoolean m_bolSetupInfoFax;
        private SqlBoolean m_bolSetupInfoEmail;
        private SqlBoolean m_bolTerminalShippedVerified;
        private SqlBoolean m_bolAccessoryCheckVerified;
        private SqlBoolean m_bolMerchantDownloadedVerified;
        private SqlByte m_bytMerchantDownloadCallCount;
        private SqlBoolean m_bolMerchantTrainingVerified;
        private SqlBoolean m_bolDuplicateTransactionsVerified;
        private SqlBoolean m_bolOrderSuppliesVerified;
        private SqlBoolean m_bolOrderSupplies;
        private SqlDateTime m_dteDateCreated;
        private SqlString m_strUserCreated;
        private SqlDateTime m_dteDateUpdated;
        private SqlString m_strUserUpdated;

        //  members from other tables
        private SqlString m_strMerchantAppUID;
        private SqlInt32 m_intMerchantID;
        private SqlString m_strBusinessDBAName;
        private SqlString m_strAuthPlatformUID;
        private SqlString m_strSettlePlatformUID;
        private SqlString m_strAuthPlatformMid;
        private SqlString m_strSettlePlatformMid;
        private SqlString m_strSettlePlatformTermID;

        //  members from no tables
        private SqlString m_strDownloadPhoneNumber;


        /// <summary>
        /// Default constructor.
        /// </summary>
        public TerminalDeployment()
        {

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
                
            }
        }

        /// <summary>
        /// The TerminalsUID field in the DB
        /// </summary>
        public string TerminalsUID
        {
            get
            {
                return (string)m_strTerminalsUID;
            }
            set
            {
                m_strTerminalsUID = value;
                
            }
        }

        /// <summary>
        /// The FunctionsNeededVerified field in the DB
        /// </summary>
        public bool FunctionsNeededVerified
        {
            get
            {
                return (bool)m_bolFunctionsNeededVerified;
            }
            set
            {
                m_bolFunctionsNeededVerified = value;
                
            }
        }

        /// <summary>
        /// The FileBuildTypeVerified field in the DB
        /// </summary>
        public bool FileBuildTypeVerified
        {
            get
            {
                return (bool)m_bolFileBuildTypeVerified;
            }
            set
            {
                m_bolFileBuildTypeVerified = value;
                
            }
        }

        /// <summary>
        /// The SpecialPromptsVerified field in the DB
        /// </summary>
        public bool SpecialPromptsVerified
        {
            get
            {
                return (bool)m_bolSpecialPromptsVerified;
            }
            set
            {
                m_bolSpecialPromptsVerified = value;
                
            }
        }

        /// <summary>
        /// The FileBuiltVerified field in the DB
        /// </summary>
        public bool FileBuiltVerified
        {
            get
            {
                return (bool)m_bolFileBuiltVerified;
            }
            set
            {
                m_bolFileBuiltVerified = value;
                
            }
        }

        /// <summary>
        /// The ImprinterPlateVerified field in the DB
        /// </summary>
        public bool ImprinterPlateVerified
        {
            get
            {
                return (bool)m_bolImprinterPlateVerified;
            }
            set
            {
                m_bolImprinterPlateVerified = value;
                
            }
        }

        /// <summary>
        /// The NumberOfPlates field in the DB
        /// </summary>
        public byte NumberOfPlates
        {
            get
            {
                return (byte)m_bytNumberOfPlates;
            }
            set
            {
                m_bytNumberOfPlates = value;
                
            }
        }

        /// <summary>
        /// The WelcomeKitSentVerified field in the DB
        /// </summary>
        public bool WelcomeKitSentVerified
        {
            get
            {
                return (bool)m_bolWelcomeKitSentVerified;
            }
            set
            {
                m_bolWelcomeKitSentVerified = value;
                
            }
        }

        /// <summary>
        /// The TerminalShippingsUID field in the DB
        /// </summary>
        public string TerminalShippingsUID
        {
            get
            {
                return (string)m_strTerminalShippingsUID;
            }
            set
            {
                m_strTerminalShippingsUID = value;
                
            }
        }

        /// <summary>
        /// The TestTransactionVerified field in the DB
        /// </summary>
        public bool TestTransactionVerified
        {
            get
            {
                return (bool)m_bolTestTransactionVerified;
            }
            set
            {
                m_bolTestTransactionVerified = value;
                
            }
        }

        /// <summary>
        /// The TestTransactionPromptsVerified field in the DB
        /// </summary>
        public bool TestTransactionPromptsVerified
        {
            get
            {
                return (bool)m_bolTestTransactionPromptsVerified;
            }
            set
            {
                m_bolTestTransactionPromptsVerified = value;
                
            }
        }

        /// <summary>
        /// The SetupInfoSentToRepVerified field in the DB
        /// </summary>
        public bool SetupInfoSentToRepVerified
        {
            get
            {
                return (bool)m_bolSetupInfoSentToRepVerified;
            }
            set
            {
                m_bolSetupInfoSentToRepVerified = value;
                
            }
        }

        /// <summary>
        /// The SetupInfoFax field in the DB
        /// </summary>
        public bool SetupInfoFax
        {
            get
            {
                return (bool)m_bolSetupInfoFax;
            }
            set
            {
                m_bolSetupInfoFax = value;
                
            }
        }

        /// <summary>
        /// The SetupInfoEmail field in the DB
        /// </summary>
        public bool SetupInfoEmail
        {
            get
            {
                return (bool)m_bolSetupInfoEmail;
            }
            set
            {
                m_bolSetupInfoEmail = value;
                
            }
        }

        /// <summary>
        /// The TerminalShippedVerified field in the DB
        /// </summary>
        public bool TerminalShippedVerified
        {
            get
            {
                return (bool)m_bolTerminalShippedVerified;
            }
            set
            {
                m_bolTerminalShippedVerified = value;
                
            }
        }

        /// <summary>
        /// The AccessoryCheckVerified field in the DB
        /// </summary>
        public bool AccessoryCheckVerified
        {
            get
            {
                return (bool)m_bolAccessoryCheckVerified;
            }
            set
            {
                m_bolAccessoryCheckVerified = value;
                
            }
        }

        /// <summary>
        /// The MerchantDownloadedVerified field in the DB
        /// </summary>
        public bool MerchantDownloadedVerified
        {
            get
            {
                return (bool)m_bolMerchantDownloadedVerified;
            }
            set
            {
                m_bolMerchantDownloadedVerified = value;
                
            }
        }

        /// <summary>
        /// The MerchantDownloadCallCount field in the DB
        /// </summary>
        public byte MerchantDownloadCallCount
        {
            get
            {
                return (byte)m_bytMerchantDownloadCallCount;
            }
            set
            {
                m_bytMerchantDownloadCallCount = value;
                
            }
        }

        /// <summary>
        /// The MerchantTrainingVerified field in the DB
        /// </summary>
        public bool MerchantTrainingVerified
        {
            get
            {
                return (bool)m_bolMerchantTrainingVerified;
            }
            set
            {
                m_bolMerchantTrainingVerified = value;
                
            }
        }

        /// <summary>
        /// The DuplicateTransactionsVerified field in the DB
        /// </summary>
        public bool DuplicateTransactionsVerified
        {
            get
            {
                return (bool)m_bolDuplicateTransactionsVerified;
            }
            set
            {
                m_bolDuplicateTransactionsVerified = value;
                
            }
        }

        /// <summary>
        /// The OrderSuppliesVerified field in the DB
        /// </summary>
        public bool OrderSuppliesVerified
        {
            get
            {
                return (bool)m_bolOrderSuppliesVerified;
            }
            set
            {
                m_bolOrderSuppliesVerified = value;
                
            }
        }

        /// <summary>
        /// The OrderSupplies field in the DB
        /// </summary>
        public bool OrderSupplies
        {
            get
            {
                return (bool)m_bolOrderSupplies;
            }
            set
            {
                m_bolOrderSupplies = value;
                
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
                
            }
        }

        /// <summary>
        /// The DateUpdated field in the DB
        /// </summary>
        public DateTime DateUpdated
        {
            get
            {
                return (DateTime)m_dteDateUpdated;
            }
            set
            {
                m_dteDateUpdated = value;
                
            }
        }

        /// <summary>
        /// The UserUpdated field in the DB
        /// </summary>
        public string UserUpdated
        {
            get
            {
                return (string)m_strUserUpdated;
            }
            set
            {
                m_strUserUpdated = value;
                
            }
        }

        /// <summary>
        /// The BusinessDBAName field in the DB
        /// </summary>
        public string BusinessDBAName
        {
            get
            {
                return (string)m_strBusinessDBAName;
            }
            set
            {
                m_strBusinessDBAName = value;                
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
            }
        }
        /// <summary>
        /// The SettlePlatformUID field in the DB
        /// </summary>
        public string SettlePlatformUID
        {
            get
            {
                return (string)m_strSettlePlatformUID;
            }
            set
            {
                m_strSettlePlatformUID = value;                
            }
        }

        /// <summary>
        /// The AuthPlatformMid field in the DB
        /// </summary>
        public string AuthPlatformMid
        {
            get
            {
                return (string)m_strAuthPlatformMid;
            }
            set
            {
                m_strAuthPlatformMid = value;                
            }
        }

        /// <summary>
        /// The SettlePlatformMid field in the DB
        /// </summary>
        public string SettlePlatformMid
        {
            get
            {
                return (string)m_strSettlePlatformMid;
            }
            set
            {
                m_strSettlePlatformMid = value;                
            }
        }

        /// <summary>
        /// The SettlePlatformTermID field in the DB
        /// </summary>
        public string SettlePlatformTermID
        {
            get
            {
                return (string)m_strSettlePlatformTermID;
            }
            set
            {
                m_strSettlePlatformTermID = value;                
            }
        }

        public string DownloadPhoneNumber
        {
            get
            {
                return (string)m_strDownloadPhoneNumber;
            }
            set
            {
                m_strDownloadPhoneNumber = value;
            }
        } 
    }
}
