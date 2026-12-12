using ClosedXML.Excel;
using System;
using System.IO;

namespace SandevLibrary.FilesExtensions.Excel.Internal
{
    /// <summary>Creates ClosedXML workbooks from supported input sources.</summary>
    internal static class ExcelWorkbookFactory
    {
        public static XLWorkbook Open(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            if (!stream.CanRead)
                throw new ArgumentException("The input stream must be readable.", nameof(stream));

            if (stream.CanSeek)
                stream.Position = 0;

            return new XLWorkbook(stream);
        }

        public static XLWorkbook Open(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path is required.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Excel file was not found.", filePath);

            ValidateInputExtension(Path.GetExtension(filePath));
            return new XLWorkbook(filePath);
        }

        public static void ValidateInputExtension(string extension)
        {
            if (extension.Equals(".xls", StringComparison.OrdinalIgnoreCase))
                throw new NotSupportedException(
                    "ClosedXML does not support legacy .xls files. Convert the file to .xlsx.");

            if (!extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) &&
                !extension.Equals(".xlsm", StringComparison.OrdinalIgnoreCase))
                throw new NotSupportedException(
                    $"Unsupported Excel extension '{extension}'. Supported input formats are .xlsx and .xlsm.");
        }

        public static string NormalizeOutputPath(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Output path is required.", nameof(filePath));

            string path = filePath.Trim();
            string extension = Path.GetExtension(path);

            if (string.IsNullOrEmpty(extension))
                return path + ".xlsx";

            if (!extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                throw new NotSupportedException("Excel export supports .xlsx output only.");

            return path;
        }
    }
}
