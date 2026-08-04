using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    public class CBAssociationProgram
    {
        private int _ZID = 0;
        private int _ChargebackProgramID = 0;
        private int _ChargebackCardID = 0;
        private string _CardAssociationName = "";
        private int _ChargebackCardProgramID = 0;
        private string _AssociationProgramName = "";
        private string _ProgramMonth = "";
        private int _CalendarMonth = 0;
        private int _CalendarYear = 0;
        private DateTime _DateReceived = DateTime.MinValue;
        private string _UserCreated = "";
        private DateTime _DateCreated = DateTime.MinValue;

        public CBAssociationProgram()
        {

        }

        public int ChargebackProgramID
        {
            get
            {
                return this._ChargebackProgramID;
            }
            set
            {
                this._ChargebackProgramID = value;
            }
        }

        public int ZID
        {
            get
            {
                return this._ZID;
            }
            set
            {
                this._ZID = value;
            }
        }

        public int ChargebackCardID
        {
            get
            {
                return this._ChargebackCardID;
            }
            set
            {
                this._ChargebackCardID = value;
            }
        }

        public string CardAssociationName
        {
            get
            {
                return this._CardAssociationName;
            }
            set
            {
                this._CardAssociationName = value;
            }
        }

        public int ChargebackCardProgramID
        {
            get
            {
                return this._ChargebackCardProgramID;
            }
            set
            {
                this._ChargebackCardProgramID = value;
            }
        }

        public string AssociationProgramName
        {
            get
            {
                return this._AssociationProgramName;
            }
            set
            {
                this._AssociationProgramName = value;
            }
        }

        public string ProgramMonth
        {
            get
            {
                return this._ProgramMonth;
            }
            set
            {
                this._ProgramMonth = value;
            }
        }

        public int CalendarMonth
        {
            get
            {
                return this._CalendarMonth;
            }
            set
            {
                this._CalendarMonth = value;
            }
        }

        public int CalendarYear
        {
            get
            {
                return this._CalendarYear;
            }
            set
            {
                this._CalendarYear = value;
            }
        }

        public string StartProgramDate
        {
            get
            {
                return string.Format("{0}/{1}/1", this.CalendarYear, this.CalendarMonth); 
            }
        }

        public DateTime DateReceived
        {
            get
            {
                return this._DateReceived;
            }
            set
            {
                this._DateReceived = value;
            }
        }

        public string UserCreated
        {
            get
            {
                return this._UserCreated;
            }
            set
            {
                this._UserCreated = value;
            }
        }

        public DateTime DateCreated
        {
            get
            {
                return this._DateCreated;
            }
            set
            {
                this._DateCreated = value;
            }
        }

        public List<string> Validate()
        {
            List<string> errors = new List<string>();

            if (this._ChargebackCardID == 0)
            {
                errors.Add("Please select a Card Association");
            }

            if (this._ChargebackCardProgramID == 0)
            {
                errors.Add("Please select a Card Association Program");
            }

            if (string.IsNullOrWhiteSpace(this._ProgramMonth))
            {
                errors.Add("Please select a Program Month");
            }

            if (this._CalendarMonth == 0)
            {
                errors.Add("Please enter a valid Calendar Month");
            }

            if (this._CalendarYear == 0)
            {
                errors.Add("Please enter a valid Calendar Year");
            }

            if (this._DateReceived == DateTime.MinValue)
            {
                errors.Add("Please enter date notification was received for associate program.");
            }

            return errors;
        }
    }
}
