namespace SandevLibrary.FilesExtensions.Excel.Results
{
    /// <summary>Describes a row- or column-level import error.</summary>
    public sealed class ExcelImportError
    {
        /// <summary>One-based Excel row number.</summary>
        public int RowNumber { get; init; }

        /// <summary>Excel header or target property associated with the error.</summary>
        public string? ColumnName { get; init; }

        /// <summary>Short error code suitable for programmatic handling.</summary>
        public string Code { get; init; } = "IMPORT_ERROR";

        /// <summary>Human-readable error description.</summary>
        public string Message { get; init; } = string.Empty;

        /// <summary>Original cell value, when available.</summary>
        public string? RawValue { get; init; }
    }
}
