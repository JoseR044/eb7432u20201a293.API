using ClickUp.Platform.u20201a293.Shared.Domain.Repositories;
using ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Repositories;

public class BaseRepository<TEntity> : IBaseRepository<TEntity>
    where TEntity : class
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<TEntity> Entities;

    protected BaseRepository(AppDbContext context)
    {
        Context = context;
        Entities = context.Set<TEntity>();
    }

    public async Task<IEnumerable<TEntity>> ListAsync() =>
        await Entities.ToListAsync();

    public async Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate) =>
        await Entities.FirstOrDefaultAsync(predicate);

    public async Task<TEntity?> FindByIdAsync(int id) =>
        await Entities.FindAsync(id);

    public async Task AddAsync(TEntity entity) =>
        await Entities.AddAsync(entity);

    public void Update(TEntity entity) =>
        Entities.Update(entity);

    public void Remove(TEntity entity) =>
        Entities.Remove(entity);
}