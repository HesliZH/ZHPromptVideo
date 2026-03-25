using System.Data;
using Npgsql;

namespace ZHPromptVideo.Api.DAL;

public sealed class NpgsqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    public IDbConnection CreateConnection()
    {
        var connectionString = configuration.GetConnectionString("Postgres");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("ConnectionStrings:Postgres não está configurado.");
        }

        return new NpgsqlConnection(connectionString);
    }
}

