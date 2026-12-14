namespace ResilientCustomerApiDotnet9.Exceptions;

public class InvalidExternalResponseException : Exception
{
    public InvalidExternalResponseException(string message)
        : base(message)
    {
    }
}