using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public enum Decision
    {
        None = 0,
        Decline = 1,
        Approve = 2
    }

    public class MBResponse
    {

        public int MicroBiltRequestID { get;set; }
        public int MicroBiltResponseID { get;set; }
        public int ZID { get;set; }
        public long TransID { get;set; }

        public string RequestUID { get;set; }
        public string StatusDesc { get;set; }
        public long StatusCode { get;set; }

        public string decisionDesc { get;set; }
        public string decisionCode { get;set; }
        public string decisionTimestamp { get;set; }
        public string decisionReason { get;set; }

        public string riskLevel { get;set; }
        public string message { get;set; }
        public string firstSeen { get;set; }
        public string category { get;set; }

        public string firstName1 { get;set; }
        public string lastName1 { get;set; }
        public string telephone1 { get;set; }

        public string firstName2 { get;set; }
        public string lastName2 { get;set; }
        public string telephone2 { get;set; }

        public string positiveTransactions { get;set; }
        public string positiveAmount { get;set; }
        public string paidTransactions { get;set; }
        public string paidAmount { get;set; }

        public string negativeTransactions { get;set; }
        public string negativeAmount { get;set; }
        public string noOfNegativeTxnsOnLinkedDL { get;set; }
        public string dollarNegativeLinkedDL { get;set; }

        public string averageDaysToPay { get;set; }

        public string ResponseXML { get; set; }

        public MBResponse(int ZID, long TransID, int MicroBiltRequestID)
        {
            this.ZID = ZID;
            this.TransID = TransID;
            this.MicroBiltRequestID = MicroBiltRequestID;

            this.decisionCode = "";
            this.decisionDesc = "";
            this.decisionReason = "";
            this.decisionTimestamp = "";
            this.riskLevel = "";
        }

        public eFraudXPCost efraudxpcost { get; set; }

        public Decision TransDecision
        {
            get
            {
                //if risk level or decision code is null, then return a none decision now
                if (this.riskLevel == null || this.decisionCode == null)
                {
                    return Decision.None;
                }

                if (this.decisionCode.ToUpper() == "D")
                {
                    //decision is declined by MB
                    if (this.riskLevel.ToUpper() == "H")
                    {
                        //risk level is high - set decision to decline
                        return Decision.Decline;
                    }
                    else if (this.riskLevel.ToUpper() == "U")
                    {
                        //U - unable to validate?
                        return Decision.Decline;
                    }
                }
                else if (this.decisionCode.ToUpper() == "W")
                {
                    //decision is warning by MB
                    if (this.riskLevel.ToUpper() == "H")
                    {
                        //risk level is high - set decision to decline
                        return Decision.Decline;
                    }
                }
                else if (this.decisionCode.ToUpper() == "A")
                {
                    //decision is approved by MB
                    if (this.riskLevel.ToUpper() == "L")
                    {
                        return Decision.Approve;
                    }
                    else if (this.riskLevel.ToUpper() == "U")
                    {
                        return Decision.Approve;
                    }
                }
                else if (this.decisionCode.ToUpper() == "P")
                {
                    //decision is 'Possible Non DDA' by MB
                    if (this.riskLevel.ToUpper() == "P")
                    {
                        return Decision.Decline;
                    }
                }

                return Decision.None;
            }
        }

    }
}
