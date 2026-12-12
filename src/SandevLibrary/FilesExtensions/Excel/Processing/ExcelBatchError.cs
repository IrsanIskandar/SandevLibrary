namespace SandevLibrary.FilesExtensions.Excel.Processing
{
    /// <summary>Describes one batch callback failure.</summary>
    public sealed class ExcelBatchError
    {
        public int BatchNumber { get; init; }
        public int FirstItemNumber { get; init; }
        public int ItemCount { get; init; }
        public string Message { get; init; } = string.Empty;
        public string ExceptionType { get; init; } = string.Empty;
    }
}
