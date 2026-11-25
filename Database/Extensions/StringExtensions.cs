namespace Database.Extensions;

public static class StringExtensions
{
    public static string? NullIfEmpty(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return value;
    }
}
