namespace FNAzureNetflix;

public interface ITicketService
{
    string GenerateTicketIdentification();
    Task<GeneratedTicketResponse> GenerateTicket(GenerateTicketRequest request, string ticketId);
    void ValidateTicketRequest(GenerateTicketRequest? request);
    Task<TicketDataRequest> ValidateTicketReadyToUploadAndRecover(string ticketId);
}
