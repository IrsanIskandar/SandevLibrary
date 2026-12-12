using System;

namespace SandevLibrary.FilesExtensions.Excel.Attributes
{
    /// <summary>
    /// Specifies an Excel number format for a model property during export.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class ExcelFormatAttribute : Attribute
    {
        public ExcelFormatAttribute(string format)
        {
            Format = format ?? throw new ArgumentNullException(nameof(format));
        }

        /// <summary>Excel number format string, for example dd/MM/yyyy.</summary>
        public string Format { get; }
    }
}
