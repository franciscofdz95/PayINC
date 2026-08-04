using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;


namespace pxp.Classes
{
    public class SqlUtil
    {
        public SqlUtil()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public static int ConvertSortDirectionToSql(SortDirection direction)
        {
            int newSortDirection;
            switch (direction)
            {
                case SortDirection.Descending:
                    newSortDirection = 1;

                    break;

                default:
                    newSortDirection = 0;

                    break;
            }
            return newSortDirection;
        }
    }
}