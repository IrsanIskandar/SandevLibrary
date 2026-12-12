using System;
using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Options
{
    /// <summary>
    /// Maps a source Excel header to a writable property on the target model.
    /// Explicit mappings take precedence over attribute and property-name matching.
    /// </summary>
    public sealed class ExcelColumnMapping
    {
        /// <summary>
        /// Primary source header. When the workbook has no header row, use the
        /// Excel column letter (for example, A or BC).
        /// </summary>
        public string SourceColumn { get; set; } = string.Empty;

        /// <summary>Name of the target writable property on the model.</summary>
        public string TargetProperty { get; set; } = string.Empty;

        /// <summary>Additional accepted source header names.</summary>
        public IList<string> Aliases { get; set; } = new List<string>();

        /// <summary>Whether the source column must exist and contain a value.</summary>
        public bool Required { get; set; }

        /// <summary>
        /// Value assigned when the source cell is blank. The value is converted
        /// to the target property type using ExcelTypeConverter.
        /// </summary>
        public object? DefaultValue { get; set; }
    }
}
