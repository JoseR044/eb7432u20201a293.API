

namespace ClickUp.Platform.u20201a293.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;


public static class StringExtensions
{
    public static string ToKebabCase(this string value)
    {
        return System.Text.RegularExpressions.Regex
            .Replace(value, "([a-z])([A-Z])", "$1-$2")
            .ToLower();
    }
}