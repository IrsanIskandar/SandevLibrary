using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Templates
{
    /// <summary>Describes one generated template column.</summary>
    public sealed class ExcelTemplateColumn
    {
        public string PropertyName { get; set; } = string.Empty;
        public string HeaderName { get; set; } = string.Empty;
        public bool Required { get; set; }
        public int Order { get; set; }
        public string? NumberFormat { get; set; }
        public string? Description { get; set; }
        public object? SampleValue { get; set; }
        public IList<string> DropdownItems { get; set; } = new List<string>();
    }
}
