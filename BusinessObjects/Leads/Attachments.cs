using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Attachments
    {
        string m_AttachmentID = string.Empty;
        string m_EmailBlasterID = string.Empty;
        string m_Name = string.Empty;        
        string m_FileName = string.Empty;       
        byte[] m_Image;        
        bool m_Checked;

        public string AttachmentID
        {
            get { return m_AttachmentID; }
            set { m_AttachmentID = value; }
        }

        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        public string EmailBlasterID
        {
            get { return m_EmailBlasterID; }
            set { m_EmailBlasterID = value; }
        }

        public string FileName
        {
            get { return m_FileName; }
            set { m_FileName = value; }
        }

        public byte[] Image
        {
            get { return m_Image; }
            set { m_Image = value; }
        }

        public bool Checked
        {
            get { return m_Checked; }
            set { m_Checked = value; }
        }

    }
}
