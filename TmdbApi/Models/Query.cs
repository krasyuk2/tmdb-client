using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;

namespace TmdbApi.Models;

/// <summary>
/// Builds a query string: skips nulls, escapes values,
/// converts enums via <see cref="QueryAttribute"/>, and formats numbers and dates with the invariant culture.
/// </summary>
public class Query
{
    private static readonly ConcurrentDictionary<Enum, string> EnumCache = new();
    private static readonly ConcurrentDictionary<Type, (PropertyInfo Property, string Name)[]> PropertyCache = new();

    private readonly List<string> _parts = new();

    /// <summary>
    /// Adds a parameter. If <paramref name="value"/> is null, the parameter is skipped.
    /// </summary>
    public Query Add(string key, object? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var parsed = ParseValue(value);
        if (parsed is not null)
            _parts.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(parsed)}");

        return this;
    }

    /// <summary>
    /// Adds every property of the object marked with <see cref="QueryAttribute"/>.
    /// </summary>
    public Query AddObject(object? source)
    {
        if (source is null)
            return this;

        var properties = PropertyCache.GetOrAdd(source.GetType(), type => type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => (Property: p, Attribute: p.GetCustomAttribute<QueryAttribute>()))
            .Where(x => x.Attribute is not null)
            .Select(x => (x.Property, x.Attribute!.Query))
            .ToArray());

        foreach (var (property, name) in properties)
            Add(name, property.GetValue(source));

        return this;
    }

    /// <summary>
    /// A string like <c>?a=1&amp;b=2</c>, or an empty string if there are no parameters.
    /// </summary>
    public override string ToString() => _parts.Count == 0 ? "" : "?" + string.Join("&", _parts);

    private static string? ParseValue(object? value) => value switch
    {
        null => null,
        string s => s,
        Enum e => ToQueryValue(e),
        bool b => b ? "true" : "false",
        DateOnly d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTime dt => dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString()
    };

    /// <summary>
    /// Query value of an enum: the string from <see cref="QueryAttribute"/>, or the member name.
    /// </summary>
    internal static string ToQueryValue(Enum value) =>
        EnumCache.GetOrAdd(value, v =>
            v.GetType().GetField(v.ToString())?.GetCustomAttribute<QueryAttribute>()?.Query
            ?? v.ToString());
}

/// <summary>
/// Enum extensions: <c>TimeWindow.Week.ToQueryValue()</c> returns "week".
/// </summary>
public static class QueryEnumExtensions
{
    public static string ToQueryValue(this Enum value) => Query.ToQueryValue(value);
}
