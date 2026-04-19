namespace DenisGYM;

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

public static class DatabaseHelper
{
    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (_connectionString == null)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false)
                    .Build();

                _connectionString = config.GetConnectionString("GymDB");
            }
            return _connectionString!;
        }
    }

    public static SqlConnection GetConnection()
        => new SqlConnection(ConnectionString);
}