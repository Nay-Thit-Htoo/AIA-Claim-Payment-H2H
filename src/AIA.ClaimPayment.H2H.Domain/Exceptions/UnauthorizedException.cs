namespace AIA.ClaimPayment.H2H.Domain.Exceptions;

public class UnauthorizedException : DomainException
{
    public UnauthorizedException(string message) : base(message, "UNAUTHORIZED") { }
}