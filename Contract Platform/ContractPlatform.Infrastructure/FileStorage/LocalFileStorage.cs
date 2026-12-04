using ContractPlatform.Application.Abstractions;
using Microsoft.Extensions.Hosting;

namespace ContractPlatform.Infrastructure.FileStorage;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _root;

    public LocalFileStorage(IHostEnvironment env, FileStorageOptions options)
    {
        var configured = string.IsNullOrWhiteSpace(options.RootPath) ? "storage" : options.RootPath.Trim();
        _root = Path.GetFullPath(
            Path.IsPathRooted(configured)
                ? configured
                : Path.Combine(env.ContentRootPath, configured));
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveAsync(string relativePath, Stream content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        var fullPath = ResolveUnderRoot(relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        await using var output = new FileStream(
            fullPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous);
        await content.CopyToAsync(output, cancellationToken);
        return NormalizeRelative(relativePath);
    }

    public Task<string> SaveTextAsync(string relativePath, string content, CancellationToken cancellationToken)
        => SaveBytesAsync(relativePath, System.Text.Encoding.UTF8.GetBytes(content ?? string.Empty), cancellationToken);

    public async Task<string> SaveBytesAsync(string relativePath, byte[] content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        using var stream = new MemoryStream(content, writable: false);
        return await SaveAsync(relativePath, stream, cancellationToken);
    }

    public Task<Stream> OpenReadAsync(string relativePath, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var fullPath = ResolveUnderRoot(relativePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("The stored file was not found.", NormalizeRelative(relativePath));
        Stream stream = new FileStream(
            fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var fullPath = ResolveUnderRoot(relativePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string relativePath, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var fullPath = ResolveUnderRoot(relativePath);
        return Task.FromResult(File.Exists(fullPath));
    }

    private string ResolveUnderRoot(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            throw new InvalidOperationException("Storage path is required.");
        if (relativePath.IndexOf('\0') >= 0)
            throw new InvalidOperationException("Storage path is invalid.");

        var normalized = relativePath.Replace('\\', '/').Trim();
        if (normalized.StartsWith('/') || normalized.StartsWith("//", StringComparison.Ordinal))
            throw new InvalidOperationException("Storage path must be relative.");
        if (Path.IsPathRooted(relativePath) || Path.IsPathRooted(normalized))
            throw new InvalidOperationException("Storage path must be relative.");
        if (normalized.Contains(':', StringComparison.Ordinal))
            throw new InvalidOperationException("Storage path must be relative.");

        var combined = Path.GetFullPath(Path.Combine(_root, normalized.Replace('/', Path.DirectorySeparatorChar)));
        if (!IsInsideRoot(combined, _root))
            throw new InvalidOperationException("Storage path is outside the configured root.");
        return combined;
    }

    private static bool IsInsideRoot(string fullPath, string root)
    {
        var resolvedPath = Path.GetFullPath(fullPath);
        var resolvedRoot = Path.GetFullPath(root);
        var prefix = resolvedRoot.EndsWith(Path.DirectorySeparatorChar)
            ? resolvedRoot
            : resolvedRoot + Path.DirectorySeparatorChar;
        return resolvedPath.Equals(resolvedRoot, StringComparison.OrdinalIgnoreCase)
               || resolvedPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizeRelative(string relativePath)
        => relativePath.Replace('\\', '/').Trim().TrimStart('/');
}
