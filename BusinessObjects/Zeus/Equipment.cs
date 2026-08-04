using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Equipment : ICloneable
    {
        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public Equipment Clone()
        {
            return (Equipment)this.MemberwiseClone();
        }

        string m_UID = string.Empty;
        string m_MerchantAppsUID = string.Empty;
        string m_EqupipmentTypeUID = string.Empty;
        string m_EqupipmentMakerUID = string.Empty;
        string m_ItemUID = string.Empty;
        string m_TerminalStatusUID = string.Empty;
        string m_Type = string.Empty;
        string m_Maker = string.Empty;
        string m_Model = string.Empty;
        string m_SerialNumber = string.Empty;
        string m_DeviceID = string.Empty;
        string m_TerminalNumber = string.Empty;
        int m_Quantity = 0;
        int m_Position;
        string m_ApplicationID = string.Empty;
        string m_DownloadNumber = string.Empty;
        string m_ShippingTrackingNumber = string.Empty;
        string m_ShippingUID = string.Empty;
        string m_TerminalShippings = string.Empty;

        DateTime m_DateCreated;
        DateTime m_DateCreatedUTC;
        string m_UserCreated = string.Empty;
        string m_UserUpdated = string.Empty;
        DateTime m_DateUpdated;
        DateTime m_DateUpdatedUTC;
        //PXP-2319
        string m_EMVCompliance = string.Empty;
        //PXP-3014
        string m_EMVComplianceMerchant = string.Empty;
        int m_QIRVendorId;
        string m_QIRCompany;
        //Niranjan PXP-8045
        int m_DeployTypeID;

        string m_DeployType;
        //Added by Koshlendra for PXP-8430
        int m_RecordID;
        string m_TerminalNumberVAR = string.Empty;
        string m_StoreNumberVAR = string.Empty;
        public string UID
        {
            get { return m_UID; }
            set { m_UID = value; }
        }
        public string MerchantAppsUID
        {
            get { return m_MerchantAppsUID; }
            set { m_MerchantAppsUID = value; }
        }
        public string EqupipmentTypeUID
        {
            get { return m_EqupipmentTypeUID; }
            set { m_EqupipmentTypeUID = value; }
        }
        public string EqupipmentMakerUID
        {
            get { return m_EqupipmentMakerUID; }
            set { m_EqupipmentMakerUID = value; }
        }
        public string ItemUID
        {
            get { return m_ItemUID; }
            set { m_ItemUID = value; }
        }

        public string TerminalStatusUID
        {
            get { return m_TerminalStatusUID; }
            set { m_TerminalStatusUID = value; }
        }

        public string Type
        {
            get { return m_Type; }
            set { m_Type = value; }
        }
        public string Maker
        {
            get { return m_Maker; }
            set { m_Maker = value; }
        }
        public string Model
        {
            get { return m_Model; }
            set { m_Model = value; }
        }
        public string SerialNumber
        {
            get { return m_SerialNumber; }
            set { m_SerialNumber = value; }
        }
        public string DeviceID
        {
            get { return m_DeviceID; }
            set { m_DeviceID = value; }
        }
        public string TerminalNumber
        {
            get { return m_TerminalNumber; }
            set { m_TerminalNumber = value; }
        }
        public int Quantity
        {
            get { return m_Quantity; }
            set { m_Quantity = value; }
        }
        public int Position
        {
            get { return m_Position; }
            set { m_Position = value; }
        }
        public string ApplicationID
        {
            get { return m_ApplicationID; }
            set { m_ApplicationID = value; }
        }
        public string DownloadNumber
        {
            get { return m_DownloadNumber; }
            set { m_DownloadNumber = value; }
        }
        public string ShippingTrackingNumber
        {
            get { return m_ShippingTrackingNumber; }
            set { m_ShippingTrackingNumber = value; }
        }
        public string ShippingUID
        {
            get { return m_ShippingUID; }
            set { m_ShippingUID = value; }
        }
        public string TerminalShippings
        {
            get { return m_TerminalShippings; }
            set { m_TerminalShippings = value; }
        }

        public DateTime DateCreated
        {
            get { return m_DateCreated; }
            set { m_DateCreated = value; }
        }

        public DateTime DateCreatedUTC
        {
            get { return m_DateCreatedUTC; }
            set { m_DateCreatedUTC = value; }
        }

        public string UserCreated
        {
            get { return m_UserCreated; }
            set { m_UserCreated = value; }
        }
        public string UserUpdated
        {
            get { return m_UserUpdated; }
            set { m_UserUpdated = value; }
        }

        public DateTime DateUpdated
        {
            get { return m_DateUpdated; }
            set { m_DateUpdated = value; }
        }

        public DateTime DateUpdatedUTC
        {
            get { return m_DateUpdatedUTC; }
            set { m_DateUpdatedUTC = value; }
        }

        //PXP-2319
        public string EMVCompliance
        {
            get { return m_EMVCompliance; }
            set { m_EMVCompliance = value; }
        }

        //PXP-3014
        public string EMVComplianceMerchant
        {
            get { return m_EMVComplianceMerchant; }
            set { m_EMVComplianceMerchant = value; }
        }

        bool m_IsEnabled;
        public bool IsEnabled
        {
            get { return m_IsEnabled; }
            set { m_IsEnabled = value; }
        }
        public int QIRVendorId
        {
            get { return m_QIRVendorId; }
            set { m_QIRVendorId = value; }
        }
        public string QIRCompany
        {
            get { return m_QIRCompany; }
            set { m_QIRCompany = value; }
        }
        //Niranjan PXP-8045
        public int DeployTypeID
        {
            get { return m_DeployTypeID; }
            set { m_DeployTypeID = value; }
        }
        public string DeployType
        {
            get { return m_DeployType; }
            set { m_DeployType = value; }
        }
        //Added for PXP-8430 by koshlendra start
        public int RecordID
        {
            get { return m_RecordID; }
            set { m_RecordID = value; }
        }
        //Added for PXP-8430 by koshlendra end
        public string TerminalNumberVAR
        {
            get { return m_TerminalNumberVAR; }
            set { m_TerminalNumberVAR = value; }
        }
        public string StoreNumberVAR
        {
            get { return m_StoreNumberVAR; }
            set { m_StoreNumberVAR = value; }
        }
    }

}
