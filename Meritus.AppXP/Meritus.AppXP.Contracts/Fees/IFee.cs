using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meritus.AppXP.Fees
{
    /// <summary>
    /// interface for fees. all common fees should be added as properties in this interface
    /// </summary>
    public interface IFee
    {
        int ApplicationID
        {
            get;
        }

        decimal VisaTransFee
        {
            get;
            set;
        }

        decimal VisaRate
        {
            get;
            set;
        }

        decimal MasterCardTransFee
        {
            get;
            set;
        }

        decimal MasterCardRate
        {
            get;
            set;
        }

        decimal DiscoverTransFee
        {
            get;
            set;
        }

        decimal DiscoverRate
        {
            get;
            set;
        }

        decimal AmericanExpressTransFee
        {
            get;
            set;
        }

        decimal AmericanExpressRate
        {
            get;
            set;
        }
    }
}
