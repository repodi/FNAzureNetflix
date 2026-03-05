using Microsoft.Azure.Cosmos;

namespace FNAzureNetflix;

public class CosmosService : ICosmosService
{
    private readonly CosmosClient _cosmosClient;

    public CosmosService(CosmosClient cosmosClient)
    {
        _cosmosClient = cosmosClient;
    }

    public async Task SaveAsync<T>(string databaseName, string containerName, T item, string partitionKey)
    {
        var container = _cosmosClient
            .GetContainer(databaseName, containerName);

        await container.CreateItemAsync(
            item,
            new PartitionKey(partitionKey));
    }

    public async Task<T?> GetByIdAsync<T>(
            string databaseName,
            string containerName,
            string id,
            string partitionKey)
    {
        var container = _cosmosClient.GetContainer(databaseName, containerName);

        try
        {
            var response = await container.ReadItemAsync<T>(
                id,
                new PartitionKey(partitionKey));

            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return default;
        }
    }

}