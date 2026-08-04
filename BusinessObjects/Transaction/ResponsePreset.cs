using System;
using System.Data;
using System.Configuration;

/// <summary>
/// Summary description for TransactionResponse
/// </summary>

namespace PaymentXP.BusinessObjects
{
    public class ResponsePreset
    {
        private string m_PresetID = string.Empty;
        private DateTime m_PostedDate = DateTime.Now;
        private string m_Message = string.Empty;
        private int m_Success;
        private string m_Status = string.Empty;


        public int Success
        {
            get { return m_Success; }
            set
            {
                m_Success = value;

                switch (m_Success)
                {
                    case 0:
                        m_Status = "DENIED";
                        break;
                    case 1:
                        m_Status = "APPROVED";
                        break;
                    case 2:
                        m_Status = "TIMEOUT";
                        break;
                    case 3:
                        m_Status = "CANCEL";
                        break;
                    default:
                        m_Status = "TIMEOUT";
                        break;
                }

            }
        }



        public string Status
        {
            get { return m_Status; }
        }

        public string PresetID
        {
            get { return m_PresetID; }
            set { m_PresetID = value; }
        }
        
        public DateTime PostedDate
        {
            get { return m_PostedDate; }
            set { m_PostedDate = value; }
        }

        public string Message
        {
            get { return m_Message; }
            set { m_Message = value; }
        }

    }
}