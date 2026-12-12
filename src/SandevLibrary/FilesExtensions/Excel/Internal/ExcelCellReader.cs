using ClosedXML.Excel;
using SandevLibrary.FilesExtensions.Excel.Options;
using System;

namespace SandevLibrary.FilesExtensions.Excel.Internal
{
    /// <summary>Reads ClosedXML cell values without exposing ClosedXML to consumers.</summary>
    internal static class ExcelCellReader
    {
        public static object? Read(IXLCell cell, ExcelImportOptions options)
        {
            if (options.FormulaValueMode == ExcelFormulaValueMode.FormulaText && cell.HasFormula)
                return cell.FormulaA1;

            if (options.UseFormattedValues)
                return cell.GetFormattedString(options.Culture);

            XLCellValue value = cell.HasFormula ? cell.CachedValue : cell.Value;

            return value.Type switch
            {
                XLDataType.Blank => null,
                XLDataType.Boolean => value.GetBoolean(),
                XLDataType.Number => value.GetNumber(),
                XLDataType.DateTime => value.GetDateTime(),
                XLDataType.TimeSpan => value.GetTimeSpan(),
                XLDataType.Text => value.GetText(),
                XLDataType.Error => value.GetError().ToString(),
                _ => value.ToString()
            };
        }
    }
}
