using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class MerchantBoarding
    {

        public int MerchantBoardingID { get; set; }
        public int PricingTypeID { get; set; }
        public string ParticipantTypeCode { get; set; }
        public int SecurityProtocolID { get; set; }
        public int TerminalActivationTypeID { get; set; }
        public int DuesAssessmentTypeID { get; set; }
        public int StatementDebitPrintTypeID { get; set; }
        public int DepositTypeID { get; set; }
        public string AuthPOSTypeCode { get; set; }
        public int MagneticStripeTypeID { get; set; }
        public int POSDeviceTypeID { get; set; }
        public int POSCapabilityTypeID { get; set; }
        public int InterchangeStatementFeeTypeID { get; set; }
        public int AccountFixedFeeTypeID { get; set; }
        public string DiscoverRefNoCode { get; set; }
        public DateTime DateCreated { get; set; }
        public string UserCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public string UserUpdated { get; set; }
        public string MerchantTypeCode { get; set; }
        public string MerchantChainCode { get; set; }
        public string AMEXPCIDTypeCode { get; set; }


        public MerchantBoarding()
        {
            MerchantBoardingID = -1;
            PricingTypeID = -1;
            ParticipantTypeCode = "-1";
            SecurityProtocolID = -1;
            TerminalActivationTypeID = -1;
            DuesAssessmentTypeID = -1;
            StatementDebitPrintTypeID = -1;
            DepositTypeID = -1;
            AuthPOSTypeCode = "-1";
            MagneticStripeTypeID = -1;
            POSDeviceTypeID = -1;
            POSCapabilityTypeID = -1;
            InterchangeStatementFeeTypeID = -1;
            AccountFixedFeeTypeID = -1;
            DiscoverRefNoCode = "";
            DateCreated = new DateTime();
            UserCreated = string.Empty;
            DateUpdated = new DateTime();
            UserUpdated = "";
            MerchantTypeCode = "-1";
            MerchantChainCode = string.Empty;
            AMEXPCIDTypeCode = string.Empty;
        }

    }
}
