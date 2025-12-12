

namespace ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class StringExtensions
{
    public static string ToSnakeCase(this string input)
        => string.Concat(
            input.Select((c, i) =>
                i > 0 && char.IsUpper(c) ? "_" + c : c.ToString()
            )
        ).ToLower();
}