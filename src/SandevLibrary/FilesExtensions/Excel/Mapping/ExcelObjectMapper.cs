using SandevLibrary.FilesExtensions.Excel.Attributes;
using SandevLibrary.FilesExtensions.Excel.Options;
using SandevLibrary.FilesExtensions.Excel.Results;
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace SandevLibrary.FilesExtensions.Excel.Mapping
{
    /// <summary>
    /// Creates target model instances and assigns values from resolved Excel columns.
    /// This class performs mapping only; it does not access a database.
    /// </summary>
    internal static class ExcelObjectMapper
    {
        /// <summary>
        /// Maps one worksheet row to T.
        /// Required-value and conversion failures are appended to the supplied error list.
        /// </summary>
        public static T? Map<T>(
            IReadOnlyDictionary<int, PropertyInfo> columnMap,
            IReadOnlyList<object?> values,
            ExcelImportOptions options,
            int excelRowNumber,
            IList<ExcelImportError> errors)
        {
            if (columnMap == null)
                throw new ArgumentNullException(nameof(columnMap));

            if (values == null)
                throw new ArgumentNullException(nameof(values));

            if (options == null)
                throw new ArgumentNullException(nameof(options));

            if (errors == null)
                throw new ArgumentNullException(nameof(errors));

            object instance;

            try
            {
                instance = Activator.CreateInstance(typeof(T))
                    ?? throw new InvalidOperationException(
                        $"Could not create an instance of {typeof(T).FullName}.");
            }
            catch (Exception exception)
            {
                errors.Add(new ExcelImportError
                {
                    RowNumber = excelRowNumber,
                    Code = "MODEL_CREATE_FAILED",
                    Message =
                        $"Cannot create model '{typeof(T).Name}'. " +
                        $"A public parameterless constructor may be required. {exception.Message}"
                });

                return default;
            }

            foreach (KeyValuePair<int, PropertyInfo> entry in columnMap)
            {
                int sourceIndex = entry.Key;
                PropertyInfo property = entry.Value;

                if (sourceIndex < 0 || sourceIndex >= values.Count)
                    continue;

                object? rawValue = values[sourceIndex];
                ExcelColumnMapping? explicitMapping = options.Columns.FirstOrDefault(mapping =>
                    mapping.TargetProperty.Equals(
                        property.Name, StringComparison.OrdinalIgnoreCase));

                ExcelColumnAttribute? attribute =
                    property.GetCustomAttribute<ExcelColumnAttribute>(inherit: true);
                RequiredAttribute? requiredAttribute =
                    property.GetCustomAttribute<RequiredAttribute>(inherit: true);

                bool isBlank = IsBlank(rawValue);

                if (isBlank)
                {
                    if (explicitMapping?.DefaultValue != null)
                    {
                        TryAssign(
                            instance,
                            property,
                            explicitMapping.DefaultValue,
                            options,
                            excelRowNumber,
                            errors);
                    }
                    else if (explicitMapping?.Required == true ||
                             attribute?.Required == true ||
                             requiredAttribute != null)
                    {
                        errors.Add(new ExcelImportError
                        {
                            RowNumber = excelRowNumber,
                            ColumnName = attribute?.Name ?? property.Name,
                            Code = "REQUIRED_VALUE",
                            Message = $"A value is required for '{property.Name}'.",
                            RawValue = rawValue == null ? null : Convert.ToString(rawValue, options.Culture)
                        });
                    }

                    continue;
                }

                TryAssign(
                    instance,
                    property,
                    rawValue,
                    options,
                    excelRowNumber,
                    errors);
            }

            return (T)instance;
        }

        private static bool IsBlank(object? value)
        {
            return value == null ||
                   value == DBNull.Value ||
                   (value is string text && string.IsNullOrWhiteSpace(text));
        }

        private static void TryAssign(
            object instance,
            PropertyInfo property,
            object? rawValue,
            ExcelImportOptions options,
            int excelRowNumber,
            IList<ExcelImportError> errors)
        {
            try
            {
                object? converted = ExcelTypeConverter.ConvertTo(
                    rawValue,
                    property.PropertyType,
                    options.Culture);

                property.SetValue(instance, converted);
            }
            catch (Exception exception)
            {
                Exception actualException = exception is TargetInvocationException invocation &&
                                            invocation.InnerException != null
                    ? invocation.InnerException
                    : exception;

                errors.Add(new ExcelImportError
                {
                    RowNumber = excelRowNumber,
                    ColumnName = property.Name,
                    Code = "VALUE_CONVERSION_FAILED",
                    RawValue = FormatRawValue(rawValue, options.Culture),
                    Message =
                        $"Cannot assign the value to '{property.Name}'. " +
                        actualException.Message
                });
            }
        }

        private static string? FormatRawValue(object? value, CultureInfo culture)
        {
            if (value == null || value == DBNull.Value)
                return null;

            return Convert.ToString(value, culture);
        }
    }
}
