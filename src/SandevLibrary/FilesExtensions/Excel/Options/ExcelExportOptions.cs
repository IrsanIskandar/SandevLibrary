using System.Globalization;
using SandevLibrary.FilesExtensions.Excel.Formatting;
using SandevLibrary.FilesExtensions.Excel.Performance;
using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Options
{
    /// <summary>Controls workbook and worksheet export behavior.</summary>
    public sealed class ExcelExportOptions
    {
        public string? WorksheetName { get; set; }
        public bool IncludeHeader { get; set; } = true;
        public bool AutoFitColumns { get; set; } = true;
        public bool FreezeHeader { get; set; } = true;
        public bool EnableAutoFilter { get; set; } = true;
        public bool ApplyHeaderStyle { get; set; } = true;
        public string DateFormat { get; set; } = "yyyy-MM-dd";
        public string TimeFormat { get; set; } = "HH:mm:ss";
        public CultureInfo Culture { get; set; } = CultureInfo.InvariantCulture;
        public bool IncludeEmptyTables { get; set; } = true;
        public bool OverwriteExistingFile { get; set; } = true;
        public ExcelStyleOptions Style { get; set; } = new ExcelStyleOptions();

        /// <summary>Optional formatting rules applied to exported columns.</summary>
        public IList<ExcelColumnStyle> ColumnStyles { get; set; } = new List<ExcelColumnStyle>();

        /// <summary>Optional conditional-formatting rules applied to data rows.</summary>
        public IList<ExcelConditionalFormat> ConditionalFormats { get; set; } = new List<ExcelConditionalFormat>();

        /// <summary>Optional worksheet and cell protection configuration.</summary>
        public ExcelCellProtection CellProtection { get; set; } = new ExcelCellProtection();
        public int? MaxRowsPerWorksheet { get; set; }
        public ExcelPerformanceOptions Performance { get; set; } = new ExcelPerformanceOptions();
    }
}
