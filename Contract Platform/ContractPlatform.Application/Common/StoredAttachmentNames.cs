namespace ContractPlatform.Application.Common;

internal static class StoredAttachmentNames
{
    public static string OriginalFileName(string fileName)
        => Path.GetFileName(fileName)?.Trim() ?? string.Empty;

    public static string RequestPath(Guid tenantId, Guid requestId, Guid fileId, string originalFileName)
        => $"{tenantId:D}/requests/{requestId:D}/{fileId:D}{SanitizeExtension(originalFileName)}";

    private static string SanitizeExtension(string originalFileName)
    {
        var extension = Path.GetExtension(Path.GetFileName(originalFileName));
        if (string.IsNullOrWhiteSpace(extension) || !extension.StartsWith('.'))
            return string.Empty;
        var rest = extension[1..];
        if (rest.Length is 0 or > 15 || rest.Contains('.') || !rest.All(char.IsLetterOrDigit))
            return string.Empty;
        return "." + rest.ToLowerInvariant();
    }
}
