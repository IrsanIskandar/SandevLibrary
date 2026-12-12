using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Results
{
    /// <summary>Describes the outcome of an Excel export operation.</summary>
    public sealed class ExcelExportResult
    {
        /// <summary>Whether the workbook was successfully generated.</summary>
        public bool IsSuccess { get; init; }

        /// <summary>Output file path, when exporting to a file.</summary>
        public string? OutputPath { get; init; }

        /// <summary>Number of worksheets created.</summary>
        public int WorksheetCount { get; init; }

        /// <summary>Number of data rows exported, excluding headers.</summary>
        public int ExportedRows { get; init; }

        /// <summary>Error message when export fails.</summary>
        public string? ErrorMessage { get; init; }

        /// <summary>Non-fatal export warnings.</summary>
        public IList<string> Warnings { get; init; } = new List<string>();
    }
}
