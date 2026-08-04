using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Zeus
{
    /// <summary>
    /// IEmployee maps to PrimusPayments.dbo.CallDirectory table
    /// </summary>
    public interface IEmployee
    {
        string Name
        {
            get;
        }

        string Department
        {
            get;
        }

        string Extension
        {
            get;
        }

        string Email
        {
            get;
        }

        string UserName
        {
            get;
        }

        string UserUID
        {
            get;
        }

        string OfficePhone
        {
            get;
        }

        string CellPhone
        {
            get;
        }

        DateTime DateHired
        {
            get;
        }

        DateTime DateTerminated
        {
            get;
        }
    }
}
