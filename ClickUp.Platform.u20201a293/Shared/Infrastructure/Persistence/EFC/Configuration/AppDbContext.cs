using Microsoft.EntityFrameworkCore;
using ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Configuration;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply EntityTypeConfiguration classes automatically
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Use snake_case + plural names for all entities
        builder.UseSnakeCaseWithPluralizedNamingConvention();

        // Apply audit date behavior
        builder.UseCreatedUpdatedDate();
    }
}