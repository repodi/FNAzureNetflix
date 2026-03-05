using System.Text.Json;
using FNAzureNetflix;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Company.Function;

public class FNCreateSendTicket
{
    private readonly ILogger<FNCreateSendTicket> _logger;
    private readonly ITicketService _ticketService;

    public FNCreateSendTicket(ILogger<FNCreateSendTicket> logger,
        ITicketService ticketService)
    {
        _logger = logger;
        _ticketService = ticketService;
    }

    [Function("CreateSendTicket")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        var ticketId = _ticketService.GenerateTicketIdentification();
        _logger.LogInformation($"Iniciando rotina de geração de ticket:{ticketId} de envio.");
        
        try
        {
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            if (string.IsNullOrWhiteSpace(requestBody))
                throw new ValidationDomainException("Dados entrada não informados");

            var ticketRequest = JsonSerializer.Deserialize<GenerateTicketRequest>(requestBody);   
            _logger.LogInformation($"Processando ticket");         
            _ticketService.ValidateTicketRequest(ticketRequest);
            var ticket = await _ticketService.GenerateTicket(ticketRequest, ticketId);
            return new OkObjectResult(ticket);            
        }
        catch(ValidationDomainException domainException)
        {
            _logger.LogWarning(domainException.Error.message);
            return new BadRequestObjectResult(domainException.Error);
        }
        catch
        {
            _logger.LogError("Ocorreu um erro desconhecido ao gerar o Ticket, verifique os detalhes do log ou Application Insights");
            throw;
        }        
    }
    
}