using ContractPlatform.Infrastructure.Identity;
using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ContractPlatform.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ContractPlatformDbContext>
{
    public ContractPlatformDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ContractPlatformDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=ContractPlatform;User Id=sa;Password=ContractPlatform_Dev1;TrustServerCertificate=True")
            .Options;

        return new ContractPlatformDbContext(options, new CurrentUser());
    }
}
