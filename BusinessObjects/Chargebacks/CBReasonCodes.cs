using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CBReasonCodes
    {

        private string _id;

        public string id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _bankType;

        public string bankType
        {
            get { return _bankType; }
            set { _bankType = value; }
        }

        private string _name;

        public string name
        {
            get { return _name; }
            set { _name = value; }
        }

        private string _description;

        public string description
        {
            get { return _description; }
            set { _description = value; }
        }

        private int _DaysToRespond;

        public int DaysToRespond
        {
            get { return _DaysToRespond; }
            set { _DaysToRespond = value; }
        }

        private string _ChargebackDetails;

        public string ChargebackDetails
        {
            get { return _ChargebackDetails; }
            set { _ChargebackDetails = value; }
        }

        public string _ChargebackInstructions;

        public string ChargebackInstructions
        {
            get { return _ChargebackInstructions; }
            set { _ChargebackInstructions = value; }
        }

        private bool _IsWinnable;

        public bool IsWinnable
        {
            get { return _IsWinnable; }
            set { _IsWinnable = value; }
        }

        private bool _IsRetrieval = false;

        public bool IsRetrieval
        {
            get { return _IsRetrieval; }
            set { _IsRetrieval = value; }
        }

        public string _UniversalDescription;

        public string UniversalDescription
        {
            get { return _UniversalDescription; }
            set { _UniversalDescription = value; }
        }


        public CBReasonCodes()
        {

        }

    }
}
