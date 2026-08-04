using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum ProductTypes 
    { 
        Meritus = 1, 
        PXP = 2, 
        CBMS = 3, 
        FXP = 4, 
        CB_REFUND = 12, 
        UPDATE_XP = 16, 
        APRIVA = 17,
        ACH_GUARD_FILTER = 21,
        ANDROID_PAY = 74,
        RDR = 92,
        RDRSetup = 93,
        RDRHandling = 94,
    }

    public enum ProductCategory 
    { 
        Unknown = 0,
        AlternativePayments = 1,
        Deployment = 2,
        PaymentAcceptance = 3,
        RiskManagement = 4,
        CBMS = 5
    }

    //btw: wee AppsFees for a similar object
    public class Product : Base
    {
        public int ProductId { get; set; }
        public string Key { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public string MarketingContent { get; set; }

        public bool IsProductOptInEnabled { get; set; }
        public bool CreateTicket { get; set; }
        public bool CreateNoteOnSubscribe { get; set; }    //PXP-2590
        public bool CreateNoteOnUnsubscribe { get; set; }    //PXP-2590

        public DateTime UserCreated { get; set; }

        public DateTime DateUpdated { get; set; }
        public DateTime UserUpdated { get; set; }

        //Each Product has Fees
        public List<Fee> FeeList { get; set; }

        public Contract Contract { get; set; }

        public bool IsVisibleOnPrivateLabel { get; set; }
        public bool IsActive { get; set; }

        public bool IsVisibleOnZeus { get; set; }
        public bool IsVisibleOnPaymentXP { get; set; }
        public bool IsVisibleOnMerchantPortal { get; set; }
        public bool IsVisibleOnAgentPortal { get; set; }
        public bool IsVisibleOnApplicationXP { get; set; }
        public bool IsMeritusProduct { get; set; }
        public bool IsOptimalProduct { get; set; }

        public bool IsVisibleOnPortal(int portalID)
        {
            if (portalID <= 0) { return false; }

            switch (portalID)
            {
                case PaymentXP.BusinessObjects.Constants.ZEUS_PORTAL:
                    return this.IsVisibleOnZeus;

                case PaymentXP.BusinessObjects.Constants.MERCHANT_PORTAL:
                    return this.IsVisibleOnMerchantPortal;

                case PaymentXP.BusinessObjects.Constants.AGENT_PORTAL:
                    return this.IsVisibleOnAgentPortal;

                case PaymentXP.BusinessObjects.Constants.PAYMENTXP_PORTAL:
                    return this.IsVisibleOnPaymentXP;

                case PaymentXP.BusinessObjects.Constants.APPLICATIONXP_PORTAL:
                    return this.IsVisibleOnApplicationXP;
            }

            return false;
        }

        private ProductCategory _Category = ProductCategory.Unknown;

        public ProductCategory Category
        {
            get
            {
                return this._Category;
            }
            set
            {
                this._Category = value;
            }
        }

        public override string ToString()
        {
            return string.Format("{0}, {1}, {2}", ProductId.ToString(), Name ?? "", Description ?? "");
        }
    }
}
