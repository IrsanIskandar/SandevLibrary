using System;

namespace SandevLibrary.FilesExtensions.Excel.Formatting
{
    /// <summary>
    /// Defines formatting and display behavior for one exported worksheet column.
    /// ColumnName must match the exported header; an Excel column letter (A, B, AA)
    /// can also be supplied.
    /// </summary>
    public sealed class ExcelColumnStyle
    {
        /// <summary>Exported header name or Excel column letter.</summary>
        public string ColumnName { get; set; } = string.Empty;

        /// <summary>Excel number format, for example #,##0.00 or dd/MM/yyyy.</summary>
        public string? NumberFormat { get; set; }

        /// <summary>Explicit column width. When null, AutoFitColumns may determine the width.</summary>
        public double? Width { get; set; }

        /// <summary>Minimum width applied after auto-fit.</summary>
        public double? MinimumWidth { get; set; }

        /// <summary>Maximum width applied after auto-fit.</summary>
        public double? MaximumWidth { get; set; }

        /// <summary>Hide the worksheet column.</summary>
        public bool Hidden { get; set; }

        /// <summary>Wrap text in data cells.</summary>
        public bool? WrapText { get; set; }

        /// <summary>Optional HTML color, for example #FFFFFF.</summary>
        public string? BackgroundColor { get; set; }

        /// <summary>Optional HTML font color, for example #333333.</summary>
        public string? FontColor { get; set; }

        public bool? Bold { get; set; }
        public bool? Italic { get; set; }

        /// <summary>Left, Center, Right, Justify, Distributed, or CenterContinuous.</summary>
        public string? HorizontalAlignment { get; set; }

        /// <summary>Top, Center, Bottom, Justify, or Distributed.</summary>
        public string? VerticalAlignment { get; set; }

        /// <summary>
        /// Sets whether cells in this column are locked when worksheet protection is enabled.
        /// Null keeps the default protection state.
        /// </summary>
        public bool? Locked { get; set; }
    }
}
