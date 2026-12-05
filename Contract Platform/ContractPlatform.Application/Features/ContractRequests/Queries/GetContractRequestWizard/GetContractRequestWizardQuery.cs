using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestWizard;

/// <param name="Id">شناسهٔ رکورد.</param>
public sealed record GetContractRequestWizardQuery(Guid Id) : IRequest<BaseResult<ContractRequestWizardDto>>;

public sealed class GetContractRequestWizardQueryHandler(
    IContractRequestRepository requests,
    ITemplateVersionRepository versions,
    ITemplateRepository templates,
    IPartyRepository parties,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<GetContractRequestWizardQuery, BaseResult<ContractRequestWizardDto>>
{
    public async Task<BaseResult<ContractRequestWizardDto>> Handle(GetContractRequestWizardQuery request, CancellationToken cancellationToken)
    {
        var entity = await requests.GetByIdAsync(user.TenantId, request.Id, cancellationToken)
            ?? throw new NotFoundException("درخواست قرارداد یافت نشد.");
        ContractRequestAccess.EnsureCanView(user, entity);
        return BaseResult.Ok(await RequestWizardFactory.Create(entity, db, templates, versions, parties, user, cancellationToken));
    }
}
