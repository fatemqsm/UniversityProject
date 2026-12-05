using ContractPlatform.Application.Features.PartyTypes.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.PartyTypes.Commands.UpdatePartyType;

/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="PartyTypeId">شناسهٔ نوع طرف قرارداد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="DisplayOrder">ترتیب نمایش.</param>
public sealed record UpdatePartyTypeCommand(
    Guid TenantId,
    int PartyTypeId,
    string Name,
    string? Description,
    int DisplayOrder) : IRequest<BaseResult<PartyTypeDto>>;

public sealed class UpdatePartyTypeCommandValidator : AbstractValidator<UpdatePartyTypeCommand>
{
    public UpdatePartyTypeCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.PartyTypeId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.DisplayOrder).GreaterThan(0);
    }
}
