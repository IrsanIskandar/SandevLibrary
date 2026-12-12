using System.Data;

namespace SandevLibrary.FilesExtensions.Excel.Extensions
{
    /// <summary>Convenience extensions for DataTable export.</summary>
    public static class DataTableExtensions
    {
        /// <summary>Wraps this table in a DataSet for multi-sheet export APIs.</summary>
        public static DataSet ToDataSet(this DataTable table, string? tableName = null)
        {
            var dataSet = new DataSet();
            DataTable copy = table.Copy();
            if (!string.IsNullOrWhiteSpace(tableName))
                copy.TableName = tableName;
            dataSet.Tables.Add(copy);
            return dataSet;
        }
    }
}
