using ContractPlatform.Application.Features.ContractRequests;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CompleteContractRequestReview;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="ContractStatus">وضعیت قرارداد.</param>
/// <param name="ContentHtml">محتوای قرارداد در قالب HTML.</param>
/// <param name="Comment">متن نظر همراه عملیات.</param>
public sealed record CompleteContractRequestReviewCommand(
    Guid Id,
    Guid TemplateId,
    string ContractStatus,
    string? ContentHtml,
    string? Comment) : IRequest<BaseResult<ApproveContractRequestResult>>;

public sealed class CompleteContractRequestReviewCommandValidator : AbstractValidator<CompleteContractRequestReviewCommand>
{
    public CompleteContractRequestReviewCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ContractStatus)
            .Must(status => Enum.TryParse<ContractStatus>(status, true, out var parsed)
                && parsed is ContractStatus.DraftGenerated or ContractStatus.Negotiation or ContractStatus.PendingSignature)
            .WithMessage("وضعیت قرارداد باید پیش‌نویس، مذاکره یا در انتظار امضا باشد.");
        RuleFor(x => x.ContentHtml).MaximumLength(500_000);
        RuleFor(x => x.Comment).MaximumLength(2000);
    }
}
