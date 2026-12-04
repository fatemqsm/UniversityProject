using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Features.ContractRequests;

internal static class ContractPeriodMapper
{
    public static void CopyFromRequest(ContractRequest request, Contract contract)
    {
        request.EnsureContractDatesPresent();
        contract.SetEffectivePeriod(request.StartDate!, request.EndDate!);
    }
}
