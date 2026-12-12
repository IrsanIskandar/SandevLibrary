using SandevLibrary.FilesExtensions.Excel.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SandevLibrary.FilesExtensions.Excel.Validation
{
    /// <summary>
    /// Runs built-in DataAnnotations and application-provided row validation.
    /// The engine does not access a database or persist imported data.
    /// </summary>
    internal static class ExcelRowValidationEngine
    {
        /// <summary>
        /// Validates one mapped model using DataAnnotations and an optional custom validator.
        /// Exceptions thrown by a custom validator are converted to validation errors.
        /// </summary>
        public static ExcelValidationResult Validate<T>(
            T item,
            int excelRowNumber,
            ExcelImportOptions options,
            IExcelRowValidator<T>? customValidator = null)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            var result = new ExcelValidationResult();

            if (item == null)
            {
                result.AddError(
                    "The mapped model is null.",
                    null,
                    "MODEL_IS_NULL");

                return result;
            }

            if (options.EnableDataAnnotationsValidation)
                ValidateDataAnnotations(item!, result);

            if (customValidator != null)
            {
                try
                {
                    ExcelValidationResult? customResult =
                        customValidator.Validate(item, excelRowNumber);

                    if (customResult != null)
                        result.AddRange(customResult);
                }
                catch (Exception exception)
                {
                    result.AddError(
                        $"Custom validator failed: {exception.Message}",
                        null,
                        "CUSTOM_VALIDATOR_EXCEPTION");
                }
            }

            return result;
        }

        private static void ValidateDataAnnotations(
            object item,
            ExcelValidationResult result)
        {
            var validationContext = new ValidationContext(item);
            var validationResults = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                item,
                validationContext,
                validationResults,
                validateAllProperties: true);

            if (isValid)
                return;

            foreach (ValidationResult validationResult in validationResults)
            {
                string? propertyName = validationResult.MemberNames.FirstOrDefault();
                string message = validationResult.ErrorMessage
                    ?? "The value did not pass validation.";

                result.AddError(
                    message,
                    propertyName,
                    "DATA_ANNOTATION_VALIDATION");
            }
        }
    }
}
