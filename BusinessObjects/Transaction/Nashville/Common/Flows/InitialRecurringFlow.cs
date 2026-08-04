using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public class InitialRecurringFlow : DefaultFlow
    {
        public InitialRecurringFlow(CreditCardTransaction m_inputInfo, TransTypeID itransType) : base(m_inputInfo, itransType)
        {
            this.fieldValues = new FieldValues(FieldValues.Flows.InitialRecurring);
        }

        public override string Fill_DE_003ProcessingCode()
        {
            return fieldValues.DE0003;
        }
    }
}
