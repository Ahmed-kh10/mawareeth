using Mawareeth.Application.Interfaces;
using Mawareeth.Infrastructure.Persistence;

namespace Mawareeth.Infrastructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly MawareethDbContext _context;

    public UnitOfWork(MawareethDbContext context)
    {
        _context = context;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}