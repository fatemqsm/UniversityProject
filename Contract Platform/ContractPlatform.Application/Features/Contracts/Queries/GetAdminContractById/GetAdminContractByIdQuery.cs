using ContractPlatform.Application.Features.Contracts.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Contracts.Queries.GetAdminContractById;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record GetAdminContractByIdQuery(Guid Id) : IRequest<BaseResult<AdminContractDetailDto>>;
