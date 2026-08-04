using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace PaymentXP.BusinessObjects
{
    public class Zeus3DEData
    {
      public int NDXDay {get;set;}
      public decimal HighTicket {get;set;}
      public decimal AvgTicket {get;set;}
      public decimal ApprovedVolume {get;set;}
      public string AccountType {get;set;}
      public string TID {get;set;}
      public decimal TotalApprovedVolume { get; set; }
      public string RiskType { get; set; }
    }

    public enum Zeus3DEVendors
    {
        MATCH = 1,
        LNBusinessInstantID = 2,
        LNOFACPEPSanctions = 3,
        ExperianPremier = 4,
        ExperianBusinessOwner = 5,
        Webshield = 6,
        Giact = 7,
        MACAlerts = 8,
        //Transunion = 11,
        DunBradstreet = 12,
        TINCheck = 13 
    }

    public class ZeusMultiLinkages
    {
        public int MultiLinkDecisionID { get; set; }
        public int ZID { get; set; }
        public int MultiLinkAccountCount { get; set; }
        public int MultiLinkDecisionStatusCode { get; set; }
    }
    
    public enum MultiLinkDecisionResponseCode
    {
        Pass = 1,
        Fail = 2,
        CU_Decline = 3

    }

    public class Zeus3DEStatus
    {
        public int Zid;
        public int RequestID;
        public int StatusCode;
        public DateTime DateCreated;
        public int RunID;
        public string RequestMessage;

    }
}
