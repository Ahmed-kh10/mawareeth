namespace Mawareeth.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

public sealed class InvalidHeirCombinationException : DomainException
{
    public InvalidHeirCombinationException(string message) : base(message) { }
}