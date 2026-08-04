using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class Ach_BankRoutineNo
    {
        public int BankTRID {get;set;}
        public string RoutineNumber {get;set;}
        public string NewRoutineNo {get;set;}
        public string BankName {get;set;}
        public string BankAddress {get;set;}
        public string BankCity {get;set;}
        public string BankState {get;set;}
        public string BankZip {get;set;}
        public string OkToAch {get;set;}
        public DateTime DateOfLastChange {get;set;}
        public string Source {get;set;}
        public int AddedBy {get;set;}
        public int UpdatedBy {get;set;}
        public DateTime DateAdded {get;set;}
        public DateTime DateUpdated { get; set; }

    }
}
