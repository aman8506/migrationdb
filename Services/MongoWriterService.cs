using MongoDB.Bson;
using MongoDB.Driver;

namespace migrationdb.Services
{
    public class MongoWriterService
    {
        private readonly IMongoDatabase _database;

        public MongoWriterService(IMongoDatabase database)
        {
            _database = database;
        }

        public async Task WriteBatchAsync(
            string tableName,
            List<BsonDocument> batch)
        {
            if (batch.Count == 0)
                return;

            var collection = _database.GetCollection<BsonDocument>(tableName);

            await collection.InsertManyAsync(batch);
        }

        public async Task<bool> CollectionExistsAsync(string collectionName)
        {
            var filter = new BsonDocument("name", collectionName);

            var collections = await _database.ListCollectionsAsync(
                new ListCollectionsOptions
                {
                    Filter = filter
                });

            return await collections.AnyAsync();
        }

        public async Task DropCollectionIfExistsAsync(string collectionName)
        {
            if (await CollectionExistsAsync(collectionName))
            {
                await _database.DropCollectionAsync(collectionName);
            }
        }
    }
}