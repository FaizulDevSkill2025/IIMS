namespace TaskManagement.Domain.Common;

internal static class Guard
{
    public static string Required(string? value, int maxLength, string field) =>
        Optional(value, maxLength, field) ?? throw new DomainException($"{field} is required.");

    public static string? Optional(string? value, int maxLength, string field)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        return trimmed.Length <= maxLength
            ? trimmed
            : throw new DomainException($"{field} cannot be longer than {maxLength} characters.");
    }

    public static TEnum Defined<TEnum>(TEnum value, string field)
        where TEnum : struct, Enum =>
        Enum.IsDefined(value) ? value : throw new DomainException($"{field} is not valid.");
}
