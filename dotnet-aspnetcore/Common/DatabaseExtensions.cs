using Dapper;
using Npgsql;

namespace Hogwarts.Api.Common;

public static class DatabaseExtensions
{
    /// <summary>
    /// Registers a pooled <see cref="NpgsqlDataSource"/> built from DB_HOST, DB_PORT, DB_NAME,
    /// DB_USER and DB_PASSWORD, and configures Dapper to map snake_case columns to PascalCase properties.
    /// </summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        var connectionString = new NpgsqlConnectionStringBuilder
        {
            Host = configuration["DB_HOST"] ?? "localhost",
            Port = configuration.GetValue("DB_PORT", 5432),
            Database = configuration["DB_NAME"] ?? "hogwarts",
            Username = configuration["DB_USER"] ?? "hogwarts",
            Password = configuration["DB_PASSWORD"] ?? "hogwarts",
        }.ConnectionString;

        services.AddNpgsqlDataSource(connectionString);
        return services;
    }
}
