using ContractPlatform.Application.Features.ContractRequests.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.GetAdminContractRequestById;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record GetAdminContractRequestByIdQuery(Guid Id) : IRequest<BaseResult<AdminContractRequestDto>>;

public sealed class GetAdminContractRequestByIdQueryValidator : AbstractValidator<GetAdminContractRequestByIdQuery>
{
    public GetAdminContractRequestByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
