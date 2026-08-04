using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Merchant;
using Tsys.Sierra1080.Transaction;

namespace Tsys.Sierra1080.Requests
{
    public class DiscoverRequest1080 : Request1080
    {
        public DiscoverRequest1080(ITASMerchant merchant, ITASTransaction trans)
            : base(merchant, trans)
        {

        }
    }
}
