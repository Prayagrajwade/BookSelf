using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using MongoService.Domain.Entities;

namespace MongoService.Infrastructure.Persistence
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration["MongoDB:ConnectionString"];
            var databaseName = configuration["MongoDB:DatabaseName"];

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);

            CreateIndexes();
        }

        public IMongoCollection<BookDocument> Books
            => _database.GetCollection<BookDocument>("books");

        private void CreateIndexes()
        {
            var indexKeys = Builders<BookDocument>.IndexKeys.Ascending(b => b.Isbn);
            var indexOptions = new CreateIndexOptions { Unique = true, Sparse = true };
            Books.Indexes.CreateOne(new CreateIndexModel<BookDocument>(indexKeys, indexOptions));
        }
    }
}
