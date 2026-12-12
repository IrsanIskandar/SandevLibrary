using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Options
{
    /// <summary>
    /// Configures duplicate detection within the current import operation.
    /// Duplicate checks use one or more public model property names.
    /// </summary>
    public sealed class ExcelDuplicateDetectionOptions
    {
        /// <summary>
        /// Model property names used to build the duplicate key.
        /// Use multiple properties for a composite key.
        /// Example: ItemCode + BatchNo + ExpireDate.
        /// </summary>
        public IList<string> KeyProperties { get; set; } = new List<string>();

        /// <summary>Compare string key values without case sensitivity.</summary>
        public bool IgnoreCase { get; set; } = true;

        /// <summary>Trim leading and trailing whitespace from string key values.</summary>
        public bool TrimStringValues { get; set; } = true;

        /// <summary>
        /// Ignore records whose complete duplicate key is empty.
        /// When false, empty keys are compared like other keys.
        /// </summary>
        public bool IgnoreEmptyKeys { get; set; } = true;

        /// <summary>Whether duplicate detection is enabled.</summary>
        public bool Enabled => KeyProperties.Count > 0;
    }
}
