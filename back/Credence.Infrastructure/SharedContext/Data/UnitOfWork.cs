using Credence.Application.SharedContext.Repositories.Abstractions;

namespace Credence.Infrastructure.SharedContext.Data;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CommitAsync() => await context.SaveChangesAsync();

    public Task RollbackAsync() => Task.CompletedTask;
}
