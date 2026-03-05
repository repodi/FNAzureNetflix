namespace FNAzureNetflix;

public class SendFileLinkRequest
{
    public string? ticketId { get; set; }
    public EFileType? fileType { get; set; }
    public string? fileName { get; set; }
    public string? extension { get; set; }
}