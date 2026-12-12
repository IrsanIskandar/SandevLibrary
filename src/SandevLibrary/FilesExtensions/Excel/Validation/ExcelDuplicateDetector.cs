using SandevLibrary.FilesExtensions.Excel.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace SandevLibrary.FilesExtensions.Excel.Validation
{
    /// <summary>
    /// Detects duplicate model keys within one import operation.
    /// Create one detector per workbook import and call Check for each mapped row.
    /// </summary>
    internal sealed class ExcelDuplicateDetector<T>
    {
        private readonly ExcelDuplicateDetectionOptions _options;
        private readonly PropertyInfo[] _keyProperties;
        private readonly Dictionary<string, int> _firstSeenRows;

        /// <summary>Creates a detector using the supplied duplicate configuration.</summary>
        public ExcelDuplicateDetector(ExcelDuplicateDetectionOptions? options = null)
        {
            _options = options ?? new ExcelDuplicateDetectionOptions();

            _firstSeenRows = new Dictionary<string, int>(
                _options.IgnoreCase
                    ? StringComparer.OrdinalIgnoreCase
                    : StringComparer.Ordinal);

            if (!_options.Enabled)
            {
                _keyProperties = Array.Empty<PropertyInfo>();
                return;
            }

            var properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var resolved = new List<PropertyInfo>();

            foreach (string propertyName in _options.KeyProperties)
            {
                if (string.IsNullOrWhiteSpace(propertyName))
                    throw new ArgumentException("Duplicate key property names cannot be empty.");

                PropertyInfo? property = properties.FirstOrDefault(p =>
                    p.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase) &&
                    p.CanRead &&
                    p.GetIndexParameters().Length == 0);

                if (property == null)
                {
                    throw new ArgumentException(
                        $"Duplicate key property '{propertyName}' was not found or is not readable on {typeof(T).Name}.");
                }

                resolved.Add(property);
            }

            if (resolved.Count != resolved.Select(p => p.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count())
                throw new ArgumentException("Duplicate key properties must be unique.");

            _keyProperties = resolved.ToArray();
        }

        /// <summary>True when duplicate detection has been configured.</summary>
        public bool IsEnabled => _keyProperties.Length > 0;

        /// <summary>
        /// Checks a model key. Returns true for the first occurrence and false for a duplicate.
        /// On duplicates, firstOccurrenceRow receives the Excel row of the first record.
        /// </summary>
        public bool Check(T item, int excelRowNumber, out int? firstOccurrenceRow)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            firstOccurrenceRow = null;

            if (!IsEnabled)
                return true;

            string key = BuildKey(item);

            if (_options.IgnoreEmptyKeys && IsEmptyKey(item))
                return true;

            if (_firstSeenRows.TryGetValue(key, out int existingRow))
            {
                firstOccurrenceRow = existingRow;
                return false;
            }

            _firstSeenRows.Add(key, excelRowNumber);
            return true;
        }

        private string BuildKey(T item)
        {
            var builder = new StringBuilder();

            foreach (PropertyInfo property in _keyProperties)
            {
                object? value = property.GetValue(item);
                string text = FormatValue(value);

                // Length-prefix encoding avoids collisions caused by delimiter characters.
                builder.Append(text.Length.ToString(CultureInfo.InvariantCulture));
                builder.Append(':');
                builder.Append(text);
                builder.Append('|');
            }

            return builder.ToString();
        }

        private bool IsEmptyKey(T item)
        {
            return _keyProperties.All(property =>
            {
                object? value = property.GetValue(item);

                return value == null ||
                       (value is string text && string.IsNullOrWhiteSpace(text));
            });
        }

        private string FormatValue(object? value)
        {
            if (value == null)
                return "<NULL>";

            if (value is string text)
            {
                if (_options.TrimStringValues)
                    text = text.Trim();

                return text;
            }

            if (value is DateTime dateTime)
                return dateTime.ToString("O", CultureInfo.InvariantCulture);

            if (value is DateTimeOffset dateTimeOffset)
                return dateTimeOffset.ToString("O", CultureInfo.InvariantCulture);

            if (value is IFormattable formattable)
                return formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty;

            return value.ToString() ?? string.Empty;
        }
    }
}
