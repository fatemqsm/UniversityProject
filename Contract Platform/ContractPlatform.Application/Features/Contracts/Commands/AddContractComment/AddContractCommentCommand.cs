using ContractPlatform.Application.Features.ContractRequests.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Contracts.Commands.AddContractComment;

/// <param name="ContractId">شناسهٔ قرارداد.</param>
/// <param name="Body">متن محتوا.</param>
public sealed record AddContractCommentCommand(Guid ContractId, string Body) : IRequest<BaseResult<RequestCommentDto>>;

public sealed class AddContractCommentCommandValidator : AbstractValidator<AddContractCommentCommand>
{
    public AddContractCommentCommandValidator()
    {
        RuleFor(x => x.ContractId).NotEmpty();
        RuleFor(x => x.Body).NotEmpty().MaximumLength(4000);
    }
}
