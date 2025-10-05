using Azure.Data.Tables;
using Azure.Identity;
using CosmosMVCApp.Models;

namespace ICE_Task_2.Services
{
    public class TableService
    {
        private readonly string _endpoint = "<your-cosmos-db-table-endpoint>";
        private readonly string _tableName = "cosmicworks-products";

        public TableClient GetTableClient()
        {
            var serviceClient = new TableServiceClient(
                new Uri(_endpoint),
                new DefaultAzureCredential()
            );
            return serviceClient.GetTableClient(_tableName);
        }

        public async Task UpsertProductAsync(ProductEntity product)
        {
            var client = GetTableClient();
            await client.UpsertEntityAsync(product, TableUpdateMode.Replace);
        }

        public async Task<ProductEntity> GetProductAsync(string partitionKey, string rowKey)
        {
            var client = GetTableClient();
            var response = await client.GetEntityAsync<ProductEntity>(rowKey, partitionKey);
            return response.Value;
        }

        public async Task<List<ProductEntity>> QueryProductsAsync(string partitionKey)
        {
            var client = GetTableClient();
            var results = client.QueryAsync<ProductEntity>(p => p.PartitionKey == partitionKey);

            var list = new List<ProductEntity>();
            await foreach (var item in results)
            {
                list.Add(item);
            }
            return list;
        }
    }
}
