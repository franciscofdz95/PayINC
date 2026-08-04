using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Meritus.AccountUpdater.Logging;

namespace Meritus.AccountUpdater.Services
{
    public class CardAccountService
    {
        private readonly ICardAccountRepository _Respository;

        private ILog _Log = new Log();

        public CardAccountService(ICardAccountRepository repository)
        {
            this._Respository = repository;
        }

        public CardAccountService(ICardAccountRepository repository, ILog log)
        {
            this._Respository = repository;
            this._Log = log;
        }

        /// <summary>
        /// given a merchantid and a card token id, returns all history associated with this card for that merchant.
        /// </summary>
        /// <param name="merchantId"></param>
        /// <param name="cardTokenId"></param>
        /// <returns></returns>
        public List<CardAccount> GetAccountUpdateHistory(int merchantId, long cardTokenId)
        {
            return this._Respository.GetAccountUpdateHistory(merchantId, cardTokenId);
        }

        /// <summary>
        /// given a merchantid and a raw card number, returns all history associated with this card for that merchant.
        /// </summary>
        /// <param name="merchantId"></param>
        /// <param name="cardTokenId"></param>
        /// <returns></returns>
        public List<CardAccount> GetAccountUpdateHistory(int merchantId, string cardNumber)
        {
            return this._Respository.GetAccountUpdateHistory(merchantId, cardNumber);
        }

        /// <summary>
        /// returns back the LATEST information related to that card. (ie, returns youngest/lastest child in tree)
        /// </summary>
        /// <param name="cardNumber"></param>
        /// <returns></returns>
        public CardAccount GetUpdateCardAccount(string cardNumber)
        {
            return this._Respository.GetUpdateCardAccount(cardNumber);
        }
    }
}
