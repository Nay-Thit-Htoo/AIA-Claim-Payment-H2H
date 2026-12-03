namespace AIA.ClaimPayment.H2H.Domain.Exceptions;

public class ValidationException : DomainException
{
    public List<string> ValidationErrors { get; } = new();
    public ValidationException(string message) : base(message, "VALIDATION_ERROR") { }
    public ValidationException(string message, List<string> validationErrors) : base(message, "VALIDATION_ERROR")
    {
        ValidationErrors = validationErrors;
    }
}