namespace Marketplace.GraphQL.Bff.GraphQL;

internal static class MarketplaceMappingHelpers
{
    public static string SafeString(string? value, string fallback = "") =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;

    public static List<T> SafeList<T>(IEnumerable<T>? value) =>
        value?.ToList() ?? [];
}
