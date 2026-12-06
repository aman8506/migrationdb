using Microsoft.Data.SqlClient;
using MongoDB.Bson;

namespace migrationdb.Services
{
    public class SqlReaderService
    {
        private readonly SqlConnection _connection;

        public SqlReaderService(SqlConnection connection)
        {
            _connection = connection;
        }

        public async IAsyncEnumerable<List<BsonDocument>> ReadTableInBatchesAsync(
            string tableName,
            int batchSize)
        {
            string query = $"SELECT * FROM [{tableName}]";

            using SqlCommand cmd = new(query, _connection);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            List<BsonDocument> batch = new();

            while (await reader.ReadAsync())
            {
                BsonDocument doc = new();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    string column = reader.GetName(i);

                    doc[column] = reader.IsDBNull(i)
                        ? BsonNull.Value
                        : BsonValue.Create(reader.GetValue(i));
                }

                batch.Add(doc);

                if (batch.Count >= batchSize)
                {
                    yield return batch;

                    batch = new List<BsonDocument>();
                }
            }

            if (batch.Count > 0)
            {
                yield return batch;
            }
        }
    }
}