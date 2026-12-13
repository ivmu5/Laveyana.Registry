namespace Laveyana.Registry;

/// <summary>Builds HTTPS GitHub links without network access.</summary>
internal static class RepositoryLinks
{
    internal static Uri? Create(Uri? repository, string suffix) =>
        TryGetPath(repository, out var path) ? new Uri("https://github.com/" + path + "/" + suffix) : null;

    internal static Uri? CreateReadme(Uri? repository, string? branch) =>
        IsSegment(branch) && TryGetPath(repository, out var path)
            ? new Uri("https://github.com/" + path + "/blob/" + branch + "/README.md") : null;

    internal static Uri? CreateRaw(Uri? repository, string? branch, string file)
    {
        if (!IsSegment(branch) || !TryGetPath(repository, out var path) ||
            !file.Split('/').All(IsSegment)) return null;
        return new Uri("https://raw.githubusercontent.com/" + path + "/" + branch + "/" + file);
    }

    internal static bool TryGetPath(Uri? repository, out string path)
    {
        path = string.Empty;
        if (repository is null || !repository.IsAbsoluteUri ||
            repository.Scheme != Uri.UriSchemeHttps ||
            !string.Equals(repository.Host, "github.com", StringComparison.OrdinalIgnoreCase) ||
            !repository.IsDefaultPort || repository.UserInfo.Length != 0 ||
            repository.Query.Length != 0 || repository.Fragment.Length != 0) return false;
        // Uri normalizes dot segments, escaping and separators. Compare with the
        // original path so malformed input cannot silently identify another repository.
        string original = repository.OriginalString;
        if (!original.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return false;
        int pathStart = original.IndexOf('/', "https://".Length);
        if (pathStart < 0) return false;
        string rawPath = original[pathStart..];
        if (!string.Equals(rawPath, repository.AbsolutePath, StringComparison.Ordinal)) return false;
        string[] segments = rawPath[1..].TrimEnd('/').Split('/');
        if (segments.Length != 2 || !segments.All(IsSegment)) return false;
        string candidate = string.Join('/', segments);
        if (rawPath != "/" + candidate && rawPath != "/" + candidate + "/") return false;
        path = candidate;
        return true;
    }

    private static bool IsSegment(string? value) => !string.IsNullOrEmpty(value) &&
        value is not "." and not ".." &&
        value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.');
}
