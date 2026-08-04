using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public class RecurringFlow : DefaultFlow
    {
        public RecurringFlow(CreditCardTransaction m_inputInfo, TransTypeID itransType) : base(m_inputInfo, itransType)
        {
            this.fieldValues = new FieldValues(FieldValues.Flows.Recurring);
        }

        public override string Fill_DE_003ProcessingCode()
        {
            return fieldValues.DE0003; //"500000"
        }
    }
}
