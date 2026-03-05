using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace FNAzureNetflix;

public class TicketService : ITicketService
{
    private readonly ILogger<TicketService> _logger;
    private readonly IDistributedCache _cache;
    private readonly ICosmosService _cosmosService;

    public TicketService(ILogger<TicketService> logger,
        IDistributedCache cache,
        ICosmosService cosmosService)
    {
        _logger = logger;
        _cache = cache;
        _cosmosService = cosmosService;
    }

    public string GenerateTicketIdentification()
    {
        return Guid.NewGuid().ToString();
    }

    public async Task<GeneratedTicketResponse> GenerateTicket(GenerateTicketRequest request, string ticketId)
    {
        _logger.LogInformation("Em processo de abertura");
        var ticket = new GeneratedTicketResponse();
        ticket.id = ticketId;
        ticket.ticketStatusId = ETicketStatus.Aberto;
        ticket.dataCreated = DateTime.Now;

#if DEBUG
        _logger.LogWarning("Executando em modo debug, não registra no COSMOS");
#else
        await RegisterTicketOnDatabase(request, ticketId, ticket);
#endif

        _logger.LogInformation("Ticket Aberto");
        return ticket;
    }

    private async Task RegisterTicketOnDatabase(GenerateTicketRequest request, string ticketId, GeneratedTicketResponse ticket)
    {
        var dataJson = new TicketDataRequest
        {
            id = ticketId,
            title = request.title,
            genre = request.genre,
            year = request.year,
            ticketStatusId = ticket.ticketStatusId,
            dataCreated = ticket.dataCreated
        };

        var document = new
        {
            id = ticketId,
            type = "ticket",
            createdAt = DateTime.UtcNow,
            data = dataJson
        };

        await _cosmosService.SaveAsync(
            databaseName: "FluxFlix",
            containerName: "Container",
            item: document,
            partitionKey: "ticket");

        _logger.LogInformation("Registrado no banco");
    }

    private async Task<TicketDataRequest> RecoverTicketOnDatabase(string ticketId)
    {

#if DEBUG
        _logger.LogWarning("Executando em modo debug, não retorna do COSMOS, retorna objeto fixo");
        return new TicketDataRequest
        {
            id = ticketId,
            title = "Movie test",
            year = 2005,
            genre = "Action",
            ticketStatusId = ETicketStatus.Aberto,
            dataCreated = DateTime.Now
        };
#endif

        var ticket = await _cosmosService.GetByIdAsync<TicketDataRequest>(
            "FluxFlix",
            "Container",
            ticketId,
            "ticket");

        if (ticket == null)
            throw new ValidationDomainException("Ticket não encontrado");

        _logger.LogInformation("Ticket recuperado do banco");

        return ticket;
    }

    public void ValidateTicketRequest(GenerateTicketRequest? request)
    {
        _logger.LogInformation("Validando ticket");

        if (request == null)
            throw new ValidationDomainException("Dados entrada não informados");

        var listErrors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.title))
            listErrors.Add("O título é obrigatório");

        if (request.year == null || request.year <= 0)
            listErrors.Add("O ano é obrigatório");

        if (string.IsNullOrWhiteSpace(request.genre))
            listErrors.Add("O gênero / categoria é obrigatório");

        if (listErrors.Count() > 0)
            throw new ValidationDomainException("Dados informados inválidos, verifique os erros", listErrors);

        _logger.LogInformation("Ticket validado");
    }

    public async Task<TicketDataRequest> ValidateTicketReadyToUploadAndRecover(string ticketId)
    {
        var ticket = await RecoverTicketOnDatabase(ticketId);

        if (ticket == null)
            throw new ValidationDomainException("Ticket não encontrado ou expirado, reinicie e faça todo o processo novamente");

        var listErrors = new List<string>();

        if (!(ticket.ticketStatusId == ETicketStatus.Aberto ||
              ticket.ticketStatusId == ETicketStatus.IncluindoArquivoImagem ||
              ticket.ticketStatusId == ETicketStatus.IncluindoArquivoVideo))
            listErrors.Add("Não é possível mais utilizar este ticket");

        return ticket;
    }

}

