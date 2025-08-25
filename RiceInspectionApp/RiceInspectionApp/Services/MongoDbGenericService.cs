using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace RiceInspectionApp.Services
{
    public class MongoDbGenericService<T> where T : class
    {
        private readonly IMongoCollection<T> _collection;

        public MongoDbGenericService(IOptions<MongoDBSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);

            // ใช้ชื่อ class เป็นชื่อ Collection เช่น "Inspection"
            var collectionName = typeof(T).Name;
            _collection = database.GetCollection<T>(collectionName);
        }

        public async Task<List<T>> GetAllAsync() =>
            await _collection.Find(_ => true).ToListAsync();

        public async Task<T?> GetByIdAsync(ObjectId id) =>
            await _collection.Find(Builders<T>.Filter.Eq("_id", id)).FirstOrDefaultAsync();

        public async Task CreateAsync(T entity) =>
            await _collection.InsertOneAsync(entity);
        public async Task DeleteAsync(ObjectId id) =>
       await _collection.DeleteOneAsync(Builders<T>.Filter.Eq("_id", id));


        public async Task UpdateAsync(ObjectId id, T entity) =>
            await _collection.ReplaceOneAsync(Builders<T>.Filter.Eq("_id", id), entity);

    }
}
