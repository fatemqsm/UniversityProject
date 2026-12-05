namespace ContractPlatform.Application.Features.ContractRequests.Dtos;

/// <param name="Content">محتوای فایل.</param>
/// <param name="ContentType">نوع رسانه‌ای فایل (MIME).</param>
/// <param name="FileName">نام فایل.</param>
public sealed record FileDownloadDto(
    Stream Content,
    string ContentType,
    string FileName);
