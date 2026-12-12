using SandevLibrary.FilesExtensions.Excel.Formatting;
using SandevLibrary.FilesExtensions.Excel.Performance;
using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Templates
{
    /// <summary>Controls generation of a model-based Excel import template.</summary>
    public sealed class ExcelTemplateOptions
    {
        public string? WorksheetName { get; set; }
        public string? InstructionsWorksheetName { get; set; } = "Instructions";
        public bool IncludeInstructionsWorksheet { get; set; } = true;
        public bool IncludeSampleRow { get; set; } = true;
        public int HeaderRow { get; set; } = 1;
        public int SampleRow { get; set; } = 2;

        /// <summary>Number of rows below the sample/header row that receive dropdown validation.</summary>
        public int ValidationRowCount { get; set; } = 1000;

        /// <summary>Controls resource limits and template generation safeguards.</summary>
        public ExcelPerformanceOptions Performance { get; set; } = new ExcelPerformanceOptions();

        /// <summary>Whether to auto-fit columns. Disable for very wide templates.</summary>
        public bool AdjustColumnsToContents { get; set; } = true;

        public bool FreezeHeader { get; set; } = true;
        public bool EnableAutoFilter { get; set; } = true;
        public bool MarkRequiredColumns { get; set; } = true;
        public IList<ExcelTemplateColumn> Columns { get; set; } = new List<ExcelTemplateColumn>();
        public ExcelStyleOptions Style { get; set; } = new ExcelStyleOptions();
    }
}
