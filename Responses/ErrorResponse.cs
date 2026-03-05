namespace FNAzureNetflix;

public class ErrorResponse
{
    public ErrorResponse()
    {
        message = "";
        errors = new List<string>();
    }

    public string message {get; set;}
    public List<string> errors { get; set; }
}