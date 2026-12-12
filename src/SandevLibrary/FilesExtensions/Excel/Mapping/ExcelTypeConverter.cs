using System;
using System.ComponentModel;
using System.Globalization;

namespace SandevLibrary.FilesExtensions.Excel.Mapping
{
    /// <summary>
    /// Converts raw Excel values into CLR property types.
    /// Conversion is culture-aware and supports nullable types and common HIS data types.
    /// </summary>
    internal static class ExcelTypeConverter
    {
        /// <summary>
        /// Converts a source value to the requested target type.
        /// Returns null for blank values assigned to reference or nullable types.
        /// Throws a conversion exception when the value cannot be represented by the target type.
        /// </summary>
        public static object? ConvertTo(
            object? value,
            Type targetType,
            CultureInfo? culture = null)
        {
            if (targetType == null)
                throw new ArgumentNullException(nameof(targetType));

            culture ??= CultureInfo.InvariantCulture;

            Type effectiveType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (value == null || value == DBNull.Value ||
                (value is string blank && string.IsNullOrWhiteSpace(blank)))
            {
                if (!targetType.IsValueType || Nullable.GetUnderlyingType(targetType) != null)
                    return null;

                throw new InvalidCastException(
                    $"A blank value cannot be assigned to non-nullable type '{targetType.Name}'.");
            }

            if (effectiveType == typeof(object))
                return value;

            if (effectiveType.IsInstanceOfType(value))
                return value;

            if (effectiveType == typeof(string))
                return Convert.ToString(value, culture);

            if (effectiveType == typeof(Guid))
                return value is Guid guid ? guid : Guid.Parse(Convert.ToString(value, culture)!);

            if (effectiveType == typeof(DateTime))
                return ConvertToDateTime(value, culture);

            if (effectiveType == typeof(DateOnly))
                return ConvertToDateOnly(value, culture);

            if (effectiveType == typeof(TimeOnly))
                return ConvertToTimeOnly(value, culture);

            if (effectiveType == typeof(TimeSpan))
                return ConvertToTimeSpan(value, culture);

            if (effectiveType == typeof(DateTimeOffset))
                return ConvertToDateTimeOffset(value, culture);

            if (effectiveType == typeof(bool))
                return ConvertToBoolean(value, culture);

            if (effectiveType == typeof(char))
                return ConvertToChar(value, culture);

            if (effectiveType.IsEnum)
                return ConvertToEnum(value, effectiveType, culture);

            if (effectiveType == typeof(byte[]))
                return ConvertToByteArray(value, culture);

            TypeConverter converter = TypeDescriptor.GetConverter(effectiveType);
            if (converter.CanConvertFrom(value.GetType()))
                return converter.ConvertFrom(null, culture, value);

            return Convert.ChangeType(value, effectiveType, culture);
        }

        private static DateTime ConvertToDateTime(object value, CultureInfo culture)
        {
            if (value is DateTime dateTime)
                return dateTime;

            if (value is double number)
                return DateTime.FromOADate(number);

            if (value is decimal decimalNumber)
                return DateTime.FromOADate((double)decimalNumber);

            if (value is DateOnly dateOnly)
                return dateOnly.ToDateTime(TimeOnly.MinValue);

            return DateTime.Parse(
                Convert.ToString(value, culture)!,
                culture,
                DateTimeStyles.AllowWhiteSpaces);
        }

        private static DateOnly ConvertToDateOnly(object value, CultureInfo culture)
        {
            if (value is DateOnly dateOnly)
                return dateOnly;

            if (value is DateTime dateTime)
                return DateOnly.FromDateTime(dateTime);

            if (value is double number)
                return DateOnly.FromDateTime(DateTime.FromOADate(number));

            return DateOnly.Parse(Convert.ToString(value, culture)!, culture);
        }

        private static TimeOnly ConvertToTimeOnly(object value, CultureInfo culture)
        {
            if (value is TimeOnly timeOnly)
                return timeOnly;

            if (value is DateTime dateTime)
                return TimeOnly.FromDateTime(dateTime);

            if (value is TimeSpan timeSpan)
                return TimeOnly.FromTimeSpan(timeSpan);

            return TimeOnly.Parse(Convert.ToString(value, culture)!, culture);
        }

        private static TimeSpan ConvertToTimeSpan(object value, CultureInfo culture)
        {
            if (value is TimeSpan timeSpan)
                return timeSpan;

            if (value is DateTime dateTime)
                return dateTime.TimeOfDay;

            if (value is double number)
                return TimeSpan.FromDays(number);

            return TimeSpan.Parse(Convert.ToString(value, culture)!, culture);
        }

        private static DateTimeOffset ConvertToDateTimeOffset(object value, CultureInfo culture)
        {
            if (value is DateTimeOffset dateTimeOffset)
                return dateTimeOffset;

            if (value is DateTime dateTime)
                return new DateTimeOffset(dateTime);

            return DateTimeOffset.Parse(
                Convert.ToString(value, culture)!,
                culture,
                DateTimeStyles.AllowWhiteSpaces);
        }

        private static bool ConvertToBoolean(object value, CultureInfo culture)
        {
            if (value is bool boolean)
                return boolean;

            string text = Convert.ToString(value, culture)!.Trim();

            if (text == "1" || text.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                text.Equals("y", StringComparison.OrdinalIgnoreCase) ||
                text.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                text.Equals("on", StringComparison.OrdinalIgnoreCase))
                return true;

            if (text == "0" || text.Equals("no", StringComparison.OrdinalIgnoreCase) ||
                text.Equals("n", StringComparison.OrdinalIgnoreCase) ||
                text.Equals("false", StringComparison.OrdinalIgnoreCase) ||
                text.Equals("off", StringComparison.OrdinalIgnoreCase))
                return false;

            return bool.Parse(text);
        }

        private static char ConvertToChar(object value, CultureInfo culture)
        {
            string text = Convert.ToString(value, culture) ?? string.Empty;

            if (text.Length != 1)
                throw new FormatException("The value must contain exactly one character.");

            return text[0];
        }

        private static object ConvertToEnum(
            object value,
            Type enumType,
            CultureInfo culture)
        {
            string text = Convert.ToString(value, culture)!.Trim();

            if (long.TryParse(text, NumberStyles.Integer, culture, out long numericValue))
                return Enum.ToObject(enumType, numericValue);

            return Enum.Parse(enumType, text, ignoreCase: true);
        }

        private static byte[] ConvertToByteArray(object value, CultureInfo culture)
        {
            if (value is byte[] bytes)
                return bytes;

            return Convert.FromBase64String(Convert.ToString(value, culture)!);
        }
    }
}
