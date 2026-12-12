using System;

namespace SandevLibrary.FilesExtensions.Excel.Attributes
{
    /// <summary>
    /// Excludes a model property from Excel import and export.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class ExcelIgnoreAttribute : Attribute
    {
    }
}
