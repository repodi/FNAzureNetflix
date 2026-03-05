namespace FNAzureNetflix;

public interface ICosmosService
{
    Task SaveAsync<T>(string databaseName, string containerName, T item, string partitionKey);
    Task<T?> GetByIdAsync<T>(string databaseName, string containerName, string id, string partitionKey);
}