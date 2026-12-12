using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Results
{
    /// <summary>Contains valid records, row previews, counts, errors, and warnings.</summary>
    public sealed class ExcelImportResult<T>
    {
        public IList<T> Data { get; init; } = new List<T>();
        public IList<ExcelImportRow<T>> Rows { get; init; } = new List<ExcelImportRow<T>>();
        public int TotalRows { get; set; }
        public int SuccessRows { get; set; }
        public int FailedRows { get; set; }
        public int WarningRows { get; set; }
        public bool IsTruncated { get; set; }
        public int OmittedErrorCount { get; set; }
        public int OmittedWarningCount { get; set; }
        public bool IsSuccess =>
            FailedRows == 0 &&
            Errors.Count == 0 &&
            OmittedErrorCount == 0 &&
            !IsTruncated;

        public bool HasData => Data.Count > 0;
        public bool HasErrors => FailedRows > 0 || Errors.Count > 0 || OmittedErrorCount > 0;
        public IList<ExcelImportError> Errors { get; init; } = new List<ExcelImportError>();
        public IList<ExcelImportWarning> Warnings { get; init; } = new List<ExcelImportWarning>();
    }
}
