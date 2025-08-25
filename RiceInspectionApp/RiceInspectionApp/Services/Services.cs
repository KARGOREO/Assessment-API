using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RiceInspectionApp.Models;

namespace RiceInspectionApp.Services
{
    public class ProductService
    {
        private readonly IMongoCollection<RiceModel> _products;

        public ProductService(IOptions<MongoDBSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(settings.Value.DatabaseName);

            _products = mongoDatabase.GetCollection<RiceModel>(settings.Value.ProductsCollection);
        }

        public async Task<List<RiceModel>> GetAsync() =>
            await _products.Find(_ => true).ToListAsync();

        public async Task<RiceModel?> GetAsync(string id) =>
            await _products.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(RiceModel newProduct) =>
            await _products.InsertOneAsync(newProduct);

        public async Task UpdateAsync(string id, RiceModel updatedProduct) =>
            await _products.ReplaceOneAsync(x => x.Id == id, updatedProduct);

        public async Task RemoveAsync(string id) =>
            await _products.DeleteOneAsync(x => x.Id == id);
    }

    public class MongoDBSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
        public string ProductsCollection { get; set; } = null!;
    }
}
