using Dapper;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Registers cached, attribute-aware Dapper type maps.
/// Dapper type maps are process-wide; register mappings once during application startup.
/// </summary>
public static class DapperTypeMapRegistry
{
    private static readonly ConcurrentDictionary<Type, byte> RegisteredTypes = new();

    public static void Register<T>(DapperMappingOptions? options = null)
        => Register(typeof(T), options);

    public static void Register(Type modelType, DapperMappingOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(modelType);
        options ??= new DapperMappingOptions();

        // Dapper exposes underscore matching as a process-wide setting.
        // Apply the requested behavior once during startup registration.
        if (options.MatchNamesWithUnderscores)
            DefaultTypeMap.MatchNamesWithUnderscores = true;

        if (!RegisteredTypes.TryAdd(modelType, 0))
            return;

        try
        {
            SqlMapper.SetTypeMap(modelType, new AttributeAwareTypeMap(modelType, options));
        }
        catch
        {
            RegisteredTypes.TryRemove(modelType, out _);
            throw;
        }
    }

    public static void RegisterAssembly(Assembly assembly, DapperMappingOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        foreach (Type type in assembly.GetTypes().Where(t =>
            t.IsClass && !t.IsAbstract && !t.ContainsGenericParameters))
        {
            Register(type, options);
        }
    }

    private sealed class AttributeAwareTypeMap : SqlMapper.ITypeMap
    {
        private readonly Type _type;
        private readonly DapperMappingOptions _options;
        private readonly SqlMapper.ITypeMap _defaultMap;
        private readonly Dictionary<string, PropertyInfo> _properties;

        public AttributeAwareTypeMap(Type type, DapperMappingOptions options)
        {
            _type = type;
            _options = options;
            _defaultMap = new DefaultTypeMap(type);

            var comparer = options.CaseInsensitive
                ? StringComparer.OrdinalIgnoreCase
                : StringComparer.Ordinal;

            _properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.GetIndexParameters().Length == 0)
                .ToDictionary(
                    p => options.UseAttributes
                        ? p.GetCustomAttribute<DbColumnAttribute>()?.Name ?? p.Name
                        : p.Name,
                    p => p,
                    comparer);
        }

        public ConstructorInfo? FindConstructor(string[] names, Type[] types)
            => _defaultMap.FindConstructor(names, types);

        public ConstructorInfo? FindExplicitConstructor()
            => _defaultMap.FindExplicitConstructor();

        public SqlMapper.IMemberMap? GetConstructorParameter(ConstructorInfo constructor, string columnName)
            => _defaultMap.GetConstructorParameter(constructor, columnName);

        public SqlMapper.IMemberMap? GetMember(string columnName)
        {
            if (_options.UseAttributes)
            {
                var ignored = _type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                    .FirstOrDefault(p =>
                        p.GetCustomAttribute<DbIgnoreAttribute>() is not null &&
                        NamesEqual(p.Name, columnName));

                if (ignored is not null)
                    return null;
            }

            if (_properties.TryGetValue(columnName, out PropertyInfo? property))
                return new PropertyMemberMap(columnName, property);

            if (_options.MatchNamesWithUnderscores)
            {
                string normalizedColumn = Normalize(columnName);
                property = _properties.FirstOrDefault(kvp =>
                    NamesEqual(Normalize(kvp.Key), normalizedColumn)).Value;

                if (property is not null)
                    return new PropertyMemberMap(columnName, property);
            }

            return _defaultMap.GetMember(columnName);
        }

        private bool NamesEqual(string left, string right)
            => string.Equals(left, right,
                _options.CaseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

        private static string Normalize(string value)
            => value.Replace("_", string.Empty, StringComparison.Ordinal)
                    .Replace(" ", string.Empty, StringComparison.Ordinal);

        /// <summary>
        /// Local implementation of Dapper's IMemberMap. Dapper's internal
        /// SimpleMemberMap is not a public API and must not be referenced.
        /// </summary>
        private sealed class PropertyMemberMap : SqlMapper.IMemberMap
        {
            public PropertyMemberMap(string columnName, PropertyInfo property)
            {
                ColumnName = columnName;
                Property = property ?? throw new ArgumentNullException(nameof(property));
            }

            public string ColumnName { get; }

            public Type MemberType => Property.PropertyType;

            public PropertyInfo? Property { get; }

            public FieldInfo? Field => null;

            public ParameterInfo? Parameter => null;
        }
    }
}
