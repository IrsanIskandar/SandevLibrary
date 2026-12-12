namespace SandevLibrary.FilesExtensions.Excel.Formatting
{
    /// <summary>Common style settings for generated workbooks.</summary>
    public sealed class ExcelStyleOptions
    {
        public string HeaderBackgroundColor { get; set; } = "#1F4E78";
        public string HeaderFontColor { get; set; } = "#FFFFFF";
        public bool HeaderBold { get; set; } = true;
        public double HeaderFontSize { get; set; } = 11;
        public bool HeaderWrapText { get; set; } = true;
        public bool ApplyThinBorders { get; set; } = true;
        public double? DefaultRowHeight { get; set; }

        /// <summary>Optional default minimum width after auto-fit.</summary>
        public double? MinimumColumnWidth { get; set; }

        /// <summary>Optional default maximum width after auto-fit.</summary>
        public double? MaximumColumnWidth { get; set; }

        /// <summary>Optional horizontal alignment for the header: Left, Center, or Right.</summary>
        public string? HeaderHorizontalAlignment { get; set; } = "Center";
    }
}
