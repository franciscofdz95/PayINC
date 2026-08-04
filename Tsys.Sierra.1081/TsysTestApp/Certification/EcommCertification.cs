using PaymentXP.BusinessObjects.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;
using Tsys.Sierra1080.Gateway;
using Tsys.Sierra1080.Groups.GroupIII;
using Tsys.Sierra1080.Merchant;
using Tsys.Sierra1080.Requests;
using Tsys.Sierra1080.Transaction;
using Tsys.Sierra1081.Client;

namespace TsysTestApp.Certification
{
    internal class EcommCertification : TsysCertification
    {
        public EcommCertification(string settlementHostName, int settlementPort, string authServerUrl)
            : base()
        {
            this._SettlementServerHostName = settlementHostName;
            this._SettlementServerPort = settlementPort;
            this._AuthServerUrl = authServerUrl;
        }

        public EcommCertification(string settlementHostName, int settlementPort, string authServerUrl, ILogging log)
            : base(log)
        {
            this._SettlementServerHostName = settlementHostName;
            this._SettlementServerPort = settlementPort;
            this._AuthServerUrl = authServerUrl;
        }

        public override void ExecuteCertification()
        {
            this.ExecuteAuthorizations();
        }

        public override void Dispose()
        {
            try
            {
                if (this._SettlementClient != null)
                {
                    this._SettlementClient.Dispose();
                }
            }
            catch
            {
                //no need to handle exceptions
            }
        }

        private void ExecuteAuthorizations()
        {
            this.InitConnections();

            //Purchase transactions
            this.ExecStep1Auths();

            //recurring transactions
            this.ExecStep2Auths();

            //installment transactions
            this.ExecStep3Auths();

            //reversal transactions
            this.ExecStep4Auths();
        }

        private void ExecStep1Auths()
        {
            TASMerchant merchant = this.GetEcommMerchant();

            //execute script 1 for ecomm
            TASTransaction trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Visa, 0.52m, VISA_CARD_CVV, 1001, true);
            Request1080 authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 2 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 0.53m, MC_CARD_CVV, 1002, true);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 3 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Amex, 1.50m, AMEX_CARD_CVV, 1003, true);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 4 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Visa, 11.12m, VISA_CARD_CVV, 1004, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 5 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 11.10m, MC_CARD_CVV, 1005, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 6 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Discover, 10.01m, "", 1006, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Discover, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);

            //override cvv fields
            authReq.SetGroup3Field(new G3v007("")
            {
                CVVPresent = CVVPresent.Illegible
            });

            this.ExecAuthRequest(authReq);

            //execute script 7 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Amex, 7.05m, AMEX_CARD_CVV, 1007, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 8 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Diners, 6.00m, DINERS_CARD_CVV, 1008, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Diners, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 9 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Discover, 10.00m, DI_CARD_CVV, 1009, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Discover, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 10 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Visa, 6.50m, "123", 1010, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 11 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.JCB, 9.67m, JCB_CARD_CVV, 1011, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.JCB, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 12 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 8.88m, MC_CARD_CVV, 1012, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 13 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Visa, 0.83m, VISA_CARD_CVV, 1013, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);

            //override G3v014
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.SecureEcomm));

            this.ExecAuthRequest(authReq);

            //execute script 14 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 9.00m, MC_CARD_CVV, 1014, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);

            //override G3v019
            authReq.SetGroup3Field(new G3v019(UCAFIndicator.DataPopulated, "AAAAAAAA".PadLeft(32, 'A')));

            this.ExecAuthRequest(authReq);

            //execute script 15 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Visa, 0.82m, VISA_CARD_CVV, 1015, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);

            //override G3v014
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.NonAuthenticated3DSecure));

            this.ExecAuthRequest(authReq);

            //execute script 16 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 10.00m, MC_CARD_CVV, 1016, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);

            //override G3v019
            authReq.SetGroup3Field(new G3v019(UCAFIndicator.Supported, ""));

            this.ExecAuthRequest(authReq);
        }

        private void ExecStep2Auths()
        {
            TASMerchant merchant = this.GetEcommMerchant();

            //execute script 17 for ecomm
            TASTransaction trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Visa, 2.00m, "", 1017, false);
            Request1080 authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 18 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 3.00m, "", 1018, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 19 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Discover, 4.00m, "", 1019, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Discover, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 20 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Amex, 5.00m, "", 1020, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 21 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Visa, 11.10m, "", 1021, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 22 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Amex, 15.00m, "", 1022, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

        }

        private void ExecStep3Auths()
        {
            TASMerchant merchant = this.GetEcommMerchant();

            //execute script 23 for ecomm
            TASTransaction trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Visa, 6.00m, "", 1023, false);
            Request1080 authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 24 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 7.00m, "", 1024, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 25 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Discover, 8.00m, "", 1025, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Discover, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 26 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Amex, 9.00m, "", 1026, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 27 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 11.10m, "", 1027, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 28 for ecomm
            trans = this.GetTransaction(TransactionCode.CardNotPresent, CertificationCardType.Amex, 15.00m, "", 1028, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);
        }

        private void ExecStep4Auths()
        {
            TASMerchant merchant = this.GetEcommMerchant();

            //execute script 29 for ecomm
            TASTransaction trans = this.GetTransaction(TransactionCode.OnlineAuthReversal, CertificationCardType.Visa, 11.12m, "", 1029, false);
            Request1080 authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 30 for ecomm
            trans = this.GetTransaction(TransactionCode.OnlineAuthReversal, CertificationCardType.Diners, 6.00m, "", 1030, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Diners, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 31 for ecomm
            trans = this.GetTransaction(TransactionCode.OnlineAuthReversal, CertificationCardType.MasterCard, 8.88m, "", 1031, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);
        }

        private void ExecAuthRequest(Request1080 authReq)
        {
            string request = authReq.ToRequestString();
            this.LogEvent("REQUEST: " + request);
            string response = this._TsysAuthGateway.SendRequest(request);
            this.LogEvent("RESPONSE: " + response);
        }

        private void ExecuteSettlements()
        {
            //initialize 1081 client connection
        }

        private void InitConnections()
        {
            this._SettlementClient = new Tsys1081Client(this._SettlementServerHostName, this._SettlementServerPort, true, this._Logger);
            this._TsysAuthGateway = new GatewayProxy(this._AuthServerUrl);
        }

        

        private TASMerchant GetEcommMerchant()
        {
            TASMerchant merchant = new TASMerchant()
            {
                AcquirerBin = "999995",
                StoreNumber = "5999",
                TerminalNumber = "1515",
                MerchantNumber = "888000001521",
                MerchantType = MerchantType.Ecommerce,
                MCC = "5999",
                MerchantStateCode = "CA",
                PostalCode = "92506",
                MerchantCity = "222-2222222",
                MerchantName = "PAYSAFE"
            };

            return merchant;
        }

        private TASTransaction GetTransaction(TransactionCode transCode, CertificationCardType cardType, decimal amount, string cvv, long transId, bool isCommercialCard)
        {
            //MotoEcommIndicator motoIndicator, AccountDataSourceCode dataSrc
            TASTransaction trans = new TASTransaction()
            {
                Amount = amount,
                CurrencyCode = "840",
                TransCode = transCode,
                CVV = cvv,
                TransID = transId,
                IsCommercialCard = isCommercialCard
            };

            //set card number
            switch(cardType)
            {
                case CertificationCardType.Visa:
                    trans.CardNumber = VISA_CARD_NUMBER;
                    trans.CardExpMMYY = VISA_CARD_EXP_MMYY;
                    break;

                case CertificationCardType.MasterCard:
                    trans.CardNumber = MC_CARD_NUMBER;
                    trans.CardExpMMYY = MC_CARD_EXP_MMYY;
                    break;

                case CertificationCardType.Amex:
                    trans.CardNumber = AMEX_CARD_NUMBER;
                    trans.CardExpMMYY = AMEX_CARD_EXP_MMYY;
                    break;

                case CertificationCardType.Discover:
                    trans.CardNumber = DI_CARD_NUMBER;
                    trans.CardExpMMYY = DI_CARD_EXP_MMYY;
                    break;

                case CertificationCardType.JCB:
                    trans.CardNumber = JCB_CARD_NUMBER;
                    trans.CardExpMMYY = JCB_CARD_EXP_MMYY;
                    break;

                case CertificationCardType.Diners:
                    trans.CardNumber = DINERS_CARD_NUMBER;
                    trans.CardExpMMYY = DINERS_CARD_EXP_MMYY;
                    break;
            }

            return trans;
        }

        private Request1080 GetRequest(TASMerchant merchant, TASTransaction trans, CertificationCardType cardType, MotoEcommIndicator motoIndicator, AccountDataSourceCode dataSrc)
        {
            Request1080 req;

            switch(cardType)
            {
                case CertificationCardType.Visa:
                    req = new VisaRequest1080(merchant, trans);
                    break;

                case CertificationCardType.MasterCard:
                    req = new MCRequest1080(merchant, trans);
                    break;

                case CertificationCardType.Amex:
                    req = new AMEXRequest1080(merchant, trans);
                    break;

                default:
                    req = new DiscoverRequest1080(merchant, trans);
                    break;
            }

            //MotoEcommIndicator - for G3v014
            if(trans.TransCode != TransactionCode.OnlineAuthReversal)
                req.SetGroup3Field(new G3v014(motoIndicator));

            //set POS data code for G3v027
            req.SetGroup3Field(new G3v027()
                {
                    CardDataInputCapability = CardDataInputCapability.MagStripeKeyEntry,
                    CardAuthenticationCapability = CardAuthenticationCapability.NoElectronicAuthentication,
                    CardCaptureCapability = CardCaptureCapability.NoCapture,
                    TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended,
                    CardHolderPresentData = CardHolderPresentData.NotPresentECommerce,
                    CardPresentData = CardPresentData.Present,
                    CardDataInputMode = CardDataInputMode.KeyEntered,
                    CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotAuthenticated,
                    CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotAuthenticated,
                    CardDataOutputCapability = CardDataOutputCapability.None,
                    TerminalDataOutputCapability = TerminalDataOutputCapability.None,
                    PinCaptureCapability = PINCaptureCapability.NoPIN
                });

            //AccountDataSourceCode = entry mode
            req.AuthorizationGroup.AccountDataSourceCode = dataSrc;

            return req;
        }
    }
}
