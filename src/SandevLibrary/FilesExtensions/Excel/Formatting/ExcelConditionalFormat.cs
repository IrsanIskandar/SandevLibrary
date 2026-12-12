namespace SandevLibrary.FilesExtensions.Excel.Formatting
{
    /// <summary>
    /// Describes a conditional-formatting rule applied to data cells in an exported column.
    /// Supported operators: Equals, NotEquals, GreaterThan, GreaterThanOrEqual,
    /// LessThan, LessThanOrEqual, Between, NotBetween, Contains, NotContains,
    /// StartsWith, and EndsWith.
    /// </summary>
    public sealed class ExcelConditionalFormat
    {
        /// <summary>Exported header name or Excel column letter.</summary>
        public string ColumnName { get; set; } = string.Empty;

        /// <summary>Conditional operator. See the class summary for supported values.</summary>
        public string Operator { get; set; } = "Equals";

        /// <summary>Comparison value. For Between and NotBetween, this is the lower bound.</summary>
        public string Value { get; set; } = string.Empty;

        /// <summary>Upper bound for Between and NotBetween.</summary>
        public string? ValueTo { get; set; }

        public string? BackgroundColor { get; set; }
        public string? FontColor { get; set; }
    }
}
