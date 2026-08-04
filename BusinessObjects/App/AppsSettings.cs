using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    [Serializable]
    public class AppsSettings
    {

        public bool DisplayMerchantsells { set; get; }

        public bool DisplayLocationTypesUID { set; get; }

        public bool DisplaySquareFootageUID { set; get; }

        public bool DisplayAreaZonesUID { set; get; }

        public bool DisplayTinfoAverageMonthlyVMCVolume { set; get; }

        //PXP-6511 abarua
        public bool DisplayDepositsFutureServices { set; get; }
        public bool DisplayBusinessCashCarry { set; get; }
        //PXP-5087
        public bool DisplayReturnCancelPolicy { set; get; }
        public bool DisplayRefundPolicyAwareness { set; get; }
        public bool DisplayTinfoAverageMonthlyAMEXVolume { set; get; }
        public bool DisplayRefundPolicyAwarenessReason { set; get; }
        public bool DisplayBusinessBankruptcy { set; get; }
        public bool DisplayAssociatedPrincipalTerminated { set; get; }
        //PXP-5933 abarua
        public bool DisplayBusinessBankruptcyReason { set; get; }
        public bool DisplayAssociatedPrincipalTerminatedReason { set; get; }

        //PXP-4950
        public bool DisplayThirdPartyCardDataAcess { set; get; }
        public bool DisplayThirdPartyCardDataAcessList { set; get; }
        public bool DisplayCBMS { set; get; }
        public bool DisplayCBMSList { set; get; }
        public bool DisplayGuarantorBy { set; get; }
        public bool DisplayIncrementalPayments { set; get; }
        public bool DisplayIncrementalDeposit1 { set; get; }
        public bool DisplayIncrementalDeposit2 { set; get; }
        public bool DisplayIncrementalDeposit3 { set; get; }
        public bool DisplayIncrementalDeposit4 { set; get; }
        public bool DisplayOtherAdvertise { set; get; }

        //PXP-6019 ABARUA
        public bool DisplayShippingServices { set; get; }
        public bool DisplayOtherShippingServices { set; get; }
        //Ani - PXP-6018
        public bool DisplayCustomerPaidInFullPoint { set; get; }


        public bool DisplayTinfoAverageVMCTicket { set; get; }

        public bool DisplayTinfoHighestTicketAmount { set; get; }

        public bool DisplayVendorName { set; get; }

        public bool DisplayPhoneNumber { set; get; }

        public bool DisplaySalesMethod { set; get; }

        public bool DisplayReturnPoliciesUID { set; get; }

        public bool DisplaycbxExistingAMEX { set; get; }

        public bool DisplayNetwork { set; get; }

        public bool DisplayWebsite { set; get; }

        public bool DisplayProductSold { set; get; }

        public bool DisplayThirdParty { set; get; }

        public bool DisplaySoftware { set; get; }

        public bool DisplayDeliveryTime { set; get; }

        public bool DisplayInternationalSales { set; get; }

        public bool DisplayProductOwner { set; get; }

        public bool DisplayConsumers { set; get; }

        public bool DisplayFulfillment { set; get; }

        public bool DisplayVendorList { set; get; }

        public bool DisplayAdvertise { set; get; }

        public bool DisplayWarranty { set; get; }

        public bool DisplayCRMVendor { set; get; }
        public bool DisplayCRM_Name { set; get; }
        //PXP-7899 Start Sanidhya
        public bool DisplayOtherCRM_Name { set; get; }
        //PXP-7899 end

        // Start PXP-6055 Fady Massoud 07/26/2018        
        public bool DisplayShoppingCart { set; get; }
        public bool DisplayShoppingCart_Name { set; get; }
        // End PXP-6055 Fady Massoud 07/26/2018

        public bool DisplayCallCenter { set; get; }
        public bool DisplayCall_Name { set; get; }

        public bool DisplaySeasonal { set; get; }

        public bool DisplaySeasonalMonths { set; get; }

        public bool DisplayAMEXMID { set; get; }

        public bool DisplayBusinessWebsite { set; get; }

        public bool DisplayConsumersDeposit { set; get; }

        public bool DisplayFulfilmentHouse { set; get; }

        public bool DisplayVendors { set; get; }

        public bool DisplayAmexStatement { set; get; }

        public bool DisplayProcessMethod { set; get; }

        public bool DisplayProductFulfillment { set; get; }


        public bool RequiredMerchantsells { set; get; }

        public bool RequiredLocationTypesUID { set; get; }

        public bool RequiredSquareFootageUID { set; get; }

        public bool RequiredAreaZonesUID { set; get; }

        public bool RequiredTinfoAverageMonthlyVMCVolume { set; get; }

        //PXP-6511 abarua
        public bool RequiredDepositsFutureServices { set; get; }
        public bool RequiredBusinessCashCarry { set; get; }
        //PXP-5087
        public bool RequiredTinfoAverageMonthlyAMEXVolume { set; get; }
        public bool RequiredReturnCancelPolicy { set; get; }
        public bool RequiredRefundPolicyAwareness { set; get; }
        public bool RequiredRefundPolicyAwarenessReason { set; get; }
        public bool RequiredBusinessBankruptcy { set; get; }
        public bool RequiredAssociatedPrincipalTerminated { set; get; }

        //PXP-5933 abarua
        public bool RequiredBusinessBankruptcyReason { set; get; }
        public bool RequiredAssociatedPrincipalTerminatedReason { set; get; }
        //PXP-4950
        public bool RequiredThirdPartyCardDataAcess { set; get; }
        public bool RequiredThirdPartyCardDataAcessList { set; get; }
        public bool RequiredCBMS { set; get; }
        public bool RequiredCBMSList { set; get; }
        public bool RequiredGuarantorBy { set; get; }
        public bool RequiredIncrementalPayments { set; get; }
        public bool RequiredIncrementalDeposit1 { set; get; }
        public bool RequiredIncrementalDeposit2 { set; get; }
        public bool RequiredIncrementalDeposit3 { set; get; }
        public bool RequiredIncrementalDeposit4 { set; get; }
        public bool RequiredOtherAdvertise { set; get; }

        //Ani - PXP-6018
        public bool RequiredCustomerPaidInFullPoint { set; get; }

        public bool RequiredTinfoAverageVMCTicket { set; get; }

        public bool RequiredTinfoHighestTicketAmount { set; get; }

        public bool RequiredVendorName { set; get; }

        public bool RequiredPhoneNumber { set; get; }

        public bool RequiredSalesMethod { set; get; }

        public bool RequiredReturnPoliciesUID { set; get; }

        public bool RequiredcbxExistingAMEX { set; get; }

        public bool RequiredNetwork { set; get; }

        public bool RequiredWebsite { set; get; }

        public bool RequiredProductSold { set; get; }

        public bool RequiredThirdParty { set; get; }

        public bool RequiredSoftware { set; get; }

        public bool RequiredDeliveryTime { set; get; }

        public bool RequiredInternationalSales { set; get; }

        public bool RequiredProductOwner { set; get; }

        public bool RequiredConsumers { set; get; }

        public bool RequiredFulfillment { set; get; }
        /// <summary>
        /// US-3170 AppXP: Add question 12 and 13 in MOTO/Internet Questionaire
        /// </summary>
        public bool RequiredCRMVendor { set; get; }
        public bool RequiredCRM_Name { set; get; }
        //PXP-7899 Sanidhya Start
        public bool RequiredOtherCRM_Name { get; set; }
        //PXP-7899 Sanidhya Start

        //Start PXP-6005 Fady Massoud 07/26/2018
        public bool RequiredShoppingCart { set; get; }
        public bool RequiredShoppingCart_Name { set; get; }
        //End PXP-6005 Fady Massoud 07/26/2018

        public bool RequiredCallCenter { set; get; }
        public bool RequiredCall_Name { set; get; }

        public bool RequiredVendorList { set; get; }

        public bool RequiredAdvertise { set; get; }

        //PXP-6019 ABARUA
        public bool RequiredShippingServices { set; get; }
        public bool RequiredOtherShippingServices { set; get; }

        public bool RequiredWarranty { set; get; }

        public bool RequiredSeasonal { set; get; }

        public bool RequiredSeasonalMonths { set; get; }

        public bool RequiredAMEXMID { set; get; }

        public bool RequiredBusinessWebsite { set; get; }

        public bool RequiredConsumersDeposit { set; get; }

        public bool RequiredFulfilmentHouse { set; get; }

        public bool RequiredVendors { set; get; }

        public bool RequiredAmexStatement { set; get; }

        public bool RequiredProcessMethod { set; get; }

        public bool RequiredProductFulfillment { set; get; }
       
        /// <summary>
        /// US-3170 AppXP: Add question 12 and 13 in MOTO/Internet Questionaire
        /// </summary>
        private string m_OverrideCRMVendor = string.Empty;
        public string OverrideCRMVendor { set { m_OverrideCRMVendor = value; } get { return m_OverrideCRMVendor; } }
        private string m_OverrideCRM_Name = string.Empty;
        public string OverrideCRM_Name { set { m_OverrideCRM_Name = value; } get { return m_OverrideCRM_Name; } }
        //PXP-7899 Start Sanidhya
        private string m_OverrideOtherCRM_Name = string.Empty;
        public string OverrideOtherCRM_Name { set { m_OverrideOtherCRM_Name = value; } get { return m_OverrideOtherCRM_Name; } }
        //PXP-7899 end
        //Start PXP-6005 Fady Massoud 07/26/2018
        private string m_OverrideShoppingCart = string.Empty;
        public string OverrideShoppingCart { set { m_OverrideShoppingCart = value; } get { return m_OverrideShoppingCart; } }
        private string m_OverrideShoppingCart_Name = string.Empty;
        public string OverrideShoppingCart_Name { set { m_OverrideShoppingCart_Name = value; } get { return m_OverrideShoppingCart_Name; } }
        //End PXP-6005 Fady Massoud 07/26/2018

        private string m_OverrideCallCenter = string.Empty;
        public string OverrideCallCenter { set { m_OverrideCallCenter = value; } get { return m_OverrideCallCenter; } }
        private string m_OverrideCall_Name = string.Empty;
        public string OverrideCall_Name { set { m_OverrideCall_Name = value; } get { return m_OverrideCall_Name; } }


        private string m_OverrideMerchantsells = string.Empty;
        public string OverrideMerchantsells { set { m_OverrideMerchantsells = value; } get { return m_OverrideMerchantsells; } }

        private string m_OverrideLocationTypesUID = string.Empty;
        public string OverrideLocationTypesUID { set { m_OverrideLocationTypesUID = value; } get { return m_OverrideLocationTypesUID; } }

        private string m_OverrideSquareFootageUID = string.Empty;
        public string OverrideSquareFootageUID { set { m_OverrideSquareFootageUID = value; } get { return m_OverrideSquareFootageUID; } }

        private string m_OverrideAreaZonesUID = string.Empty;
        public string OverrideAreaZonesUID { set { m_OverrideAreaZonesUID = value; } get { return m_OverrideAreaZonesUID; } }

        private string m_OverrideTinfoAverageMonthlyVMCVolume = string.Empty;
        public string OverrideTinfoAverageMonthlyVMCVolume { set { m_OverrideTinfoAverageMonthlyVMCVolume = value; } get { return m_OverrideTinfoAverageMonthlyVMCVolume; } }


        //PXP-4950 ABARU
        private string m_OverrideThirdPartyCardDataAcess = string.Empty;
        public string OverrideThirdPartyCardDataAcess { set { m_OverrideThirdPartyCardDataAcess = value; } get { return m_OverrideThirdPartyCardDataAcess; } }
        private string m_OverrideThirdPartyCardDataAcessList = string.Empty;
        public string OverrideThirdPartyCardDataAcessList { set { m_OverrideThirdPartyCardDataAcessList = value; } get { return m_OverrideThirdPartyCardDataAcessList; } }
        private string m_OverrideCBMS = string.Empty;
        public string OverrideCBMS { set { m_OverrideCBMS = value; } get { return m_OverrideCBMS; } }
        private string m_OverrideCBMSList = string.Empty;
        public string OverrideCBMSList { set { m_OverrideCBMSList = value; } get { return m_OverrideCBMSList; } }

        private string m_OverrideGuarantorBy = string.Empty;
        public string OverrideGuarantorBy { set { m_OverrideGuarantorBy = value; } get { return m_OverrideGuarantorBy; } }
        private string m_OverrideIncrementalPayments = string.Empty;
        public string OverrideIncrementalPayments { set { m_OverrideIncrementalPayments = value; } get { return m_OverrideIncrementalPayments; } }
        private string m_OverrideIncrementalDeposit1 = string.Empty;
        public string OverrideIncrementalDeposit1 { set { m_OverrideIncrementalDeposit1 = value; } get { return m_OverrideIncrementalDeposit1; } }
        private string m_OverrideIncrementalDeposit2 = string.Empty;
        public string OverrideIncrementalDeposit2 { set { m_OverrideIncrementalDeposit2 = value; } get { return m_OverrideIncrementalDeposit2; } }
        private string m_OverrideIncrementalDeposit3 = string.Empty;
        public string OverrideIncrementalDeposit3 { set { m_OverrideIncrementalDeposit3 = value; } get { return m_OverrideIncrementalDeposit3; } }
        private string m_OverrideIncrementalDeposit4 = string.Empty;
        public string OverrideIncrementalDeposit4 { set { m_OverrideIncrementalDeposit4 = value; } get { return m_OverrideIncrementalDeposit4; } }
        private string m_OverrideOtherAdvertise = string.Empty;
        public string OverrideOtherAdvertise { set { m_OverrideOtherAdvertise = value; } get { return m_OverrideOtherAdvertise; } }

        //PXP-6019 ABARUA

        private string m_OverrideShippingServices = string.Empty;
        public string OverrideShippingServices { set { m_OverrideShippingServices = value; } get { return m_OverrideShippingServices; } }
        private string m_OverrideOtherShippingServices = string.Empty;
        public string OverrideOtherShippingServices { set { m_OverrideOtherShippingServices = value; } get { return m_OverrideOtherShippingServices; } }



        //Ani - PXP-6018       
        private string m_OverrideCustomerPaidInFullPoint = string.Empty;
        public string OverrideCustomerPaidInFullPoint { set { m_OverrideCustomerPaidInFullPoint = value; } get { return m_OverrideCustomerPaidInFullPoint; } }
        //PXP-6511 abarua
        private string m_OverrideDepositsFutureServices = string.Empty;
        public string OverrideDepositsFutureServices { set { m_OverrideDepositsFutureServices = value; } get { return m_OverrideDepositsFutureServices; } }
        private string m_OverrideBusinessCashCarry = string.Empty;
        public string OverrideBusinessCashCarry { set { m_OverrideBusinessCashCarry = value; } get { return m_OverrideBusinessCashCarry; } }
        //PXP-5087
        private string m_OverrideReturnCancelPolicy = string.Empty;
        public string OverrideReturnCancelPolicy { set { m_OverrideReturnCancelPolicy = value; } get { return m_OverrideReturnCancelPolicy; } }
        private string m_OverrideTinfoAverageMonthlyAMEXVolume = string.Empty;
        public string OverrideTinfoAverageMonthlyAMEXVolume { set { m_OverrideTinfoAverageMonthlyAMEXVolume = value; } get { return m_OverrideTinfoAverageMonthlyAMEXVolume; } }
        private string m_OverrideRefundPolicyAwareness = string.Empty;
        public string OverrideRefundPolicyAwareness { set { m_OverrideRefundPolicyAwareness = value; } get { return m_OverrideRefundPolicyAwareness; } }
        private string m_OverrideRefundPolicyAwarenessReason = string.Empty;
        public string OverrideRefundPolicyAwarenessReason { set { m_OverrideRefundPolicyAwarenessReason = value; } get { return m_OverrideRefundPolicyAwarenessReason; } }
        private string m_OverrideBusinessBankruptcy = string.Empty;
        public string OverrideBusinessBankruptcy { set { m_OverrideBusinessBankruptcy = value; } get { return m_OverrideBusinessBankruptcy; } }
        private string m_OverrideAssociatedPrincipalTerminated = string.Empty;
        public string OverrideAssociatedPrincipalTerminated { set { m_OverrideAssociatedPrincipalTerminated = value; } get { return m_OverrideAssociatedPrincipalTerminated; } }

        //PXP-5933 abarua
        private string m_OverrideBusinessBankruptcyReason = string.Empty;
        public string OverrideBusinessBankruptcyReason { set { m_OverrideBusinessBankruptcyReason = value; } get { return m_OverrideBusinessBankruptcyReason; } }
        private string m_OverrideAssociatedPrincipalTerminatedReason = string.Empty;
        public string OverrideAssociatedPrincipalTerminatedReason { set { m_OverrideAssociatedPrincipalTerminatedReason = value; } get { return m_OverrideAssociatedPrincipalTerminatedReason; } }


        private string m_OverrideTinfoAverageVMCTicket = string.Empty;
        public string OverrideTinfoAverageVMCTicket { set { m_OverrideTinfoAverageVMCTicket = value; } get { return m_OverrideTinfoAverageVMCTicket; } }

        private string m_OverrideTinfoHighestTicketAmount = string.Empty;
        public string OverrideTinfoHighestTicketAmount { set { m_OverrideTinfoHighestTicketAmount = value; } get { return m_OverrideTinfoHighestTicketAmount; } }

        private string m_OverrideVendorName = string.Empty;
        public string OverrideVendorName { set { m_OverrideVendorName = value; } get { return m_OverrideVendorName; } }

        private string m_OverridePhoneNumber = string.Empty;
        public string OverridePhoneNumber { set { m_OverridePhoneNumber = value; } get { return m_OverridePhoneNumber; } }

        private string m_OverrideSalesMethod = string.Empty;
        public string OverrideSalesMethod { set { m_OverrideSalesMethod = value; } get { return m_OverrideSalesMethod; } }

        private string m_OverrideReturnPoliciesUID = string.Empty;
        public string OverrideReturnPoliciesUID { set { m_OverrideReturnPoliciesUID = value; } get { return m_OverrideReturnPoliciesUID; } }

        private string m_OverridecbxExistingAMEX = string.Empty;
        public string OverridecbxExistingAMEX { set { m_OverridecbxExistingAMEX = value; } get { return m_OverridecbxExistingAMEX; } }

        private string m_OverrideNetwork = string.Empty;
        public string OverrideNetwork { set { m_OverrideNetwork = value; } get { return m_OverrideNetwork; } }

        private string m_OverrideWebsite = string.Empty;
        public string OverrideWebsite { set { m_OverrideWebsite = value; } get { return m_OverrideWebsite; } }

        private string m_OverrideProductSold = string.Empty;
        public string OverrideProductSold { set { m_OverrideProductSold = value; } get { return m_OverrideProductSold; } }

        private string m_OverrideThirdParty = string.Empty;
        public string OverrideThirdParty { set { m_OverrideThirdParty = value; } get { return m_OverrideThirdParty; } }

        private string m_OverrideSoftware = string.Empty;
        public string OverrideSoftware { set { m_OverrideSoftware = value; } get { return m_OverrideSoftware; } }

        private string m_OverrideDeliveryTime = string.Empty;
        public string OverrideDeliveryTime { set { m_OverrideDeliveryTime = value; } get { return m_OverrideDeliveryTime; } }

        private string m_OverrideInternationalSales = string.Empty;
        public string OverrideInternationalSales { set { m_OverrideInternationalSales = value; } get { return m_OverrideInternationalSales; } }

        private string m_OverrideProductOwner = string.Empty;
        public string OverrideProductOwner { set { m_OverrideProductOwner = value; } get { return m_OverrideProductOwner; } }

        private string m_OverrideConsumers = string.Empty;
        public string OverrideConsumers { set { m_OverrideConsumers = value; } get { return m_OverrideConsumers; } }

        private string m_OverrideFulfillment = string.Empty;
        public string OverrideFulfillment { set { m_OverrideFulfillment = value; } get { return m_OverrideFulfillment; } }

        private string m_OverrideVendorList = string.Empty;
        public string OverrideVendorList { set { m_OverrideVendorList = value; } get { return m_OverrideVendorList; } }

        private string m_OverrideAdvertise = string.Empty;
        public string OverrideAdvertise { set { m_OverrideAdvertise = value; } get { return m_OverrideAdvertise; } }

        private string m_OverrideWarranty = string.Empty;
        public string OverrideWarranty { set { m_OverrideWarranty = value; } get { return m_OverrideWarranty; } }


        private string m_OverrideSeasonal = string.Empty;
        public string OverrideSeasonal { set { m_OverrideSeasonal = value; } get { return m_OverrideSeasonal; } }

        private string m_OverrideSeasonalMonths = string.Empty;
        public string OverrideSeasonalMonths { set { m_OverrideSeasonalMonths = value; } get { return m_OverrideSeasonalMonths; } }

        private string m_OverrideAMEXMID = string.Empty;
        public string OverrideAMEXMID { set { m_OverrideAMEXMID = value; } get { return m_OverrideAMEXMID; } }

        private string m_OverrideBusinessWebsite = string.Empty;
        public string OverrideBusinessWebsite { set { m_OverrideBusinessWebsite = value; } get { return m_OverrideBusinessWebsite; } }

        private string m_OverrideConsumersDeposit = string.Empty;
        public string OverrideConsumersDeposit { set { m_OverrideConsumersDeposit = value; } get { return m_OverrideConsumersDeposit; } }

        private string m_OverrideFulfilmentHouse = string.Empty;
        public string OverrideFulfilmentHouse { set { m_OverrideFulfilmentHouse = value; } get { return m_OverrideFulfilmentHouse; } }

        private string m_OverrideVendors = string.Empty;
        public string OverrideVendors { set { m_OverrideVendors = value; } get { return m_OverrideVendors; } }

        private string m_OverrideAmexStatement = string.Empty;
        public string OverrideAmexStatement { set { m_OverrideAmexStatement = value; } get { return m_OverrideAmexStatement; } }

        private string m_OverrideProcessMethod = string.Empty;
        public string OverrideProcessMethod { set { m_OverrideProcessMethod = value; } get { return m_OverrideProcessMethod; } }

        private string m_OverrideProductFulfillment = string.Empty;
        public string OverrideProductFulfillment { set { m_OverrideProductFulfillment = value; } get { return m_OverrideProductFulfillment; } }



        private string m_DefaultMerchantsells = string.Empty;
        public string DefaultMerchantsells { set { m_DefaultMerchantsells = value; } get { return m_DefaultMerchantsells; } }

        private string m_DefaultLocationTypesUID = string.Empty;
        public string DefaultLocationTypesUID { set { m_DefaultLocationTypesUID = value; } get { return m_DefaultLocationTypesUID; } }

        private string m_DefaultSquareFootageUID = string.Empty;
        public string DefaultSquareFootageUID { set { m_DefaultSquareFootageUID = value; } get { return m_DefaultSquareFootageUID; } }

        private string m_DefaultAreaZonesUID = string.Empty;
        public string DefaultAreaZonesUID { set { m_DefaultAreaZonesUID = value; } get { return m_DefaultAreaZonesUID; } }

        private string m_DefaultTinfoAverageMonthlyVMCVolume = string.Empty;
        public string DefaultTinfoAverageMonthlyVMCVolume { set { m_DefaultTinfoAverageMonthlyVMCVolume = value; } get { return m_DefaultTinfoAverageMonthlyVMCVolume; } }


        //PXP-4950 ABARUA
        private string m_DefaultThirdPartyCardDataAcess = string.Empty;
        public string DefaultThirdPartyCardDataAcess { set { m_DefaultThirdPartyCardDataAcess = value; } get { return m_DefaultThirdPartyCardDataAcess; } }
        private string m_DefaultThirdPartyCardDataAcessList = string.Empty;
        public string DefaultThirdPartyCardDataAcessList { set { m_DefaultThirdPartyCardDataAcessList = value; } get { return m_DefaultThirdPartyCardDataAcessList; } }
        private string m_DefaultCBMS = string.Empty;
        public string DefaultCBMS { set { m_DefaultCBMS = value; } get { return m_DefaultCBMS; } }
        private string m_DefaultCBMSList = string.Empty;
        public string DefaultCBMSList { set { m_DefaultCBMSList = value; } get { return m_DefaultCBMSList; } }

        private string m_DefaultGuarantorBy = string.Empty;
        public string DefaultGuarantorBy { set { m_DefaultGuarantorBy = value; } get { return m_DefaultGuarantorBy; } }
        private string m_DefaultIncrementalPayments = string.Empty;
        public string DefaultIncrementalPayments { set { m_DefaultIncrementalPayments = value; } get { return m_DefaultIncrementalPayments; } }
        private string m_DefaultIncrementalDeposit1 = string.Empty;
        public string DefaultIncrementalDeposit1 { set { m_DefaultIncrementalDeposit1 = value; } get { return m_DefaultIncrementalDeposit1; } }
        private string m_DefaultIncrementalDeposit2 = string.Empty;
        public string DefaultIncrementalDeposit2 { set { m_DefaultIncrementalDeposit2 = value; } get { return m_DefaultIncrementalDeposit2; } }
        private string m_DefaultIncrementalDeposit3 = string.Empty;
        public string DefaultIncrementalDeposit3 { set { m_DefaultIncrementalDeposit3 = value; } get { return m_DefaultIncrementalDeposit3; } }
        private string m_DefaultIncrementalDeposit4 = string.Empty;
        public string DefaultIncrementalDeposit4 { set { m_DefaultIncrementalDeposit4 = value; } get { return m_DefaultIncrementalDeposit4; } }
        private string m_DefaultOtherAdvertise = string.Empty;
        public string DefaultOtherAdvertise { set { m_DefaultOtherAdvertise = value; } get { return m_DefaultOtherAdvertise; } }

        //PXP-6019 ABARUA

        private string m_DefaultShippingServices = string.Empty;
        public string DefaultShippingServices { set { m_DefaultShippingServices = value; } get { return m_DefaultShippingServices; } }
        private string m_DefaultOtherShippingServices = string.Empty;
        public string DefaultOtherShippingServices { set { m_DefaultOtherShippingServices = value; } get { return m_DefaultOtherShippingServices; } }

        //Ani-PXP-6018      
        private string m_DefaultCustomerPaidInFullPoint = string.Empty;
        public string DefaultCustomerPaidInFullPoint { set { m_DefaultCustomerPaidInFullPoint = value; } get { return m_DefaultCustomerPaidInFullPoint; } }
        //PXP-6511 abarua
        private string m_DefaultDepositsFutureServices = string.Empty;
        public string DefaultDepositsFutureServices { set { m_DefaultDepositsFutureServices = value; } get { return m_DefaultDepositsFutureServices; } }
        private string m_DefaultBusinessCashCarry = string.Empty;
        public string DefaultBusinessCashCarry { set { m_DefaultBusinessCashCarry = value; } get { return m_DefaultBusinessCashCarry; } }
        //PXP-5087 abarua
        private string m_DefaultTinfoAverageMonthlyAMEXVolume = string.Empty;
        public string DefaultTinfoAverageMonthlyAMEXVolume { set { m_DefaultTinfoAverageMonthlyAMEXVolume = value; } get { return m_DefaultTinfoAverageMonthlyAMEXVolume; } }

        private string m_DefaultReturnCancelPolicy = string.Empty;
        public string DefaultReturnCancelPolicy { set { m_DefaultReturnCancelPolicy = value; } get { return m_DefaultReturnCancelPolicy; } }
        private string m_DefaultRefundPolicyAwareness = string.Empty;
        public string DefaultRefundPolicyAwareness { set { m_DefaultRefundPolicyAwareness = value; } get { return m_DefaultRefundPolicyAwareness; } }
        private string m_DefaultRefundPolicyAwarenessReason = string.Empty;
        public string DefaultRefundPolicyAwarenessReason { set { m_DefaultRefundPolicyAwarenessReason = value; } get { return m_DefaultRefundPolicyAwarenessReason; } }
        private string m_DefaultBusinessBankruptcy = string.Empty;
        public string DefaultBusinessBankruptcy { set { m_DefaultBusinessBankruptcy = value; } get { return m_DefaultBusinessBankruptcy; } }
        private string m_DefaultAssociatedPrincipalTerminated = string.Empty;
        public string DefaultAssociatedPrincipalTerminated { set { m_DefaultAssociatedPrincipalTerminated = value; } get { return m_DefaultAssociatedPrincipalTerminated; } }

        //PXP-5933 abarua
        private string m_DefaultBusinessBankruptcyReason = string.Empty;
        public string DefaultBusinessBankruptcyReason { set { m_DefaultBusinessBankruptcyReason = value; } get { return m_DefaultBusinessBankruptcyReason; } }
        private string m_DefaultAssociatedPrincipalTerminatedReason = string.Empty;
        public string DefaultAssociatedPrincipalTerminatedReason { set { m_DefaultAssociatedPrincipalTerminatedReason = value; } get { return m_DefaultAssociatedPrincipalTerminatedReason; } }

        private string m_DefaultTinfoAverageVMCTicket = string.Empty;
        public string DefaultTinfoAverageVMCTicket { set { m_DefaultTinfoAverageVMCTicket = value; } get { return m_DefaultTinfoAverageVMCTicket; } }

        private string m_DefaultTinfoHighestTicketAmount = string.Empty;
        public string DefaultTinfoHighestTicketAmount { set { m_DefaultTinfoHighestTicketAmount = value; } get { return m_DefaultTinfoHighestTicketAmount; } }

        private string m_DefaultVendorName = string.Empty;
        public string DefaultVendorName { set { m_DefaultVendorName = value; } get { return m_DefaultVendorName; } }

        private string m_DefaultPhoneNumber = string.Empty;
        public string DefaultPhoneNumber { set { m_DefaultPhoneNumber = value; } get { return m_DefaultPhoneNumber; } }

        private string m_DefaultSalesMethod = string.Empty;
        public string DefaultSalesMethod { set { m_DefaultSalesMethod = value; } get { return m_DefaultSalesMethod; } }

        private string m_DefaultReturnPoliciesUID = string.Empty;
        public string DefaultReturnPoliciesUID { set { m_DefaultReturnPoliciesUID = value; } get { return m_DefaultReturnPoliciesUID; } }

        private string m_DefaultcbxExistingAMEX = string.Empty;
        public string DefaultcbxExistingAMEX { set { m_DefaultcbxExistingAMEX = value; } get { return m_DefaultcbxExistingAMEX; } }

        private string m_DefaultNetwork = string.Empty;
        public string DefaultNetwork { set { m_DefaultNetwork = value; } get { return m_DefaultNetwork; } }

        private string m_DefaultWebsite = string.Empty;
        public string DefaultWebsite { set { m_DefaultWebsite = value; } get { return m_DefaultWebsite; } }
        private string m_DefaultProductSold = string.Empty;
        public string DefaultProductSold { set { m_DefaultProductSold = value; } get { return m_DefaultProductSold; } }

        private string m_DefaultThirdParty = string.Empty;
        public string DefaultThirdParty { set { m_DefaultThirdParty = value; } get { return m_DefaultThirdParty; } }

        private string m_DefaultSoftware = string.Empty;
        public string DefaultSoftware { set { m_DefaultSoftware = value; } get { return m_DefaultSoftware; } }

        private string m_DefaultDeliveryTime = string.Empty;
        public string DefaultDeliveryTime { set { m_DefaultDeliveryTime = value; } get { return m_DefaultDeliveryTime; } }

        private string m_ = string.Empty;
        public string DefaultInternationalSales { set { m_ = value; } get { return m_; } }

        private string m_DefaultProductOwner = string.Empty;
        public string DefaultProductOwner { set { m_DefaultProductOwner = value; } get { return m_DefaultProductOwner; } }

        private string m_DefaultConsumers = string.Empty;
        public string DefaultConsumers { set { m_DefaultConsumers = value; } get { return m_DefaultConsumers; } }

        private string m_DefaultFulfillment = string.Empty;
        public string DefaultFulfillment { set { m_DefaultFulfillment = value; } get { return m_DefaultFulfillment; } }
        /// <summary>
        /// US-3170 AppXP: Add question 12 and 13 in MOTO/Internet Questionaire
        /// </summary>
        private string m_DefaultCRMVendor = string.Empty;
        public string DefaultCRMVendor { set { m_DefaultCRMVendor = value; } get { return m_DefaultCRMVendor; } }
        private string m_DefaultCRM_Name = string.Empty;
        public string DefaultCRM_Name { set { m_DefaultCRM_Name = value; } get { return m_DefaultCRM_Name; } }
        //PXP-7899 Sanidhya Kumar start
        private string m_DefaultOtherCRM_Name = string.Empty;
        public string DefaultOtherCRM_Name { set { m_DefaultOtherCRM_Name = value; } get { return m_DefaultOtherCRM_Name; } }
        //PXP-7899 Sanidhya Kumar end
        // Start PXP-6055 Fady Massoud 07/26/2018        
        private string m_DefaultShoppingCart = string.Empty;
        public string DefaultShoppingCart { set { m_DefaultShoppingCart = value; } get { return m_DefaultShoppingCart; } }
        private string m_DefaultShoppingCart_Name = string.Empty;
        public string DefaultShoppingCart_Name { set { m_DefaultShoppingCart_Name = value; } get { return m_DefaultShoppingCart_Name; } }
        // End PXP-6055 Fady Massoud 07/26/2018

        private string m_DefaultCallCenter = string.Empty;
        public string DefaultCallCenter { set { m_DefaultCallCenter = value; } get { return m_DefaultCallCenter; } }
        private string m_DefaultCall_Name = string.Empty;
        public string DefaultCall_Name { set { m_DefaultCall_Name = value; } get { return m_DefaultCall_Name; } }


        private string m_DefaultVendorList = string.Empty;
        public string DefaultVendorList { set { m_DefaultVendorList = value; } get { return m_DefaultVendorList; } }

        private string m_DefaultAdvertise = string.Empty;
        public string DefaultAdvertise { set { m_DefaultAdvertise = value; } get { return m_DefaultAdvertise; } }

        private string m_DefaultWarranty = string.Empty;
        public string DefaultWarranty { set { m_DefaultWarranty = value; } get { return m_DefaultWarranty; } }

        private string m_DefaultSeasonal = string.Empty;
        public string DefaultSeasonal { set { m_DefaultSeasonal = value; } get { return m_DefaultSeasonal; } }

        private string m_DefaultSeasonalMonths = string.Empty;
        public string DefaultSeasonalMonths { set { m_DefaultSeasonalMonths = value; } get { return m_DefaultSeasonalMonths; } }

        private string m_DefaultAMEXMID = string.Empty;
        public string DefaultAMEXMID { set { m_DefaultAMEXMID = value; } get { return m_DefaultAMEXMID; } }

        private string m_DefaultBusinessWebsite = string.Empty;
        public string DefaultBusinessWebsite { set { m_DefaultBusinessWebsite = value; } get { return m_DefaultBusinessWebsite; } }

        private string m_DefaultConsumersDeposit = string.Empty;
        public string DefaultConsumersDeposit { set { m_DefaultConsumersDeposit = value; } get { return m_DefaultConsumersDeposit; } }

        private string m_DefaultFulfilmentHouse = string.Empty;
        public string DefaultFulfilmentHouse { set { m_DefaultFulfilmentHouse = value; } get { return m_DefaultFulfilmentHouse; } }

        private string m_DefaultVendors = string.Empty;
        public string DefaultVendors { set { m_DefaultVendors = value; } get { return m_DefaultVendors; } }

        private string m_DefaultAmexStatement = string.Empty;
        public string DefaultAmexStatement { set { m_DefaultAmexStatement = value; } get { return m_DefaultAmexStatement; } }

        private string m_DefaultProcessMethod = string.Empty;
        public string DefaultProcessMethod { set { m_DefaultProcessMethod = value; } get { return m_DefaultProcessMethod; } }

        private string m_DefaultProductFulfillment = string.Empty;

        public string DefaultProductFulfillment { set { m_DefaultProductFulfillment = value; } get { return m_DefaultProductFulfillment; } }

        //Added by koshlendra for PXP-6016 start        
        public bool DisplayGeographicAreas { set; get; }
        public bool RequiredGeographicAreas { set; get; }
        private string m_OverrideGeographicAreas = string.Empty;
        public string OverrideGeographicAreas { set { m_OverrideGeographicAreas = value; } get { return m_OverrideGeographicAreas; } }
        private string m_DefaultGeographicAreas = string.Empty;
        public string DefaultGeographicAreas { set { m_DefaultGeographicAreas = value; } get { return m_DefaultGeographicAreas; } }
        //Added by koshlendra for PXP-6016 End

        //Added by koshlendra for PXP-6013 start
        public bool DisplayPurchaseOrOrderProduct { set; get; }
        public bool RequiredPurchaseOrOrderProduct { set; get; }
        private string m_OverridePurchaseOrOrderProduct = string.Empty;
        public string OverridePurchaseOrOrderProduct { set { m_OverridePurchaseOrOrderProduct = value; } get { return m_OverridePurchaseOrOrderProduct; } }
        private string m_DefaultPurchaseOrOrderProduct = string.Empty;
        public string DefaultPurchaseOrOrderProduct { set { m_DefaultPurchaseOrOrderProduct = value; } get { return m_DefaultPurchaseOrOrderProduct; } }
        //Added by koshlendra for PXP-6013 end

        //code added by koshlendra for PXP-4972 start

        public bool DisplayOtherLocation { get; set; }

        public bool DisplayStoreFrontNameMatchDBA { get; set; }

        public bool DisplayInventoryByBusinessType { get; set; }

        public bool DisplayStoreFrontNameMatchDBAExplain { get; set; }

        public bool DisplayInventoryByBusinessTypeReason { get; set; }

        public bool DisplayBusinessHourFrom { get; set; }

        public bool DisplayNumberOfEmployees { get; set; }

        public bool DisplayTimeZone { get; set; }

        public bool DisplayBusinessHourTo { get; set; }

        public bool DisplayMCCSICCode { get; set; }

        public bool DisplayBusinessClassification { get; set; }

        public string m_DefaultOtherLocation = string.Empty;
        public string DefaultOtherLocation { set { m_DefaultOtherLocation = value; } get { return m_DefaultOtherLocation; } }

        private string m_DefaultDescriptor = string.Empty;
        public string DefaultDescriptor { set { m_DefaultDescriptor = value; } get { return m_DefaultDescriptor; } }

        private string m_DefaultStoreFrontNameMatchDBA = string.Empty;
        public string DefaultStoreFrontNameMatchDBA { set { m_DefaultStoreFrontNameMatchDBA = value; } get { return m_DefaultStoreFrontNameMatchDBA; } }

        private string m_DefaultStoreFrontNameMatchDBAExplain = string.Empty;
        public string DefaultStoreFrontNameMatchDBAExplain { set { m_DefaultStoreFrontNameMatchDBAExplain = value; } get { return m_DefaultStoreFrontNameMatchDBAExplain; } }

        private string m_DefaultInventoryByBusinessTypeReason = string.Empty;
        public string DefaultInventoryByBusinessTypeReason { set { m_DefaultInventoryByBusinessTypeReason = value; } get { return m_DefaultInventoryByBusinessTypeReason; } }

        private string m_DefaultInventoryByBusinessType = string.Empty;
        public string DefaultInventoryByBusinessType { set { m_DefaultInventoryByBusinessType = value; } get { return m_DefaultInventoryByBusinessType; } }

        private string m_DefaultBusinessHourTo = string.Empty;
        public string DefaultBusinessHourTo { set { m_DefaultBusinessHourTo = value; } get { return m_DefaultBusinessHourTo; } }

        private string m_DefaultBusinessHourFrom = string.Empty;
        public string DefaultBusinessHourFrom { set { m_DefaultBusinessHourFrom = value; } get { return m_DefaultBusinessHourFrom; } }

        private string m_DefaultNumberOfEmployees = string.Empty;
        public string DefaultNumberOfEmployees { set { m_DefaultNumberOfEmployees = value; } get { return m_DefaultNumberOfEmployees; } }

        private string m_DefaultTimeZone = string.Empty;
        public string DefaultTimeZone { set { m_DefaultTimeZone = value; } get { return m_DefaultTimeZone; } }

        private string m_DefaultMCCSICCode = string.Empty;
        public string DefaultMCCSICCode { set { m_DefaultMCCSICCode = value; } get { return m_DefaultMCCSICCode; } }

        private string m_DefaultBusinessClassification = string.Empty;
        public string DefaultBusinessClassification { set { m_DefaultBusinessClassification = value; } get { return m_DefaultBusinessClassification; } }

        //code added by koshlendra for PXP-4972 end

        //Code added by Amit for PXP-4951
        public bool DisplayTinfoAverageMonthlyVolume { get; set; }
        public bool DisplayTinfoAverageTransactionVolume { get; set; }
        public bool DisplayTinfoHighestTransactionVolume { get; set; }
        public bool DisplayTinfoEstimatedMonthlyVolume { get; set; }
        public bool DisplayTinfoEstimatedMonthlyReturns { get; set; }
        public bool DisplayTinfoEstimatedMonthlyCredits { get; set; }
        public bool DisplayACHTransMethod { get; set; }
        public bool DisplayProductSoldTo { get; set; }
        public bool DisplayProcessedACHTrans { get; set; }
        public bool DisplayACHTransReasonForLeaving { get; set; }

        private string m_DefaultTinfoAverageMonthlyVolume = string.Empty;
        public string DefaultTinfoAverageMonthlyVolume { set { m_DefaultTinfoAverageMonthlyVolume = value; } get { return m_DefaultTinfoAverageMonthlyVolume; } }

        private string m_DefaultTinfoAverageTransactionVolume = string.Empty;
        public string DefaultTinfoAverageTransactionVolume { set { m_DefaultTinfoAverageTransactionVolume = value; } get { return m_DefaultTinfoAverageTransactionVolume; } }

        private string m_DefaultTinfoHighestTransactionVolume = string.Empty;
        public string DefaultTinfoHighestTransactionVolume { set { m_DefaultTinfoHighestTransactionVolume = value; } get { return m_DefaultTinfoHighestTransactionVolume; } }

        private string m_DefaultTinfoEstimatedMonthlyVolume = string.Empty;
        public string DefaultTinfoEstimatedMonthlyVolume { set { m_DefaultTinfoEstimatedMonthlyVolume = value; } get { return m_DefaultTinfoEstimatedMonthlyVolume; } }

        private string m_DefaultTinfoEstimatedMonthlyReturns = string.Empty;
        public string DefaultTinfoEstimatedMonthlyReturns { set { m_DefaultTinfoEstimatedMonthlyReturns = value; } get { return m_DefaultTinfoEstimatedMonthlyReturns; } }

        private string m_DefaultTinfoEstimatedMonthlyCredits = string.Empty;
        public string DefaultTinfoEstimatedMonthlyCredits { set { m_DefaultTinfoEstimatedMonthlyCredits = value; } get { return m_DefaultTinfoEstimatedMonthlyCredits; } }

        private string m_DefaultACHTransMethod = string.Empty;
        public string DefaultACHTransMethod { set { m_DefaultACHTransMethod = value; } get { return m_DefaultACHTransMethod; } }

        private string m_DefaultProductSoldTo = string.Empty;
        public string DefaultProductSoldTo { set { m_DefaultProductSoldTo = value; } get { return m_DefaultProductSoldTo; } }

        private string m_DefaultProcessedACHTrans = string.Empty;
        public string DefaultProcessedACHTrans { set { m_DefaultProcessedACHTrans = value; } get { return m_DefaultProcessedACHTrans; } }

        private string m_DefaultTinfoWrittenContractPercent = string.Empty;
        public string DefaultTinfoWrittenContractPercent { set { m_DefaultTinfoWrittenContractPercent = value; } get { return m_DefaultTinfoWrittenContractPercent; } }

        private string m_DefaultTinfoInternetInitiatedPercent = string.Empty;
        public string DefaultTinfoInternetInitiatedPercent { set { m_DefaultTinfoInternetInitiatedPercent = value; } get { return m_DefaultTinfoInternetInitiatedPercent; } }

        private string m_DefaultTinfoPaymentPageURL = string.Empty;
        public string DefaultTinfoPaymentPageURL { set { m_DefaultTinfoPaymentPageURL = value; } get { return m_DefaultTinfoPaymentPageURL; } }

        private string m_DefaultTinfoTelephoneInitiatedPercent = string.Empty;
        public string DefaultTinfoTelephoneInitiatedPercent { set { m_DefaultTinfoTelephoneInitiatedPercent = value; } get { return m_DefaultTinfoTelephoneInitiatedPercent; } }

        private string m_DefaultTinfoConsumerPercent = string.Empty;
        public string DefaultTinfoConsumerPercent { set { m_DefaultTinfoConsumerPercent = value; } get { return m_DefaultTinfoConsumerPercent; } }

        private string m_DefaultTinfoBusinessPercent = string.Empty;
        public string DefaultTinfoBusinessPercent { set { m_DefaultTinfoBusinessPercent = value; } get { return m_DefaultTinfoBusinessPercent; } }

        private string m_DefaultACHTransReasonForLeaving = string.Empty;
        public string DefaultACHTransReasonForLeaving { set { m_DefaultACHTransReasonForLeaving = value; } get { return m_DefaultACHTransReasonForLeaving; } }

        //EndCode added by Amit for PXP-4951

        //Niranjan : PXP-6027 APEX/APPXP - MPA Question #17 needs to be added to AppXP and a drop down with the date references.  
        public bool DisplayAuthmerchandise { get; set; }
        private string m_DefaultAuthmerchandise = string.Empty;
        public string DefaultAuthmerchandise { set { m_DefaultAuthmerchandise = value; } get { return m_DefaultAuthmerchandise; } }

        //Code added by amit for PXP-6009
        public bool DisplayAmexMarketingMaterials { get; set; }
        private string m_DefaultAmexMarketingMaterials = string.Empty;
        public string DefaultAmexMarketingMaterials { set { m_DefaultAmexMarketingMaterials = value; } get { return m_DefaultAmexMarketingMaterials; } }

    }

}
