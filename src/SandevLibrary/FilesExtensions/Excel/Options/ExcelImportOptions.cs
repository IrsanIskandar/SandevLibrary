using System.Collections.Generic;
using SandevLibrary.FilesExtensions.Excel.Performance;
using System.Globalization;

namespace SandevLibrary.FilesExtensions.Excel.Options
{
    /// <summary>Controls workbook reading, mapping, and validation. Row/column indexes are one-based.</summary>
    public sealed class ExcelImportOptions
    {
        public string? WorksheetName { get; set; }
        public int? WorksheetIndex { get; set; }
        public bool HasHeader { get; set; } = true;
        public int HeaderRow { get; set; } = 1;
        public int? DataStartRow { get; set; }
        public int StartColumn { get; set; } = 1;
        public int? EndColumn { get; set; }
        public bool SkipEmptyRows { get; set; } = true;
        public bool UseFormattedValues { get; set; }
        public ExcelFormulaValueMode FormulaValueMode { get; set; } = ExcelFormulaValueMode.CachedValue;
        public CultureInfo Culture { get; set; } = CultureInfo.InvariantCulture;
        public int? MaxRows { get; set; }
        public IList<ExcelColumnMapping> Columns { get; set; } = new List<ExcelColumnMapping>();
        public bool FailIfRequiredColumnMissing { get; set; } = true;
        public bool EnableDataAnnotationsValidation { get; set; } = true;
        /// <summary>Retain every row model and row-level outcome for preview. Disabled by default to reduce memory use.</summary>
        public bool IncludeRowDetails { get; set; }
        public ExcelDuplicateDetectionOptions DuplicateDetection { get; set; } = new ExcelDuplicateDetectionOptions();
        public ExcelPerformanceOptions Performance { get; set; } = new ExcelPerformanceOptions();
    }

    public enum ExcelFormulaValueMode
    {
        CachedValue = 0,
        FormulaText = 1
    }
}
