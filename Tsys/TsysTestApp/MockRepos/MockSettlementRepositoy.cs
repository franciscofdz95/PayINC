using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Response;
using Tsys.Sierra1081.Logging;
using Tsys.Sierra1081.Merchants;
using Tsys.Sierra1081.Transactions;

namespace TsysTestApp.MockRepos
{
    public enum CertificationCardType
    {
        Visa = 1,
        MasterCard = 2,
        Amex = 3,
        Discover = 4,
        JCB = 5,
        Diners = 6,
    }

    public class MockSettlementRepositoy : ITASTransactionRepository
    {
        private ILogging _Log = new TASLogging();
        protected List<ITASResponse> _TSysResponses = new List<ITASResponse>();
        private ITASMerchant _Merchant;

        public MockSettlementRepositoy(ITASMerchant merchant)
        {
            this._Merchant = merchant;
        }

        public MockSettlementRepositoy(ITASMerchant merchant, ILogging log)
        {
            this._Merchant = merchant;
            this._Log = log;
        }

        public IEnumerable<ITASTransaction> RetrieveBatchTransactions(int batchId)
        {
            List<ITASTransaction> transactions = new List<ITASTransaction>();

            foreach (ITASResponse authResp in this._TSysResponses)
            {
                transactions.Add(this.GenerateSettlementTrans(authResp));
            }

            //ITASTransaction trans = new TASTransaction()
            //{
            //    AuthCode = "TAS623",
            //    AuthorizedAmt = .53m,
            //    SettlementAmt = .53m,
            //    TransID = 6001,
            //    TransCode = TransactionCode.PurchaseCNP,
            //    CardNumber = "4012000098765439",
            //    CardType = CardType.CT_306_VISA_04_16,
            //    AccountDataSourceCode = "T",
            //    CardholderIdCode = "N",
            //    MerchantData = "5|050516131257",
            //    ReturnedACI = "E",
            //    RequestedACI = "Y",
            //    ResponseCode = "00",
            //    AVSResultCode = "0",
            //    TransactionIdentifier = "000000001788901",
            //    CAVVResponseCode = "",
            //    ValidationCode = "PUIW",
            //    AuthorizationSourceCode = "5"
            //};

            //transactions.Add(trans);

            return transactions;
        }

        public void AddAuthResponse(ITASResponse authResponse)
        {
            if(authResponse != null)
            {
                this._TSysResponses.Add(authResponse);
            }
        }

        private Tsys.Sierra1081.Records.TransactionCode ConvertTransCode(Tsys.Sierra1080.Fields.TransactionCode _TransCode)
        {
            Tsys.Sierra1081.Records.TransactionCode _SettleTransCode = new Tsys.Sierra1081.Records.TransactionCode();

            switch (_TransCode)
            {
                case Tsys.Sierra1080.Fields.TransactionCode.CardNotPresent:
                    _SettleTransCode =  Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP;
                        break;
                case Tsys.Sierra1080.Fields.TransactionCode.Credit:
                        _SettleTransCode = Tsys.Sierra1081.Records.TransactionCode.CreditReturn;
                        break;
                case Tsys.Sierra1080.Fields.TransactionCode.Purchase:
                        _SettleTransCode = Tsys.Sierra1081.Records.TransactionCode.Purchase;
                        break;
  
            }

            return _SettleTransCode;

        }


        private ITASTransaction GenerateSettlementTrans(ITASResponse authResp)
        {
            ITASTransaction settleTrans = new TASTransaction()
            {
                 AuthCode = authResp.ApprovalCode,
                 AuthorizedAmt = authResp.AuthorizedAmount,
                 SettlementAmt = authResp.AuthorizedAmount,
                 TransID = long.Parse(authResp.TransactionSequenceNumber),
                 TransCode = ConvertTransCode(authResp.TransCode),
                 CardNumber = authResp.CardNumber,
                 CardType = (Tsys.Sierra1081.CardType)(int)authResp.CardType,
                 AccountDataSourceCode = (char)authResp.AccountDataSource.GetHashCode(),
                 CardholderIdCode = (char)authResp.CardHolderIDCode.GetHashCode(),
                 MerchantData = string.Format("{0}|{1}", (char)authResp.AuthorizationSourceCode.GetHashCode(), authResp.TransactionDateTime),
                 ReturnedACI = (char)authResp.ReturnedACI.GetHashCode(),
                 RequestedACI = (char)authResp.RequestedACI.GetHashCode(),
                 ResponseCode = authResp.ResponseCode,
                 AVSResultCode = (char)authResp.AVSResultCode.GetHashCode(),
                 TransactionIdentifier = authResp.TransactionIdentifier,
                 //CAVVResponseCode = authResp.CAVVResponse,
                 ValidationCode = authResp.ValidationCode,
                 AuthorizationSourceCode = (char)authResp.AuthorizationSourceCode.GetHashCode(),
                 Merchant = this._Merchant,
                 CardProductCode = authResp.CardProductCode,
                 IsRecurring = authResp.IsRecurring,
                 IsInstallment = authResp.IsInstallment,
                 MultipleClearingSequenceCount = authResp.MultipleClearingSequenceCount,
                 MultipleClearingSequenceNumber = authResp.MultipleClearingSequenceNumber,

            };
            //ITASTransaction settleTrans = new TASTransaction()
            //{
            //    AuthCode = authResp.ApprovalCode,
            //    AuthorizedAmt = .52m,
            //    SettlementAmt = .52m,
            //    TransID = long.Parse(authResp.TransactionSequenceNumber),
            //    TransCode = Tsys.Sierra1081.Records.TransactionCode.PurchaseCNP,
            //    CardNumber = MockConstants.VISA_CARD_NUMBER,
            //    CardType = Tsys.Sierra1081.CardType.CT_306_VISA_04_16,
            //    //AccountDataSourceCode = (char)authResp.AccountDataSource.GetHashCode(),
            //    AccountDataSourceCode = 'T',
            //    //CardholderIdCode = (char)authResp.CardHolderIDCode.GetHashCode(),
            //    CardholderIdCode = 'N',
            //    MerchantData = string.Format("{0}|{1}", (char)authResp.AuthorizationSourceCode.GetHashCode(), authResp.TransactionDateTime),
            //    ReturnedACI = (char)authResp.ReturnedACI.GetHashCode(),
            //    //RequestedACI = (char)authResp.RequestedACI.GetHashCode(),
            //    RequestedACI = 'Y',
            //    ResponseCode = "00",
            //    AVSResultCode = (char)authResp.AVSResultCode.GetHashCode(),
            //    TransactionIdentifier = authResp.TransactionIdentifier,
            //    CAVVResponseCode = "00",
            //    ValidationCode = authResp.ValidationCode,
            //    AuthorizationSourceCode = (char)authResp.AuthorizationSourceCode.GetHashCode(),
            //    Merchant = this._Merchant
            //};

            //string[] data = authResp.MerchantData.Split('|');

            //ITASTransaction settleTrans = new TASTransaction()
            //{
            //    AuthCode = authResp.AuthorizationCode,
            //    AuthorizedAmt = .52m,
            //    SettlementAmt = .52m,
            //    TransID = 6013,
            //    TransCode = TransactionCode.PurchaseCNP,
            //    CardNumber = MockConstants.VISA_CARD_NUMBER,
            //    CardType = Tsys.Sierra1081.CardType.CT_306_VISA_04_16,
            //    //AccountDataSourceCode = (char)authResp.AccountDataSource.GetHashCode(),
            //    AccountDataSourceCode = 'T',
            //    //CardholderIdCode = (char)authResp.CardHolderIDCode.GetHashCode(),
            //    CardholderIdCode = 'N',
            //    MerchantData = authResp.MerchantData,
            //    ReturnedACI = authResp.AuthorizationCharID[0],
            //    RequestedACI = 'Y',
            //    ResponseCode = "00",
            //    AVSResultCode = authResp.AVSResponseCode[0],
            //    TransactionIdentifier = authResp.Table14Data,
            //    CAVVResponseCode = authResp.CAVVResponseMessage,
            //    ValidationCode = authResp.ValidationCode,
            //    AuthorizationSourceCode = data[0][0]
            //};

           return settleTrans;
        }

       

        public void Dispose()
        {
            
        }

        IEnumerable<ITASTransaction> ITASTransactionRepository.RetrieveBatchTransactions(int batchId)
        {
            throw new NotImplementedException();
        }

        //void ITASTransactionRepository.SettleTransactions(int zid, List<long> transIds)
        //{
        //    throw new NotImplementedException();
        //}

        TASTransaction ITASTransactionRepository.GetTransaction(long transId, bool IsRefundcall)
        {
            throw new NotImplementedException();
        }

        //void ITASTransactionRepository.RemoveTransactions(int ZID, List<long> list)
        //{
        //    throw new NotImplementedException();
        //}

        void IDisposable.Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
