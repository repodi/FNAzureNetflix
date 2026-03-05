using System.Runtime.Serialization;

namespace FNAzureNetflix;

public class ValidationDomainException : Exception
{
    public ErrorResponse Error {get; set; }

     // Default constructor
    public ValidationDomainException()
    {
        Error = new ErrorResponse();
    }

    // Constructor with a message
    public ValidationDomainException(string message) : base(message)
    {
        Error = new ErrorResponse
        {
            message = message,
            errors = new List<string>()
        };
    }

    // Constructor with a message and a error list
    public ValidationDomainException(string message, List<string> errors) : base(message)
    {
        Error = new ErrorResponse
        {
            message = message,
            errors = errors
        };
    }

    // Constructor with a message and an inner exception
    public ValidationDomainException(string message, Exception innerException) 
        : base(message, innerException)
    {
        Error = new ErrorResponse
        {
            message = message,
            errors = new List<string>()
        };
    }
}
