using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonUtility
{
    public static class SqlDataReaderExtensions
    {
        public static bool HasColumn(this IDataRecord dr, string colName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(colName, StringComparison.InvariantCultureIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public static T GetValue<T>(this IDataRecord dr, string colName)
        {
            try
            {
                var o = dr[colName];
                return (o != null || o != DBNull.Value) ? (T)Convert.ChangeType(o, typeof(T)) : default(T);
            }
            catch (Exception)
            {
                return default(T);
            }
        }

        public static T GetValue<T>(this DataRow dr, string colName)
        {
            try
            {
                var o = dr[colName];
                return (o != null || o != DBNull.Value) ? (T)Convert.ChangeType(o, typeof(T)) : default(T);
            }
            catch (Exception)
            {
                return default(T);
            }
        }
    }
}
