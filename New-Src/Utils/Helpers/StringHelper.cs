namespace Utils.Helpers;

public static class StringHelper
{
    public static bool Eq(this string? param1, string? param2)
        => string.Equals(param1?.Trim(), param2?.Trim(), StringComparison.OrdinalIgnoreCase);
}
