using Dapper;
using Npgsql;

namespace Hogwarts.Api.Houses;

public sealed class HouseRepository(NpgsqlDataSource dataSource)
{
    /// <summary>
    /// Column list for the house table (alias "h"). Always placed last in a query so that
    /// Dapper's multi-mapping can split the row at the house's "id" column.
    /// </summary>
    public const string Columns = "h.id, h.name, h.founder, h.color1, h.color2";

    public async Task<IReadOnlyList<House>> FindAllAsync()
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var houses = await connection.QueryAsync<House>($"SELECT {Columns} FROM house h ORDER BY h.id");
        return houses.ToList();
    }

    public async Task<House?> FindByIdAsync(long id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.QuerySingleOrDefaultAsync<House>(
            $"SELECT {Columns} FROM house h WHERE h.id = @Id",
            new { Id = id });
    }
}
