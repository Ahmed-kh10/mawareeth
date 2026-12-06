using Mawareeth.Domain.Enums;
using Mawareeth.Domain.ValueObjects;

namespace Mawareeth.Domain.Entities;

public sealed class Heir
{
    public Guid Id { get; private set; }
    public HeirType Type { get; private set; }
    public int Count { get; private set; }
    public bool IsBlocked { get; private set; }

    public long ShareNumerator { get; private set; }
    public long ShareDenominator { get; private set; } = 1;

    public Fraction CalculatedShare => new(ShareNumerator, ShareDenominator);

    private Heir() { } // Required by EF Core

    public Heir(HeirType type, int count = 1)
    {
        if (count < 1)
            throw new ArgumentException("Heir count must be at least 1.", nameof(count));

        Type = type;
        Count = count;
    }

    public void AssignShare(Fraction share)
    {
        ShareNumerator = share.Numerator;
        ShareDenominator = share.Denominator;
        IsBlocked = false;
    }

    public void Block()
    {
        ShareNumerator = 0;
        ShareDenominator = 1;
        IsBlocked = true;
    }
}