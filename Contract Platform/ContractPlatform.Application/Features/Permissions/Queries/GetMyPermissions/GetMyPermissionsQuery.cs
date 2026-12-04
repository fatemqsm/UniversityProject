using ContractPlatform.Application.Features.Permissions.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Permissions.Queries.GetMyPermissions;

public sealed record GetMyPermissionsQuery : IRequest<BaseResult<MyAccessDto>>;
