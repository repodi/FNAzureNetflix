namespace FNAzureNetflix;

public class TicketDataRequest
{
    public string? id { get; set; }
    public string? title { get; set; }
    public int? year { get; set; }
    public string? genre { get; set; }
    public ETicketStatus ticketStatusId { get; set; }
    public DateTime dataCreated { get; set; }
}
