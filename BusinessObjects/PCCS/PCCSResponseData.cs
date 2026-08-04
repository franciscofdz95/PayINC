using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CommonUtility;
using Newtonsoft.Json;


namespace PaymentXP.PCCS.Models
{
    public class PCCSResponseData 
    {
        [JsonProperty("consentId")]
        public string consentId { get; set; }//consentid value: id": "C12345",
        [JsonProperty("status")]   
        public string status { get; set; }//consentStatus value"status": "CANCELLED"/Pending/Declined/CPmfirmed,
        [JsonProperty("statusDate")]  
        public string statusDate { get; set; }//"statusDate": "2020-07-14T10:32:28Z",

        [JsonProperty("statusMessage")]
        public string statusMessage { get; set; }
        [JsonProperty("merchant")]
        public PCCSMerchant merchant { get; set; }
        [JsonProperty("transaction")]
        public PCCSTransaction transaction { get; set; }
        [JsonProperty("crm")]
        public PCCSCrm crm { get; set; }
        [JsonProperty("subscription")]
        public PCCSSubscription subscription { get; set; }
        [JsonProperty("customer")]
        public PCCSCustomer customer { get; set; }

        [JsonProperty("error")]
        public ErrorResponse ResponseError { get; set; }



    }
     
}
