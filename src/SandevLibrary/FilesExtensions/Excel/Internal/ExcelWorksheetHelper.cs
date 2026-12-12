using ClosedXML.Excel;
using SandevLibrary.FilesExtensions.Excel.Options;
using SandevLibrary.FilesExtensions.Excel.Formatting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SandevLibrary.FilesExtensions.Excel.Internal
{
    /// <summary>Provides worksheet naming, selection, and layout helpers.</summary>
    internal static class ExcelWorksheetHelper
    {
        public static string CreateUniqueName(string? requestedName, ISet<string> existingNames, int fallbackIndex)
        {
            char[] invalid = { ':', '\\', '/', '?', '*', '[', ']' };
            string name = new string((requestedName ?? string.Empty)
                .Where(c => !invalid.Contains(c)).ToArray()).Trim().Trim('\'');

            if (string.IsNullOrWhiteSpace(name))
                name = $"Sheet{fallbackIndex}";

            if (name.Length > 31)
                name = name.Substring(0, 31);

            string candidate = name;
            int suffix = 1;

            while (!existingNames.Add(candidate))
            {
                string suffixText = $"_{++suffix}";
                int maxLength = 31 - suffixText.Length;
                candidate = (name.Length > maxLength ? name.Substring(0, maxLength) : name) + suffixText;
            }

            return candidate;
        }

        public static IXLWorksheet SelectWorksheet(XLWorkbook workbook, string? worksheetName, int? worksheetIndex)
        {
            if (!string.IsNullOrWhiteSpace(worksheetName))
            {
                if (!workbook.TryGetWorksheet(worksheetName, out IXLWorksheet worksheet))
                    throw new ArgumentException($"Worksheet '{worksheetName}' was not found.", nameof(worksheetName));

                return worksheet;
            }

            int index = worksheetIndex ?? 0;
            if (index < 0 || index >= workbook.Worksheets.Count)
                throw new ArgumentOutOfRangeException(nameof(worksheetIndex), "Worksheet index is outside the workbook.");

            return workbook.Worksheet(index + 1);
        }

        public static string GetColumnLetter(int columnNumber)
        {
            if (columnNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(columnNumber));

            string result = string.Empty;
            int number = columnNumber;

            while (number > 0)
            {
                int remainder = (number - 1) % 26;
                result = (char)('A' + remainder) + result;
                number = (number - 1) / 26;
            }

            return result;
        }

        public static void ApplyExportLayout(
            IXLWorksheet worksheet,
            int lastRow,
            int lastColumn,
            ExcelExportOptions options)
        {
            if (lastRow < 1 || lastColumn < 1)
                return;

            if (options.IncludeHeader && options.ApplyHeaderStyle)
                ExcelHeaderStyle.Apply(worksheet.Range(1, 1, 1, lastColumn), options.Style);

            if (options.IncludeHeader && options.FreezeHeader)
                worksheet.SheetView.FreezeRows(1);

            if (options.IncludeHeader && options.EnableAutoFilter)
                worksheet.Range(1, 1, lastRow, lastColumn).SetAutoFilter();

            if (options.AutoFitColumns && options.Performance.AdjustColumnsToContents)
                worksheet.Columns(1, lastColumn).AdjustToContents();

            var headers = new List<string>(lastColumn);
            for (int column = 1; column <= lastColumn; column++)
            {
                string header = options.IncludeHeader
                    ? worksheet.Cell(1, column).GetFormattedString().Trim()
                    : GetColumnLetter(column);
                headers.Add(header);
            }

            ExcelFormattingEngine.Apply(worksheet, lastRow, lastColumn, headers, options);
        }
    }
}
