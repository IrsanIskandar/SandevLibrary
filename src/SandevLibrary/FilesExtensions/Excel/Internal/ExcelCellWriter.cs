using ClosedXML.Excel;
using System;
using System.Globalization;

namespace SandevLibrary.FilesExtensions.Excel.Internal
{
    /// <summary>Writes CLR values to ClosedXML cells.</summary>
    internal static class ExcelCellWriter
    {
        public static void Write(
            IXLCell cell,
            object? value,
            CultureInfo culture,
            string dateFormat,
            string timeFormat = "HH:mm:ss")
        {
            if (value == null || value == DBNull.Value)
            {
                cell.Clear(XLClearOptions.Contents);
                return;
            }

            switch (value)
            {
                case string text:
                    cell.Value = text;
                    break;
                case char character:
                    cell.Value = character.ToString();
                    break;
                case bool boolean:
                    cell.Value = boolean;
                    break;
                case DateTime dateTime:
                    cell.Value = dateTime;
                    cell.Style.DateFormat.Format = dateFormat;
                    break;
                case DateTimeOffset dateTimeOffset:
                    // Excel cells do not retain an offset. ISO-8601 text preserves it.
                    cell.Value = dateTimeOffset.ToString("O", CultureInfo.InvariantCulture);
                    break;
                case DateOnly dateOnly:
                    cell.Value = dateOnly.ToDateTime(TimeOnly.MinValue);
                    cell.Style.DateFormat.Format = dateFormat;
                    break;
                case TimeOnly timeOnly:
                    cell.Value = timeOnly.ToTimeSpan();
                    cell.Style.DateFormat.Format = timeFormat;
                    break;
                case TimeSpan timeSpan:
                    cell.Value = timeSpan;
                    cell.Style.DateFormat.Format = timeFormat;
                    break;
                case byte[] bytes:
                    cell.Value = Convert.ToBase64String(bytes);
                    break;
                case Guid guid:
                    cell.Value = guid.ToString();
                    break;
                case Enum enumValue:
                    cell.Value = enumValue.ToString();
                    break;
                case decimal decimalValue:
                    // Excel numeric cells have approximately 15 significant digits.
                    cell.Value = Convert.ToDouble(decimalValue, culture);
                    break;
                case byte or sbyte or short or ushort or int or uint or long or ulong
                    or float or double:
                    cell.Value = Convert.ToDouble(value, culture);
                    break;
                default:
                    cell.Value = Convert.ToString(value, culture) ?? string.Empty;
                    break;
            }
        }
    }
}
