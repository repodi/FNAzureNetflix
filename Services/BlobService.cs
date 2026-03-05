using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Microsoft.Extensions.Logging;

namespace FNAzureNetflix;

public class BlobService : IBlobService
{
    private readonly ILogger<BlobService> _logger;
    private readonly BlobServiceClient _blobServiceClient;

    public BlobService(ILogger<BlobService> logger, 
        BlobServiceClient blobServiceClient)
    {
        _logger = logger;
        _blobServiceClient = blobServiceClient;
    }

    public string GenerateUploadSasUrl(string containerName, string fileName)
    {
        var container = _blobServiceClient.GetBlobContainerClient(containerName);
        container.CreateIfNotExists();

        var blob = container.GetBlobClient(fileName);

        var sasBuilder = new BlobSasBuilder
        {
            BlobContainerName = containerName,
            BlobName = fileName,
            Resource = "b",
            ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(30)
        };

        sasBuilder.SetPermissions(BlobSasPermissions.Create | BlobSasPermissions.Write);

        var sasToken = blob.GenerateSasUri(sasBuilder);

        return sasToken.ToString();
    }    


    public void ValidateSendFileLinkRequest(SendFileLinkRequest? request)
    {
        _logger.LogInformation("Validando dados");

        if (request == null)
            throw new ValidationDomainException("Dados entrada não informados");

        var listErrors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.fileName))
            listErrors.Add("O nome do arquivo é obrigatório");

        if (string.IsNullOrWhiteSpace(request.extension))
            listErrors.Add("A extensão do arquivo é obrigatória");

        if (request.fileType == null)
            listErrors.Add("O tipo do arquivo é obrigatório");
        else if(!Enum.IsDefined(typeof(EFileType), request.fileType)) 
            listErrors.Add("O tipo do arquivo é inválido");

        if (listErrors.Count() > 0)
            throw new ValidationDomainException("Dados informados inválidos, verifique os erros", listErrors);

        _logger.LogInformation("Ticket validado");
    }


}