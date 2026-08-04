using ExcelDataReader;
using System.IO;

namespace CommonUtility
{
    public class ExcelHandling
    {
        public static System.Data.DataTable GetExcelData(string FilePath, string WorkSheetName = null, ExcelDataSetConfiguration DataSetConfiguration = null, ExcelReaderConfiguration ExcelReaderConfig = null)
        {
            var fileInfo = new FileInfo(FilePath);
            if (DataSetConfiguration == null)
                DataSetConfiguration = new ExcelDataSetConfiguration()
                {
                    // Gets or sets a callback to obtain configuration options for a DataTable. 
                    ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                    {
                        // Gets or sets a value indicating whether to use a row from the 
                        // data as column names.
                        UseHeaderRow = true,
                    }
                };

            System.Data.DataTable dTable = null;

            using (var stream = File.Open(FilePath, FileMode.Open, FileAccess.Read))
            {

                // Auto-detect format, supports:
                //  - Binary Excel files (2.0-2003 format; *.xls)
                //  - OpenXml Excel files (2007 format; *.xlsx, *.xlsb)
                using (var reader = fileInfo.Extension.ToLower().Equals(".csv") ? ExcelReaderFactory.CreateCsvReader(stream, ExcelReaderConfig) : ExcelReaderFactory.CreateReader(stream, ExcelReaderConfig))
                {
                    var result = reader.AsDataSet(DataSetConfiguration);

                    // The result of each spreadsheet is in result.Tables

                    if (result.Tables.Count > 0)
                    {
                        if (string.IsNullOrEmpty(WorkSheetName) || string.IsNullOrWhiteSpace(WorkSheetName))
                            dTable = result.Tables[0];
                        else if (result.Tables.Contains(WorkSheetName))
                            dTable = result.Tables[WorkSheetName];
                    }
                }
            }
            return dTable;
        }
        public static System.Data.DataSet GetExcelDataToDataSet(string FilePath, ExcelDataSetConfiguration DataSetConfiguration = null, ExcelReaderConfiguration ExcelReaderConfig = null)
        {
            var fileInfo = new FileInfo(FilePath);
            if (DataSetConfiguration == null)
                DataSetConfiguration = new ExcelDataSetConfiguration()
                {
                    // Gets or sets a callback to obtain configuration options for a DataTable. 
                    ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                    {
                        // Gets or sets a value indicating whether to use a row from the 
                        // data as column names.
                        UseHeaderRow = true,
                    }
                };

            System.Data.DataSet dSet = null;
            using (var stream = File.Open(FilePath, FileMode.Open, FileAccess.Read))
            {

                // Auto-detect format, supports:
                //  - Binary Excel files (2.0-2003 format; *.xls)
                //  - OpenXml Excel files (2007 format; *.xlsx, *.xlsb)
                using (var reader = fileInfo.Extension.ToLower().Equals(".csv") ? ExcelReaderFactory.CreateCsvReader(stream, ExcelReaderConfig) : ExcelReaderFactory.CreateReader(stream, ExcelReaderConfig))
                {
                    // 2. Use the AsDataSet extension method
                    dSet = reader.AsDataSet(DataSetConfiguration);
                }
            }
            return dSet;
        }
    }
}
