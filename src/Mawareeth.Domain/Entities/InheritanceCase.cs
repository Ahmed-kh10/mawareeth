using Mawareeth.Domain.Enums;

namespace Mawareeth.Domain.Entities;

public sealed class InheritanceCase
{
    private readonly List<Heir> _heirs = new();

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public CaseStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<Heir> Heirs => _heirs.AsReadOnly();

    private InheritanceCase() { } // Required by EF Core

    public InheritanceCase(Guid userId)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Status = CaseStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddHeir(HeirType type, int count = 1)
    {
        if (Status != CaseStatus.Draft)
            throw new InvalidOperationException("Cannot modify heirs after calculation.");

        if (_heirs.Any(h => h.Type == type))
            throw new InvalidOperationException($"Heir type {type} already added to this case.");

        _heirs.Add(new Heir(type, count));
    }

    public void MarkAsCalculated()
    {
        Status = CaseStatus.Calculated;
    }
}