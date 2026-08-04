using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;
using TsysTestApp.Gateway;
using Tsys.Sierra1080.Groups.GroupIII;
using Tsys.Sierra1080.Merchant;
using Tsys.Sierra1080.Requests;
using Tsys.Sierra1080.Response;
using Tsys.Sierra1080.Transaction;
using Tsys.Sierra1081.Batch;
using Tsys.Sierra1081.Client;
using Tsys.Sierra1081.Logging;
using Tsys.Sierra1081.Records;
using Tsys.Sierra1081.Records.ODG;
using TsysTestApp.MockRepos;

namespace TsysTestApp.Certification
{
    internal class MOTOCertification: TsysCertification
    {
         public MOTOCertification(string settlementHostName, int settlementPort, string authServerUrl)
            : base()
        {
            this._SettlementServerHostName = settlementHostName;
            this._SettlementServerPort = settlementPort;
            this._AuthServerUrl = authServerUrl;
            this._TSysResponses = new List<TASResponse>();
        }

         public MOTOCertification(string settlementHostName, int settlementPort, string authServerUrl, ILogging log)
            : base(log)
        {
            this._SettlementServerHostName = settlementHostName;
            this._SettlementServerPort = settlementPort;
            this._AuthServerUrl = authServerUrl;
            this._TSysResponses = new List<TASResponse>();
        }

        public override void ExecuteCertification()
        {
            this.ExecuteAuthorizations();
            this.ExecuteSettlements();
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

        private void ExecuteSettlements()
        {

            //Credit/Return Transactions
            ExecStep5Settle();

            //Offline/Force Entry Transactions
            ExecStep6Settle();

            //Modify _TASResponses for Certification
            PrepareforSettle();



            try
            {

                MockBatchRepository mockBatchRepo = new MockBatchRepository(this._Logger);

                MockSettlementRepositoy mockSettlements = new MockSettlementRepositoy(GetSettlementMOTOMerchant(), this._Logger);

                foreach (ITASResponse resp in this._TSysResponses)
                {
                    mockSettlements.AddAuthResponse(resp);
                }

                //let's get this motherfather started!
                TASBatchService _TASBatchService = new TASBatchService(mockBatchRepo, mockSettlements, this._Logger);

                _TASBatchService.RunSettlement();


                //string HeaderString;
                //string ParameterString;
                //string TrailerString;
                //string DetailString = String.Empty;
                //List<DetailRecord> DetailRecords = new List<DetailRecord>();
                //byte[] rsp = new byte[10];
                //this._SettlementClient.Connect();
                ////Create a header record, I should recieve an ACK back
                //HeaderString = GetHeaderRecord();
                //TASCertLog.TsysSettlementLog.InfoFormat("Header String: {0}", HeaderString);
                //rsp = this._SettlementClient.SendRequest(HeaderString);
                //TASCertLog.TsysSettlementLog.InfoFormat("Header Response: {0}", System.Text.Encoding.Default.GetString(rsp));

                ////sendRecord(HeaderString, RecordConstants.RECORD_TYPE_HEADER);

                ////Create Parameter record and send it. , I should receive a BEL Back
                //ParameterString = GetParameterRecord(Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP);
                //TASCertLog.TsysSettlementLog.InfoFormat("Parameter String: {0}", ParameterString);
                //rsp = this._SettlementClient.SendRequest(ParameterString);
                //TASCertLog.TsysSettlementLog.InfoFormat("Parameter Response: {0}", System.Text.Encoding.Default.GetString(rsp));

                ////sendRecord(ParameterString, RecordConstants.RECORD_TYPE_PARAMETER);

                ////loop through the transactions. I should receive alternating ACK and BEL.
                //foreach (TASResponse Trans in this._TSysResponses)
                //{
                //    Tsys.Sierra1081.Records.TransactionCode SettleTransCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;
                //    if (Trans.TransCode == Tsys.Sierra1080.Fields.TransactionCode.Credit)
                //    {
                //        SettleTransCode = Tsys.Sierra1081.Records.TransactionCode.CreditReturn;
                //    }

                //    DetailRecord detailrecord = CreateDetailRecord(SettleTransCode, Trans, Certification.CertificationCardType.Visa);
                //    DetailString = detailrecord.BuildRecord(false);
                //    TASCertLog.TsysSettlementLog.InfoFormat("Detail Request: TransID: {0}, Request: {1}", Trans.TransactionSequenceNumber, DetailString);
                //    rsp = this._SettlementClient.SendRequest(DetailString);
                //    var str = System.Text.Encoding.Default.GetString(rsp);
                //    TASCertLog.TsysSettlementLog.InfoFormat("Detail Response: TransID: {0}, Response: {1}", Trans.TransactionSequenceNumber, System.Text.Encoding.Default.GetString(rsp));
                //    DetailString = string.Empty;
                //    DetailRecords.Add(detailrecord);
                //}

                ////Send trailer record., Receive a DC2 and Batch response.
                //TrailerString = GetTrailerRecord(DetailRecords, false, _BatchID, 1);
                //TASCertLog.TsysSettlementLog.InfoFormat("Trailer String: {0}", TrailerString);
                //rsp = this._SettlementClient.SendRequest(TrailerString);
                //TASCertLog.TsysSettlementLog.InfoFormat("Response: {0}", System.Text.Encoding.Default.GetString(rsp));

                ////Check if we recieved a Response.
                //if (ParseTrailerResponse(rsp))
                //{
                //    this.LogEvent("Batch ACCEPTED");
                //}

                //else
                //{
                //    this.LogEvent("Batch REJECTED");
                //}

                ////Send ACK to close teh transmission. I should recive EOT.
                //this.sendACK();
            }

            catch (Exception ex)
            {

            }
        }


        private Tsys.Sierra1081.Merchants.TASMerchant GetSettlementMOTOMerchant()
        {
            Tsys.Sierra1081.Merchants.TASMerchant merchant = new Tsys.Sierra1081.Merchants.TASMerchant()
            {
                AcquirerBin = "999995",
                AgentBank = "000000",
                AgentChain = "111111",
                MerchantNumber = "888000001521",
                StoreNumber = "5999",
                TerminalNumber = "1515",
                CountryCode = "840",
                BusinessState = "CA",
                BusinessCity = "2222222222",
                MerchantName = "PAYSAFE",
                SicCode = "5999",
                Classification = Tsys.Sierra1081.Merchants.MerchantClassification.MOTO,
                MerchantLocationNumber = "00001",
                TID = "71133433",
                BusinessPostalCode = "92606"
            };

            return merchant;
        }

        private static DetailRecord CreateDetailRecord(Tsys.Sierra1081.Records.TransactionCode trtype, TASResponse TransResponse, CertificationCardType CardType)
        {

            DetailRecord detailrecordbase = new DetailRecord(Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP, false);

            detailrecordbase.DR_09RequestedACI = Convert.ToString((char)TransResponse.RequestedACI.GetHashCode());
            detailrecordbase.DR_06CardholderIdentificationCode = Convert.ToString((char)TransResponse.CardHolderIDCode.GetHashCode());
            detailrecordbase.DR_07AccountDataSourceCode = Convert.ToString((char)TransResponse.AccountDataSource.GetHashCode());
            detailrecordbase.DR_08CardholderAccountNumber = TransResponse.CardNumber;
            detailrecordbase.DR_10ReturnedACI = Convert.ToString((char)TransResponse.ReturnedACI.GetHashCode());
            detailrecordbase.DR_11AuthorizationSourceCode = Convert.ToString((char)TransResponse.AuthorizationSourceCode.GetHashCode());

            if (trtype == Tsys.Sierra1081.Records.TransactionCode.CreditReturn)
                detailrecordbase.DR_11AuthorizationSourceCode = "9";

            detailrecordbase.DR_12TransactionSequenceNumber = TransResponse.TransactionSequenceNumber;
            detailrecordbase.DR_13ResponseCode = TransResponse.ResponseCode;
            detailrecordbase.DR_14ApprovalCode = TransResponse.ApprovalCode;
            DateTime dt;
            DateTime.TryParseExact(TransResponse.TransactionDateTime, "MMddyyHHmmss", System.Globalization.CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
            detailrecordbase.DR_15LocalTransactionDate = dt;
            detailrecordbase.DR_16LocalTransactionTime = dt;
            detailrecordbase.DR_17AVSResultCode = Convert.ToString((char)TransResponse.AVSResultCode.GetHashCode());
            detailrecordbase.DR_18TransactionIdentifier = TransResponse.TransactionIdentifier;
            detailrecordbase.DR_19ValidationCode = TransResponse.ValidationCode;
            detailrecordbase.DR_20VoidIndicator = " ";
            detailrecordbase.DR_21TransactionStatusCode = "00";
            detailrecordbase.DR_22ReimbursementAttribute = "0";

            //Check how to form the Settlement Amount.
            detailrecordbase.DR_23SettlementAmount = TransResponse.AuthorizedAmount;
            detailrecordbase.DR_24AuthorizedAmount = TransResponse.AuthorizedAmount;


            DetailRecord detailrecord = SetOptionalDataGroups(detailrecordbase, TransResponse, CardType, false, false);
            return detailrecord;

        }


        private static DetailRecord SetOptionalDataGroups(DetailRecord detailrecord, TASResponse TransResponse, CertificationCardType CardType, bool IsL2L3, bool IsRecurring)
        {
            //We will assign this only if required.
            ODG41 odg41 = new ODG41();

            //ODG3
            detailrecord.SetOptionalDataGroup(new ODG3(TransResponse.AuthorizedAmount, PurchaseIdentifierFormat.DirectMarketing, TransResponse.TransactionIdentifier));

            if (IsRecurring)
            {
                //ODG12
                EciIndicatorFormat odg12eci = IsRecurring == true ? EciIndicatorFormat.RecurringMOTO : EciIndicatorFormat.OneTimeMOTO;
                detailrecord.SetOptionalDataGroup(new ODG12(0, 0, Convert.ToString((char)odg12eci.GetHashCode())));
            }

            //ODG23 - Automatically generated by the Detail record class

            //Group Map Extension (Group 25 - 48)
            switch (CardType)
            {

                case CertificationCardType.Visa:

                    if (IsL2L3)
                    {
                        detailrecord.SetOptionalDataGroup(new ODG22("0", 0m, TransResponse.TransactionIdentifier));
                    }
                    //ODG38 - Visa Miscellaneous Fields
                    //If the transaction being settled was authorized online, this field must contain the value returned in the authorization response.
                    //Group III Versions 034 in the Auth Reponse is added to this ODG
                    //If the transaction is a credit or was otherwise processed offline, this field should be defaulted to two spaces.
                    detailrecord.SetOptionalDataGroup(new ODG38("001", TransResponse.ResponseCode));

                    odg41.SetOptionalDataGroup41(new ODG41Tags("SQI", " ", 1, typeof(string), false), 0);
                    detailrecord.SetOptionalDataGroup(odg41);
                    break;

                //build ODG41 for Mastercard L2/L3 transactions                       
                case CertificationCardType.MasterCard:
                    if (IsL2L3)
                    {
                        odg41.SetOptionalDataGroup41(new ODG41Tags("OAI", "0", 1, typeof(string), false), 0);
                        odg41.SetOptionalDataGroup41(new ODG41Tags("OA", "0", 12, typeof(decimal), true), 1);
                        odg41.SetOptionalDataGroup41(new ODG41Tags("PON", " ", 25, typeof(string), false), 2);

                        detailrecord.SetOptionalDataGroup(odg41);
                    }
                    break;
            }

            //ODG32 - Build POS DATA for Settlement transactions
            //The values sent for G3V027 of the Auth transaction should match the values of ODG32 of the settlement transaction
            if (TransResponse.TransCode != Tsys.Sierra1080.Fields.TransactionCode.OnlineAuthReversal)
            {
                detailrecord.SetOptionalDataGroup(new ODG32()
                {
                    CardDataInputCapability = Tsys.Sierra1081.Records.ODG.CardDataInputCapability.MagStripeKeyEntry,
                    CardAuthenticationCapability = Tsys.Sierra1081.Records.ODG.CardAuthenticationCapability.NoElectronicAuthentication,
                    CardCaptureCapability = Tsys.Sierra1081.Records.ODG.CardCaptureCapability.NoCapture,
                    TerminalOperatingEnv = Tsys.Sierra1081.Records.ODG.TerminalOperatingEnv.OnCardAccPremisesAttended,
                    CardHolderPresentData = TransResponse.TransCode.Equals(Tsys.Sierra1080.Fields.TransactionCode.Purchase) ? Tsys.Sierra1081.Records.ODG.CardHolderPresentData.Present : Tsys.Sierra1081.Records.ODG.CardHolderPresentData.NotPresent,
                    CardPresentData = TransResponse.TransCode.Equals(Tsys.Sierra1080.Fields.TransactionCode.Purchase) ? Tsys.Sierra1081.Records.ODG.CardPresentData.Present : Tsys.Sierra1081.Records.ODG.CardPresentData.NotPresent,
                    CardDataInputMode = TransResponse.TransCode.Equals(Tsys.Sierra1080.Fields.TransactionCode.Purchase) ? Tsys.Sierra1081.Records.ODG.CardDataInputMode.KeyEntered : Tsys.Sierra1081.Records.ODG.CardDataInputMode.MagStripe,
                    CardHolderAuthenticationMethod = Tsys.Sierra1081.Records.ODG.CardHolderAuthenticationMethod.NotAuthenticated,
                    CardHolderAuthenticationEntity = Tsys.Sierra1081.Records.ODG.CardHolderAuthenticationEntity.NotAuthenticated,
                    CardDataOutputCapability = Tsys.Sierra1081.Records.ODG.CardDataOutputCapability.None,
                    TerminalDataOutputCapability = Tsys.Sierra1081.Records.ODG.TerminalDataOutputCapability.None,
                    PinCaptureCapability = Tsys.Sierra1081.Records.ODG.PINCaptureCapability.NoPIN
                });

            }

            return detailrecord;
        }


        private void ExecStep1Auths()
        {
            TASMerchant merchant = this.GetMOTOMerchant();

            //execute script 1 for moto
            TASTransaction trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Visa, 0.52m, VISA_CARD_CVV, 2001, true,false,false);
            Request1080 authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 2 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 0.53m, MC_CARD_CVV, 2002, true,false,false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 3 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Amex, 1.50m, AMEX_CARD_CVV, 2003, true,false,false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 4 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Visa, 11.12m, VISA_CARD_CVV, 2004, true,false,false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 5 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 11.10m, MC_CARD_CVV, 2005, true,false,false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 6 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Discover, 10.01m, "", 2006, false,false,false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Discover, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);

            //override cvv fields
            authReq.SetGroup3Field(new G3v007("")
            {
                CVVPresent = CVVPresent.Illegible
            });

            this.ExecAuthRequest(authReq);

            //execute script 7 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Amex, 7.05m, AMEX_CARD_CVV, 2007, false,false,false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 8 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Diners, 6.00m, DINERS_CARD_CVV, 2008, false,false,false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Diners, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 9 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Discover, 10.00m, DI_CARD_CVV, 2009, false,false,false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Discover, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 10 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Visa, 6.50m, "123", 2010, false,false,false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 11 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.JCB, 9.67m, JCB_CARD_CVV, 2011, false, false, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.JCB, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 12 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 8.88m, MC_CARD_CVV, 2012, false, false, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.OneTimeMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);
        }

        private void ExecStep2Auths()
        {
            TASMerchant merchant = this.GetMOTOMerchant();

            //execute script 13 for moto
            TASTransaction trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Visa, 2.00m, "", 2013, false, true, false);
            Request1080 authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.RecurringMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 14 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 3.00m, "", 2014, false, true, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.RecurringMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 15 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Discover, 4.00m, "", 2015, false, true, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Discover, MotoEcommIndicator.RecurringMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 16 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Amex, 5.00m, "", 2016, false, true, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.RecurringMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 17 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Visa, 11.10m, "", 2017, false, true, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.RecurringMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            //execute script 18 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Amex, 15.00m, "", 2018, false, true, false);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.RecurringMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

        }

        private void ExecStep3Auths()
        {
            TASMerchant merchant = this.GetMOTOMerchant();

            //execute script 19 for ecomm
            TASTransaction trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Visa, 6.00m, "", 2019, false,false,true);
            Request1080 authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.InstallmentMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 20 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 7.00m, "", 2020, false, false, true);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.InstallmentMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 21 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Discover, 8.00m, "", 2021, false, false, true);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Discover, MotoEcommIndicator.InstallmentMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 22 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Amex, 9.00m, "", 2022, false, false, true);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.InstallmentMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 23 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.MasterCard, 11.10m, "", 2023, false, false, true);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.InstallmentMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);

            //execute script 24 for ecomm
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent, CertificationCardType.Amex, 15.00m, "", 2024, false, false, true);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Amex, MotoEcommIndicator.InstallmentMoto, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            authReq.SetGroup3Field(new G3v014(MotoEcommIndicator.InstallmentMoto));
            this.ExecAuthRequest(authReq);
        }



        private void ExecStep4Auths()
        {
            TASMerchant merchant = this.GetMOTOMerchant();

            //execute script 25 for moto
            TASTransaction trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.OnlineAuthReversal, CertificationCardType.Visa, 11.12m, "", 2025, false, _TSysResponses.First(i => i.TransactionSequenceNumber.Equals("2004")), 6.12m);
            Request1080 authReq = this.GetRequest(merchant, trans, CertificationCardType.Visa, MotoEcommIndicator.NonAuthenticatedSecureChannel, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            ////execute script 26 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.OnlineAuthReversal, CertificationCardType.Diners, 6.00m, "", 2026, false, _TSysResponses.First(i => i.TransactionSequenceNumber.Equals("2008")), 6.00m);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.Diners, MotoEcommIndicator.NonAuthenticatedSecureChannel, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);

            ////execute script 27 for moto
            trans = this.GetTransaction(Tsys.Sierra1080.Fields.TransactionCode.OnlineAuthReversal, CertificationCardType.MasterCard, 8.88m, "", 2027, false, _TSysResponses.First(i => i.TransactionSequenceNumber.Equals("2012")), 8.88m);
            authReq = this.GetRequest(merchant, trans, CertificationCardType.MasterCard, MotoEcommIndicator.NonAuthenticatedSecureChannel, Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyTrack2Capable);
            this.ExecAuthRequest(authReq);
        }

        private void ExecStep5Settle()
        {
            //execute script 28 for moto
            TASResponse transrsp = GetResponse(Tsys.Sierra1080.Fields.TransactionCode.Credit, CertificationCardType.Visa, AuthSourceCode.NonAuthorizedTransaction, 8.00m, "", 2028, false);
            this._TSysResponses.Add(transrsp);

            //execute script 29 for moto
            transrsp = GetResponse(Tsys.Sierra1080.Fields.TransactionCode.Credit, CertificationCardType.MasterCard, AuthSourceCode.NonAuthorizedTransaction, 9.00m, "", 2029, false);
            this._TSysResponses.Add(transrsp);

        }

        private void ExecStep6Settle()
        {
            //execute script 30 for ecomm
            TASResponse transrsp = GetResponse(Tsys.Sierra1080.Fields.TransactionCode.Credit, CertificationCardType.MasterCard, AuthSourceCode.OffLineApproval_ManuallyKeyed, 2.22m, "", 2030, false);
            this._TSysResponses.Add(transrsp);

            //execute script 31 for ecomm
            transrsp = GetResponse(Tsys.Sierra1080.Fields.TransactionCode.Credit, CertificationCardType.Discover, AuthSourceCode.OffLineApproval_ManuallyKeyed, 10.1m, "", 2031, false);
            this._TSysResponses.Add(transrsp);

        }

        private void PrepareforSettle()
        {
            //Remove the transactions where we got Call or CVVMisMatch on Auth.
            _TSysResponses.Remove(_TSysResponses.First(i => i.TransactionSequenceNumber.Equals("2006")));
            _TSysResponses.Remove(_TSysResponses.First(i => i.TransactionSequenceNumber.Equals("2010")));


            //We need not settle the Step 4 Auths. Remove them from the response object.
            _TSysResponses.Remove(_TSysResponses.First(i => i.TransactionSequenceNumber.Equals("2025")));
            _TSysResponses.Remove(_TSysResponses.First(i => i.TransactionSequenceNumber.Equals("2026")));
            _TSysResponses.Remove(_TSysResponses.First(i => i.TransactionSequenceNumber.Equals("2027")));

            //Assign Multiple Clearing Sequence Counts for Installment Transactions.
            TASResponse TsysResponse;
            TsysResponse = _TSysResponses.FirstOrDefault(i => i.TransactionSequenceNumber.Equals("2019"));
            TsysResponse.MultipleClearingSequenceCount = 5;
            TsysResponse.MultipleClearingSequenceNumber = 2;

            TsysResponse = _TSysResponses.FirstOrDefault(i => i.TransactionSequenceNumber.Equals("2020"));
            TsysResponse.MultipleClearingSequenceCount = 22;
            TsysResponse.MultipleClearingSequenceNumber = 9;

            TsysResponse = _TSysResponses.FirstOrDefault(i => i.TransactionSequenceNumber.Equals("2021"));
            TsysResponse.MultipleClearingSequenceCount = 55;
            TsysResponse.MultipleClearingSequenceNumber = 5;

            TsysResponse = _TSysResponses.FirstOrDefault(i => i.TransactionSequenceNumber.Equals("2022"));
            TsysResponse.MultipleClearingSequenceCount = 12;
            TsysResponse.MultipleClearingSequenceNumber = 8;

            TsysResponse = _TSysResponses.FirstOrDefault(i => i.TransactionSequenceNumber.Equals("2023"));
            TsysResponse.MultipleClearingSequenceCount = 22;
            TsysResponse.MultipleClearingSequenceNumber = 15;

            TsysResponse = _TSysResponses.FirstOrDefault(i => i.TransactionSequenceNumber.Equals("2024"));
            TsysResponse.MultipleClearingSequenceCount = 12;
            TsysResponse.MultipleClearingSequenceNumber = 11;

        }

        private TASResponse GetResponse(Tsys.Sierra1080.Fields.TransactionCode transCode, CertificationCardType cardType, AuthSourceCode authsourcecode, decimal amount, string cvv, long transId, bool isCommercialCard)
        {
            TASResponse tsysResponse = new TASResponse();

            tsysResponse.RequestedACI = RequestedACI.CPS_Capable;
            tsysResponse.ReturnedACI = ReturnedACI.NotQualified_VASDownGrade;
            tsysResponse.AuthorizationSourceCode = authsourcecode;
            tsysResponse.TransactionSequenceNumber = transId.ToString();
            tsysResponse.ResponseCode = " ";
            tsysResponse.ApprovalCode = " ";
            tsysResponse.TransactionDateTime = DateTime.Now.ToString("MMddyyHHmmss");
            tsysResponse.AVSResultCode = AVSResultCode.Approved;
            tsysResponse.TransactionIdentifier = "000000000000000";
            tsysResponse.ValidationCode = " ";
            tsysResponse.TransCode = transCode;
            tsysResponse.AuthorizedAmount = amount;
            tsysResponse.AccountDataSource = Tsys.Sierra1080.Fields.AccountDataSourceCode.ManualKeyNoReadCapability;
            tsysResponse.CardType = ConvertCardType(cardType);
            tsysResponse.CardHolderIDCode = Tsys.Sierra1080.Fields.CardholderIDCode.CardNotPresent;


            //set card number
            switch (cardType)
            {
                case CertificationCardType.Visa:
                    tsysResponse.CardNumber = VISA_CARD_NUMBER;
                    break;

                case CertificationCardType.MasterCard:
                    tsysResponse.CardNumber = MC_CARD_NUMBER;
                    break;

                case CertificationCardType.Amex:
                    tsysResponse.CardNumber = AMEX_CARD_NUMBER;
                    break;

                case CertificationCardType.Discover:
                    tsysResponse.CardNumber = DI_CARD_NUMBER;
                    break;

                case CertificationCardType.JCB:
                    tsysResponse.CardNumber = JCB_CARD_NUMBER;
                    break;

                case CertificationCardType.Diners:
                    tsysResponse.CardNumber = DINERS_CARD_NUMBER;
                    break;
            }

            return tsysResponse;

        }
           


        private TASMerchant GetMOTOMerchant()
        {
            TASMerchant merchant = new TASMerchant()
            {
                AcquirerBin = "999995",
                StoreNumber = "5999",
                TerminalNumber = "1515",
                MerchantNumber = "888000001521",
                MerchantType = MerchantType.MOTO,
                MCC = "5999",
                MerchantStateCode = "CA",
                PostalCode = "92506",
                MerchantCity = "222-2222222",
                MerchantName = "PAYSAFE"
            };

            return merchant;
        }

        private TASTransaction GetTransaction(Tsys.Sierra1080.Fields.TransactionCode transCode, CertificationCardType cardType, decimal amount, string cvv, long transId, bool isCommercialCard, bool isRecurring,bool isInstallment)
        {
            //MotoEcommIndicator motoIndicator, AccountDataSourceCode dataSrc
            TASTransaction trans = new TASTransaction()
            {
                Amount = amount,
                CurrencyCode = "840",
                TransCode = transCode,
                CVV = cvv,
                TransID = transId,
                IsCommercialCard = isCommercialCard,
                 BillingAddress = "8320",
                BillingPostalCode = "85284",
                IsRecurring = isRecurring,
                IsInstallment = isInstallment
            };


            //set card number
            switch (cardType)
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

        private TASTransaction GetTransaction(Tsys.Sierra1080.Fields.TransactionCode transCode, CertificationCardType cardType, decimal amount, string cvv, long transId, bool isCommercialCard, TASResponse originaltasresponse, decimal returnamount)
        {
            //MotoEcommIndicator motoIndicator, AccountDataSourceCode dataSrc
            TASTransaction trans = new TASTransaction()
            {
                Amount = amount,
                CurrencyCode = "840",
                TransCode = transCode,
                CVV = cvv,
                TransID = transId,
                IsCommercialCard = isCommercialCard,
                ReturnAmount = returnamount,
                BillingAddress = "8320",
                BillingPostalCode = "85284"

            };

            if (transCode == Tsys.Sierra1080.Fields.TransactionCode.OnlineAuthReversal)
            {
                trans.RetrievalReferenceNumber = originaltasresponse.RetrievalReferenceNumber;
                trans.AuthCode = originaltasresponse.ApprovalCode;
                trans.TransactionIdentifier = originaltasresponse.TransactionIdentifier;
                DateTime result;
                string[] formats = { "MMddyyHHmmss" };
                DateTime.TryParseExact(originaltasresponse.TransactionDateTime, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
                trans.OriginalTransDate = result;
            }


            //set card number
            switch (cardType)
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

        private Request1080 GetRequest(TASMerchant merchant, TASTransaction trans, CertificationCardType cardType, MotoEcommIndicator motoIndicator, Tsys.Sierra1080.Fields.AccountDataSourceCode dataSrc)
        {
            Request1080 req;

            switch (cardType)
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

            ////MotoEcommIndicator - for G3v014
            //if (trans.TransCode != Tsys.Sierra1080.Fields.TransactionCode.OnlineAuthReversal)
            //    req.SetGroup3Field(new G3v014(motoIndicator));

            //if (trans.TransCode != Tsys.Sierra1080.Fields.TransactionCode.OnlineAuthReversal)
            //{
            //    //set POS data code for G3v027
            //    req.SetGroup3Field(new G3v027()
            //    {
            //        CardDataInputCapability = Tsys.Sierra1080.Fields.CardDataInputCapability.MagStripeKeyEntry,
            //        CardAuthenticationCapability = Tsys.Sierra1080.Fields.CardAuthenticationCapability.NoElectronicAuthentication,
            //        CardCaptureCapability = Tsys.Sierra1080.Fields.CardCaptureCapability.NoCapture,
            //        TerminalOperatingEnv = Tsys.Sierra1080.Fields.TerminalOperatingEnv.OnCardAccPremisesAttended,
            //        CardHolderPresentData = Tsys.Sierra1080.Fields.CardHolderPresentData.NotPresentECommerce,
            //        CardPresentData = Tsys.Sierra1080.Fields.CardPresentData.NotPresent,
            //        CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.KeyEntered,
            //        CardHolderAuthenticationMethod = Tsys.Sierra1080.Fields.CardHolderAuthenticationMethod.NotAuthenticated,
            //        CardHolderAuthenticationEntity = Tsys.Sierra1080.Fields.CardHolderAuthenticationEntity.NotAuthenticated,
            //        CardDataOutputCapability = Tsys.Sierra1080.Fields.CardDataOutputCapability.None,
            //        TerminalDataOutputCapability = Tsys.Sierra1080.Fields.TerminalDataOutputCapability.None,
            //        PinCaptureCapability = Tsys.Sierra1080.Fields.PINCaptureCapability.NoPIN
            //    });
            //}

            ////AccountDataSourceCode = entry mode
            //req.AuthorizationGroup.AccountDataSourceCode = dataSrc;

            return req;
        }



        //private void ExecAuthRequest(Request1080 authReq)
        //{
        //    string request = authReq.ToRequestString();
        //    this.LogEvent(authReq.AuthorizationGroup.TransSeqNumber + " REQUEST: " + request);
        //    TASCertLog.TsysSettlementLog.InfoFormat("Auth Request TrandID:{0} AuthRequest String: {1}", authReq.AuthorizationGroup.TransSeqNumber, request);
        //    string response = this._TsysAuthGateway.SendRequest(request);
        //    this.LogEvent(authReq.AuthorizationGroup.TransSeqNumber +  " RESPONSE: " + response);
        //    TASCertLog.TsysSettlementLog.InfoFormat("Auth Response TrandID:{0} AuthResponse String: {1}", authReq.AuthorizationGroup.TransSeqNumber, response);


        //    //Parse and add to the Response collection.
        //    _TSysResponses.Add(_ParseTASResponse.ParseResponse(response, authReq, authReq.AuthorizationGroup.TransactionCode));
        //}

        private void ExecAuthRequest(Request1080 authReq)
        {

            string request = authReq.ToRequestString();
            this.LogEvent(authReq.AuthorizationGroup.TransSeqNumber + " REQUEST: " + request);
            _Logger.InfoFormat("Auth Request TrandID:{0} AuthRequest String: {1}", authReq.AuthorizationGroup.TransSeqNumber, request);

            string response = _TsysClientProxy.CallGateWayProxy(request);
            this.LogEvent(authReq.AuthorizationGroup.TransSeqNumber + " RESPONSE: " + response);
            _Logger.InfoFormat("Auth Response TrandID:{0} AuthResponse String: {1}", authReq.AuthorizationGroup.TransSeqNumber, response);


            //Parse and add to the Response collection.
            _TSysResponses.Add(_ParseTASResponse.ParseResponse(response, authReq, authReq.AuthorizationGroup.TransactionCode));
        }
           


        private void InitConnections()
        {
            this._SettlementClient = new Tsys1081Client(this._SettlementServerHostName, this._SettlementServerPort, true, this._Logger);
            this._TsysAuthGateway = new GatewayProxy(this._AuthServerUrl);
            this._ParseTASResponse = new ParseTASResponse();
            this._TsysClientProxy = new ClientProxy();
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
    }
}
