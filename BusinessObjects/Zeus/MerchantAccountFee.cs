using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantAccountFee
    {
        //general account fees
        private decimal m_ACHBatchFee = 0;
        private decimal m_AvsVoiceAuthFee = 0;
        private decimal m_AvsFee = 0;
        private decimal m_StatementFee = 0;
        private decimal m_RetrievalRequestFee = 0;
        private decimal m_MonthlyMinimumFee = 0;
        private int m_MonthlyMinimumTypeID = 0;
        private decimal m_ApplicationFee = 0;
        private decimal m_AnnualFee = 0;
        private decimal m_VoiceAuthFee = 0;
        private decimal m_ReturnItemFee = 0;
        private decimal m_PCIFee = 0;
        private decimal m_RegulatoryFee = 0;
        private decimal m_VRUARUFee = 0;
        private decimal m_MerchantClub = 0;
        private decimal m_EarlyTerminationFee = 0;
        private bool m_EarlyTerminationWaived = false;
        private int m_HighRiskMonitoringFee = 0;//PXP-18232
        //product fees
        private decimal m_GatewayMonthlyFee = 0;
        private decimal m_GatewayTransFee = 0;
        private decimal m_GatewaySetupFee = 0;
        private bool m_GatewayMonthlyWaived = false;
        private bool m_GatewayTransWaived = false;
        private bool m_GatewaySetupWaived = false;
        private decimal m_FraudXPTransFee = 0;
        private decimal m_FraudXPMonthlyFee = 0;
        private decimal m_FraudXPSetupFee = 0;
        private bool m_FraudXPTransWaived = false;
        private bool m_FraudXPMonthlyWaived = false;
        private bool m_FraudXPSetupWaived = false;
        private decimal m_CBMSMonthly1 = 0;
        private decimal m_CBMSMonthly2 = 0;
        private decimal m_CBMSSetupFee = 0;
        private bool m_CBMSMonthly1Waived = false;
        private bool m_CBMSMonthly2Waived = false;
        private bool m_CBMSSetupWaived = false;
        private decimal m_AUTransFee = 0;
        private decimal m_AUTransFeePercent = 0;
        private decimal m_AUMonthlyFee = 0;
        private decimal m_AUSetupFee = 0;
        private bool m_AUTransWaived = false;
        private bool m_AUTransPercentWaived = false;
        private bool m_AUMonthlyWaived = false;
        private bool m_AUSetupWaived = false;
        private decimal m_CBMSPlusAlertFee = 0;
        private bool m_CBMSPlusAlertWaived = false;
        private decimal m_WirelessPerTrans = 0;
        private decimal m_WirelessServiceFee = 0;
        private decimal m_WirelessStmntFee = 0;
        private bool m_WirelessPerTransWaived = false;
        private bool m_WirelessServiceWaived = false;
        private bool m_WirelessStmntWaived = false;
        private decimal m_WirelessPerDeviceFee = 0;
        private bool m_WirelessPerDeviceWaived = false;
        private bool m_HighRiskMonitoringFeeWaived = false;
        //Ani:START: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
        private decimal m_AUPerMatchFee = 0;

        private decimal m_DebitMonthlyFee = 0;
        private decimal m_DebitCashBackMax = 0;
        private decimal m_DebitTransFee = 0;
        private decimal m_DebitAccessFee = 0;
        private decimal m_DebitDiscount = 0;
        private decimal m_EBTCashBackMax = 0;
        private decimal m_EBTTransFee = 0;
        //PXP-6183 abarua
        private decimal m_PetroleumWEXTransFee = 0;

        //Ani:START: PXP-6123
        private decimal m_ThirdPartyMonthlyFee = 0;
        private decimal m_ThirdPartyTransFee = 0;
        private decimal m_ThirdPartySetupFee = 0;
        private bool m_ThirdPartyMonthlyWaived = false;
        private bool m_ThirdPartyTransWaived = false;
        private bool m_ThirdPartySetupWaived = false;
        //Ani:End: PXP-6123

        //other fees
        private string m_OtherFeeName1 = string.Empty;
        private string m_OtherFeeName2 = string.Empty;
        private string m_OtherFeeName3 = string.Empty;
        private string m_OtherFeeName4 = string.Empty;
        private decimal m_OtherFeeAmount1 = 0;
        private decimal m_OtherFeeAmount2 = 0;
        private decimal m_OtherFeeAmount3 = 0;
        private decimal m_OtherFeeAmount4 = 0;

        //optimal specific fees
        private bool m_IntlAssociationFee = false;
        private bool m_DuesAssociationFee = false;
        private bool m_GeneralInvoice = false;
        private int m_Source = 0;
        private decimal m_CBInsuFee = 0;
        private decimal m_PCIInsuFee = 0;
        private decimal m_PCINonComply = 0;
        private decimal m_BACSReturnFee = 0;
        private decimal m_BACSTransFee = 0;
        private decimal m_EFTReturnFee = 0;
        private decimal m_EFTTransFee = 0;
        private decimal m_PaymentReturnFee = 0;
        private decimal m_PaymentTransFee = 0;
        private decimal m_WIREReturnFee = 0;
        private decimal m_WIRETransFee = 0;

        private string m_GeneralInvoiceCurrency = "";

        // Previous fee before waived PXP_4513 start
        private decimal m_EarlyTerminationFeeWaived = 0;
        private decimal m_GatewayMonthlyFeeWaived = 0;
        private decimal m_GatewayTransFeeWaived = 0;
        private decimal m_GatewaySetupFeeWaived = 0;
        private decimal m_FraudXPTransFeeWaived = 0;
        private decimal m_FraudXPMonthlyFeeWaived = 0;
        private decimal m_FraudXPSetupFeeWaived = 0;
        private decimal m_CBMSMonthly1FeeWaived = 0;
        private decimal m_CBMSMonthly2FeeWaived = 0;
        private decimal m_CBMSSetupFeeWaived = 0;
        private decimal m_AUTransFeeWaived = 0;
        private decimal m_AUTransFeePercentWaived = 0;
        private decimal m_AUMonthlyFeeWaived = 0;
        private decimal m_AUSetupFeeWaived = 0;
        private decimal m_AUPerMatchFeeWaived = 0;
        private decimal m_CBMSPlusAlertFeeWaived = 0;
        private decimal m_WirelessPerTransFeeWaived = 0;
        private decimal m_WirelessServiceFeeWaived = 0;
        private decimal m_WirelessStmntFeeWaived = 0;
        private decimal m_WirelessPerDeviceFeeWaived = 0;
        private bool m_AUPerMatchWaived = false;
        //PXP_4513 start end
        
        //DM-2957 ini
        private decimal m_RDRTransFee = 0;
        private decimal m_RDRMonthlyFee = 0;
        private decimal m_RDRSetupFee = 0;
        private decimal m_RDRHandlingFee = 0;
        private bool m_RDRTransWaived = false;
        private bool m_RDRMonthlyWaived = false;
        private bool m_RDRSetupWaived = false;
        private bool m_RDRHandlingWaived = false;
        //DM-2957 end

        public decimal ACHBatchFee
        {
            get { return m_ACHBatchFee; }
            set { m_ACHBatchFee = value; }
        }

        public decimal AvsVoiceAuthFee
        {
            get { return m_AvsVoiceAuthFee; }
            set { m_AvsVoiceAuthFee = value; }
        }

        public decimal AvsFee
        {
            get { return m_AvsFee; }
            set { m_AvsFee = value; }
        }

        public decimal StatementFee
        {
            get { return m_StatementFee; }
            set { m_StatementFee = value; }
        }

        public decimal RetrievalRequestFee
        {
            get { return m_RetrievalRequestFee; }
            set { m_RetrievalRequestFee = value; }
        }

        public decimal MonthlyMinimumFee
        {
            get { return m_MonthlyMinimumFee; }
            set { m_MonthlyMinimumFee = value; }
        }

        public int MonthlyMinimumTypeID
        {
            get { return m_MonthlyMinimumTypeID; }
            set { m_MonthlyMinimumTypeID = value; }
        }

        //PXP-18232 start
        public int HighRiskMonitoringFee
        {
            get { return m_HighRiskMonitoringFee; }
            set { m_HighRiskMonitoringFee = value; }
        }
        //PXP-18232 end
        public decimal WirelessPerTrans
        {
            get { return m_WirelessPerTrans; }
            set { m_WirelessPerTrans = value; }
        }

        public decimal WirelessServiceFee
        {
            get { return m_WirelessServiceFee; }
            set { m_WirelessServiceFee = value; }
        }

        public decimal WirelessStmntFee
        {
            get { return m_WirelessStmntFee; }
            set { m_WirelessStmntFee = value; }
        }

        public bool WirelessPerTransWaived
        {
            get { return m_WirelessPerTransWaived; }
            set { m_WirelessPerTransWaived = value; }
        }

        public bool WirelessServiceWaived
        {
            get { return m_WirelessServiceWaived; }
            set { m_WirelessServiceWaived = value; }
        }

        public bool WirelessStmntWaived
        {
            get { return m_WirelessStmntWaived; }
            set { m_WirelessStmntWaived = value; }
        }

        public decimal WirelessPerDeviceFee
        {
            get { return m_WirelessPerDeviceFee; }
            set { m_WirelessPerDeviceFee = value; }
        }

        public bool WirelessPerDeviceWaived
        {
            get { return m_WirelessPerDeviceWaived; }
            set { m_WirelessPerDeviceWaived = value; }
        }

        public decimal DebitMonthlyFee
        {
            get { return m_DebitMonthlyFee; }
            set { m_DebitMonthlyFee = value; }
        }

        public decimal DebitCashBackMax
        {
            get { return m_DebitCashBackMax; }
            set { m_DebitCashBackMax = value; }
        }

        public decimal DebitTransFee
        {
            get { return m_DebitTransFee; }
            set { m_DebitTransFee = value; }
        }

        public decimal DebitAccessFee
        {
            get { return m_DebitAccessFee; }
            set { m_DebitAccessFee = value; }
        }

        public decimal DebitDiscount
        {
            get { return m_DebitDiscount; }
            set { m_DebitDiscount = value; }
        }

        public decimal EBTCashBackMax
        {
            get { return m_EBTCashBackMax; }
            set { m_EBTCashBackMax = value; }
        }

        public decimal EBTTransFee
        {
            get { return m_EBTTransFee; }
            set { m_EBTTransFee = value; }
        }

        public decimal PetroleumWEXTransFee
        {
            get { return m_PetroleumWEXTransFee; }
            set { m_PetroleumWEXTransFee = value; }
        }


        public decimal ApplicationFee
        {
            get { return m_ApplicationFee; }
            set { m_ApplicationFee = value; }
        }

        public decimal AnnualFee
        {
            get { return m_AnnualFee; }
            set { m_AnnualFee = value; }
        }

        public decimal VoiceAuthFee
        {
            get { return m_VoiceAuthFee; }
            set { m_VoiceAuthFee = value; }
        }

        public decimal ReturnItemFee
        {
            get { return m_ReturnItemFee; }
            set { m_ReturnItemFee = value; }
        }

        public decimal PCIFee
        {
            get { return m_PCIFee; }
            set { m_PCIFee = value; }
        }

        public decimal VRUARUFee
        {
            get { return m_VRUARUFee; }
            set { m_VRUARUFee = value; }
        }

        public decimal MerchantClub
        {
            get { return m_MerchantClub; }
            set { m_MerchantClub = value; }
        }

        public decimal EarlyTerminationFee
        {
            get { return m_EarlyTerminationFee; }
            set { m_EarlyTerminationFee = value; }
        }

        public bool EarlyTerminationWaived
        {
            get { return m_EarlyTerminationWaived; }
            set { m_EarlyTerminationWaived = value; }
        }

        public decimal GatewayMonthlyFee
        {
            get { return m_GatewayMonthlyFee; }
            set { m_GatewayMonthlyFee = value; }
        }

        public decimal GatewayTransFee
        {
            get { return m_GatewayTransFee; }
            set { m_GatewayTransFee = value; }
        }

        public decimal GatewaySetupFee
        {
            get { return m_GatewaySetupFee; }
            set { m_GatewaySetupFee = value; }
        }

        public bool GatewayMonthlyWaived
        {
            get { return m_GatewayMonthlyWaived; }
            set { m_GatewayMonthlyWaived = value; }
        }

        public bool GatewayTransWaived
        {
            get { return m_GatewayTransWaived; }
            set { m_GatewayTransWaived = value; }
        }

        public bool GatewaySetupWaived
        {
            get { return m_GatewaySetupWaived; }
            set { m_GatewaySetupWaived = value; }
        }

        public decimal FraudXPTransFee
        {
            get { return m_FraudXPTransFee; }
            set { m_FraudXPTransFee = value; }
        }

        public decimal FraudXPMonthlyFee
        {
            get { return m_FraudXPMonthlyFee; }
            set { m_FraudXPMonthlyFee = value; }
        }

        public decimal FraudXPSetupFee
        {
            get { return m_FraudXPSetupFee; }
            set { m_FraudXPSetupFee = value; }
        }

        public bool FraudXPTransWaived
        {
            get { return m_FraudXPTransWaived; }
            set { m_FraudXPTransWaived = value; }
        }

        public bool FraudXPMonthlyWaived
        {
            get { return m_FraudXPMonthlyWaived; }
            set { m_FraudXPMonthlyWaived = value; }
        }

        public bool FraudXPSetupWaived
        {
            get { return m_FraudXPSetupWaived; }
            set { m_FraudXPSetupWaived = value; }
        }

        public decimal CBMSMonthly1
        {
            get { return m_CBMSMonthly1; }
            set { m_CBMSMonthly1 = value; }
        }

        public decimal CBMSMonthly2
        {
            get { return m_CBMSMonthly2; }
            set { m_CBMSMonthly2 = value; }
        }

        public decimal CBMSSetupFee
        {
            get { return m_CBMSSetupFee; }
            set { m_CBMSSetupFee = value; }
        }

        public bool CBMSMonthly1Waived
        {
            get { return m_CBMSMonthly1Waived; }
            set { m_CBMSMonthly1Waived = value; }
        }

        public bool CBMSMonthly2Waived
        {
            get { return m_CBMSMonthly2Waived; }
            set { m_CBMSMonthly2Waived = value; }
        }

        public bool CBMSSetupWaived
        {
            get { return m_CBMSSetupWaived; }
            set { m_CBMSSetupWaived = value; }
        }

        public decimal RegulatoryFee
        {
            get { return m_RegulatoryFee; }
            set { m_RegulatoryFee = value; }
        }

        //Ani:START: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]
        public decimal AUPerMatchFee
        {
            get { return m_AUPerMatchFee; }
            set { m_AUPerMatchFee = value; }
        }
        //Ani:END: PXP3144 [CAU: Bill per match fee to UpdateXP merchant]

        public decimal AUTransFee
        {
            get { return m_AUTransFee; }
            set { m_AUTransFee = value; }
        }

        public decimal AUTransFeePercent
        {
            get { return m_AUTransFeePercent; }
            set { m_AUTransFeePercent = value; }
        }

        public decimal AUMonthlyFee
        {
            get { return m_AUMonthlyFee; }
            set { m_AUMonthlyFee = value; }
        }

        public decimal AUSetupFee
        {
            get { return m_AUSetupFee; }
            set { m_AUSetupFee = value; }
        }

        public bool AUTransWaived
        {
            get { return m_AUTransWaived; }
            set { m_AUTransWaived = value; }
        }

        public bool AUTransPercentWaived
        {
            get { return m_AUTransPercentWaived; }
            set { m_AUTransPercentWaived = value; }
        }

        public bool AUMonthlyWaived
        {
            get { return m_AUMonthlyWaived; }
            set { m_AUMonthlyWaived = value; }
        }

        public bool AUSetupWaived
        {
            get { return m_AUSetupWaived; }
            set { m_AUSetupWaived = value; }
        }

        public decimal CBMSPlusAlertFee
        {
            get { return m_CBMSPlusAlertFee; }
            set { m_CBMSPlusAlertFee = value; }
        }

        public bool CBMSPlusAlertWaived
        {
            get { return m_CBMSPlusAlertWaived; }
            set { m_CBMSPlusAlertWaived = value; }
        }

        public string OtherFeeName1
        {
            get { return m_OtherFeeName1; }
            set { m_OtherFeeName1 = value; }
        }

        public string OtherFeeName2
        {
            get { return m_OtherFeeName2; }
            set { m_OtherFeeName2 = value; }
        }

        public string OtherFeeName3
        {
            get { return m_OtherFeeName3; }
            set { m_OtherFeeName3 = value; }
        }

        public string OtherFeeName4
        {
            get { return m_OtherFeeName4; }
            set { m_OtherFeeName4 = value; }
        }

        public decimal OtherFeeAmount1
        {
            get { return m_OtherFeeAmount1; }
            set { m_OtherFeeAmount1 = value; }
        }

        public decimal OtherFeeAmount2
        {
            get { return m_OtherFeeAmount2; }
            set { m_OtherFeeAmount2 = value; }
        }

        public decimal OtherFeeAmount3
        {
            get { return m_OtherFeeAmount3; }
            set { m_OtherFeeAmount3 = value; }
        }

        public decimal OtherFeeAmount4
        {
            get { return m_OtherFeeAmount4; }
            set { m_OtherFeeAmount4 = value; }
        }

        public bool IntlAssociationFee
        {
            get { return m_IntlAssociationFee; }
            set { m_IntlAssociationFee = value; }
        }

        public bool DuesAssociationFee
        {
            get { return m_DuesAssociationFee; }
            set { m_DuesAssociationFee = value; }
        }

        public bool GeneralInvoice
        {
            get { return m_GeneralInvoice; }
            set { m_GeneralInvoice = value; }
        }

        public string GeneralInvoiceCurrency
        {
            get { return m_GeneralInvoiceCurrency; }
            set { m_GeneralInvoiceCurrency = value; }
        }

        public int Source
        {
            get { return m_Source; }
            set { m_Source = value; }
        }

        public decimal CBInsuFee
        {
            get { return m_CBInsuFee; }
            set { m_CBInsuFee = value; }
        }

        public decimal PCIInsuFee
        {
            get { return m_PCIInsuFee; }
            set { m_PCIInsuFee = value; }
        }

        public decimal PCINonComply
        {
            get { return m_PCINonComply; }
            set { m_PCINonComply = value; }
        }

        public decimal BACSReturnFee
        {
            get { return m_BACSReturnFee; }
            set { m_BACSReturnFee = value; }
        }

        public decimal BACSTransFee
        {
            get { return m_BACSTransFee; }
            set { m_BACSTransFee = value; }
        }

        public decimal EFTReturnFee
        {
            get { return m_EFTReturnFee; }
            set { m_EFTReturnFee = value; }
        }

        public decimal EFTTransFee
        {
            get { return m_EFTTransFee; }
            set { m_EFTTransFee = value; }
        }

        public decimal PaymentReturnFee
        {
            get { return m_PaymentReturnFee; }
            set { m_PaymentReturnFee = value; }
        }

        public decimal PaymentTransFee
        {
            get { return m_PaymentTransFee; }
            set { m_PaymentTransFee = value; }
        }

        public decimal WIREReturnFee
        {
            get { return m_WIREReturnFee; }
            set { m_WIREReturnFee = value; }
        }

        public decimal WIRETransFee
        {
            get { return m_WIRETransFee; }
            set { m_WIRETransFee = value; }
        }

        //Ani: START: PXP-6123
        public decimal ThirdPartyMonthlyFee
        {
            get { return m_ThirdPartyMonthlyFee; }
            set { m_ThirdPartyMonthlyFee = value; }
        }

        public decimal ThirdPartyTransFee
        {
            get { return m_ThirdPartyTransFee; }
            set { m_ThirdPartyTransFee = value; }
        }

        public decimal ThirdPartySetupFee
        {
            get { return m_ThirdPartySetupFee; }
            set { m_ThirdPartySetupFee = value; }
        }

        public bool ThirdPartyMonthlyWaived
        {
            get { return m_ThirdPartyMonthlyWaived; }
            set { m_ThirdPartyMonthlyWaived = value; }
        }

        public bool ThirdPartyTransWaived
        {
            get { return m_ThirdPartyTransWaived; }
            set { m_ThirdPartyTransWaived = value; }
        }

        public bool ThirdPartySetupWaived
        {
            get { return m_ThirdPartySetupWaived; }
            set { m_ThirdPartySetupWaived = value; }
        }

        //Ani: End: PXP:6123
        // Koshlendra: PXP-4513 Start
        public decimal EarlyTerminationFeeWaived
        {
            get { return m_EarlyTerminationFeeWaived;}
            set {m_EarlyTerminationFeeWaived=value;}

        }
        public decimal GatewayMonthlyFeeWaived
        {
            get { return m_GatewayMonthlyFeeWaived; }
            set { m_GatewayMonthlyFeeWaived = value; }
        }

        public decimal GatewayTransFeeWaived
        {
            get { return m_GatewayTransFeeWaived; }
            set { m_GatewayTransFeeWaived = value; }
        }
        public decimal GatewaySetupFeeWaived
        {
            get { return m_GatewaySetupFeeWaived; }
            set { m_GatewaySetupFeeWaived = value; }
        }
        public decimal FraudXPTransFeeWaived
        {
            get { return m_FraudXPTransFeeWaived; }
            set { m_FraudXPTransFeeWaived = value; }
        }
        public decimal FraudXPMonthlyFeeWaived
        {
            get { return m_FraudXPMonthlyFeeWaived; }
            set { m_FraudXPMonthlyFeeWaived = value; }
        }
        public decimal FraudXPSetupFeeWaived
        {
            get { return m_FraudXPSetupFeeWaived; }
            set { m_FraudXPSetupFeeWaived = value; }
        }
        public decimal CBMSMonthly1FeeWaived
        {
            get { return m_CBMSMonthly1FeeWaived; }
            set { m_CBMSMonthly1FeeWaived = value; }
        }
        public decimal CBMSMonthly2FeeWaived
        {
            get { return m_CBMSMonthly2FeeWaived; }
            set { m_CBMSMonthly2FeeWaived = value; }
        }
        public decimal CBMSSetupFeeWaived
        {
            get { return m_CBMSSetupFeeWaived; }
            set { m_CBMSSetupFeeWaived = value; }
        }
        public decimal AUTransFeeWaived
        {
            get { return m_AUTransFeeWaived; }
            set { m_AUTransFeeWaived = value; }
        }
        public decimal AUTransFeePercentWaived
        {
            get { return m_AUTransFeePercentWaived; }
            set { m_AUTransFeePercentWaived = value; }
        }
        public decimal AUMonthlyFeeWaived
        {
            get { return m_AUMonthlyFeeWaived; }
            set { m_AUMonthlyFeeWaived = value; }
        }
        public decimal AUSetupFeeWaived
        {
            get { return m_AUSetupFeeWaived; }
            set { m_AUSetupFeeWaived = value; }
        }
        public decimal AUPerMatchfeeWaived
        {
            get { return m_AUPerMatchFeeWaived; }
            set { m_AUPerMatchFeeWaived = value; }
        }

        public bool AUPerMatchWaived
        {
            get { return m_AUPerMatchWaived; }
            set { m_AUPerMatchWaived = value; }
        }

        public decimal CBMSPlusAlertFeeWaived
        {
            get { return m_CBMSPlusAlertFeeWaived; }
            set { m_CBMSPlusAlertFeeWaived = value; }
        }
        public decimal WirelessPerTransFeeWaived
        {
            get { return m_WirelessPerTransFeeWaived; }
            set { m_WirelessPerTransFeeWaived = value; }
        }
        public decimal WirelessServiceFeeWaived
        {
            get { return m_WirelessServiceFeeWaived; }
            set { m_WirelessServiceFeeWaived = value; }
        }
        public decimal WirelessStmntFeeWaived
        {
            get { return m_WirelessStmntFeeWaived; }
            set { m_WirelessStmntFeeWaived = value; }
        }
        public decimal WirelessPerDeviceFeeWaived
        {
            get { return m_WirelessPerDeviceFeeWaived; }
            set { m_WirelessPerDeviceFeeWaived = value; }
        }

        //DM-2957 ini
        public decimal RDRTransFee
        {
            get { return m_RDRTransFee; }
            set { m_RDRTransFee = value; }
        }
        public decimal RDRMonthlyFee
        {
            get { return m_RDRMonthlyFee; }
            set { m_RDRMonthlyFee = value; }
        }
        public decimal RDRSetupFee
        {
            get { return m_RDRSetupFee; }
            set { m_RDRSetupFee = value; }
        }
        public decimal RDRHandlingFee
        {
            get { return m_RDRHandlingFee; }
            set { m_RDRHandlingFee = value; }
        }
        public bool RDRTransWaived
        {
            get { return m_RDRTransWaived; }
            set { m_RDRTransWaived = value; }
        }
        public bool RDRMonthlyWaived
        {
            get { return m_RDRMonthlyWaived; }
            set { m_RDRMonthlyWaived = value; }
        }
        public bool RDRSetupWaived
        {
            get { return m_RDRSetupWaived; }
            set { m_RDRSetupWaived = value; }
        }
        public bool RDRHandlingWaived
        {
            get { return m_RDRHandlingWaived; }
            set { m_RDRHandlingWaived = value; }
        }
        //DM-2957 end
        public bool HighRiskMonitoringFeeWaived
        {
            get { return m_HighRiskMonitoringFeeWaived; }
            set { m_HighRiskMonitoringFeeWaived = value; }
        }

        /// <summary>
        /// sets fees to 0 if any fees are waived
        /// 
        /// </summary>
        public void SetWaivedFees()
        {
            //remove the code to set the actual Fee to 0 for PXP-16251

            if (this.m_GatewayMonthlyWaived)
            {
                if (this.m_GatewayMonthlyFee != 0)
                    this.m_GatewayMonthlyFeeWaived = this.m_GatewayMonthlyFee;
            }

            if (this.m_GatewaySetupWaived)
            {
                if (this.m_GatewaySetupFee != 0)
                    this.m_GatewaySetupFeeWaived = this.m_GatewaySetupFee;
            }

            if (this.m_GatewayTransWaived)
            {
                if (this.m_GatewayTransFee != 0)
                    this.m_GatewayTransFeeWaived = this.m_GatewayTransFee;
            }

            if (this.m_CBMSMonthly1Waived)
            {
                if (this.m_CBMSMonthly1 != 0)
                    this.m_CBMSMonthly1FeeWaived = this.m_CBMSMonthly1;
            }

            if (this.m_CBMSMonthly2Waived)
            {
                if (this.m_CBMSMonthly2 != 0)
                    this.m_CBMSMonthly2FeeWaived = this.m_CBMSMonthly2;
            }

            if (this.m_CBMSSetupWaived)
            {
                if (this.m_CBMSSetupFee != 0)
                    this.m_CBMSSetupFeeWaived = this.m_CBMSSetupFee;
            }

            if (this.m_CBMSPlusAlertWaived)
            {
                if (this.m_CBMSPlusAlertFee != 0)
                    this.m_CBMSPlusAlertFeeWaived = this.m_CBMSPlusAlertFee;
            }

            if (this.m_FraudXPMonthlyWaived)
            {
                if (this.m_FraudXPMonthlyFee != 0)
                    this.m_FraudXPMonthlyFeeWaived = this.m_FraudXPMonthlyFee;
            }

            if (this.m_FraudXPSetupWaived)
            {
                if (this.m_FraudXPSetupFee != 0)
                    this.m_FraudXPSetupFeeWaived = this.m_FraudXPSetupFee;
            }

            if (this.m_FraudXPTransWaived)
            {
                if (this.m_FraudXPTransFee != 0)
                    this.m_FraudXPTransFeeWaived = this.m_FraudXPTransFee;
            }

            if (this.m_WirelessPerTransWaived)
            {
                if (this.m_WirelessPerTrans != 0)
                    this.m_WirelessPerTransFeeWaived = this.m_WirelessPerTrans;
            }

            if (this.m_WirelessServiceWaived)
            {
                if (this.m_WirelessServiceFee != 0)
                    this.m_WirelessServiceFeeWaived = this.m_WirelessServiceFee;
            }

            if (this.m_WirelessStmntWaived)
            {
                if (this.m_WirelessStmntFee != 0)
                    this.m_WirelessStmntFeeWaived = this.m_WirelessStmntFee;
            }

            if (this.m_WirelessPerDeviceWaived)
            {
                if (this.m_WirelessPerDeviceFee != 0)
                    this.m_WirelessPerDeviceFeeWaived = this.m_WirelessPerDeviceFee;
            }

            if (this.m_AUMonthlyWaived)
            {
                if (this.m_AUMonthlyFee != 0)
                    this.m_AUMonthlyFeeWaived = this.m_AUMonthlyFee;
            }

            if (this.m_AUSetupWaived)
            {
                if (this.m_AUSetupFee != 0)
                    this.m_AUSetupFeeWaived = this.m_AUSetupFee;
            }

            if (this.AUPerMatchWaived)
            {
                if (this.m_AUPerMatchFee != 0)
                    this.m_AUPerMatchFeeWaived = this.m_AUPerMatchFee;
            }

            if (this.m_EarlyTerminationWaived)
            {
                if (this.m_EarlyTerminationFee != 0)
                    this.m_EarlyTerminationFeeWaived = this.m_EarlyTerminationFee;
            }

            // Koshlendra: PXP-4513 End
        }
    }
}
