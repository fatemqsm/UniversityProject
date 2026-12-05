using ContractPlatform.Application.Features.PartyTypes.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.PartyTypes.Commands.CreatePartyType;

/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="Code">کد رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="DisplayOrder">ترتیب نمایش.</param>
public sealed record CreatePartyTypeCommand(
    Guid TenantId,
    string Code,
    string Name,
    string? Description = null,
    int? DisplayOrder = null) : IRequest<BaseResult<PartyTypeDto>>;

public sealed class CreatePartyTypeCommandValidator : AbstractValidator<CreatePartyTypeCommand>
{
    public CreatePartyTypeCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.DisplayOrder).GreaterThan(0).When(x => x.DisplayOrder is not null);
    }
}
