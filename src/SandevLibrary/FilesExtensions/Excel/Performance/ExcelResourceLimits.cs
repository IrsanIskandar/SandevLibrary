namespace SandevLibrary.FilesExtensions.Excel.Performance
{
    /// <summary>Resource limits applied before and during workbook processing.</summary>
    public sealed class ExcelResourceLimits
    {
        /// <summary>Maximum compressed input file size. Null disables this limit.</summary>
        public long? MaxFileSizeBytes { get; set; } = 50L * 1024 * 1024;

        /// <summary>Maximum non-empty data rows processed from one worksheet.</summary>
        public int MaxRows { get; set; } = 1_000_000;

        /// <summary>Maximum columns read from one worksheet.</summary>
        public int MaxColumns { get; set; } = 16_384;

        /// <summary>Maximum worksheets opened from one workbook.</summary>
        public int MaxWorksheets { get; set; } = 100;

        /// <summary>Maximum total cells processed in one worksheet import.</summary>
        public long MaxCells { get; set; } = 10_000_000;

        /// <summary>Maximum errors retained in an import result. Zero means retain none.</summary>
        public int MaxRetainedErrors { get; set; } = 1_000;

        /// <summary>Maximum warnings retained in an import result. Zero means retain none.</summary>
        public int MaxRetainedWarnings { get; set; } = 500;

        /// <summary>Maximum structured batch errors retained. Zero means retain none.</summary>
        public int MaxRetainedBatchErrors { get; set; } = 500;
    }
}
