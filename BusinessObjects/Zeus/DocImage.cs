using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class DocImage
    {
        string m_UID = string.Empty;
        string m_ImageUID = string.Empty;
        byte[] m_Image;

        public DocImage()
        {
        }
        public DocImage(byte[] image)
        {
            m_Image = image;
        }

        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }

        public string ImageUID
        {
            get { return m_ImageUID; }
            set { m_ImageUID = value; }
        }

        public byte[] Image
        {
            get { return m_Image; }
            set { m_Image = value; }
        }
    }
}
