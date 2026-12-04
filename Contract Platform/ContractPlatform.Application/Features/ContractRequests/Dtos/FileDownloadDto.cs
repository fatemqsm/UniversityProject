namespace ContractPlatform.Application.Features.ContractRequests.Dtos;

public sealed record FileDownloadDto(
    Stream Content,
    string ContentType,
    string FileName);
