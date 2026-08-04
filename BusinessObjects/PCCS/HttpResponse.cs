using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.PCCS.Models
{
    public class HttpResponse
    {
        //Sepcific For Response Logs
        public bool IsSuccessStatusCode { get; set; }
        public HttpStatusCode StatusCode { get; set; }

        public string ResponseJson { get; set; }
        public string ModifiedBy { get; set; }
        public Exception Exception { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ErrorResponse
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("details")]
        public List<string> Details { get; set; }

        [JsonProperty("fieldErrors")]
        public List<FieldError> FieldErrors { get; set; }
    }

    public class FieldError
    {
        [JsonProperty("field")]
        public string Field { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }
    }
}
