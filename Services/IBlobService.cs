namespace FNAzureNetflix;

public interface IBlobService
{
    string GenerateUploadSasUrl(string containerName, string fileName);
    void ValidateSendFileLinkRequest(SendFileLinkRequest? request);
}