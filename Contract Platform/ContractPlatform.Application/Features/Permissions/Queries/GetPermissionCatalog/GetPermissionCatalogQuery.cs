using ContractPlatform.Application.Features.Permissions.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Permissions.Queries.GetPermissionCatalog;

public sealed record GetPermissionCatalogQuery : IRequest<BaseResult<PermissionCatalogDto>>;
