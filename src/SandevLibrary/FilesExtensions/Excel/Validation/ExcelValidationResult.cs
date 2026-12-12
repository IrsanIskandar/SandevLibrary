using System.Collections.Generic;

namespace SandevLibrary.FilesExtensions.Excel.Validation
{
    public sealed class ExcelValidationResult
    {
        public bool IsValid => Details.Count == 0 && Errors.Count == 0;
        public IList<string> Errors { get; } = new List<string>();
        public IList<ExcelValidationError> Details { get; } = new List<ExcelValidationError>();

        public void AddError(string message) => AddError(message, null, "CUSTOM_VALIDATION");

        public void AddError(string message, string? propertyName, string code)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            Errors.Add(message);
            Details.Add(new ExcelValidationError
            {
                PropertyName = propertyName,
                Code = string.IsNullOrWhiteSpace(code) ? "CUSTOM_VALIDATION" : code,
                Message = message
            });
        }

        public void AddRange(ExcelValidationResult other)
        {
            if (other == null)
                return;

            foreach (ExcelValidationError detail in other.Details)
                AddError(detail.Message, detail.PropertyName, detail.Code);

            if (other.Details.Count == 0)
                foreach (string message in other.Errors)
                    AddError(message);
        }
    }

    public sealed class ExcelValidationError
    {
        public string? PropertyName { get; init; }
        public string Code { get; init; } = "CUSTOM_VALIDATION";
        public string Message { get; init; } = string.Empty;
    }
}
