using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Campaigns
{
    /// <summary>
    /// campaigns can have multiple leads, this interface defines the properties and methods
    /// that make up a campaign lead
    /// </summary>
    public interface ILead
    {
        string FirstName
        {
            get;
            set;
        }

        string LastName
        {
            get;
            set;
        }

        string Address
        {
            get;
            set;
        }

        string City
        {
            get;
            set;
        }

        string State
        {
            get;
            set;
        }

        string Zip
        {
            get;
            set;
        }

        string Country
        {
            get;
            set;
        }

        string Email
        {
            get;
            set;
        }

        string Phone
        {
            get;
            set;
        }

        string MobilePhone
        {
            get;
            set;
        }

        string Fax
        {
            get;
            set;
        }
    }
}
