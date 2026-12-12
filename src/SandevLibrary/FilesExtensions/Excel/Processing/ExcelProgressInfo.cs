namespace SandevLibrary.FilesExtensions.Excel.Processing
{
    /// <summary>Progress information emitted during batch processing.</summary>
    public sealed class ExcelProgressInfo
    {
        public int ProcessedItems { get; init; }
        public int TotalItems { get; init; } = -1;
        public int CompletedBatches { get; init; }
        public int FailedBatches { get; init; }
        public int TotalBatches { get; init; } = -1;
        public int CurrentBatchNumber { get; init; }
        public int SucceededItems { get; init; }
        public int FailedItems { get; init; }

        public bool HasKnownTotal => TotalItems >= 0;

        /// <summary>
        /// Returns a percentage from 0 to 100. A known empty workload is considered 100% complete.
        /// </summary>
        public double Percentage
        {
            get
            {
                if (TotalItems < 0)
                    return 0d;

                if (TotalItems == 0)
                    return 100d;

                double percentage = (double)ProcessedItems / TotalItems * 100d;
                return percentage < 0d ? 0d : percentage > 100d ? 100d : percentage;
            }
        }
    }
}
