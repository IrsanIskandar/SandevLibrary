using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Processing
{
    /// <summary>Aggregate outcome of a batch processing operation.</summary>
    public sealed class ExcelBatchResult
    {
        /// <summary>Total source item count, or -1 when the source count is not known in advance.</summary>
        public int TotalItems { get; set; } = -1;

        /// <summary>Items passed to a batch callback, including items in failed batches.</summary>
        public int ProcessedItems { get; set; }

        /// <summary>Items in batches whose callback completed successfully.</summary>
        public int SucceededItems { get; set; }

        /// <summary>Items in batches whose callback threw an exception.</summary>
        public int FailedItems { get; set; }

        public int CompletedBatches { get; set; }
        public int FailedBatches { get; set; }
        public bool IsCancelled { get; set; }

        /// <summary>True only when the source enumerable was consumed to completion.</summary>
        public bool IsSourceCompleted { get; set; }

        /// <summary>True when processing stopped early because a batch failed.</summary>
        public bool StoppedOnBatchError { get; set; }

        /// <summary>Number of error messages omitted because of configured retention limits.</summary>
        public int OmittedErrorCount { get; set; }

        /// <summary>Number of structured batch errors omitted because of configured retention limits.</summary>
        public int OmittedBatchErrorCount { get; set; }

        /// <summary>Backward-compatible readable error messages.</summary>
        public IList<string> Errors { get; } = new List<string>();

        /// <summary>Structured details for failed batches.</summary>
        public IList<ExcelBatchError> BatchErrors { get; } = new List<ExcelBatchError>();

        public bool IsSuccess => FailedBatches == 0 && !IsCancelled && IsSourceCompleted;
        public bool HasErrors => FailedBatches > 0;
        public bool IsComplete => IsSourceCompleted && !IsCancelled;
    }
}
