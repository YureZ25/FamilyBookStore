using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Data;

namespace Data
{
    public static class StartupTasks
    {
        public static async Task RunMigrateDbStartupTask(this IHost host, IHostEnvironment env, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("SqlServer");
            await using var connection = new SqlConnection(connectionString);

            try
            {
                await connection.OpenAsync();
            }
            catch (SqlException ex) when (ex.Number == 4060)
            {
                await CreateDatabaseIfMissing(connectionString);
                SqlConnection.ClearPool(connection);
                await connection.OpenAsync();
            }

            var seedDemoUser = bool.TryParse(configuration["Database:SeedDemoUser"], out var configuredSeedDemoUser)
                && configuredSeedDemoUser;
            await using var transaction = connection.BeginTransaction();

            foreach (var scriptsDir in Directory.GetDirectories(Path.Combine(env.ContentRootPath, "sql-scripts")).OrderBy(x => x))
            {
                foreach (var filePath in Directory.GetFiles(scriptsDir).OrderBy(x => x))
                {
                    if (!seedDemoUser && Path.GetFileName(filePath) == "00.users.sql")
                        continue;

                    await using var command = connection.CreateCommand();
                    command.Transaction = transaction;
                    command.CommandText = await File.ReadAllTextAsync(filePath);
                    await command.ExecuteNonQueryAsync();
                }
            }

            await transaction.CommitAsync();
        }

        private static async Task CreateDatabaseIfMissing(string connectionString)
        {
            var masterConnectionString = new SqlConnectionStringBuilder(connectionString);
            var database = masterConnectionString.InitialCatalog;
            masterConnectionString.InitialCatalog = "master";

            await using var connection = new SqlConnection(masterConnectionString.ConnectionString);
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = """
                IF DB_ID(@database) IS NULL
                BEGIN
                    DECLARE @sql nvarchar(max) = N'CREATE DATABASE ' + QUOTENAME(@database);
                    EXEC sys.sp_executesql @sql;
                END;
                """;
            command.Parameters.Add("@database", SqlDbType.NVarChar, 128).Value = database;
            await command.ExecuteNonQueryAsync();
        }
    }
}
