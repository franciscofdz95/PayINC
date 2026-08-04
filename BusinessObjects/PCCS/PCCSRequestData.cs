using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace PaymentXP.PCCS.Models
{
    public class PCCSRequestData 
    {
        
        [JsonProperty("consentId")]
        public string consentId { get; set; }
        [JsonProperty("crm")]
        public PCCSCrm crm { get; set; }
        [JsonProperty("customer")]
        public PCCSCustomer customer { get; set; }
        [JsonProperty("merchant")]
        public PCCSMerchant merchant { get; set; }
        [JsonProperty("subscription")]
        public PCCSSubscription subscription { get; set; }
        [JsonProperty("transaction")]
        public PCCSTransaction transaction { get; set; }
       
    }
    public class PCCSMerchant
    {
        [JsonProperty("customerServicePhoneNumber")]
        public string customerServicePhoneNumber { get; set; }//"value": "7145551212"
        [JsonProperty("id")]
        public string id { get; set; }    //"value": "M12345",  
        [JsonProperty("name")]
        public string name { get; set; } //"value": "Garys Donuts",
        [JsonProperty("website")]
        public string website { get; set; } //"value": "https://www.buystuff.com",
       
    }
    public class PCCSTransaction
    {
        [JsonProperty("amount")]
        public string amount { get; set; }//"value": "1000",
        [JsonProperty("authCode")]
        public string authCode { get; set; }//"value": "XX",

        [JsonProperty("paymentxpTransactionId")]
        public string paymentXpTransactionId { get; set; }//value": "PXP_TRANS_ID_12345",
        [JsonProperty("crmOrderId")]
        public string crmOrderId { get; set; }   //value: "O12345",
        [JsonProperty("descriptor")]
        public string descriptor { get; set; }//"value": "BUYSTUFF.COM BUYAHECKOFALOTOFSTUFFONLI",
        [JsonProperty("billingMethod")]
        public string billingMethod { get; set; }  //value": "INITIAL_RECURRING",
       
        [JsonProperty("currencyCode")]
        public string currencyCode { get; set; }//"currencyCode": "USD", currencyCode
        [JsonProperty("frontendGateway")]
        public string frontendGateway { get; set; }//"value": "NMI",
        [JsonProperty("frontendGatewayTransactionId")]
        public string frontendGatewayTransactionId { get; set; }//"value": "TRANS12345",       
       
        [JsonProperty("txnTime")]
        public string txnTime { get; set; } //     value": "2020-07-14T10:32:28Z",
        [JsonProperty("card")]
        public PCCSCard card { get; set; }
        [JsonProperty("billingDetails")]
        public PCCSBillingDetails billingDetails { get; set; }
        [JsonProperty("shippingDetails")]
        public PCCSShippingDetails shippingDetails { get; set; }
    }
    public class PCCSCard
    {
        [JsonProperty("type")]
        public string type { get; set; }//"value": "VI",
        [JsonProperty("lastDigits")]
        public string lastDigits { get; set; }//"value": "1234"
    }
    public class PCCSBillingDetails
    {
        [JsonProperty("name")]
        public string Name { get; set; } //"value": "",
        [JsonProperty("street")]
        public string street { get; set; }//"street": "",
        [JsonProperty("street2")]
        public string street2 { get; set; }//"street2": "",
        [JsonProperty("city")]
        public string city { get; set; }// "city": "",
        [JsonProperty("state")]
        public string state { get; set; }//"state": "",
        [JsonProperty("country")]
        public string country { get; set; }//"country": "",
        [JsonProperty("zip")]
        public string zip { get; set; }//"zip": "
    }
    public class PCCSShippingDetails
    {
        [JsonProperty("recipientName")]
        public string recipientName { get; set; }//"recipientName": "",
        [JsonProperty("street")]
        public string street { get; set; }//"street": "",
        [JsonProperty("street2")]
        public string street2 { get; set; }//"street2": "",
        [JsonProperty("city")]
        public string city { get; set; }// "city": "",
        [JsonProperty("state")]
        public string state { get; set; }//"state": "",
        [JsonProperty("country")]
        public string country { get; set; }//"country": "",
        [JsonProperty("zip")]
        public string zip { get; set; }//"zip": "
    }
    public class PCCSCrm
    {
        [JsonProperty("vendorId")]
        public string vendorId { get; set; }//"vendorId": "7dd0ce24-c5ee-11ea-87d0-0242ac130003"
        [JsonProperty("vendorName")]
        public string vendorName { get; set; }//value": "KONNEKTIVE",

    }
    public class PCCSSubscription
    {
        [JsonProperty("amount")]
        public string amount { get; set; }//"amount": "20000",
        [JsonProperty("cancelUrl")]
        public string cancelUrl { get; set; }
        [JsonProperty("id")]
        public string id { get; set; } //"value": "S12345",
        [JsonProperty("startDate")]
        public string startDate { get; set; }//"value": "2020-08-26",
        [JsonProperty("itemQuantity")]
        public string itemQuantity { get; set; }
        [JsonProperty("secondaryBillingDate")]
        public string secondaryBillingDate { get; set; }
       
        [JsonProperty("trial")]
        public PCCSTrial trial { get; set; }

        [JsonProperty("unitCost")]
        public string unitCost { get; set; }
    }
    public class PCCSTrial
    {
        [JsonProperty("startDate")]
        public string startDate { get; set; }// value"startDate": "2020-08-19",
        [JsonProperty("endDate")]
        public string endDate { get; set; }//value": "2020-08-25",
        [JsonProperty("amount")]
        public string amount { get; set; } // amount"9990"}
    }
    public class PCCSCustomer
    {
        [JsonProperty("email")]
        public string email { get; set; }//value": "first.last@domain.com"
        [JsonProperty("id")]
        public string id { get; set; }//value: "Customer_123",
        [JsonProperty("name")]
        public string name { get; set; }//Value": "First Last",
        [JsonProperty("phone")]
        public string phone { get; set; }// value: "XXXXXXXXXXXXX"
       
    }


}
