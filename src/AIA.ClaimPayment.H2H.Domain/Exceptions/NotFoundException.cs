namespace AIA.ClaimPayment.H2H.Domain.Exceptions;

public class NotFoundException : DomainException
{
    public NotFoundException(string message) : base(message, "NOT_FOUND") { }
}