using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CreateContractRequestAmendment;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="ContentHtml">محتوای قرارداد در قالب HTML.</param>
/// <param name="ChangeSummary">خلاصهٔ تغییرات نسخه.</param>
public sealed record CreateContractRequestAmendmentCommand(
    Guid Id,
    Guid? TemplateId,
    string? ContentHtml,
    string? ChangeSummary) : IRequest<BaseResult<RequestAmendmentDto>>;
