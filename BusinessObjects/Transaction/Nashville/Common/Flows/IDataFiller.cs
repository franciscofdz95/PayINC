using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentXP.BusinessObjects.Nashville
{
    public interface IDataFiller
    {
        string Fill_DE_003ProcessingCode();
        string Fill_DE_060AdditionalPOSInfo();
        string Fill_DE_025POSConditionCode(string DE_022POSEntryMode);
        string Fill_DE_038AuthCode();
        string Fill_DE_048AdditionalPrivateData();
        

        byte[] Fill_BuildTable14CreditCardCreditReversal();
        byte[] Fill_BuildTable60();
        byte[] Fill_TableSDForVPR();
    }
}
