namespace Mawareeth.Domain.ValueObjects;

public readonly record struct Fraction
{
    public long Numerator { get; }
    public long Denominator { get; }

    public Fraction(long numerator, long denominator)
    {
        if (denominator == 0)
            throw new DivideByZeroException("Fraction denominator cannot be zero.");

        var gcd = GreatestCommonDivisor(Math.Abs(numerator), Math.Abs(denominator));
        var sign = denominator < 0 ? -1 : 1;

        Numerator = sign * numerator / gcd;
        Denominator = sign * denominator / gcd;
    }

    public static Fraction Zero => new(0, 1);

    public Fraction Add(Fraction other)
    {
        var numerator = (Numerator * other.Denominator) + (other.Numerator * Denominator);
        var denominator = Denominator * other.Denominator;
        return new Fraction(numerator, denominator);
    }

    public Fraction Multiply(long factor) => new(Numerator * factor, Denominator);

    public Fraction Divide(long divisor)
    {
        if (divisor == 0) throw new DivideByZeroException();
        return new Fraction(Numerator, Denominator * divisor);
    }

    private static long GreatestCommonDivisor(long a, long b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }
        return a == 0 ? 1 : a;
    }

    public override string ToString() => $"{Numerator}/{Denominator}";
}