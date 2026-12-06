# MSSQL to MongoDB Data Migrator

A straightforward .NET console application designed to migrate data from Microsoft SQL Server (MSSQL) to MongoDB. Simply configure your source and destination connection strings and run the app to transfer your data.

## Features
- Connects directly to Microsoft SQL Server (SSMS / LocalDB / SQL Express) and MongoDB.
- Clean, modular structure (`Helpers`, `Models`, `Services`) for easy customization.
- Zero complex setup—just update the connection strings and run.

## Quick Start
1. Clone this repository.
2. Open `Program.cs` (or your configuration file) and update `SqlConnectionString` and `MongoConnectionString` with your database details.
3. Run the application:
   ```bash
   dotnet run
