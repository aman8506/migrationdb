using migrationdb.Models;
using migrationdb.Services;
using MongoDB.Bson;

MigrationSettings settings = new()
{
    SqlConnectionString = "Server=YOUR_SERVER_NAME;Database=YOUR_DB_NAME;Integrated Security=True;TrustServerCertificate=True;",
    MongoConnectionString = "mongodb://localhost:27017",
    MongoDatabaseName = "YOUR_DB_NAME",
    BatchSize = 1000
};

Console.WriteLine("======================================");
Console.WriteLine(" SQL Server -> MongoDB Migration Tool");
Console.WriteLine("======================================");
Console.WriteLine();

DatabaseService databaseService = new(
    settings.SqlConnectionString,
    settings.MongoConnectionString);

try
{
    using var sqlConnection = databaseService.GetSqlConnection();

    await sqlConnection.OpenAsync();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("✓ Connected to SQL Server");

    var mongoDatabase = databaseService.GetMongoDatabase(settings.MongoDatabaseName);

    await mongoDatabase.RunCommandAsync<BsonDocument>(
        new BsonDocument("ping", 1));

    Console.WriteLine("✓ Connected to MongoDB");

    Console.ResetColor();

    
    var mongoWriter = new MongoWriterService(mongoDatabase);

    var migrationService = new MigrationService(
        sqlConnection,
        mongoWriter);

   
    var tables = await migrationService.GetAllTablesAsync();

    Console.WriteLine();
    Console.WriteLine($"Found {tables.Count} tables.");
    Console.WriteLine();

   
    foreach (var table in tables)
    {
        await migrationService.MigrateTableAsync(
            table,
            settings.BatchSize);
    }

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine();
    Console.WriteLine("======================================");
    Console.WriteLine(" Migration Completed Successfully");
    Console.WriteLine("======================================");
    Console.ResetColor();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine();
    Console.WriteLine("ERROR:");
    Console.WriteLine(ex.Message);
    Console.ResetColor();
}

Console.WriteLine();
Console.WriteLine("Press any key to exit...");
Console.ReadKey();