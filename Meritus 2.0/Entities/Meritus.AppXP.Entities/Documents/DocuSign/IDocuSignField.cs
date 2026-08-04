using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Meritus.AppXP.Documents.DocuSign
{
    /// <summary>
    /// DocuSign tab (field) data types
    /// </summary>
    public enum DocuSignTabType
    {
        Unknown = 0,

        Approve = 1,

        Checkbox = 2,

        Company = 3,

        DateSigned = 4,

        Date = 5,

        Decline = 6,

        Email = 7,

        EmailAddress = 8,

        EnvelopeID = 9,

        FirstName = 10,

        Formula = 11,

        FullName = 12,

        InitialHere = 13,

        LastName = 14,

        List = 15,

        Note = 16,

        Number = 17,

        RadioGroup = 18,

        SignHere = 19,

        SignerAttachement = 20,

        SSN = 21,

        Text = 22,

        Title = 23,

        Zip = 24,

    }

    /// <summary>
    /// stores DocuSign document field values. need to implement a class that will
    /// store these values. document fields in DocuSign are known as tabs
    /// </summary>
    public interface IDocuSignField
    {
        string tabLabel
        {
            get;
        }

        /// <summary>
        /// the user friendly tab name. we use the ScriptIgnore annotation so that
        /// when we serialize/deserialize using a json string, we don't wanna use 
        /// this property
        /// </summary>
        [ScriptIgnore]
        string Name
        {
            get;
        }

        string value
        {
            get;
        }

        [ScriptIgnore]
        DocuSignTabType Type
        {
            get;
        }
    }
}
