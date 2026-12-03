namespace AIA.ClaimPayment.H2H.Domain.Exceptions;

public class RetryExhaustedException : DomainException
{
    public RetryExhaustedException(string message) : base(message, "RETRY_EXHAUSTED") { }
}