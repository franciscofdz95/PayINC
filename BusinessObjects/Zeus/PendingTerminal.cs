using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class PendingTerminal
    {
        //	members from table
        private string m_strUID;
        private string m_strMerchantAppsUID;
        private string m_strTerminalTypeUID;
        private string m_MakerName;
        private string m_strType;
        private string m_strModel;
        private string m_strSerialNumber;
        private int m_intQuantity;
        private string m_strTerminalStatusUID;
        int m_Position;
        private string m_strUserCreated;
        private DateTime m_dteDateCreated;
        private string m_strUserUpdated;
        private DateTime m_dteDateUpdated;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public PendingTerminal()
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
        /// The MerchantAppsUID field in the DB
        /// </summary>
        public string MerchantAppsUID
        {
            get
            {
                return (string)m_strMerchantAppsUID;
            }
            set
            {
                m_strMerchantAppsUID = value;

            }
        }

        /// The TerminalTypeUID field in the DB
        /// </summary>
        public string TerminalTypeUID
        {
            get
            {
                return (string)m_strTerminalTypeUID;
            }
            set
            {
                m_strTerminalTypeUID = value;

            }
        }

        public string MakerName
        {
            get
            {
                return (string)m_MakerName;
            }
            set
            {
                m_MakerName = value;

            }
        }
        /// <summary>
        /// The Type field in the DB
        /// </summary>
        public string Type
        {
            get
            {
                return (string)m_strType;
            }
            set
            {
                m_strType = value;

            }
        }

        /// <summary>
        /// The Model field in the DB
        /// </summary>
        public string Model
        {
            get
            {
                return (string)m_strModel;
            }
            set
            {
                m_strModel = value;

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

            }
        }

        /// <summary>
        /// The Quantity field in the DB
        /// </summary>
        public int Quantity
        {
            get
            {
                return (int)m_intQuantity;
            }
            set
            {
                m_intQuantity = value;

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

            }
        }

        public int Position
        {
            get { return m_Position; }
            set { m_Position = value; }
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

    }
}
