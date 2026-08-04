using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.GroupFields;

namespace Meritus.AppXP.Apps
{
    public class AppField : GroupField
    {
        protected bool _Display = false;
        protected bool _AppVisibility = false;

        public AppField()
        {

        }

        /// <summary>
        /// used to indicate that a field should be visible to users
        /// </summary>
        public bool Display
        {
            get
            {
                return this._Display;
            }
            set
            {
                this._Display = value;
            }
        }

        /// <summary>
        /// determines if field should be displayed for bank app type
        /// </summary>
        public bool AppVisibility
        {
            get
            {
                return this._AppVisibility;
            }
            set
            {
                this._AppVisibility = value;
            }
        }
    }
}
