using System.Data;

namespace SandevLibrary.FilesExtensions.Excel.Extensions
{
    /// <summary>Convenience extensions for DataSet worksheet access.</summary>
    public static class DataSetExtensions
    {
        /// <summary>Returns a table by name, or null when no matching table exists.</summary>
        public static DataTable? GetWorksheet(this DataSet dataSet, string worksheetName)
        {
            if (dataSet == null || string.IsNullOrWhiteSpace(worksheetName))
                return null;

            return dataSet.Tables.Contains(worksheetName)
                ? dataSet.Tables[worksheetName]
                : null;
        }
    }
}
