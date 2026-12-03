using System.Runtime.Serialization;

namespace AIA.ClaimPayment.H2H.Domain.Exceptions;

[Serializable]
public class DomainException : Exception
{
    public string ErrorCode { get; }

    public DomainException() : base() { }

    public DomainException(string message) : base(message)
    {
        ErrorCode = "DOMAIN_ERROR";
    }

    public DomainException(string message, string errorCode) : base(message)
    {
        ErrorCode = errorCode;
    }

    public DomainException(string message, Exception innerException) : base(message, innerException)
    {
        ErrorCode = "DOMAIN_ERROR";
    }

    protected DomainException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
        ErrorCode = info.GetString("ErrorCode") ?? "DOMAIN_ERROR";
    }

    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        base.GetObjectData(info, context);
        info.AddValue("ErrorCode", ErrorCode);
    }
}