using System.Text.Json;
using FNAzureNetflix;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace Company.Function;

public class FNGenerateUploadUrl
{
    private readonly ILogger<FNGenerateUploadUrl> _logger;
    private readonly IBlobService _blobService;
    private readonly ITicketService _ticketService;

    public FNGenerateUploadUrl(ILogger<FNGenerateUploadUrl> logger,
        IBlobService blobService,
        ITicketService ticketService)
    {
        _logger = logger;
        _blobService = blobService;
        _ticketService = ticketService;
    }

   

    [Function("GenerateUploadUrl")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
    {
        _logger.LogInformation($"Iniciando geração de link para upload de arquivo");

         try
        {
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            if (string.IsNullOrWhiteSpace(requestBody))
                throw new ValidationDomainException("Dados entrada não informados");

            var request = JsonSerializer.Deserialize<SendFileLinkRequest>(requestBody);
            if (string.IsNullOrWhiteSpace(request.ticketId))
                throw new ValidationDomainException("O ticketId é obrigatório");
     
            _logger.LogInformation($"Processando...");         
            _blobService.ValidateSendFileLinkRequest(request);
            var ticket = await _ticketService.ValidateTicketReadyToUploadAndRecover(request.ticketId);
            
            var fileName = $"videos/{request.ticketId}.{request.extension}";
            var url = _blobService.GenerateUploadSasUrl("videos", fileName);

            return new OkObjectResult(url);            
        }
        catch(ValidationDomainException domainException)
        {
            _logger.LogWarning(domainException.Error.message);
            return new BadRequestObjectResult(domainException.Error);
        }
        catch
        {
            _logger.LogError("Ocorreu um erro desconhecido ao obter a URL para upload, verifique os detalhes do log ou Application Insights");
            throw;
        }        
    }

}

