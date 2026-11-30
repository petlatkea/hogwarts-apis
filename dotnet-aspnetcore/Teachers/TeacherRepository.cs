using Dapper;
using Hogwarts.Api.Houses;
using Npgsql;

namespace Hogwarts.Api.Teachers;

public sealed class TeacherRepository(NpgsqlDataSource dataSource)
{
    private const string Select = $"""
        SELECT t.id, t.name, {HouseRepository.Columns}
        FROM teacher t
        JOIN house h ON h.id = t.house_id
        """;

    public async Task<IReadOnlyList<Teacher>> FindAllAsync()
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var teachers = await connection.QueryAsync<Teacher, House, Teacher>(
            Select + " ORDER BY t.id",
            (teacher, house) => teacher with { House = house },
            splitOn: "id");
        return teachers.ToList();
    }

    public async Task<Teacher?> FindByIdAsync(long id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var teachers = await connection.QueryAsync<Teacher, House, Teacher>(
            Select + " WHERE t.id = @Id",
            (teacher, house) => teacher with { House = house },
            new { Id = id },
            splitOn: "id");
        return teachers.FirstOrDefault();
    }

    public async Task<Teacher> CreateAsync(TeacherRequest request)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var id = await connection.ExecuteScalarAsync<long>(
            """
            INSERT INTO teacher (name, house_id)
            VALUES (@Name, @HouseId)
            RETURNING id
            """,
            new { request.Name, request.HouseId });
        return (await FindByIdAsync(id))!;
    }

    /// <returns>The updated teacher, or null if it does not exist.</returns>
    public async Task<Teacher?> UpdateAsync(long id, TeacherRequest request)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var rows = await connection.ExecuteAsync(
            """
            UPDATE teacher
            SET name = @Name, house_id = @HouseId
            WHERE id = @Id
            """,
            new { Id = id, request.Name, request.HouseId });
        return rows == 0 ? null : await FindByIdAsync(id);
    }

    /// <returns>True if a row was deleted.</returns>
    public async Task<bool> DeleteAsync(long id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.ExecuteAsync("DELETE FROM teacher WHERE id = @Id", new { Id = id }) > 0;
    }
}
