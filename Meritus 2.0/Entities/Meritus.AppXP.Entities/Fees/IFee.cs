using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;

namespace Meritus.AppXP.Fees
{
    /// <summary>
    /// used to determine the pricing type for a merchant processing credit cards
    /// </summary>
    public enum PricingType
    {
        None = 0,
        TierPricing = 1,
        Interchange = 2,
        ERR = 3,
    }

    /// <summary>
    /// interface for fees. all common fees should be added as properties in this interface
    /// </summary>
    public interface IFee
    {
        /// <summary>
        /// get/set: pricing type of credit card transaction processing
        /// </summary>
        PricingType Pricing
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: include ACH fees, if true then is means the merchant will be processing ACH transactions
        /// </summary>
        bool IncludeACHFees
        {
            get;
            set;
        }

        #region All Fixed Charge Fees

        // All Fixed charges are editable only when the Agent has the checkbox EnableFixedCharges (on Zeus Agent profile page) checked.
 
        /// <summary>
        /// get/set: chargeback fee for all bank applications processing credit cards
        /// </summary>
        decimal Chargeback
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: electronic AVS fee for all bank applications processing credit cards
        /// </summary>
        decimal ElectronicAVS
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: retrieval request fee for all bank applications processing credit cards
        /// </summary>
        decimal RetrievalRequest
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: monthly minimum fee for all bank applications processing credit cards
        /// </summary>
        decimal MonthlyMin
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: application fee for all bank applications processing credit cards
        /// </summary>
        decimal Application
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: AVS voice authorization fee for all bank applications processing credit cards
        /// </summary>
        decimal AVSVoiceAuth
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: annual fee for all bank applications processing credit cards
        /// </summary>
        decimal Annual
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ACH batch fee for all bank applications processing credit cards
        /// </summary>
        decimal ACHBatch
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: statement fee for all bank applications processing credit cards
        /// </summary>
        decimal Statement
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: return item fee for all bank applications processing credit cards
        /// </summary>
        decimal ReturnItem
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: PCI compliance fee for all bank applications processing credit cards
        /// </summary>
        decimal PCI
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: voice authorization fee for all bank applications processing credit cards
        /// </summary>
        decimal VoiceAuth
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: VRU/ARU fee for all bank applications processing credit cards
        /// </summary>
        decimal VruAru
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: merchant club fee for all bank applications processing credit cards.
        /// Only applicable for Retial equipment and merchant has Merchant Club setup
        /// </summary>
        decimal MerchantClub
        {
            get;
            set;
        }

        #endregion

        #region Tier Pricing

        /// <summary>
        /// get/set: tier qual rate for credit card processing on Tiered Pricing type 
        /// </summary>
        decimal TierQual
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: tier mide qual rate for credit card processing on Tiered Pricing type 
        /// </summary>
        decimal TierMidQual
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: tier check card rate for credit card processing on Tiered Pricing type 
        /// </summary>
        decimal TierCheckCard
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: tier non qual surchage rate for credit card processing on Tiered Pricing type 
        /// </summary>
        decimal TierNonQual
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: tier trans fee for credit card processing on Tiered Pricing type 
        /// </summary>
        decimal TierTrans
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: tier check card trans fee for credit card processing on Tiered Pricing type 
        /// </summary>
        decimal TierCheckCardTrans
        {
            get;
            set;
        }

        #endregion

        #region Interchange

        /// <summary>
        /// get/set: interchange plus rate for credit card processing on Interchange Pricing type 
        /// </summary>
        decimal InterchangePlus
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: interchange trans fee for credit card processing on Interchange Pricing type 
        /// </summary>
        decimal InterchangeTrans
        {
            get;
            set;
        }

        //fees available only for Direct sales Sales Partner
        /// <summary>
        /// get/set: interchange base rate fee for Visa for credit card processing on Interchange Pricing type
        /// </summary>
        decimal InterchangeVisa
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: interchange base rate fee for Discover for credit card processing on Interchange Pricing type 
        /// </summary>
        decimal InterchangeDisc
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: interchange base rate fee for Master Card for credit card processing on Interchange Pricing type
        /// </summary>
        decimal InterchangeMC
        {
            get;
            set;
        }

        #endregion

        #region ERR Rates

        /// <summary>
        /// get/set: ERR discount rate for credit card processing on ERR Pricing type 
        /// </summary>
        decimal ERRDiscount
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ERR check card rate for credit card processing on ERR Pricing type 
        /// </summary>
        decimal ERRCheckCard
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ERR trans fee for credit card processing on ERR Pricing type 
        /// </summary>
        decimal ERRTrans
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ERR non-qual rate for credit card processing on ERR Pricing type 
        /// </summary>
        decimal ERRNonQual
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ERR cheack card trans fee for credit card processing on ERR Pricing type 
        /// </summary>
        decimal ERRCheckCardTrans
        {
            get;
            set;
        }

        #endregion

        #region ACH

        /// <summary>
        /// get/set: ACH trans fee for ACH processing
        /// </summary>
        decimal ACHTrans
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ACH monthly minimum fee for ACH processing
        /// </summary>
        decimal ACHMonthlyMin
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ACH discount rate for ACH processing
        /// </summary>
        decimal ACHDiscount
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ACH return fee for ACH processing
        /// </summary>
        decimal ACHReturn
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ACH overdraft fee for ACH processing
        /// </summary>
        decimal ACHOverDraft
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: ACH statement fee for ACH processing
        /// </summary>
        decimal ACHStatement
        {
            get;
            set;
        }

        #endregion

        #region Other Fees

        /// <summary>
        /// get/set: Gateway (PXP) trans fee for merchant using PXP (Equipment used=Gateway)
        /// </summary>
        decimal GatewayTrans
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: Gateway (PXP) monthly fee for merchant using PXP (Equipment used=Gateway)
        /// </summary>
        decimal GatewayMonthly
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: Gateway (PXP) setup fee for merchant using PXP (Equipment used=Gateway)
        /// </summary>
        decimal GatewaySetup
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: wireless trans fee for merchant on retail equipment using a wireless terminal
        /// </summary>
        decimal WirelessTrans
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: wireless monthly fee for merchant on retail equipment using a wireless terminal
        /// </summary>
        decimal WirelessMonthly
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: wireless setup fee for merchant on retail equipment using a wireless terminal
        /// </summary>
        decimal WirelessSetup
        {
            get;
            set;
        }

        #endregion

        #region Debit Fees

        /// <summary>
        /// get/set: debit monthly fee for merchant on retail equipment processing credit card 
        /// transactions with Pin based debit
        /// </summary>
        decimal DebitMonthly
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: debit discount rate for merchant on retail equipment processing credit card 
        /// transactions with Pin based debit
        /// </summary>
        decimal DebitDiscount
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: debit authorization fee for merchant on retail equipment processing credit card 
        /// transactions with Pin based debit
        /// </summary>
        decimal DebitAuthorization
        {
            get;
            set;
        }

        /// <summary>
        /// get/set: debit network fee for merchant on retail equipment processing credit card 
        /// transactions with Pin based debit
        /// </summary>
        decimal DebitNetwork
        {
            get;
            set;
        }

        #endregion

        /// <summary>
        /// validate fees
        /// </summary>
        List<IValidationError> Validate();
    }
}
