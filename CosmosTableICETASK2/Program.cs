using System;
using Azure;
using Azure.Data.Tables;
using Azure.Identity;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var serviceClient = new TableServiceClient(
            new Uri("https://<your-account-name>.table.cosmos.azure.com"),//Dont exactly know how to create the azure cosmos since I see payment methods there
            new DefaultAzureCredential()
        );

        // Get a reference to a table
        var tableClient = serviceClient.GetTableClient("Products");

        // Create an entity
        var product = new Product
        {
            RowKey = Guid.NewGuid().ToString(),
            PartitionKey = "gear-surf-surfboards",
            Name = "Surfboard",
            Quantity = 10,
            Price = 300.00m,
            Clearance = true
        };

        // Insert or update
        await tableClient.UpsertEntityAsync(product);

        Console.WriteLine("Entity inserted!");

        // Retrieve it back
        var retrieved = await tableClient.GetEntityAsync<Product>(
            rowKey: product.RowKey,
            partitionKey: product.PartitionKey
        );

        Console.WriteLine($"Retrieved: {retrieved.Value.Name} - {retrieved.Value.Price}");
    }
}
