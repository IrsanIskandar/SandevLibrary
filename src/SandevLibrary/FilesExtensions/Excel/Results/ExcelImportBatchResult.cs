using SandevLibrary.FilesExtensions.Excel.Processing;
using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Results
{
    /// <summary>
    /// Summary of importing a worksheet and forwarding valid models to batch callbacks.
    /// The result intentionally does not retain all imported model instances.
    /// </summary>
    public sealed class ExcelImportBatchResult
    {
        /// <summary>Rows considered by mapping and validation.</summary>
        public int TotalRows { get; set; }

        /// <summary>Rows that passed mapping and validation, before callback persistence.</summary>
        public int SuccessRows { get; set; }

        /// <summary>Rows rejected by mapping or validation.</summary>
        public int FailedRows { get; set; }

        /// <summary>Rows included in a batch callback attempt.</summary>
        public int ProcessedItems { get; set; }

        /// <summary>
        /// Rows in batches whose callback completed successfully. This does not guarantee
        /// database persistence unless the callback itself commits its transaction.
        /// </summary>
        public int CallbackSucceededRows { get; set; }

        /// <summary>
        /// Backward-compatible alias for CallbackSucceededRows. The callback may perform
        /// work other than database persistence.
        /// </summary>
        [System.Obsolete("Use CallbackSucceededRows. A successful callback does not guarantee database persistence.")]
        public int PersistedRows
        {
            get => CallbackSucceededRows;
            set => CallbackSucceededRows = value;
        }

        /// <summary>Valid model rows in batches whose callback failed.</summary>
        public int BatchFailedRows { get; set; }
        public int CompletedBatches { get; set; }
        public int FailedBatches { get; set; }
        public bool IsCancelled { get; set; }
        public bool IsTruncated { get; set; }
        public bool IsSourceCompleted { get; set; }

        public int OmittedErrorCount { get; set; }
        public int OmittedWarningCount { get; set; }
        public int OmittedBatchErrorCount { get; set; }

        public IList<ExcelImportError> Errors { get; } = new List<ExcelImportError>();
        public IList<ExcelImportWarning> Warnings { get; } = new List<ExcelImportWarning>();
        public IList<ExcelBatchError> BatchErrors { get; } = new List<ExcelBatchError>();

        public bool HasErrors => FailedRows > 0 || FailedBatches > 0;
        public bool IsSuccess => !HasErrors && !IsCancelled && !IsTruncated && IsSourceCompleted;
        public bool IsComplete => IsSourceCompleted && !IsCancelled && !IsTruncated;
    }
}
