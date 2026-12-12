using ClosedXML.Excel;
using System;

namespace SandevLibrary.FilesExtensions.Excel.Formatting
{
    /// <summary>Applies the standard SandevLibrary header style.</summary>
    internal static class ExcelHeaderStyle
    {
        public static void Apply(IXLRange range, ExcelStyleOptions? options = null)
        {
            options ??= new ExcelStyleOptions();

            range.Style.Font.Bold = options.HeaderBold;
            range.Style.Font.FontSize = options.HeaderFontSize;
            range.Style.Font.FontColor = XLColor.FromHtml(options.HeaderFontColor);
            range.Style.Fill.BackgroundColor = XLColor.FromHtml(options.HeaderBackgroundColor);
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Alignment.WrapText = options.HeaderWrapText;

            if (!string.IsNullOrWhiteSpace(options.HeaderHorizontalAlignment) &&
                Enum.TryParse(options.HeaderHorizontalAlignment, true, out XLAlignmentHorizontalValues horizontal))
            {
                range.Style.Alignment.Horizontal = horizontal;
            }

            if (options.ApplyThinBorders)
            {
                range.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                range.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                range.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                range.Style.Border.RightBorder = XLBorderStyleValues.Thin;
            }
        }
    }
}
