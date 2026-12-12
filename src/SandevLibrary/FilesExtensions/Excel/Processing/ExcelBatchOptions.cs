namespace SandevLibrary.FilesExtensions.Excel.Processing
{
    /// <summary>Controls batch size, failure behavior, and diagnostic retention.</summary>
    public sealed class ExcelBatchOptions
    {
        /// <summary>Maximum number of items passed to one batch callback.</summary>
        public int BatchSize { get; set; } = 500;

        /// <summary>
        /// When true, stop after the first failed batch. When false, continue with later batches.
        /// A failed batch is not automatically retried.
        /// </summary>
        public bool StopOnBatchError { get; set; } = true;

        /// <summary>Maximum number of readable error messages retained.</summary>
        public int MaxRetainedErrors { get; set; } = 1000;

        /// <summary>Maximum number of structured batch errors retained.</summary>
        public int MaxRetainedBatchErrors { get; set; } = 500;

        /// <summary>Import progress reporting interval in worksheet rows. Zero disables interval reports.</summary>
        public int ProgressIntervalRows { get; set; } = 250;
    }
}
