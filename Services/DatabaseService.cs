using Microsoft.Data.SqlClient;
using MongoDB.Driver;

namespace migrationdb.Services
{
    public class DatabaseService
    {
        private readonly string _sqlConnection;
        private readonly string _mongoConnection;

        public DatabaseService(string sqlConnection, string mongoConnection)
        {
            _sqlConnection = sqlConnection;
            _mongoConnection = mongoConnection;
        }

        public SqlConnection GetSqlConnection()
        {
            return new SqlConnection(_sqlConnection);
        }

        public IMongoDatabase GetMongoDatabase(string databaseName)
        {
            var client = new MongoClient(_mongoConnection);
            return client.GetDatabase(databaseName);
        }
    }
}