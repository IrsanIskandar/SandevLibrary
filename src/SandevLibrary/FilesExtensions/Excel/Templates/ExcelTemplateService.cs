using ClosedXML.Excel;
using SandevLibrary.FilesExtensions.Excel.Attributes;
using SandevLibrary.FilesExtensions.Excel.Formatting;
using SandevLibrary.FilesExtensions.Excel.Internal;
using SandevLibrary.FilesExtensions.Excel.Performance;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace SandevLibrary.FilesExtensions.Excel.Templates
{
    /// <summary>Generates XLSX import templates from model metadata and explicit options.</summary>
    public static class ExcelTemplateService
    {
        public static MemoryStream Generate<T>(ExcelTemplateOptions? options = null)
        {
            options ??= new ExcelTemplateOptions();
            Validate(options);

            List<ExcelTemplateColumn> columns = options.Columns.Count > 0
                ? options.Columns.OrderBy(c => c.Order).ToList()
                : GetColumnsFromModel<T>();

            if (columns.Count == 0)
                throw new InvalidOperationException($"No exportable columns were found on {typeof(T).Name}.");

            var limits = options.Performance.ResourceLimits;
            if (columns.Count > limits.MaxColumns)
                throw new InvalidDataException(
                    $"Template exceeds the configured maximum of {limits.MaxColumns} columns.");

            bool hasDropdowns = columns.Any(c => c.DropdownItems.Count > 0);
            int worksheetCount = 1 +
                (options.IncludeInstructionsWorksheet ? 1 : 0) +
                (hasDropdowns ? 1 : 0);

            if (worksheetCount > limits.MaxWorksheets)
                throw new InvalidDataException(
                    $"Template requires {worksheetCount} worksheets, exceeding the configured maximum of {limits.MaxWorksheets}.");

            using var workbook = new XLWorkbook();
            string worksheetName = ExcelWorksheetHelper.CreateUniqueName(
                options.WorksheetName ?? typeof(T).Name,
                new HashSet<string>(StringComparer.OrdinalIgnoreCase), 1);

            IXLWorksheet worksheet = workbook.Worksheets.Add(worksheetName);
            int headerRow = options.HeaderRow;
            int dataStartRow = options.IncludeSampleRow
                ? Math.Max(headerRow + 1, options.SampleRow + 1)
                : headerRow + 1;
            int validationEndRow = hasDropdowns
                ? checked(dataStartRow + options.ValidationRowCount - 1)
                : dataStartRow;

            if (hasDropdowns && validationEndRow > Math.Min(limits.MaxRows, 1_048_576))
                throw new InvalidDataException(
                    $"Template validation range exceeds the configured maximum row count of {limits.MaxRows}.");

            IXLWorksheet? dropdownWorksheet = null;
            if (hasDropdowns)
            {
                string dropdownSheetName = ExcelWorksheetHelper.CreateUniqueName(
                    "_DropdownValues",
                    new HashSet<string>(workbook.Worksheets.Select(w => w.Name), StringComparer.OrdinalIgnoreCase),
                    workbook.Worksheets.Count + 1);

                dropdownWorksheet = workbook.Worksheets.Add(dropdownSheetName);
                dropdownWorksheet.Visibility = XLWorksheetVisibility.VeryHidden;
            }

            int dropdownColumn = 1;
            long totalCells = columns.Count * (long)(1 + (options.IncludeSampleRow ? 1 : 0));

            if (options.IncludeInstructionsWorksheet)
            {
                if (columns.Count + 1 > limits.MaxRows)
                    throw new InvalidDataException(
                        "Instructions worksheet exceeds the configured maximum row count.");

                totalCells += (long)(columns.Count + 1) * 3;
            }

            if (limits.MaxCells > 0 && totalCells > limits.MaxCells)
                throw new InvalidDataException(
                    $"Template exceeds the configured maximum of {limits.MaxCells} cells.");

            for (int index = 0; index < columns.Count; index++)
            {
                ExcelTemplateColumn column = columns[index];
                IXLCell headerCell = worksheet.Cell(headerRow, index + 1);
                headerCell.Value = column.HeaderName;

                if (options.MarkRequiredColumns && column.Required)
                {
                    headerCell.Style.Font.FontColor = XLColor.Red;
                    headerCell.GetComment().AddText("Required field.");
                }

                if (!string.IsNullOrWhiteSpace(column.Description))
                    headerCell.GetComment().AddText(column.Description);

                if (options.IncludeSampleRow)
                {
                    IXLCell sampleCell = worksheet.Cell(options.SampleRow, index + 1);
                    if (column.SampleValue != null)
                        ExcelCellWriter.Write(
                            sampleCell, column.SampleValue,
                            System.Globalization.CultureInfo.InvariantCulture,
                            "yyyy-MM-dd");

                    if (!string.IsNullOrWhiteSpace(column.NumberFormat))
                        sampleCell.Style.NumberFormat.Format = column.NumberFormat;
                }

                if (column.DropdownItems.Count > 0)
                {
                    if (column.DropdownItems.Any(string.IsNullOrWhiteSpace))
                        throw new ArgumentException(
                            $"Dropdown values for column '{column.HeaderName}' cannot contain null or blank entries.");

                    if (column.DropdownItems.Count > limits.MaxRows)
                        throw new InvalidDataException(
                            $"Dropdown for column '{column.HeaderName}' exceeds the configured maximum row count.");

                    if (column.DropdownItems.Any(item => item.Length > 32_767))
                        throw new ArgumentException(
                            $"Dropdown values for column '{column.HeaderName}' cannot exceed 32,767 characters.");

                    totalCells += column.DropdownItems.Count;
                    if (limits.MaxCells > 0 && totalCells > limits.MaxCells)
                        throw new InvalidDataException(
                            $"Template exceeds the configured maximum of {limits.MaxCells} cells.");

                    int dropdownItemRow = 1;
                    foreach (string item in column.DropdownItems)
                    {
                        dropdownWorksheet!.Cell(dropdownItemRow++, dropdownColumn).Value = item;
                    }

                    string rangeName = $"SandevDropdown_{dropdownColumn}";
                    IXLRange dropdownRange = dropdownWorksheet.Range(
                        1, dropdownColumn, column.DropdownItems.Count, dropdownColumn);

                    workbook.DefinedNames.Add(rangeName, dropdownRange).Visible = false;

                    worksheet.Range(dataStartRow, index + 1, validationEndRow, index + 1)
                        .SetDataValidation()
                        .List($"={rangeName}", true);

                    dropdownColumn++;
                }
            }

            ExcelHeaderStyle.Apply(
                worksheet.Range(headerRow, 1, headerRow, columns.Count),
                options.Style);

            if (options.FreezeHeader)
                worksheet.SheetView.FreezeRows(headerRow);

            int filterEndRow = options.IncludeSampleRow
                ? Math.Max(headerRow, options.SampleRow)
                : headerRow;

            if (options.EnableAutoFilter)
                worksheet.Range(headerRow, 1, filterEndRow, columns.Count).SetAutoFilter();

            if (options.AdjustColumnsToContents && options.Performance.AdjustColumnsToContents)
                worksheet.Columns(1, columns.Count).AdjustToContents();

            if (options.IncludeInstructionsWorksheet)
                AddInstructionsWorksheet(workbook, options, columns);

            var output = new MemoryStream();
            workbook.SaveAs(output);
            output.Position = 0;
            return output;
        }

        public static byte[] GenerateBytes<T>(ExcelTemplateOptions? options = null)
        {
            using MemoryStream stream = Generate<T>(options);
            return stream.ToArray();
        }

        public static void Generate<T>(string filePath, ExcelTemplateOptions? options = null)
        {
            using MemoryStream stream = Generate<T>(options);
            string path = ExcelWorkbookFactory.NormalizeOutputPath(filePath);
            string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
            using var file = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
            stream.CopyTo(file);
        }

        private static List<ExcelTemplateColumn> GetColumnsFromModel<T>()
        {
            return typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0 &&
                            p.GetCustomAttribute<ExcelIgnoreAttribute>(true) == null)
                .Select(p =>
                {
                    ExcelColumnAttribute? attribute = p.GetCustomAttribute<ExcelColumnAttribute>(true);
                    ExcelFormatAttribute? format = p.GetCustomAttribute<ExcelFormatAttribute>(true);

                    return new ExcelTemplateColumn
                    {
                        PropertyName = p.Name,
                        HeaderName = attribute?.Name ?? p.Name,
                        Required = attribute?.Required == true ||
                            p.GetCustomAttribute<System.ComponentModel.DataAnnotations.RequiredAttribute>(true) != null,
                        Order = attribute?.Order ?? int.MaxValue,
                        NumberFormat = format?.Format
                    };
                })
                .OrderBy(c => c.Order)
                .ToList();
        }

        private static void AddInstructionsWorksheet(
            XLWorkbook workbook,
            ExcelTemplateOptions options,
            IReadOnlyList<ExcelTemplateColumn> columns)
        {
            string name = ExcelWorksheetHelper.CreateUniqueName(
                options.InstructionsWorksheetName,
                new HashSet<string>(workbook.Worksheets.Select(w => w.Name), StringComparer.OrdinalIgnoreCase),
                workbook.Worksheets.Count + 1);

            IXLWorksheet sheet = workbook.Worksheets.Add(name);
            sheet.Cell(1, 1).Value = "Column";
            sheet.Cell(1, 2).Value = "Required";
            sheet.Cell(1, 3).Value = "Description";

            for (int i = 0; i < columns.Count; i++)
            {
                sheet.Cell(i + 2, 1).Value = columns[i].HeaderName;
                sheet.Cell(i + 2, 2).Value = columns[i].Required ? "Yes" : "No";
                sheet.Cell(i + 2, 3).Value = columns[i].Description ?? string.Empty;
            }

            ExcelHeaderStyle.Apply(sheet.Range(1, 1, 1, 3), options.Style);
            if (options.AdjustColumnsToContents && options.Performance.AdjustColumnsToContents)
                sheet.Columns(1, 3).AdjustToContents();
        }

        private static void Validate(ExcelTemplateOptions options)
        {
            if (options.HeaderRow < 1 || options.HeaderRow > 1_048_576)
                throw new ArgumentOutOfRangeException(nameof(options.HeaderRow));

            if (options.IncludeSampleRow && options.SampleRow <= options.HeaderRow)
                throw new ArgumentException("SampleRow must be below HeaderRow.");

            if (options.ValidationRowCount < 1)
                throw new ArgumentOutOfRangeException(nameof(options.ValidationRowCount));

            if (options.Columns == null || options.Style == null ||
                options.Performance == null || options.Performance.ResourceLimits == null)
                throw new ArgumentException("Template options and nested settings cannot be null.", nameof(options));

            ExcelResourceLimits limits = options.Performance.ResourceLimits;
            if (limits.MaxRows < 1 || limits.MaxRows > 1_048_576 ||
                limits.MaxColumns < 1 || limits.MaxColumns > 16_384 ||
                limits.MaxWorksheets < 1 || limits.MaxCells < 0 ||
                limits.MaxRetainedErrors < 0 || limits.MaxRetainedWarnings < 0 ||
                limits.MaxRetainedBatchErrors < 0 ||
                (limits.MaxFileSizeBytes.HasValue && limits.MaxFileSizeBytes.Value < 0))
                throw new ArgumentOutOfRangeException(nameof(options.Performance.ResourceLimits));

            if (options.HeaderRow > limits.MaxRows ||
                (options.IncludeSampleRow && options.SampleRow > limits.MaxRows))
                throw new ArgumentOutOfRangeException(nameof(options),
                    "HeaderRow and SampleRow must be within the configured maximum row count.");

            if (options.Columns.Any(c =>
                c == null ||
                string.IsNullOrWhiteSpace(c.HeaderName) ||
                c.DropdownItems == null))
                throw new ArgumentException(
                    "Every template column must have a header name and a non-null dropdown collection.");

            var duplicateHeaders = options.Columns
                .GroupBy(c => c.HeaderName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToArray();

            if (duplicateHeaders.Length > 0)
                throw new ArgumentException(
                    "Template column headers must be unique: " + string.Join(", ", duplicateHeaders));

            if (options.IncludeInstructionsWorksheet &&
                string.IsNullOrWhiteSpace(options.InstructionsWorksheetName))
                throw new ArgumentException(
                    "InstructionsWorksheetName is required when the instructions worksheet is enabled.");
        }
    }
}
