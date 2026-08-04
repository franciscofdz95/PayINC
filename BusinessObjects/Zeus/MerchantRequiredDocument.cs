using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantRequiredDocument
    {
        string m_MerchantUID	= string.Empty;
        string m_DocumentUID = string.Empty;
        string m_DocumentType = string.Empty;
        string m_StatusUID= string.Empty;
        string m_ImageUID = string.Empty;
        bool m_Required;
        bool m_Received;
        bool m_Approved;
        DateTime m_DateReceived;
        bool m_Scanned;
        IList<DocImage> m_Images;
        string m_FiledName = string.Empty;
        string m_FolderName	= string.Empty;
        string m_Notes= string.Empty;
        string m_Reason= string.Empty;
        string m_Other= string.Empty;
        DateTime m_DateCreated;
        string m_UserCreated;
        string m_UserModified;

        bool m_Insert = false;

        public string MerchantUID
        {
            get { return m_MerchantUID; }
            set { m_MerchantUID = value; }
        }

        public string DocumentUID
        {
            get { return m_DocumentUID; }
            set { m_DocumentUID = value; }
        }
        public string DocumentType
        {
            get { return m_DocumentType; }
            set { m_DocumentType = value; }
        }
       
        public string StatusUID
         {
             get { return m_StatusUID; }
             set { m_StatusUID = value; }
         }
        public string ImageUID
         {
             get { return m_ImageUID; }
             set { m_ImageUID = value; }
         }

        public string UserModified
        {
            get { return m_UserModified; }
            set { m_UserModified = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }
        
        public bool Insert
        {
            get { return m_Insert; }
            set { m_Insert = value; }
        }

        public bool Required
        {
            get { return m_Required; }
            set { m_Required = value; }
        }


        public bool Received
        {
            get { return m_Received; }
            set { m_Received = value; }
        }


        public bool Approved
        {
            get { return m_Approved; }
            set { m_Approved = value; }
        }


        public DateTime DateReceived
        {  
            get { return m_DateReceived; }
            set { m_DateReceived = value; }
        }

        public bool Scanned
        {
            get { return m_Scanned; }
            set { m_Scanned = value; }
        }

        public IList<DocImage> Images
        {
            get { return m_Images; }
            set { m_Images = value; }
        }

        public string FiledName
        {
            get { return m_FiledName; }
            set { m_FiledName = value; }
        }

        public string FolderName
        {
            get { return m_FolderName; }
            set { m_FolderName = value; }
        }

        public string Notes
        {
            get { return m_Notes; }
            set { m_Notes = value; }
        }

        public string Reason
        {
            get { return m_Reason; }
            set { m_Reason = value; }
        }

        public string Other
        {
            get { return m_Other; }
            set { m_Other = value; }
        }
        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }
















    }
}
