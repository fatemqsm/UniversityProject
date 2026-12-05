using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Contracts.Commands.AddContractAttachment;

/// <param name="ContractId">شناسهٔ قرارداد.</param>
/// <param name="FileName">نام فایل.</param>
/// <param name="ContentType">نوع رسانه‌ای فایل (MIME).</param>
/// <param name="Content">محتوای فایل.</param>
/// <param name="SizeBytes">اندازهٔ فایل به بایت.</param>
public sealed record AddContractAttachmentCommand(
    Guid ContractId,
    string FileName,
    string ContentType,
    Stream Content,
    long SizeBytes) : IRequest<BaseResult<RequestAttachmentDto>>;
