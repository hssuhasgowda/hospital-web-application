namespace Hospital.Web.Models;

/// <summary>
/// Turns wwwroot file paths into browser URLs (e.g. /Asset/Chandana.jpg).
/// </summary>
public static class StaticWebPath
{
    public static string Resolve(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        var value = path.Trim();

        if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || value.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || value.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            return value;
        }

        const string wwwrootSegment = "wwwroot";
        var index = value.IndexOf(wwwrootSegment, StringComparison.OrdinalIgnoreCase);
        if (index >= 0)
        {
            value = value[(index + wwwrootSegment.Length)..];
        }

        value = value.Replace('\\', '/').TrimStart('/');

        return "/" + value;
    }
}
