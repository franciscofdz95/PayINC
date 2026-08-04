using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PaymentXP.PCCS.Models;

namespace PaymentXP.PCCS.Models
{
    public class ProcessEntity<T> : HttpResponse
    {
        public T Data { get; set; }

    }
    
}
