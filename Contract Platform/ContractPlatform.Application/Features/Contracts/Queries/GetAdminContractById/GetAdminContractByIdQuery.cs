using ContractPlatform.Application.Features.Contracts.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Contracts.Queries.GetAdminContractById;

public sealed record GetAdminContractByIdQuery(Guid Id) : IRequest<BaseResult<AdminContractDetailDto>>;
