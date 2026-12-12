using System;

namespace SandevLibrary.FilesExtensions.Excel.Attributes
{
    /// <summary>
    /// Defines the Excel header name and optional aliases for a model property.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class ExcelColumnAttribute : Attribute
    {
        public ExcelColumnAttribute(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Column name is required.", nameof(name));

            Name = name;
        }

        /// <summary>Primary Excel header name.</summary>
        public string Name { get; }

        /// <summary>Alternative header names accepted during import.</summary>
        public string[] Aliases { get; set; } = Array.Empty<string>();

        /// <summary>Indicates whether a value is required for this property.</summary>
        public bool Required { get; set; }

        /// <summary>Zero-based order used when exporting model properties.</summary>
        public int Order { get; set; } = int.MaxValue;
    }
}
