using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum AmexServiceType
    {
        Select = -1,
        OptBlue = 1,
        ESA = 2
    }

    [Serializable]
    public class AppsFees
    {

        [ParameterIgnore()]
        public AppsBank BankApplicationType
        {
            get
            {
                switch (this.fileid)
                {
                    case 2:
                        return AppsBank.ACHOnly;
                    case 1:
                    case 6:
                        return AppsBank.Wells;
                    case 3:
                    case 4:
                    case 5:
                        return AppsBank.Woodforest;
                    case 7:
                        return AppsBank.BMO_Harris;
                    case 8:
                        return AppsBank.BBVA;  // Adding BBVA Fady Massoud 06/14/2019
                    default:
                        return AppsBank.Unknown;
                }
            }
        }

        //DM-2952
        private bool _isRDRChecked;
        public bool IsRDRChecked
        {
            get { return _isRDRChecked; }
            set { _isRDRChecked = value; }
        }
        //Dm-2952

        private string uid = string.Empty;
        public string UID
        {
            get { return uid; }
            set { uid = value; }
        }

        private int? feeid = 0;
        public int? FeeID
        {
            get { return feeid; }
            set { feeid = value; }
        }

        private string agentuid = string.Empty;
        public string AgentUID
        {
            get { return agentuid; }
            set { agentuid = value; }
        }
       
        private string merchantapptypeuid = string.Empty;
        public string MerchantAppTypeUID
        {
            get { return merchantapptypeuid; }
            set { merchantapptypeuid = value; }
        }

        private int? themeid = 0;
        public int? ThemeID
        {
            get { return themeid; }
            set { themeid = value; }
        }

        private string feename = string.Empty;
        public string FeeName
        {
            get { return feename; }
            set { feename = value; }
        }

        private bool? suppressnetworkfees = false;
        public bool? SuppressNetworkFees
        {
            get { return suppressnetworkfees; }
            set { suppressnetworkfees = value; }
        }

        private bool? suppressachfees = false;
        public bool? SuppressACHFees
        {
            get { return suppressachfees; }
            set { suppressachfees = value; }
        }

        private decimal? atmmthlyaccfee = decimal.Zero;
        public decimal? AtmMthlyAccFee
        {
            get { return atmmthlyaccfee; }
            set { atmmthlyaccfee = value; }
        }

        private decimal? atmtransfee = decimal.Zero;
        public decimal? AtmTransFee
        {
            get { return atmtransfee; }
            set { atmtransfee = value; }
        }

        private decimal? atmcashbackfee = decimal.Zero;
        public decimal? AtmCashBackFee
        {
            get { return atmcashbackfee; }
            set { atmcashbackfee = value; }
        }

        private decimal? atmmaxdollarfee = decimal.Zero;
        public decimal? AtmMaxDollarFee
        {
            get { return atmmaxdollarfee; }
            set { atmmaxdollarfee = value; }
        }

        private decimal? atmsurchargefee = decimal.Zero;
        public decimal? AtmSurchargeFee
        {
            get { return atmsurchargefee; }
            set { atmsurchargefee = value; }
        }

        private decimal? ebtcashbackmax = decimal.Zero;
        public decimal? EBTCashBackMax
        {
            get { return ebtcashbackmax; }
            set { ebtcashbackmax = value; }
        }

        private decimal? ebttransfee = decimal.Zero;
        public decimal? EBTTransFee
        {
            get { return ebttransfee; }
            set { ebttransfee = value; }
        }

        private decimal? debittransfee = decimal.Zero;
        public decimal? DebitTransFee
        {
            get { return debittransfee; }
            set { debittransfee = value; }
        }

        private decimal? debitaccessfee = decimal.Zero;
        public decimal? DebitAccessFee
        {
            get { return debitaccessfee; }
            set { debitaccessfee = value; }
        }

        private decimal? debitmonthlyfee = decimal.Zero;
        public decimal? DebitMonthlyFee
        {
            get { return debitmonthlyfee; }
            set { debitmonthlyfee = value; }
        }

        private decimal? debitcashbackmax = decimal.Zero;
        public decimal? DebitCashBackMax
        {
            get { return debitcashbackmax; }
            set { debitcashbackmax = value; }
        }

        private decimal? errvisadiscountrate = decimal.Zero;
        public decimal? ErrVisaDiscountRate
        {
            get { return errvisadiscountrate; }
            set { errvisadiscountrate = value; }
        }

        private decimal? errvisanonqualrate = decimal.Zero;
        public decimal? ErrVisaNonQualRate
        {
            get { return errvisanonqualrate; }
            set { errvisanonqualrate = value; }
        }

        private decimal? errmcdiscountrate = decimal.Zero;
        public decimal? ErrMCDiscountRate
        {
            get { return errmcdiscountrate; }
            set { errmcdiscountrate = value; }
        }

        private decimal? errmcnonqualrate = decimal.Zero;
        public decimal? ErrMCNonQualRate
        {
            get { return errmcnonqualrate; }
            set { errmcnonqualrate = value; }
        }

        private decimal? petroleumwextransfee = decimal.Zero;
        public decimal? PetroleumWEXTransFee
        {
            get { return petroleumwextransfee; }
            set { petroleumwextransfee = value; }
        }

        private decimal? petroleumvoyagertransfee = decimal.Zero;
        public decimal? PetroleumVoyagerTransFee
        {
            get { return petroleumvoyagertransfee; }
            set { petroleumvoyagertransfee = value; }
        }

        private decimal? visadiscountpercent = decimal.Zero;
        public decimal? VisaDiscountPercent
        {
            get { return visadiscountpercent; }
            set { visadiscountpercent = value; }
        }

        private decimal? visatransfee = decimal.Zero;
        public decimal? VisaTransFee
        {
            get { return visatransfee; }
            set { visatransfee = value; }
        }

        private decimal? mcdiscountpercent = decimal.Zero;
        public decimal? MCDiscountPercent
        {
            get { return mcdiscountpercent; }
            set { mcdiscountpercent = value; }
        }

        private decimal? mctransfee = decimal.Zero;
        public decimal? MCTransFee
        {
            get { return mctransfee; }
            set { mctransfee = value; }
        }

        private decimal? amextransfee = decimal.Zero;
        public decimal? AmexTransFee
        {
            get { return amextransfee; }
            set { amextransfee = value; }
        }

        private decimal? discovertransfee = decimal.Zero;
        public decimal? DiscoverTransFee
        {
            get { return discovertransfee; }
            set { discovertransfee = value; }
        }

        private decimal? jcbtransfee = decimal.Zero;
        public decimal? JCBTransFee
        {
            get { return jcbtransfee; }
            set { jcbtransfee = value; }
        }

        private decimal? otherfeeamount1 = decimal.Zero;
        public decimal? OtherFeeAmount1
        {
            get { return otherfeeamount1; }
            set { otherfeeamount1 = value; }
        }

        private decimal? otherfeeamount2 = decimal.Zero;
        public decimal? OtherFeeAmount2
        {
            get { return otherfeeamount2; }
            set { otherfeeamount2 = value; }
        }

        private decimal? monthlyvolumebudget = decimal.Zero;
        public decimal? MonthlyVolumeBudget
        {
            get { return monthlyvolumebudget; }
            set { monthlyvolumebudget = value; }
        }

        private decimal? monthlyvolumeactual = decimal.Zero;
        public decimal? MonthlyVolumeActual
        {
            get { return monthlyvolumeactual; }
            set { monthlyvolumeactual = value; }
        }

        private decimal? averageticketbudget = decimal.Zero;
        public decimal? AverageTicketBudget
        {
            get { return averageticketbudget; }
            set { averageticketbudget = value; }
        }

        private decimal? averageticketactual = decimal.Zero;
        public decimal? AverageTicketActual
        {
            get { return averageticketactual; }
            set { averageticketactual = value; }
        }

        private decimal? achbatchfee = decimal.Zero;
        public decimal? ACHBatchFee
        {
            get { return achbatchfee; }
            set { achbatchfee = value; }
        }

        private decimal? voiceauthfee = decimal.Zero;
        public decimal? VoiceAuthFee
        {
            get { return voiceauthfee; }
            set { voiceauthfee = value; }
        }

        private decimal? avsvoiceauthfee = decimal.Zero;
        public decimal? AvsVoiceAuthFee
        {
            get { return avsvoiceauthfee; }
            set { avsvoiceauthfee = value; }
        }

        private decimal? avsfee = decimal.Zero;
        public decimal? AvsFee
        {
            get { return avsfee; }
            set { avsfee = value; }
        }

        private decimal? chargebackfee = decimal.Zero;
        public decimal? ChargeBackFee
        {
            get { return chargebackfee; }
            set { chargebackfee = value; }
        }

        //PXP-6183 abarua
        private decimal? wEXauthorizationfee;
        public decimal? WEXAuthorizationFee
        {
            get { return wEXauthorizationfee; }
            set { wEXauthorizationfee = value; }
        }
        private decimal? eBTtransactionfee;
        public decimal? EBTTransactionFee
        {
            get { return eBTtransactionfee; }
            set { eBTtransactionfee = value; }
        }



        private decimal? retrievalrequestfee = decimal.Zero;
        public decimal? RetrievalRequestFee
        {
            get { return retrievalrequestfee; }
            set { retrievalrequestfee = value; }
        }

        private decimal? returnitemfee = decimal.Zero;
        public decimal? ReturnItemFee
        {
            get { return returnitemfee; }
            set { returnitemfee = value; }
        }

        private decimal? monthlyminimumfee = decimal.Zero;
        public decimal? MonthlyMinimumFee
        {
            get { return monthlyminimumfee; }
            set { monthlyminimumfee = value; }
        }

        private decimal? statementfee = decimal.Zero;
        public decimal? StatementFee
        {
            get { return statementfee; }
            set { statementfee = value; }
        }

        private decimal? customizedstmtsetupfee = decimal.Zero;
        public decimal? CustomizedStmtSetupFee
        {
            get { return customizedstmtsetupfee; }
            set { customizedstmtsetupfee = value; }
        }

        private decimal? customizedstmtmonthlyfee = decimal.Zero;
        public decimal? CustomizedStmtMonthlyFee
        {
            get { return customizedstmtmonthlyfee; }
            set { customizedstmtmonthlyfee = value; }
        }

        private decimal? midqualifyingratepercent = decimal.Zero;
        public decimal? MidQualifyingRatePercent
        {
            get { return midqualifyingratepercent; }
            set { midqualifyingratepercent = value; }
        }

        private decimal? midqualifyingratefee = decimal.Zero;
        public decimal? MidQualifyingRateFee
        {
            get { return midqualifyingratefee; }
            set { midqualifyingratefee = value; }
        }

        private decimal? nonqualifyingratepercent = decimal.Zero;
        public decimal? NonQualifyingRatePercent
        {
            get { return nonqualifyingratepercent; }
            set { nonqualifyingratepercent = value; }
        }

        private decimal? nonqualifyingratefee = decimal.Zero;
        public decimal? NonQualifyingRateFee
        {
            get { return nonqualifyingratefee; }
            set { nonqualifyingratefee = value; }
        }

        private decimal? annualfee = decimal.Zero;
        public decimal? AnnualFee
        {
            get { return annualfee; }
            set { annualfee = value; }
        }

        //DM-5123 by Jorge
        private bool isDmAllocation = false;
        public bool IsDmAllocation
        {
            get { return isDmAllocation; }
            set { isDmAllocation = value; }
        }

        //DM-5071 by Jorge
        private decimal fraudDisputeFee = decimal.Zero;
        public decimal FraudDisputeFee
        {
            get { return fraudDisputeFee; }
            set { fraudDisputeFee = value; }
        }

        private decimal? applicationfee = decimal.Zero;
        public decimal? ApplicationFee
        {
            get { return applicationfee; }
            set { applicationfee = value; }
        }

        private decimal? merchantclub = decimal.Zero;
        public decimal? MerchantClub
        {
            get { return merchantclub; }
            set { merchantclub = value; }
        }

        private decimal? maintenancefee = decimal.Zero;
        public decimal? MaintenanceFee
        {
            get { return maintenancefee; }
            set { maintenancefee = value; }
        }

        private decimal? giftcardtransfeelocal = decimal.Zero;
        public decimal? GiftCardTransFeeLocal
        {
            get { return giftcardtransfeelocal; }
            set { giftcardtransfeelocal = value; }
        }

        private decimal? giftcardtransfee800 = decimal.Zero;
        public decimal? GiftCardTransFee800
        {
            get { return giftcardtransfee800; }
            set { giftcardtransfee800 = value; }
        }

        private decimal? giftcardachfee = decimal.Zero;
        public decimal? GiftCardAchFee
        {
            get { return giftcardachfee; }
            set { giftcardachfee = value; }
        }

        private decimal? giftcardstatementfee = decimal.Zero;
        public decimal? GiftCardStatementFee
        {
            get { return giftcardstatementfee; }
            set { giftcardstatementfee = value; }
        }

        private decimal? callcardtransfeelocal = decimal.Zero;
        public decimal? CallCardTransFeeLocal
        {
            get { return callcardtransfeelocal; }
            set { callcardtransfeelocal = value; }
        }

        private decimal? callcardachfee = decimal.Zero;
        public decimal? CallCardAchFee
        {
            get { return callcardachfee; }
            set { callcardachfee = value; }
        }

        private decimal? callcardstatementfee = decimal.Zero;
        public decimal? CallCardStatementFee
        {
            get { return callcardstatementfee; }
            set { callcardstatementfee = value; }
        }

        private decimal? callcardcommissionpercent = decimal.Zero;
        public decimal? CallCardCommissionPercent
        {
            get { return callcardcommissionpercent; }
            set { callcardcommissionpercent = value; }
        }

        private decimal? internettransfee = decimal.Zero;
        public decimal? InternetTransFee
        {
            get { return internettransfee; }
            set { internettransfee = value; }
        }

        private decimal? internetgatewayfee = decimal.Zero;
        public decimal? InternetGatewayFee
        {
            get { return internetgatewayfee; }
            set { internetgatewayfee = value; }
        }

        private decimal? internethostingfee = decimal.Zero;
        public decimal? InternetHostingFee
        {
            get { return internethostingfee; }
            set { internethostingfee = value; }
        }

        private decimal? internetdesignfeehr = decimal.Zero;
        public decimal? InternetDesignFeeHr
        {
            get { return internetdesignfeehr; }
            set { internetdesignfeehr = value; }
        }

        private decimal? internetshoppingcartfee = decimal.Zero;
        public decimal? InternetShoppingCartFee
        {
            get { return internetshoppingcartfee; }
            set { internetshoppingcartfee = value; }
        }

        private decimal? internetmonthlyfee = decimal.Zero;
        public decimal? InternetMonthlyFee
        {
            get { return internetmonthlyfee; }
            set { internetmonthlyfee = value; }
        }

        private decimal? loyaltytransactionfeelocal = decimal.Zero;
        public decimal? LoyaltyTransactionFeeLocal
        {
            get { return loyaltytransactionfeelocal; }
            set { loyaltytransactionfeelocal = value; }
        }

        private decimal? loyaltytransfee800 = decimal.Zero;
        public decimal? LoyaltyTransFee800
        {
            get { return loyaltytransfee800; }
            set { loyaltytransfee800 = value; }
        }

        private decimal? loyaltyachfee = decimal.Zero;
        public decimal? LoyaltyAchFee
        {
            get { return loyaltyachfee; }
            set { loyaltyachfee = value; }
        }

        private decimal? loyaltystatementfee = decimal.Zero;
        public decimal? LoyaltyStatementFee
        {
            get { return loyaltystatementfee; }
            set { loyaltystatementfee = value; }
        }

        private decimal? privatecarddesignfee = decimal.Zero;
        public decimal? PrivateCardDesignFee
        {
            get { return privatecarddesignfee; }
            set { privatecarddesignfee = value; }
        }

        private decimal? privatecardcosthr = decimal.Zero;
        public decimal? PrivateCardCostHr
        {
            get { return privatecardcosthr; }
            set { privatecardcosthr = value; }
        }

        private decimal? visaifapercent = decimal.Zero;
        public decimal? VisaIFAPercent
        {
            get { return visaifapercent; }
            set { visaifapercent = value; }
        }

        private decimal? visaifafee = decimal.Zero;
        public decimal? VisaIFAFee
        {
            get { return visaifafee; }
            set { visaifafee = value; }
        }

        private decimal? mastercardifapercent = decimal.Zero;
        public decimal? MasterCardIFAPercent
        {
            get { return mastercardifapercent; }
            set { mastercardifapercent = value; }
        }

        private decimal? mastercardifafee = decimal.Zero;
        public decimal? MasterCardIFAFee
        {
            get { return mastercardifafee; }
            set { mastercardifafee = value; }
        }

        private decimal? wirelessstmntfee = decimal.Zero;
        public decimal? WirelessStmntFee
        {
            get { return wirelessstmntfee; }
            set { wirelessstmntfee = value; }
        }

        private DateTime? effectivedate;
        public DateTime? EffectiveDate
        {
            get { return effectivedate; }
            set { effectivedate = value; }
        }

        private string lastupdatedby;
        public string LastUpdatedBy
        {
            get { return lastupdatedby; }
            set { lastupdatedby = value; }
        }

        private DateTime? lastupdated;
        public DateTime? LastUpdated
        {
            get { return lastupdated; }
            set { lastupdated = value; }
        }

        private decimal? giftcardpertransfee = decimal.Zero;
        public decimal? GiftCardPerTransFee
        {
            get { return giftcardpertransfee; }
            set { giftcardpertransfee = value; }
        }

        private decimal? amexdiscapprovedfee = decimal.Zero;
        public decimal? AmexDiscApprovedFee
        {
            get { return amexdiscapprovedfee; }
            set { amexdiscapprovedfee = value; }
        }

        private decimal? amexdiscactivationfee = decimal.Zero;
        public decimal? AmexDiscActivationFee
        {
            get { return amexdiscactivationfee; }
            set { amexdiscactivationfee = value; }
        }

        private decimal? amexdiscmemberfee = decimal.Zero;
        public decimal? AmexDiscMemberFee
        {
            get { return amexdiscmemberfee; }
            set { amexdiscmemberfee = value; }
        }

        private decimal? discoverdiscrate = decimal.Zero;
        public decimal? discoverDiscRate
        {
            get { return discoverdiscrate; }
            set { discoverdiscrate = value; }
        }

        private decimal? giftcardreturnitemfee = decimal.Zero;
        public decimal? GiftCardReturnItemFee
        {
            get { return giftcardreturnitemfee; }
            set { giftcardreturnitemfee = value; }
        }

        private decimal? svtransfeeactivate = decimal.Zero;
        public decimal? SVTransFeeActivate
        {
            get { return svtransfeeactivate; }
            set { svtransfeeactivate = value; }
        }

        private decimal? svtransfeerecharge = decimal.Zero;
        public decimal? SVTransFeeRecharge
        {
            get { return svtransfeerecharge; }
            set { svtransfeerecharge = value; }
        }

        private decimal? svtransfeereturn = decimal.Zero;
        public decimal? SVTransFeeReturn
        {
            get { return svtransfeereturn; }
            set { svtransfeereturn = value; }
        }

        private decimal? svtransfeesales = decimal.Zero;
        public decimal? SVTransFeeSales
        {
            get { return svtransfeesales; }
            set { svtransfeesales = value; }
        }

        private decimal? svtransfeebalinq = decimal.Zero;
        public decimal? SVTransFeeBalInq
        {
            get { return svtransfeebalinq; }
            set { svtransfeebalinq = value; }
        }

        private decimal? svtransfeedeclines = decimal.Zero;
        public decimal? SVTransFeeDeclines
        {
            get { return svtransfeedeclines; }
            set { svtransfeedeclines = value; }
        }

        private bool? suppressnmcintfees = false;
        public bool? SuppressNmcIntFees
        {
            get { return suppressnmcintfees; }
            set { suppressnmcintfees = value; }
        }

        private decimal? gatewayfee = decimal.Zero;
        public decimal? GatewayFee
        {
            get { return gatewayfee; }
            set { gatewayfee = value; }
        }

        private decimal? mfservicefee = decimal.Zero;
        public decimal? MFServiceFee
        {
            get { return mfservicefee; }
            set { mfservicefee = value; }
        }

        private decimal? wirelessservicefee = decimal.Zero;
        public decimal? WirelessServiceFee
        {
            get { return wirelessservicefee; }
            set { wirelessservicefee = value; }
        }

        private decimal? wirelesspertrans = decimal.Zero;
        public decimal? WirelessPerTrans
        {
            get { return wirelesspertrans; }
            set { wirelesspertrans = value; }
        }

        private decimal? verisignservicefee = decimal.Zero;
        public decimal? VerisignServiceFee
        {
            get { return verisignservicefee; }
            set { verisignservicefee = value; }
        }

        private decimal? verisignpertrans = decimal.Zero;
        public decimal? VerisignPerTrans
        {
            get { return verisignpertrans; }
            set { verisignpertrans = value; }
        }

        private decimal? vmcdiscountreserve = decimal.Zero;
        public decimal? vmcDiscountReserve
        {
            get { return vmcdiscountreserve; }
            set { vmcdiscountreserve = value; }
        }

        private decimal? reservepercent = decimal.Zero;
        public decimal? ReservePercent
        {
            get { return reservepercent; }
            set { reservepercent = value; }
        }

        private decimal? pcifee = decimal.Zero;
        public decimal? PCIFee
        {
            get { return pcifee; }
            set { pcifee = value; }
        }

        private decimal? interchangeplus = decimal.Zero;
        public decimal? InterchangePlus
        {
            get { return interchangeplus; }
            set { interchangeplus = value; }
        }

        private decimal? interchangeperitem = decimal.Zero;
        public decimal? InterchangePerItem
        {
            get { return interchangeperitem; }
            set { interchangeperitem = value; }
        }

        private decimal? checkcarddiscountrate = decimal.Zero;
        public decimal? CheckCardDiscountRate
        {
            get { return checkcarddiscountrate; }
            set { checkcarddiscountrate = value; }
        }

        private decimal? checkcardtransfee = decimal.Zero;
        public decimal? CheckCardTransFee
        {
            get { return checkcardtransfee; }
            set { checkcardtransfee = value; }
        }

        private decimal? gatewaymonthlyfee = decimal.Zero;
        public decimal? GatewayMonthlyFee
        {
            get { return gatewaymonthlyfee; }
            set { gatewaymonthlyfee = value; }
        }

        private decimal? gatewaytransfee = decimal.Zero;
        public decimal? GatewayTransFee
        {
            get { return gatewaytransfee; }
            set { gatewaytransfee = value; }
        }

        private decimal? gatewaysetupfee = decimal.Zero;
        public decimal? GatewaySetupFee
        {
            get { return gatewaysetupfee; }
            set { gatewaysetupfee = value; }
        }

        private decimal? fraudxptransfee = decimal.Zero;
        public decimal? FraudXPTransFee
        {
            get { return fraudxptransfee; }
            set { fraudxptransfee = value; }
        }

        private decimal? fraudxpmonthlyfee = decimal.Zero;
        public decimal? FraudXPMonthlyFee
        {
            get { return fraudxpmonthlyfee; }
            set { fraudxpmonthlyfee = value; }
        }

        private decimal? fraudxpsetupfee = decimal.Zero;
        public decimal? FraudXPSetupFee
        {
            get { return fraudxpsetupfee; }
            set { fraudxpsetupfee = value; }
        }

        private decimal? debitdiscount = decimal.Zero;
        public decimal? DebitDiscount
        {
            get { return debitdiscount; }
            set { debitdiscount = value; }
        }

        private decimal? upfrontreserve = decimal.Zero;
        public decimal? UpfrontReserve
        {
            get { return upfrontreserve; }
            set { upfrontreserve = value; }
        }

        private bool? includeach = false;
        public bool? IncludeACH
        {
            get { return includeach; }
            set { includeach = value; }
        }

        private decimal? achtransfee = decimal.Zero;
        public decimal? AchTransFee
        {
            get { return achtransfee; }
            set { achtransfee = value; }
        }

        private decimal? achreturnfee = decimal.Zero;
        public decimal? AchReturnFee
        {
            get { return achreturnfee; }
            set { achreturnfee = value; }
        }

        private decimal? achoverdraftfee = decimal.Zero;
        public decimal? AchOverdraftFee
        {
            get { return achoverdraftfee; }
            set { achoverdraftfee = value; }
        }

        private decimal? achdiscountfee = decimal.Zero;
        public decimal? AchDiscountFee
        {
            get { return achdiscountfee; }
            set { achdiscountfee = value; }
        }
        //PXP-2680
        private decimal? achdiscountfee_dollar = decimal.Zero;
        public decimal? AchDiscountFee_Dollar
        {
            get { return achdiscountfee_dollar; }
            set { achdiscountfee_dollar = value; }
        }

        private decimal? achmonthlyminfee = decimal.Zero;
        public decimal? AchMonthlyMinFee
        {
            get { return achmonthlyminfee; }
            set { achmonthlyminfee = value; }
        }

        private decimal? achstatementfee = decimal.Zero;
        public decimal? AchStatementFee
        {
            get { return achstatementfee; }
            set { achstatementfee = value; }
        }

        private bool? enabled = false;
        public bool? Enabled
        {
            get { return enabled; }
            set { enabled = value; }
        }

        private string pricingtype = string.Empty;
        public string PricingType
        {
            get { return pricingtype; }
            set { pricingtype = value; }
        }

        private string ccto = string.Empty;
        public string CCTo
        {
            get { return ccto; }
            set { ccto = value; }
        }
                        
        private string additionalRecipients = string.Empty;

        public string AdditionalRecipients
        {
            get { return additionalRecipients; }
            set { additionalRecipients = value; }
        }

        private string specialrequest = string.Empty;
        public string SpecialRequest
        {
            get { return specialrequest; }
            set { specialrequest = value; }
        }

        private bool? productionmode;
        public bool? ProductionMode
        {
            get { return productionmode; }
            set { productionmode = value; }
        }


        //private bool? defaultfees;
        //public bool? DefaultFees
        //{
        //    get { return defaultfees; }
        //    set { defaultfees = value; }
        //}

        private decimal? wirelesssetupfee = decimal.Zero;
        public decimal? WirelessSetupFee
        {
            get { return wirelesssetupfee; }
            set { wirelesssetupfee = value; }
        }
        
        private decimal? vruarufee = decimal.Zero;
        public decimal? VRUARUFee
        {
            get { return vruarufee; }
            set { vruarufee = value; }
        }
        private decimal? regulatoryree = decimal.Zero;
        public decimal? RegulatoryFee
        {
            get { return regulatoryree; }
            set { regulatoryree = value; }
        }

        private decimal? errvisaauthfee = decimal.Zero;
        public decimal? ErrVisaAuthFee
        {
            get { return errvisaauthfee; }
            set { errvisaauthfee = value; }
        }


        private decimal? visaInterchangebaserate = decimal.Zero;
        public decimal? VisaInterchangeBaseRate
        {
            get { return visaInterchangebaserate; }
            set { visaInterchangebaserate = value; }
        }

        private decimal? mcInterchangebaserate = decimal.Zero;
        public decimal? MCInterchangeBaseRate
        {
            get { return mcInterchangebaserate; }
            set { mcInterchangebaserate = value; }
        }

        private decimal? discInterchangebaserate = decimal.Zero;
        public decimal? DiscInterchangeBaseRate
        {
            get { return discInterchangebaserate; }
            set { discInterchangebaserate = value; }
        }

        private int agentbankfileid;
        public int AgentBankFileID
        {
            get { return agentbankfileid; }
            set { agentbankfileid = value; }
        }

        private int fileid;
        [ParameterIgnore()]
        public int FileID
        {
            get { return fileid; }
            set { fileid = value; }
        }

        public int EquipmentProviderID
        {
            set;
            get;
        }

        public int EquipmentSetupTypeID
        {
            set;
            get;
        }

        //PXP-5458 Rohit Thakur//PXP-6023 abarua

        private string m_DeployType = string.Empty;
        public string DeployType
        {
            set
            {
                m_DeployType = value;
            }
            get
            {
                return m_DeployType;
            }
        }

        //PXP-6023 abarua
        public int VarStageType
        {
            set;
            get;
        }

        public int GatewayPaysafeSetupType
        {
            set;
            get;
        }

        private string m_VARStageOtherSpecify = string.Empty;
        public string VARStageOtherSpecify
        {
            set
            {
                m_VARStageOtherSpecify = value;
            }
            get
            {
                return m_VARStageOtherSpecify;
            }
        }


        private string m_TerminalModel = string.Empty;
        public string TerminalModel
        {
            set
            {
                m_TerminalModel = value;
            }
            get
            {
                return m_TerminalModel;
            }
        }

        public int TerminalConnectionID
        {
            set;
            get;
        }

        private string m_IsPinDebitRequired = string.Empty;
        public string IsPinDebitRequired
        {
            set
            {
                m_IsPinDebitRequired = value;
            }
            get
            {
                return m_IsPinDebitRequired;
            }
        }

        private string m_IsPinPadNeeded = string.Empty;
        public string IsPinPadNeeded
        {
            set
            {
                m_IsPinPadNeeded = value;
            }
            get
            {
                return m_IsPinPadNeeded;
            }
        }

        private string m_IsWirelessTerminalRequired = string.Empty;
        public string IsWirelessTerminalRequired
        {
            set
            {
                m_IsWirelessTerminalRequired = value;
            }
            get
            {
                return m_IsWirelessTerminalRequired;
            }
        }

        private string m_IsCheckServiceRequired = string.Empty;
        public string IsCheckServiceRequired
        {
            set
            {
                m_IsCheckServiceRequired = value;
            }
            get
            {
                return m_IsCheckServiceRequired;
            }
        }

        private string m_IsThereExistingVendor = string.Empty;
        public string IsThereExistingVendor
        {
            set
            {
                m_IsThereExistingVendor = value;
            }
            get
            {
                return m_IsThereExistingVendor;
            }
        }


        private string m_VendorName = string.Empty;
        public string VendorName
        {
            set
            {
                m_VendorName = value;
            }
            get
            {
                return m_VendorName;
            }
        }


        private string m_VendorEntitlementNumbers = string.Empty;
        public string VendorEntitlementNumbers
        {
            set
            {
                m_VendorEntitlementNumbers = value;
            }
            get
            {
                return m_VendorEntitlementNumbers;
            }
        }

        private string m_IsCheckReaderRequired = string.Empty;
        public string IsCheckReaderRequired
        {
            set
            {
                m_IsCheckReaderRequired = value;
            }
            get
            {
                return m_IsCheckReaderRequired;
            }
        }

        private string m_IsPetroleumTransRequired = string.Empty;
        public string IsPetroleumTransRequired
        {
            set
            {
                m_IsPetroleumTransRequired = value;
            }
            get
            {
                return m_IsPetroleumTransRequired;
            }
        }

        private string m_IsWrightExpressAccepted = string.Empty;
        public string IsWrightExpressAccepted
        {
            set
            {
                m_IsWrightExpressAccepted = value;
            }
            get
            {
                return m_IsWrightExpressAccepted;
            }
        }

        private string m_WEXEntitlementNumber = string.Empty;
        public string WEXEntitlementNumber
        {
            set
            {
                m_WEXEntitlementNumber = value;
            }
            get
            {
                return m_WEXEntitlementNumber;
            }
        }

        private string m_IsVoyagerAccepted = string.Empty;
        public string IsVoyagerAccepted
        {
            set
            {
                m_IsVoyagerAccepted = value;
            }
            get
            {
                return m_IsVoyagerAccepted;
            }
        }

        private string m_VoyagerEntitlementNumber = string.Empty;
        public string VoyagerEntitlementNumber
        {
            set
            {
                m_VoyagerEntitlementNumber = value;
            }
            get
            {
                return m_VoyagerEntitlementNumber;
            }
        }

        private string m_IsEBTTransRequired = string.Empty;
        public string IsEBTTransRequired
        {
            set
            {
                m_IsEBTTransRequired = value;
            }
            get
            {
                return m_IsEBTTransRequired;
            }
        }

        private string m_IsFoodStampNeeded = string.Empty;
        public string IsFoodStampNeeded
        {
            set
            {
                m_IsFoodStampNeeded = value;
            }
            get
            {
                return m_IsFoodStampNeeded;
            }
        }

        private string m_IsCashBenefitNeeded = string.Empty;
        public string IsCashBenefitNeeded
        {
            set
            {
                m_IsCashBenefitNeeded = value;
            }
            get
            {
                return m_IsCashBenefitNeeded;
            }
        }

        private string m_IsPurchaseWithCashbackNeeded = string.Empty;
        public string IsPurchaseWithCashbackNeeded
        {
            set
            {
                m_IsPurchaseWithCashbackNeeded = value;
            }
            get
            {
                return m_IsPurchaseWithCashbackNeeded;
            }
        }

        private string m_FCSEntitlementNumber = string.Empty;
        public string FCSEntitlementNumber
        {
            set
            {
                m_FCSEntitlementNumber = value;
            }
            get
            {
                return m_FCSEntitlementNumber;
            }
        }

        public int GatewayProviderID
        {
            set;
            get;
        }

        private string m_SoftwareVendor = string.Empty;
        public string SoftwareVendor
        {
            set
            {
                m_SoftwareVendor = value;
            }
            get
            {
                return m_SoftwareVendor;
            }
        }

        private string m_CurrentEquipment = string.Empty;
        public string CurrentEquipment
        {
            set
            {
                m_CurrentEquipment = value;
            }
            get
            {
                return m_CurrentEquipment;
            }
        }

        public int EquipmentBillPartyID
        {
            set;
            get;
        }

        private string m_CompletionDeploymentContact = string.Empty;
        public string CompletionDeploymentContact
        {
            set
            {
                m_CompletionDeploymentContact = value;
            }
            get
            {
                return m_CompletionDeploymentContact;
            }
        }

        private string m_IsMerchantClubSetupRequired = string.Empty;
        public string IsMerchantClubSetupRequired
        {
            set
            {
                m_IsMerchantClubSetupRequired = value;
            }
            get
            {
                return m_IsMerchantClubSetupRequired;
            }
        }

        private string m_SimCard = string.Empty;
        public string SimCard
        {
            set
            {
                m_SimCard = value;
            }
            get
            {
                return m_SimCard;
            }
        }

        private string m_SerialNumber = string.Empty;
        public string SerialNumber
        {
            set
            {
                m_SerialNumber = value;
            }
            get
            {
                return m_SerialNumber;
            }
        }

        private AppsSettings m_Settings;
        [ParameterIgnore()]
        public AppsSettings Settings
        { 
            set
            {
                m_Settings = value; 
            } 
            get
            {
                return m_Settings; 
            }
        }

        protected int _AmexServiceTypeID = 0;
        public int AmexServiceTypeID
        {
            get { return this._AmexServiceTypeID; }
            set { this._AmexServiceTypeID = value; }
        }

        private decimal? tieredamextransfee = decimal.Zero;
        public decimal? TieredAmexTransFee
        {
            get { return tieredamextransfee; }
            set { tieredamextransfee = value; }
        }
          
        private decimal? tieredamexqualrate = decimal.Zero;
        public decimal? TieredAmexQualRate
        {
            get { return tieredamexqualrate; }
            set { tieredamexqualrate = value; }
        }

        private decimal? tieredamexmidqualrate = decimal.Zero;
        public decimal? TieredAmexMidQualRate
        {
            get { return tieredamexmidqualrate; }
            set { tieredamexmidqualrate = value; }
        }
        
        private decimal? tieredamexnonqualrate = decimal.Zero;
        public decimal? TieredAmexNonQualRate
        {
            get { return tieredamexnonqualrate; }
            set { tieredamexnonqualrate = value; }
        }

        private decimal? erramextransfee = decimal.Zero;
        public decimal? ErrAmexTransFee
        {
            get { return erramextransfee; }
            set { erramextransfee = value; }
        }

        private decimal? erramexqualrate = decimal.Zero;
        public decimal? ErrAmexQualRate
        {
            get { return erramexqualrate; }
            set { erramexqualrate = value; }
        }

        private decimal? erramexnonqualrate = decimal.Zero;
        public decimal? ErrAmexNonQualRate
        {
            get { return erramexnonqualrate; }
            set { erramexnonqualrate = value; }
        }

        private decimal? interchangeamextransfee = decimal.Zero;
        public decimal? InterchangeAmexTransFee
        {
            get { return interchangeamextransfee; }
            set { interchangeamextransfee = value; }
        }

        private decimal? interchangeamexrate = decimal.Zero;
        public decimal? InterchangeAmexRate
        {
            get { return interchangeamexrate; }
            set { interchangeamexrate = value; }
        }

        private string footer;
        [ParameterIgnore()]
        public string Footer
        {
            get { return footer; }
            set { footer = value; }
        }

        private decimal? cashissuanceamount = decimal.Zero;
        public decimal? CashIssuanceAmount
        {
            get { return cashissuanceamount; }
            set { cashissuanceamount = value; }
        }

        //PXP-4995 Rohit Thakur
        private decimal? errAmexESAFee = decimal.Zero;
        public decimal? ErrAmexESAFee
        {
            get { return errAmexESAFee; }
            set { errAmexESAFee = value; }
        }

        private decimal? errAmexSettlementFee = decimal.Zero;
        public decimal? ErrAmexSettlementFee
        {
            get { return errAmexSettlementFee; }
            set { errAmexSettlementFee = value; }
        }

        private decimal? errSettlementFee = decimal.Zero;
        public decimal? ErrSettlementFee
        {
            get { return errSettlementFee; }
            set { errSettlementFee = value; }
        }

        private decimal? tieredAmexESAFee = decimal.Zero;
        public decimal? TieredAmexESAFee
        {
            get { return tieredAmexESAFee; }
            set { tieredAmexESAFee = value; }
        }

        private decimal? tieredAmexSettlementFee = decimal.Zero;
        public decimal? TieredAmexSettlementFee
        {
            get { return tieredAmexSettlementFee; }
            set { tieredAmexSettlementFee = value; }
        }

        private decimal? tieredSettlementFee = decimal.Zero;
        public decimal? TieredSettlementFee
        {
            get { return tieredSettlementFee; }
            set { tieredSettlementFee = value; }
        }

        private decimal? interchangeAmexESAFee = decimal.Zero;
        public decimal? InterchangeAmexESAFee
        {
            get { return interchangeAmexESAFee; }
            set { interchangeAmexESAFee = value; }
        }

        private decimal? interchangeAmexSettlementFee = decimal.Zero;
        public decimal? InterchangeAmexSettlementFee
        {
            get { return interchangeAmexSettlementFee; }
            set { interchangeAmexSettlementFee = value; }
        }

        private decimal? interchangeSettlementFee = decimal.Zero;
        public decimal? InterchangeSettlementFee
        {
            get { return interchangeSettlementFee; }
            set { interchangeSettlementFee = value; }
        }



        private string customFeeField1 = string.Empty;
        public string CustomFeeField1
        {
            set
            {
                customFeeField1 = value;
            }
            get
            {
                return customFeeField1;
            }
        }
        private decimal? customFee1 = decimal.Zero;
        public decimal? CustomFee1
        {
            get { return customFee1; }
            set { customFee1 = value; }
        }


        private string customFeeField2 = string.Empty;
        public string CustomFeeField2
        {
            set
            {
                customFeeField2 = value;
            }
            get
            {
                return customFeeField2;
            }
        }
        private decimal? customFee2 = decimal.Zero;
        public decimal? CustomFee2
        {
            get { return customFee2; }
            set { customFee2 = value; }
        }

        //Code added by amit for PXP-6025
        protected int _IsPayAtPump = 0;
        public int IsPayAtPump
        {
            get
            {
                return this._IsPayAtPump;
            }
            set
            {
                this._IsPayAtPump = value;
            }
        }
        //START:PXP-9129 Is Offer Trail Period by Ali Khan
        private bool isOfferTrailPeriod;
        public bool IsOfferTrailPeriod
        {
            get { return isOfferTrailPeriod; }
            set { isOfferTrailPeriod = value; }
        }
        //END:PXP-9129 Is Offer Trail Period by Ali Khan

        //START:PXP-11870 Add New Question Period by Ali Khan
        private bool waiveOtherItemFee;
        public bool WaiveOtherItemFee
        {
            get { return waiveOtherItemFee; }
            set { waiveOtherItemFee = value; }
        }
        private bool chargebackExcessiveFeeWaived;
        public bool ChargebackExcessiveFeeWaived
        {
            get { return chargebackExcessiveFeeWaived; }
            set { chargebackExcessiveFeeWaived = value; }
        }
        private bool suppressProcessingStatements;
        public bool SuppressProcessingStatements
        {
            get { return suppressProcessingStatements; }
            set { suppressProcessingStatements = value; }
        }
        private bool visa;
        public bool Visa
        {
            get { return visa; }
            set { visa = value; }
        }
        private bool masterCard;
        public bool MasterCard
        {
            get { return masterCard; }
            set { masterCard = value; }
        }
        private bool discoverNovus;
        public bool DiscoverNovus
        {
            get { return discoverNovus; }
            set { discoverNovus = value; }
        }
        private string discountMethod = string.Empty;
        public string DiscountMethod
        {
            get { return discountMethod; }
            set { discountMethod = value; }
        }
        private string billingMethodUID = string.Empty;
        public string BillingMethodUID
        {
            get { return billingMethodUID; }
            set { billingMethodUID = value; }
        }
        //END:PXP-11870 Add New Question by Ali Khan

        //Start code for PXP-15467
        private string _directMarketingSpace = string.Empty;
        public string DirectMarketingSpace
        {
            get { return _directMarketingSpace; }
            set { _directMarketingSpace = value; }
        }

        private decimal _rollingReservePercentage = decimal.Zero;
        public decimal RollingReservePercentage
        {
            get { return _rollingReservePercentage; }
            set { _rollingReservePercentage = value; }
        }
        //End code for PXP-15467

        private decimal? flatRateDiscountPercent = decimal.Zero;
        public decimal? FlatRateDiscountPercent
        {
            get { return flatRateDiscountPercent; }
            set { flatRateDiscountPercent = value; }
        }

        private decimal? flatRateAuthFee = decimal.Zero;
        public decimal? FlatRateAuthFee
        {
            get { return flatRateAuthFee; }
            set { flatRateAuthFee = value; }
        }

        private decimal? flatRateSettlementFee = decimal.Zero;
        public decimal? FlatRateSettlementFee
        {
            get { return flatRateSettlementFee; }
            set { flatRateSettlementFee = value; }
        }

        // Flat Rate Amex properties
        private decimal? flatRateAmexDiscountPercent = decimal.Zero;
        public decimal? FlatRateAmexDiscountPercent
        {
            get { return flatRateAmexDiscountPercent; }
            set { flatRateAmexDiscountPercent = value; }
        }

        private decimal? flatRateAmexAuthFee = decimal.Zero;
        public decimal? FlatRateAmexAuthFee
        {
            get { return flatRateAmexAuthFee; }
            set { flatRateAmexAuthFee = value; }
        }

        private decimal? flatRateAmexSettlementFee = decimal.Zero;
        public decimal? FlatRateAmexSettlementFee
        {
            get { return flatRateAmexSettlementFee; }
            set { flatRateAmexSettlementFee = value; }
        }

        // Dual Pricing checkbox
        private bool dualPricing = false;
        public bool DualPricing
        {
            get { return dualPricing; }
            set { dualPricing = value; }
        }

        private decimal? flatRateAmexESAFee = decimal.Zero;
        public decimal? FlatRateAmexESAFee
        {
            get { return flatRateAmexESAFee; }
            set { flatRateAmexESAFee = value; }
        }
    }
}
