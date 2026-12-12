using SandevLibrary.FilesExtensions.Excel.Attributes;
using SandevLibrary.FilesExtensions.Excel.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SandevLibrary.FilesExtensions.Excel.Mapping
{
    /// <summary>
    /// Resolves worksheet headers to writable properties on a target model.
    /// Resolution order: explicit options mapping, ExcelColumn attribute, property name.
    /// </summary>
    internal static class ExcelColumnResolver
    {
        /// <summary>
        /// Builds a zero-based source-column-index to target-property map.
        /// Unmatched worksheet columns are ignored. Ambiguous or conflicting mappings
        /// throw an InvalidOperationException instead of silently assigning the wrong property.
        /// </summary>
        public static IReadOnlyDictionary<int, PropertyInfo> Resolve<T>(
            IReadOnlyList<string> headers,
            ExcelImportOptions options)
        {
            if (headers == null)
                throw new ArgumentNullException(nameof(headers));

            if (options == null)
                throw new ArgumentNullException(nameof(options));

            if (options.Columns == null)
                throw new ArgumentException("Import column mappings cannot be null.", nameof(options));

            PropertyInfo[] properties = GetWritableProperties(typeof(T));
            var propertyByName = properties.ToDictionary(
                p => p.Name,
                p => p,
                StringComparer.OrdinalIgnoreCase);

            ValidateExplicitMappings(options, propertyByName);

            var normalizedHeaders = new Dictionary<string, int>(StringComparer.Ordinal);
            var result = new Dictionary<int, PropertyInfo>();
            var mappedProperties = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int columnIndex = 0; columnIndex < headers.Count; columnIndex++)
            {
                string header = Normalize(headers[columnIndex]);

                if (header.Length == 0)
                    continue;

                if (normalizedHeaders.TryGetValue(header, out int previousIndex))
                {
                    throw new InvalidOperationException(
                        $"Duplicate Excel header '{headers[columnIndex]}' was found in columns " +
                        $"{previousIndex + 1} and {columnIndex + 1}.");
                }

                normalizedHeaders.Add(header, columnIndex);

                PropertyInfo? property = ResolveExplicitMapping(
                    header, options.Columns, propertyByName);

                property ??= ResolveAttributeOrPropertyName(header, properties);

                if (property == null)
                    continue;

                if (mappedProperties.TryGetValue(property.Name, out int existingColumn))
                {
                    throw new InvalidOperationException(
                        $"Multiple Excel columns map to property '{property.Name}' " +
                        $"(columns {existingColumn + 1} and {columnIndex + 1}).");
                }

                mappedProperties.Add(property.Name, columnIndex);
                result.Add(columnIndex, property);
            }

            return result;
        }

        /// <summary>
        /// Normalizes a header for case- and whitespace-insensitive comparison.
        /// Spaces, underscores, and hyphens are ignored.
        /// </summary>
        public static string Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return new string(value.Trim()
                .Where(c => !char.IsWhiteSpace(c) && c != '_' && c != '-')
                .Select(char.ToUpperInvariant)
                .ToArray());
        }

        private static PropertyInfo[] GetWritableProperties(Type modelType)
        {
            return modelType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(property =>
                    property.CanWrite &&
                    property.SetMethod?.IsPublic == true &&
                    property.GetIndexParameters().Length == 0 &&
                    property.GetCustomAttribute<ExcelIgnoreAttribute>(inherit: true) == null)
                .ToArray();
        }

        private static void ValidateExplicitMappings(
            ExcelImportOptions options,
            IReadOnlyDictionary<string, PropertyInfo> propertyByName)
        {
            var mappedTargets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (ExcelColumnMapping mapping in options.Columns)
            {
                if (mapping == null)
                    throw new ArgumentException("Import mappings cannot contain null entries.", nameof(options));

                if (string.IsNullOrWhiteSpace(mapping.SourceColumn))
                    throw new ArgumentException("Every explicit mapping must define SourceColumn.", nameof(options));

                if (string.IsNullOrWhiteSpace(mapping.TargetProperty))
                    throw new ArgumentException(
                        $"Mapping for source column '{mapping.SourceColumn}' must define TargetProperty.",
                        nameof(options));

                if (!propertyByName.ContainsKey(mapping.TargetProperty))
                {
                    throw new ArgumentException(
                        $"Target property '{mapping.TargetProperty}' does not exist, is not writable, " +
                        "or is excluded with ExcelIgnoreAttribute.",
                        nameof(options));
                }

                if (!mappedTargets.Add(mapping.TargetProperty))
                {
                    throw new ArgumentException(
                        $"More than one explicit mapping targets property '{mapping.TargetProperty}'.",
                        nameof(options));
                }
            }
        }

        private static PropertyInfo? ResolveExplicitMapping(
            string normalizedHeader,
            IList<ExcelColumnMapping> mappings,
            IReadOnlyDictionary<string, PropertyInfo> propertyByName)
        {
            ExcelColumnMapping[] matches = mappings
                .Where(mapping =>
                    Matches(normalizedHeader, mapping.SourceColumn) ||
                    mapping.Aliases.Any(alias => Matches(normalizedHeader, alias)))
                .ToArray();

            if (matches.Length > 1)
            {
                throw new InvalidOperationException(
                    $"Excel header '{normalizedHeader}' matches multiple explicit column mappings.");
            }

            if (matches.Length == 0)
                return null;

            return propertyByName[matches[0].TargetProperty];
        }

        private static PropertyInfo? ResolveAttributeOrPropertyName(
            string normalizedHeader,
            IEnumerable<PropertyInfo> properties)
        {
            var matches = new List<PropertyInfo>();

            foreach (PropertyInfo property in properties)
            {
                // The CLR property name remains a valid header even when an attribute exists.
                if (Normalize(property.Name) == normalizedHeader)
                {
                    matches.Add(property);
                    continue;
                }

                ExcelColumnAttribute? attribute =
                    property.GetCustomAttribute<ExcelColumnAttribute>(inherit: true);

                if (attribute == null)
                    continue;

                bool attributeMatches =
                    Normalize(attribute.Name) == normalizedHeader ||
                    attribute.Aliases.Any(alias => Normalize(alias) == normalizedHeader);

                if (attributeMatches)
                    matches.Add(property);
            }

            if (matches.Count > 1)
            {
                throw new InvalidOperationException(
                    $"Excel header '{normalizedHeader}' is ambiguous. " +
                    $"It matches properties: {string.Join(", ", matches.Select(p => p.Name))}.");
            }

            return matches.SingleOrDefault();
        }

        private static bool Matches(string normalizedHeader, string? candidate)
            => normalizedHeader == Normalize(candidate);
    }
}
