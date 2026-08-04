using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentXP.PCCS.Models;
using PaymentXP.BusinessObjects;

namespace PaymentXP.PCCS
{
    public interface IPCCSClient
    {
        PCCSConfig Config { get; }
        bool IsValidConfig { get; }
        bool IsValidRequest { get; }

        Task RetryPostPCCS();
        Task<bool> PostPCCS(CreditCardTransaction CTrans, string CreatedBy);
        PCCSResponseData GetPCCS(string Id, string CreatedBy);
        PCCSResponseData GetPCCS(string ConsentId, string CreatedBy, int PCCSConsentID);
    }
}
