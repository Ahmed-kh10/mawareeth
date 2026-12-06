using Mawareeth.Application.Interfaces;
using Mawareeth.Domain.Entities;
using Mawareeth.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Mawareeth.Infrastructure.Repositories;

public sealed class InheritanceCaseRepository : IInheritanceCaseRepository
{
    private readonly MawareethDbContext _context;

    public InheritanceCaseRepository(MawareethDbContext context)
    {
        _context = context;
    }

    public async Task<InheritanceCase?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.InheritanceCases
            .Include("Heirs") // لازم اسم الـ Navigation الخاص بالظبط
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task AddAsync(InheritanceCase inheritanceCase, CancellationToken cancellationToken)
    {
        await _context.InheritanceCases.AddAsync(inheritanceCase, cancellationToken);
    }
}