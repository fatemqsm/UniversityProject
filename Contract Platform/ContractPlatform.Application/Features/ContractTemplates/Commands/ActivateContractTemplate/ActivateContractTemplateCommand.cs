using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractTemplates.Commands.ActivateContractTemplate;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record ActivateContractTemplateCommand(Guid Id) : IRequest<BaseResult<ContractTemplateDetailDto>>;

public sealed class ActivateContractTemplateCommandValidator : AbstractValidator<ActivateContractTemplateCommand>
{
    public ActivateContractTemplateCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
