using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.PCCS.Models
{
    public class HttpRequest
    {
        public string HttpMethod { get; set; }
        // Specific for Request Logs
        public string RequestUri { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }

        public int PCCSConsentLogId { get; set; }
        public int Id { get; set; }
        public string ConsentID { get; set; }
        public string ConsentStatus { get; set; }
        public string RequestJson { get; set; }
        public bool IsRetry { get; set; }
        public int RetryCount { get; set; }
        public DateTime? DateRetryLastModified { get; set; }

        public HttpRequest() { }
        public HttpRequest(string RequestURi, string HttpMethod, string CreatedBy, PCCSRequestData RequestData)
        {
            this.RequestUri = RequestURi;
            this.HttpMethod = HttpMethod;
            this.CreatedBy = CreatedBy;
            this.UpdatedBy = CreatedBy;
            var jsonSerializerSettings = new JsonSerializerSettings()
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
            this.RequestJson = JsonConvert.SerializeObject(RequestData, jsonSerializerSettings);
        }
    }
}
