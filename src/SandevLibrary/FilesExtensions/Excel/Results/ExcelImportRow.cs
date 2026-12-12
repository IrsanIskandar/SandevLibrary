using System.Collections.Generic;
using System.Linq;

namespace SandevLibrary.FilesExtensions.Excel.Results
{
    /// <summary>Represents one source row and its import/validation outcome.</summary>
    public sealed class ExcelImportRow<T>
    {
        /// <summary>One-based source Excel row number.</summary>
        public int RowNumber { get; init; }

        /// <summary>Mapped model. May be null when model creation failed.</summary>
        public T? Data { get; init; }

        /// <summary>Errors associated with this row.</summary>
        public IList<ExcelImportError> Errors { get; init; } = new List<ExcelImportError>();

        /// <summary>Warnings associated with this row.</summary>
        public IList<ExcelImportWarning> Warnings { get; init; } = new List<ExcelImportWarning>();

        /// <summary>True when this row has no errors.</summary>
        public bool IsValid => Errors.Count == 0;

        /// <summary>True when this row has one or more warnings.</summary>
        public bool HasWarnings => Warnings.Count > 0;

        /// <summary>Convenient row status for preview screens.</summary>
        public string Status => IsValid ? (HasWarnings ? "Warning" : "Valid") : "Invalid";
    }
}
