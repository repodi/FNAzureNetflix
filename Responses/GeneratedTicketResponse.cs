namespace FNAzureNetflix;

public class GeneratedTicketResponse
{
    public GeneratedTicketResponse()
    {
        mensagem = "Ticket criado";
    }

    public string? id { get; set; }
    public ETicketStatus ticketStatusId { get; set; }
    public DateTime dataCreated { get; set; }
    public string mensagem { get; set; }
}
