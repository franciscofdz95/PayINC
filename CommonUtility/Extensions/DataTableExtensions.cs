using System.Data;
using System;

namespace CommonUtility
{
    public static class DataTableExtensions
    {

        public static DataRow CloneRow(this DataTable table, DataRow sourceRow)
        {
            if (table == null) return default;
            if (sourceRow == null) return default;

            DataRow newRow = table.NewRow();
            for (int i = 0; i < table.Columns.Count; i++)
            {
                newRow[i] = sourceRow[i];
            }
            return newRow;
        }

        public static double DivideColumn(this DataTable table, string columnName, int rowIndexA, int rowIndexB)
        {
            if (table == null) return 0;
            if (!table.Columns.Contains(columnName))return 0;
            if (rowIndexA < 0 || rowIndexA >= table.Rows.Count) return 0;
            if (rowIndexB < 0 || rowIndexB >= table.Rows.Count) return 0;

            double numerator = Convert.ToDouble(table.Rows[rowIndexA][columnName]);
            double denominator = Convert.ToDouble(table.Rows[rowIndexB][columnName]);

            if (denominator == 0)
                return 0;

            return numerator / denominator;
        }

    }
}
