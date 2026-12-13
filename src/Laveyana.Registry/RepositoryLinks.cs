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

    private static bool TryGetPath(Uri? repository, out string path)
    {
        path = string.Empty;
        if (repository is null || !repository.IsAbsoluteUri ||
            repository.Scheme != Uri.UriSchemeHttps ||
            !string.Equals(repository.Host, "github.com", StringComparison.OrdinalIgnoreCase) ||
            !repository.IsDefaultPort || repository.UserInfo.Length != 0 ||
            repository.Query.Length != 0 || repository.Fragment.Length != 0) return false;
        string original = repository.OriginalString;
        if (original.Contains('%') || original.Contains('\\') || original.Contains("/../", StringComparison.Ordinal) ||
            original.Contains("/./", StringComparison.Ordinal)) return false;
        string[] segments = repository.AbsolutePath.Trim('/').Split('/');
        if (segments.Length != 2 || !segments.All(IsSegment)) return false;
        path = string.Join('/', segments);
        return true;
    }

    private static bool IsSegment(string? value) => !string.IsNullOrEmpty(value) &&
        value is not "." and not ".." &&
        value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.');
}
