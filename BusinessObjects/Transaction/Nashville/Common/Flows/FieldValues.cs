using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    /// <summary>
    /// This class contains the constant values for the selected flow 
    /// </summary>
    public class FieldValues
    {
        readonly Flows _selectedFlow;

        public enum Flows
        {
            Default, CoF, OnlineRefund, InitialRecurring, Recurring
        }

        public enum Classification
        {
            Default, Retail, Moto, Ecom
        }

        public FieldValues(Flows selectedFlow)
        {
            _selectedFlow = selectedFlow;    
        }

        private readonly Dictionary<Flows, string> _DE003 = new Dictionary<Flows, string>()
        {
            {Flows.Default, "000000"},
            {Flows.OnlineRefund, "200000"},
            {Flows.Recurring, "500000"},
            {Flows.InitialRecurring, "500000"}
        };

        public string DE0003
        {
            get { return _DE003[_selectedFlow]; }
        }

        private readonly Dictionary<Classification, string> _DE060 = new Dictionary<Classification, string>()
        {
            {Classification.Default, "01"},
            {Classification.Retail, "42"}            
        };

        public string DE0060(Classification condition)
        {
            return _DE060[condition];
        }
    }
}
