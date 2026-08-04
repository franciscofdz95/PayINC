using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Zeus
{
    public abstract class Merchant : ICloneable
    {
        #region Implementing ICloneable

        object ICloneable.Clone()
        {
            return this.Clone();
        }

        public Merchant Clone()
        {
            return (Merchant)this.MemberwiseClone();
        }

        public Merchant MerchantAppClone = null;

        public void CloneMerchantApp()
        {
            this.MerchantAppClone = (Merchant)this.MemberwiseClone();
        }

        #endregion

        #region Properties

        
        // 1. MERCHANT INFORMATION VARIABLES
        private int m_AchID = 0; 
        private int m_AgentID = 0;
        private string m_DSCFeeAcctUID = string.Empty;
        private string m_AssignToUID = string.Empty;
        private string m_MerchantAppUID = string.Empty;
        private string m_MerchantKey = string.Empty;
        private int m_ID = 0;
        private string m_LeadsUID = string.Empty;
        private string m_StatusUID = string.Empty;
        private string m_StatusName = string.Empty;
        private string m_ReportStatusGroup = string.Empty;
        private string m_MerchantAppTypeUID = string.Empty;
        private string m_AgentUID = string.Empty;
        private string m_AgentDBA = string.Empty;
        private string m_AgentFirstLastName = string.Empty;
        private string m_AgentPhone = string.Empty;
        private string m_PrivateLabelUID = string.Empty;
        private string m_GatewayModeUID = string.Empty;
        private string m_Descriptor = string.Empty;
        private string m_BusinessLegalName = string.Empty;
        private string m_BusinessDBAName = string.Empty;
        private string m_BusinessAddress = string.Empty;
        private string m_BusinessCity = string.Empty;
        private string m_BusinessCounty = string.Empty;
        private string m_BusinessState = string.Empty;
        private string m_BusinessZip = string.Empty;
        private string m_BusinessMailingAddress = string.Empty;
        private string m_BusinessMailingCity = string.Empty;
        private string m_BusinessMailingCounty = string.Empty;
        private string m_BusinessMailingState = string.Empty;
        private string m_BusinessMailingZip = string.Empty;
        private string m_BusinessPhone = string.Empty;
        private string m_BusinessDBAPhone = string.Empty;
        private string m_BusinessFax = string.Empty;
        private string m_BusinessContact = string.Empty;
        private string m_BusinessContactTitle = string.Empty;
        private string m_BusinessTaxID = string.Empty;
        private string m_BusinessLicense = string.Empty;
        private string m_BusinessStateFiled = string.Empty;
        private string m_BusinessWebsite = string.Empty;
        private string m_BusinessEmailAddress = string.Empty;
        private string m_BusinessType = string.Empty;
     

        private Dictionary<int, MerchantAlerts> m_MerchantAlerts = null;

        public Dictionary<int, MerchantAlerts> MerchantAlerts
        {
            get { return m_MerchantAlerts; }
            set { m_MerchantAlerts = value; }
        }




        bool m_HasMerchantPin = false;

        public bool HasMerchantPin
        {
            get { return m_HasMerchantPin; }
            set { m_HasMerchantPin = value; }
        }

      

        bool m_UseAdvancedReporting = false;

        public bool UseAdvancedReporting
        {
            get { return m_UseAdvancedReporting; }
            set { m_UseAdvancedReporting = value; }
        }

       

        //bool m_EnableDeviceCheck = false;
        //bool m_EnableHighTicketDeviceCheck = false;   


        // 1. MERCHANT INFORMATION PROPERTIES
        public string DSCFeeAcctUID
        {
            get { return m_DSCFeeAcctUID; }
            set { m_DSCFeeAcctUID = value; }
        }

        public string AssignToUID
        {
            get { return m_AssignToUID; }
            set { m_AssignToUID = value; }
        }

        public string MerchantAppUID
        {
            get { return m_MerchantAppUID; }
            set { m_MerchantAppUID = value; }
        }

        public string MerchantKey
        {
            get { return m_MerchantKey; }
            set { m_MerchantKey = value; }
        }

        public int AchID
        {
            get { return m_AchID; }
            set { m_AchID = value; }
        }

        public int ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        public string MerchantAppTypeUID
        {
            get { return m_MerchantAppTypeUID; }
            set { m_MerchantAppTypeUID = value; }
        }

        public string StatusUID
        {
            get { return m_StatusUID; }
            set { m_StatusUID = value; }
        }

        public string StatusName
        {
            get { return m_StatusName; }
            set { m_StatusName = value; }
        }

        public string ReportStatusGroup
        {
            get { return m_ReportStatusGroup; }
            set { m_ReportStatusGroup = value; }
        }

        public string LeadsUID
        {
            get { return m_LeadsUID; }
            set { m_LeadsUID = value; }
        }

        public string AgentUID
        {
            get { return m_AgentUID; }
            set { m_AgentUID = value; }
        }

        public int AgentID
        {
            get { return m_AgentID; }
            set { m_AgentID = value; }
        }

        public string AgentDBA
        {
            get { return m_AgentDBA; }
            set { m_AgentDBA = value; }
        }

        public string AgentFirstLastName
        {
            get { return m_AgentFirstLastName; }
            set { m_AgentFirstLastName = value; }
        }

        public string AgentPhone
        {
            get { return m_AgentPhone; }
            set { m_AgentPhone = value; }
        }

        public string PrivateLabelUID
        {
            get { return m_PrivateLabelUID; }
            set { m_PrivateLabelUID = value; }
        }

        public string GatewayModeUID
        {
            get { return m_GatewayModeUID; }
            set { m_GatewayModeUID = value; }
        }

        public string Descriptor
        {
            get { return m_Descriptor; }
            set { m_Descriptor = value; }
        }

        public string BusinessLegalName
        {
            get { return m_BusinessLegalName; }
            set { m_BusinessLegalName = value; }
        }

        public string BusinessDBAName
        {
            get { return m_BusinessDBAName; }
            set { m_BusinessDBAName = value; }
        }

        public string BusinessAddress
        {
            get { return m_BusinessAddress; }
            set { m_BusinessAddress = value; }
        }

        public string BusinessCity
        {
            get { return m_BusinessCity; }
            set { m_BusinessCity = value; }
        }

        public string BusinessCounty
        {
            get { return m_BusinessCounty; }
            set { m_BusinessCounty = value; }
        }

        public string BusinessState
        {
            get { return m_BusinessState; }
            set { m_BusinessState = value; }
        }

        public string BusinessZip
        {
            get { return m_BusinessZip; }
            set { m_BusinessZip = value; }
        }

        public string BusinessMailingAddress
        {
            get { return m_BusinessMailingAddress; }
            set { m_BusinessMailingAddress = value; }
        }

        public string BusinessMailingCity
        {
            get { return m_BusinessMailingCity; }
            set { m_BusinessMailingCity = value; }
        }

        public string BusinessMailingCounty
        {
            get { return m_BusinessMailingCounty; }
            set { m_BusinessMailingCounty = value; }
        }

        public string BusinessMailingState
        {
            get { return m_BusinessMailingState; }
            set { m_BusinessMailingState = value; }
        }

        public string BusinessMailingZip
        {
            get { return m_BusinessMailingZip; }
            set { m_BusinessMailingZip = value; }
        }

        public string BusinessPhone
        {
            get { return m_BusinessPhone; }
            set { m_BusinessPhone = value; }
        }

        public string BusinessDBAPhone
        {
            get { return m_BusinessDBAPhone; }
            set { m_BusinessDBAPhone = value; }
        }

        public string BusinessFax
        {
            get { return m_BusinessFax; }
            set { m_BusinessFax = value; }
        }

        public string BusinessContact
        {
            get { return m_BusinessContact; }
            set { m_BusinessContact = value; }
        }

        public string BusinessContactTitle
        {
            get { return m_BusinessContactTitle; }
            set { m_BusinessContactTitle = value; }
        }

        public string BusinessTaxID
        {
            get { return m_BusinessTaxID; }
            set { m_BusinessTaxID = value; }
        }

        public string BusinessLicense
        {
            get { return m_BusinessLicense; }
            set { m_BusinessLicense = value; }
        }

        public string BusinessStateFiled
        {
            get { return m_BusinessStateFiled; }
            set { m_BusinessStateFiled = value; }
        }

        public string BusinessWebsite
        {
            get { return m_BusinessWebsite; }
            set { m_BusinessWebsite = value; }
        }

        public string BusinessEmailAddress
        {
            get { return m_BusinessEmailAddress; }
            set { m_BusinessEmailAddress = value; }
        }

        public string BusinessType
        {
            get { return m_BusinessType; }
            set { m_BusinessType = value; }
        }

        public string GatewayMode
        {
            get
            {
                switch (this.GatewayModeUID.ToUpper())
                {
                    case Constants.GATEWAY_MODE_TEST:
                        return "TEST";

                    case Constants.GATEWAY_MODE_LIVE:
                        return "LIVE";

                    default:
                        return string.Empty;
                }
            }
        }

        private Platform _AuthPlatform;

        public Platform AuthPlatform
        {
            get
            {
                return this._AuthPlatform;
            }
            protected set
            {
                this._AuthPlatform = value;
            }
        }

        private string _DivisionNumber = "";

        /// <summary>
        /// get/set: Compass Platform specific field. Used to retrieve the Merchant info on the First Data side.
        /// This field is absolutely REQUIRED if the merchant is processing transaction on Compass for authorizations
        /// and/or settlement. This field is A.K.A. External Number on First Data's POS Management Web app
        /// </summary>
        public string DivisionNumber
        {
            get
            {
                return this._DivisionNumber;
            }
            protected set
            {
                this._DivisionNumber = value;
            }
        }

        private string _Key = "";

        public string Key
        {
            private get
            {
                return this._Key;
            }
            set
            {
                this._Key = value;
            }
        }

        #endregion

        

        #region Methods



        #endregion
    }
}
