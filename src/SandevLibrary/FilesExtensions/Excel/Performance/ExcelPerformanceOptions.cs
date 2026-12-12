namespace SandevLibrary.FilesExtensions.Excel.Performance
{
    /// <summary>Controls memory use and safeguards for workbook processing.</summary>
    public sealed class ExcelPerformanceOptions
    {
        public ExcelResourceLimits ResourceLimits { get; set; } = new ExcelResourceLimits();

        /// <summary>Pre-allocates small row collections where a reliable size is known.</summary>
        public bool PreSizeCollections { get; set; } = true;

        /// <summary>Allows worksheet auto-fit. Disable for large exports to reduce processing time.</summary>
        public bool AdjustColumnsToContents { get; set; } = true;

        /// <summary>Retain row-level preview objects in normal Import&lt;T&gt; results.</summary>
        public bool RetainImportRowDetails { get; set; }

        /// <summary>Default batch size used by streaming-to-callback import overloads.</summary>
        public int ImportBatchSize { get; set; } = 500;

    }
}
