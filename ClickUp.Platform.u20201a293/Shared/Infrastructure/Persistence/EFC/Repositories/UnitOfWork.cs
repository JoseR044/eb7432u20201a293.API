using ClickUp.Platform.u20201a293.Shared.Domain.Repositories;
using ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task CompleteAsync()
    {
        await _context.SaveChangesAsync();
    }
}