using System;
using System.ComponentModel;
using System.Globalization;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Common CLR conversion helpers for values returned by ADO.NET providers.
/// Dapper already performs its own conversions; use this helper for custom
/// mapping code and provider-specific values.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Advanced)]
public static class DapperTypeConverter
{
    public static T? ConvertTo<T>(object? value)
    {
        object? converted = ConvertTo(value, typeof(T));
        return converted is null ? default : (T)converted;
    }

    public static object? ConvertTo(object? value, Type destinationType)
    {
        ArgumentNullException.ThrowIfNull(destinationType);

        Type targetType = Nullable.GetUnderlyingType(destinationType) ?? destinationType;

        if (value is null || value is DBNull)
        {
            if (destinationType.IsValueType && Nullable.GetUnderlyingType(destinationType) is null)
                return Activator.CreateInstance(destinationType);

            return null;
        }

        if (targetType.IsInstanceOfType(value))
            return value;

        if (targetType.IsEnum)
        {
            if (value is string enumText)
                return Enum.Parse(targetType, enumText, ignoreCase: true);

            object enumValue = Convert.ChangeType(
                value, Enum.GetUnderlyingType(targetType), CultureInfo.InvariantCulture);

            return Enum.ToObject(targetType, enumValue);
        }

        if (targetType == typeof(Guid))
            return value is byte[] bytes
                ? new Guid(bytes)
                : Guid.Parse(Convert.ToString(value, CultureInfo.InvariantCulture)!);

        if (targetType == typeof(DateOnly))
        {
            if (value is DateTime dateTime)
                return DateOnly.FromDateTime(dateTime);

            return DateOnly.Parse(
                Convert.ToString(value, CultureInfo.InvariantCulture)!,
                CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(TimeOnly))
        {
            if (value is TimeSpan timeSpan)
                return TimeOnly.FromTimeSpan(timeSpan);

            if (value is DateTime timeDateTime)
                return TimeOnly.FromDateTime(timeDateTime);

            return TimeOnly.Parse(
                Convert.ToString(value, CultureInfo.InvariantCulture)!,
                CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(string))
            return Convert.ToString(value, CultureInfo.InvariantCulture);

        TypeConverter converter = TypeDescriptor.GetConverter(targetType);
        if (converter.CanConvertFrom(value.GetType()))
            return converter.ConvertFrom(null, CultureInfo.InvariantCulture, value);

        return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
    }
}
