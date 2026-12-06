using Mawareeth.Domain.Entities;

namespace Mawareeth.Application.Interfaces;

public interface IInheritanceCaseRepository
{
    Task<InheritanceCase?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(InheritanceCase inheritanceCase, CancellationToken cancellationToken);
}