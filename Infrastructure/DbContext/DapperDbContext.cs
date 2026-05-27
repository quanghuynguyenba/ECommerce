using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Infrastructure.DbContext;

public class DapperDbContext
{
    private readonly IConfiguration _configuration;
    private readonly IDbConnection _connection;
    public DapperDbContext(IConfiguration configuration)
    {
        _configuration = configuration;
        string? connectionString = configuration.GetConnectionString("PostgresConnection");
        
        // Create new NpgsqlConnection with the retrieved connection string
        _connection = new NpgsqlConnection(connectionString);
    }

    public IDbConnection DbConnection => _connection;
}