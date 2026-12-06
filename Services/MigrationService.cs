using Microsoft.Data.SqlClient;

namespace migrationdb.Services
{
    public class MigrationService
    {
        private readonly SqlConnection _sqlConnection;
        private readonly SqlReaderService _sqlReader;
        private readonly MongoWriterService _mongoWriter;

        public MigrationService(
            SqlConnection sqlConnection,
            MongoWriterService mongoWriter)
        {
            _sqlConnection = sqlConnection;
            _mongoWriter = mongoWriter;
            _sqlReader = new SqlReaderService(sqlConnection);
        }

        public async Task<List<string>> GetAllTablesAsync()
        {
            List<string> tables = new();

            string query = @"
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE='BASE TABLE'
ORDER BY TABLE_NAME";

            using SqlCommand cmd = new(query, _sqlConnection);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                tables.Add(reader.GetString(0));
            }

            return tables;
        }

        public async Task MigrateTableAsync(
            string tableName,
            int batchSize)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nMigrating {tableName}");
            Console.ResetColor();

            await _mongoWriter.DropCollectionIfExistsAsync(tableName);

            int totalRows = 0;

            await foreach (var batch in _sqlReader.ReadTableInBatchesAsync(tableName, batchSize))
            {
                await _mongoWriter.WriteBatchAsync(tableName, batch);

                totalRows += batch.Count;

                Console.Write($"\rRows Migrated : {totalRows}");
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ {tableName} Completed ({totalRows} rows)");
            Console.ResetColor();
        }
    }
}