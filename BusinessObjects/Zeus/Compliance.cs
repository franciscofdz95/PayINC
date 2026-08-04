#region Assembly PaymentXP.BusinessObjects.dll, v1.0.0.0
// C:\Users\abaruda\workspace\Development\Source\Library\BusinessObjects\bin\Debug\PaymentXP.BusinessObjects.dll
#endregion


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects
{
   
    public class Compliance : ICloneable
    {

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public Compliance Clone()
        {
            return (Compliance)this.MemberwiseClone();
        }

        public Compliance TicketClone = null;

        public void CloneTicket()
        {
            this.TicketClone = (Compliance)this.MemberwiseClone();
        }

        int m_CRMID = 0;
        string m_CRMUID = string.Empty;
        string m_CRMType = string.Empty;
        string m_CRMName = string.Empty;
        string m_VendorID = string.Empty;
        string m_UpdatedBy = string.Empty;
        string m_CreatedBy = string.Empty;
        string m_StatusUID = string.Empty;
        string m_Description = string.Empty;
        string m_Status = string.Empty;
        bool m_TPPCertifiedflag = false;
        bool m_AcceptTransactions = false;
        bool m_EnableFlag = false;
         DateTime m_CertifiedDate;
         DateTime m_CreatedDate;
         DateTime m_UpdateDate;
         DateTime m_DateCreatedUTC;
         DateTime m_DateModifiedUTC;
         //START:PXP-8395: Add PCI Validation Date and Last Scanned Date By Ali Khan
         DateTime m_PCIValidationDate;
         DateTime m_LastScannedDate;
         //END:PXP-8395: Add PCI Validation Date and Last Scanned Date By Ali Khan

         public string StatusUID
         {
             get { return m_StatusUID; }
             set { m_StatusUID = value; }
         }
        public string Description
         {
             get { return m_Description; }
             set { m_Description = value; }
         }

         public string Status
         {
             get { return m_Status; }
             set { m_Status = value; }
         }
         public DateTime DateModifiedUTC
         {
             get { return m_DateModifiedUTC; }
             set { m_DateModifiedUTC = value; }
         }
         public DateTime DateCreatedUTC
         {
             get { return m_DateCreatedUTC; }
             set { m_DateCreatedUTC = value; }
         }
         public DateTime CertifiedDate
         {
             get { return m_CertifiedDate; }
             set { m_CertifiedDate = value; }
         }
         public DateTime CreatedDate
         {
             get { return m_CreatedDate; }
             set { m_CreatedDate = value; }
         }
         public DateTime UpdateDate
         {
             get { return m_UpdateDate; }
             set { m_UpdateDate = value; }
         }

         public string CRMUID
        {
            get { return m_CRMUID; }
            set { m_CRMUID = value; }
        }
         public string CRMType
         {
             get { return m_CRMType; }
             set { m_CRMType = value; }
         }
         public string CRMName
         {
             get { return m_CRMName; }
             set { m_CRMName = value; }
         }
         public string VendorID
         {
             get { return m_VendorID; }
             set { m_VendorID = value; }
         }
         public string UpdatedBy
         {
             get { return m_UpdatedBy; }
             set { m_UpdatedBy = value; }
         }
         public string CreatedBy
         {
             get { return m_CreatedBy; }
             set { m_CreatedBy = value; }
         }


         public int CRMID
        {
            get { return m_CRMID; }
            set { m_CRMID = value; }

        }

         public bool TPPCertifiedflag
        {
            get { return m_TPPCertifiedflag; }
            set { m_TPPCertifiedflag = value; }
        }
         public bool AcceptTransactions
         {
             get { return m_AcceptTransactions; }
             set { m_AcceptTransactions = value; }
         }
       
         //START:PXP-8395: Add PCI Validation Date and Last Scanned Date By Ali Khan
         public DateTime PCIValidationDate
         {
             get { return m_PCIValidationDate; }
             set { m_PCIValidationDate = value; }
         }
         public bool EnableFlag
         {
             get { return m_EnableFlag; }
             set { m_EnableFlag = value; }
         }
        
         public DateTime LastScannedDate
         {
             get { return m_LastScannedDate; }
             set { m_LastScannedDate = value; }
         }
         //END:PXP-8395: Add PCI Validation Date and Last Scanned Date By Ali Khan
    }
}
