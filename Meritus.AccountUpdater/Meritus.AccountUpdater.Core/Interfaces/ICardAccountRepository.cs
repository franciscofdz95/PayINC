using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AccountUpdater
{
    public interface ICardAccountRepository
    {
        List<CardAccount> GetAccountUpdateHistory(int merchantId, long cardTokenId);

        List<CardAccount> GetAccountUpdateHistory(int merchantId, string cardNumber);

        CardAccount GetUpdateCardAccount(string cardNumber);
    }
}
