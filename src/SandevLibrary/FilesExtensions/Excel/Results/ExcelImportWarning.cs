namespace SandevLibrary.FilesExtensions.Excel.Results
{
    /// <summary>Describes a non-fatal issue encountered during import.</summary>
    public sealed class ExcelImportWarning
    {
        /// <summary>One-based Excel row number, or null for worksheet-level warnings.</summary>
        public int? RowNumber { get; init; }

        /// <summary>Related column name, when applicable.</summary>
        public string? ColumnName { get; init; }

        /// <summary>Human-readable warning description.</summary>
        public string Message { get; init; } = string.Empty;
    }
}
