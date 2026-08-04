using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentXP.BusinessObjects
{
    /// <summary>
    /// Note: This should be the base for all objects. We could also have another class BaseTrackable that inhierits from Base but has DateCreated, DateModified, UserCreated and UserModified - sma
    /// </summary>
    [Serializable]
    public class Base
    {
        private DateTime dateCreated = DateTime.MinValue;
        public DateTime DateCreated
        {
            get
            {
                return dateCreated;
            }
            set
            {
                dateCreated = value;
            }
        }
    }
}
