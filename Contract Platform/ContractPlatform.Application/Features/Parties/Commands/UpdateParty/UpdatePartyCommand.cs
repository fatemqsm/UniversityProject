using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Parties.Commands.UpdateParty;

// The party's own fields; its users are edited through UpdateUserCommand.
/// <param name="PartyId">شناسهٔ طرف قرارداد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Phone">شمارهٔ تماس.</param>
/// <param name="PartyTypeId">شناسهٔ نوع طرف قرارداد.</param>
public sealed record UpdatePartyCommand(
    Guid PartyId,
    string Name,
    string Phone,
    int PartyTypeId) : IRequest<BaseResult<PartyDto>>;

public sealed class UpdatePartyCommandValidator : AbstractValidator<UpdatePartyCommand>
{
    public UpdatePartyCommandValidator()
    {
        RuleFor(x => x.PartyId).NotEqual(Guid.Empty);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PartyTypeId).GreaterThan(0);
    }
}
