using SkeletonApp.Application.SharedContext.Repositories.Abstractions;

namespace SkeletonApp.Infrastructure.SharedContext.Data;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CommitAsync() => await context.SaveChangesAsync();

    public Task RollbackAsync() => Task.CompletedTask;
}
