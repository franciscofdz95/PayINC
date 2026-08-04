using System;
using System.Collections.Generic;
using System.Text;

namespace Tsys.Sierra1081
{
    public enum RecordFormat
    {
        HR = 0,
        PR = 1,
        DR = 2,
        LI = 3,
        TR = 4
    }

    public enum ErrorType
    {
        REQUIRED = 0,
        LENGTH = 1,
        INVALID = 2
    }

    public enum AccountDataSource
    {
        /// <summary>
        /// Unknown
        /// </summary>
        ADS_UK = 0,

        /// <summary>
        /// Manually keyed, Track 2 capable
        /// </summary>
        ADS_T = 1,

        /// <summary>
        /// Manually keyed, Track 1 capable
        /// </summary>
        ADS_X = 2,

        /// <summary>
        /// Manually keyed, terminal has no card reading capability
        /// </summary>
        ADS_AT = 3
    }

    public enum TransactionCode
    {
        /// <summary>
        /// Unknown
        /// </summary>
        TC_UK = 0,

        /// <summary>
        /// Purchase/Card Not Present (Online or Offline)
        /// </summary>
        TC_56 = 1,

        /// <summary>
        /// Bill Payment Transaction
        /// </summary>
        TC_5B = 2,

        /// <summary>
        /// Account Funding Purchase/Card Not Present (Online or Offline)
        /// </summary>
        TC_5H = 3,

        /// <summary>
        /// Cardholder Funds Transfer/Card Not Present (Online or Offline)
        /// </summary>
        TC_5K = 4,

        /// <summary>
        /// Credit/Return (Capture Only)
        /// </summary>
        TC_CR = 5,

        /// <summary>
        /// Private Label: Card Not Present - Private Issue Card
        /// </summary>
        TC_86 = 6,

        /// <summary>
        /// Account Funding Credit/Return (Capture Only)
        /// </summary>
        TC_FR = 7,

        /// <summary>
        /// Cardholder Funds Transfer Credit/Return (Capture Only)
        /// </summary>
        TC_TR = 8,

        /// <summary>
        /// Authorization Reversal
        /// </summary>
        TC_59 = 9,


        /// <summary>
        /// Retail
        /// </summary>
        TC_54 = 10
    }

    public enum CardholderIdentificationCode
    {
        /// <summary>
        /// Unknown
        /// </summary>
        CIC_UK = 0,

        /// <summary>
        /// Address Verification Data, CPS/Card Not Present, or Electronic Commerce
        /// </summary>
        CIC_N = 1
    }

    public enum AuthorizationSourceCode
    {
        /// <summary>
        /// Unknown
        /// </summary>
        ACS_UK = 0,

        /// <summary>
        /// STIP (Stand-In Processing): time-out response
        /// </summary>
        ACS_1 = 1,

        /// <summary>
        /// STIP: amount below issuer limit
        /// </summary>
        ACS_2 = 2,

        /// <summary>
        /// STIP: issuer in Suppress Inquiry mode
        /// </summary>
        ACS_3 = 3,

        /// <summary>
        /// Direct Connect Issuer Generated Response (MasterCard, American Express) or STIP: issuer unavailable
        /// </summary>
        ACS_4 = 4,

        /// <summary>
        /// Issuer Generated Response
        /// </summary>
        ACS_5 = 5,

        /// <summary>
        /// POS system generated authorization code
        /// </summary>
        ACS_6 = 6,

        /// <summary>
        /// Acquirer approval: BASE I unavailable
        /// </summary>
        ACS_7 = 7,

        /// <summary>
        /// Acquirer approval of a referral
        /// </summary>
        ACS_8 = 8,

        /// <summary>
        /// Not Authorized (Includes Credits/Refunds)
        /// </summary>
        ACS_9 = 9,

        /// <summary>
        /// Referral: authorization code manually keyed
        /// </summary>
        ACS_D = 10,

        /// <summary>
        /// Offline voice center or chip-approved transaction, manually keyed approval code (for example, referrals)
        /// </summary>
        ACS_E = 11,

        /// <summary>
        /// CAFIS Interface Offline Post-Auth NOTE Currently in use by Japan Acquirer Services (JAS)
        /// </summary>
        ACS_F = 12,

        /// <summary>
        /// Issuer Approval, Post-Auth
        /// </summary>
        ACS_G = 13
    }

    public enum TransactionStatusCode
    {
        /// <summary>
        /// No Authorization Reversal Transmitted
        /// </summary>        
        TSC_00_AuthorizationReversal = 0,

        /// <summary>
        /// An Authorization Reversal Was Transmitted
        /// </summary>
        TSC_10_AuthorizationReversal = 1
    }
}

