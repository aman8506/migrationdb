namespace migrationdb.Models
{
    public class MigrationSettings
    {
        public string SqlConnectionString { get; set; } = string.Empty;

        public string MongoConnectionString { get; set; } = string.Empty;

        public string MongoDatabaseName { get; set; } = string.Empty;

        public int BatchSize { get; set; } = 1000;
    }
}