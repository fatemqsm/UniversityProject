using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypeContractRules.Commands.DeletePartyTypeContractRule;

public sealed class DeletePartyTypeContractRuleCommandHandler(
    IAppDbContext db) : IRequestHandler<DeletePartyTypeContractRuleCommand>
{
    public async Task Handle(DeletePartyTypeContractRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await db.PartyTypeContractRules.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.TenantId == request.TenantId && r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("قانون قرارداد یافت نشد.");

        var inUse = await db.ContractRequests.IgnoreQueryFilters()
            .AnyAsync(r => r.PartyTypeContractRuleId == rule.Id, cancellationToken);
        if (inUse)
            throw new DomainException("partytypecontractrule.in.use", "این قانون در درخواست‌های قرارداد استفاده شده و قابل حذف نیست.");

        db.Remove(rule);
        await db.SaveChangesAsync(cancellationToken);
    }
}
