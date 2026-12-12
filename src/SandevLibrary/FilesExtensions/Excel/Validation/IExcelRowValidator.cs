namespace SandevLibrary.FilesExtensions.Excel.Validation
{
    /// <summary>
    /// Provides application-specific validation for an imported model.
    /// Keep database access and persistence in the consuming application.
    /// </summary>
    public interface IExcelRowValidator<in T>
    {
        /// <summary>Validates one mapped record.</summary>
        ExcelValidationResult Validate(T item, int excelRowNumber);
    }
}
