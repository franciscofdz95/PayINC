using System;
using System.Collections.Generic;
using System.Text;

using PaymentXP.DenariiAPI.net.denariisystems;


namespace PaymentXP.DenariiAPI
{
    public class DenariiRequest
    {
        
      public int nMerchantId;
      public int nTerminalId; 
      public string sPasscode;       
      public string sCardNo; 
      public string sExpirationDateYYMM;
      public string sCCV2; 
      public string sEmail; 
      public string sFirstName; 
      public string sLastName;
      public string sAddress; 
      public string sCity; 
      public string sState; 
      public string sZipCode; 
      public string sCountry; 
      public string sPhone; 
      public double nAmount; 
      public long nPreviousReferenceTransactionId; 
      public string sPreviousAuthorizationId; 
      public string sVerificationReferenceId; 
      public string sPin; 
      public string sText1; 
      public string sText2;
      public string sCurrencyCode;
      public string sSubscriptionID;
      public string sClassification;
       

    }
}
