using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Formatting
{
    /// <summary>Controls worksheet protection and editable columns/ranges.</summary>
    public sealed class ExcelCellProtection
    {
        /// <summary>Enables worksheet protection.</summary>
        public bool Enabled { get; set; }

        /// <summary>Optional worksheet protection password. This is not encryption for sensitive data.</summary>
        public string? Password { get; set; }

        /// <summary>Locks all used cells before applying unlocked columns and ranges.</summary>
        public bool LockAllCells { get; set; } = true;

        /// <summary>
        /// Header names or Excel column letters whose data cells should remain editable.
        /// Header cells are not unlocked by this setting.
        /// </summary>
        public IList<string> UnlockedColumns { get; set; } = new List<string>();

        /// <summary>
        /// Explicit worksheet ranges to unlock, for example C2:C500 or F2:G100.
        /// </summary>
        public IList<string> UnlockedRanges { get; set; } = new List<string>();
    }
}
